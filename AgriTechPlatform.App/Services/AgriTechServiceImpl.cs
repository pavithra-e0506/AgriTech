using AgriTechPlatform.App.Dao;
using AgriTechPlatform.App.Entity;
using AgriTechPlatform.App.Exceptions;

namespace AgriTechPlatform.App.Services
{
    public class AgriTechServiceImpl : IAgriTechService
    {
        private readonly IAgriTechDao _dao;

        public AgriTechServiceImpl(IAgriTechDao dao)
        {
            _dao = dao ?? throw new ArgumentNullException(nameof(dao));
        }

        // ---------------- FR1 ----------------
        public int RegisterFarmer(Farmer farmer, string performedBy = "System")
        {
            if (string.IsNullOrWhiteSpace(farmer.FullName) || string.IsNullOrWhiteSpace(farmer.Phone) || string.IsNullOrWhiteSpace(farmer.Email))
                throw new InvalidOperationRuleException("Farmer name, phone, and email are required.");

            int id = _dao.InsertFarmer(farmer);
            _dao.WriteAudit("REGISTER", "Farmer", id, performedBy, $"Registered farmer {farmer.FullName}.");
            return id;
        }

        public int RegisterPlot(Plot plot, string performedBy = "System")
        {
            if (plot.AreaAcres <= 0)
                throw new InvalidOperationRuleException("Plot area must be greater than zero.");

            if (!_dao.FarmerExists(plot.FarmerId))
                throw new RecordNotFoundException($"Farmer with ID {plot.FarmerId} was not found.");

            int id = _dao.InsertPlot(plot);
            _dao.WriteAudit("REGISTER", "Plot", id, performedBy, $"Registered plot {plot.PlotName} ({plot.AreaAcres} acres).");
            return id;
        }

        public int RegisterCrop(Crop crop, string performedBy = "System")
        {
            if (string.IsNullOrWhiteSpace(crop.CropName) || crop.ExpectedDurationDays <= 0)
                throw new InvalidOperationRuleException("Crop name is required and duration must be > 0.");

            int id = _dao.InsertCrop(crop);
            _dao.WriteAudit("REGISTER", "Crop", id, performedBy, $"Registered crop {crop.CropName}.");
            return id;
        }

        public int RegisterBuyer(Buyer buyer, string performedBy = "System")
        {
            if (string.IsNullOrWhiteSpace(buyer.BuyerName) || string.IsNullOrWhiteSpace(buyer.Phone) || string.IsNullOrWhiteSpace(buyer.Email))
                throw new InvalidOperationRuleException("Buyer name, phone, and email are required.");

            int id = _dao.InsertBuyer(buyer);
            _dao.WriteAudit("REGISTER", "Buyer", id, performedBy, $"Registered buyer {buyer.BuyerName}.");
            return id;
        }

        public List<Farmer> GetAllFarmers() => _dao.GetAllFarmers();
        public List<Plot> GetAllPlots() => _dao.GetAllPlots();
        public List<Crop> GetAllCrops() => _dao.GetAllCrops();
        public List<Input> GetAllInputs() => _dao.GetAllInputs();
        public List<Buyer> GetAllBuyers() => _dao.GetAllBuyers();

        // ---------------- FR2 (BR1 & BR2) ----------------
        public int PlanCropCycle(CropCycle cycle, string performedBy = "System")
        {
            if (cycle.ExpectedHarvestDate < cycle.StartDate)
                throw new InvalidOperationRuleException("Expected harvest date cannot be before start date.");

            if (!_dao.PlotExists(cycle.PlotId))
                throw new RecordNotFoundException($"Plot with ID {cycle.PlotId} was not found.");

            if (!_dao.CropExists(cycle.CropId))
                throw new RecordNotFoundException($"Crop with ID {cycle.CropId} was not found.");

            // BR1: Overlapping crop cycles on the same plot
            if (_dao.HasOverlappingCycle(cycle.PlotId, cycle.StartDate, cycle.ExpectedHarvestDate))
                throw new OverlappingCropCycleException($"BR1 Violation: Plot {cycle.PlotId} already has an overlapping crop cycle.");

            int id = _dao.InsertCropCycle(cycle);
            _dao.WriteAudit("PLAN_CYCLE", "CropCycle", id, performedBy, $"Planned cycle on Plot {cycle.PlotId} for Crop {cycle.CropId}.");
            return id;
        }

        public void MarkCycleSown(int cycleId, string performedBy = "System")
        {
            if (!_dao.MarkCycleSown(cycleId))
                throw new InvalidOperationRuleException($"Cycle {cycleId} could not be marked as Sown (not found or not in Planned status).");

            _dao.WriteAudit("MARK_SOWN", "CropCycle", cycleId, performedBy, $"Crop cycle {cycleId} moved to Sown.");
        }

        public int LogInputUsage(InputUsage usage, string performedBy = "System")
        {
            if (usage.Quantity <= 0)
                throw new InvalidOperationRuleException("Input quantity must be greater than zero.");

            var expectedHarvestDate = _dao.GetCycleExpectedHarvestDate(usage.CycleId)
                ?? throw new RecordNotFoundException($"Crop cycle {usage.CycleId} was not found.");

            var inputDetails = _dao.GetInputDetails(usage.InputId)
                ?? throw new RecordNotFoundException($"Input {usage.InputId} was not found.");

            // BR2: Restricted pesticide cannot be used within 14 days before expected harvest
            if (inputDetails.IsRestricted)
            {
                int daysBeforeHarvest = (expectedHarvestDate.Date - usage.AppliedDate.Date).Days;
                if (daysBeforeHarvest < 14)
                    throw new RestrictedPesticideException(
                        $"BR2 Violation: Restricted pesticide cannot be used within 14 days of expected harvest (only {daysBeforeHarvest} day(s) remaining).");
            }

            decimal totalCost = inputDetails.UnitCost * usage.Quantity;
            int id = _dao.InsertInputUsage(usage, totalCost);
            _dao.WriteAudit("LOG_INPUT", "InputUsage", id, performedBy, $"Logged {usage.Quantity} units of Input {usage.InputId} on Cycle {usage.CycleId} (Cost: {totalCost:F2}).");
            return id;
        }

        public List<CropCycle> GetAllCropCycles() => _dao.GetAllCropCycles();

        // ---------------- FR3 (BR3) ----------------
        public void RecordHarvest(int cycleId, DateTime actualHarvestDate, decimal harvestedQty, string performedBy = "System")
        {
            if (harvestedQty <= 0)
                throw new InvalidOperationRuleException("Harvested quantity must be greater than zero.");

            var cycle = _dao.GetAllCropCycles().FirstOrDefault(c => c.CycleId == cycleId)
                ?? throw new RecordNotFoundException($"Crop cycle {cycleId} was not found.");

            if (cycle.Status == "Sold")
                throw new InvalidOperationRuleException($"Cycle {cycleId} is already Sold and cannot be re-harvested.");

            if (actualHarvestDate.Date < cycle.StartDate.Date)
                throw new InvalidOperationRuleException($"Actual harvest date ({actualHarvestDate:yyyy-MM-dd}) cannot be before start date ({cycle.StartDate:yyyy-MM-dd}).");

            if (!_dao.UpdateHarvest(cycleId, actualHarvestDate, harvestedQty))
                throw new RecordNotFoundException($"Crop cycle {cycleId} was not found.");

            _dao.WriteAudit("RECORD_HARVEST", "CropCycle", cycleId, performedBy, $"Harvested {harvestedQty:F2} units on {actualHarvestDate:yyyy-MM-dd}.");
        }

        public int ListProduceLot(ProduceLot lot, string performedBy = "System")
        {
            if (lot.Quantity <= 0 || lot.ReservePrice < 0)
                throw new InvalidOperationRuleException("Lot quantity must be > 0 and reserve price cannot be negative.");

            decimal harvestedQty = _dao.GetCycleHarvestedQty(lot.CycleId)
                ?? throw new RecordNotFoundException($"Crop cycle {lot.CycleId} was not found.");

            decimal alreadyListed = _dao.GetTotalListedQtyForCycle(lot.CycleId);
            decimal available = harvestedQty - alreadyListed;

            // BR3: Lot cannot be larger than harvested quantity (remaining un-lotted harvest)
            if (lot.Quantity > available)
                throw new InsufficientHarvestException(
                    $"BR3 Violation: Requested lot quantity ({lot.Quantity:F2}) exceeds available harvest ({available:F2}).");

            int id = _dao.InsertProduceLot(lot);
            _dao.WriteAudit("LIST_LOT", "ProduceLot", id, performedBy, $"Listed lot {lot.LotCode} ({lot.Quantity:F2} units, reserve {lot.ReservePrice:F2}).");
            return id;
        }

        public List<ProduceLot> GetListedProduceLots() => _dao.GetListedProduceLots();
        public List<ProduceLot> GetAllProduceLots() => _dao.GetAllProduceLots();

        // ---------------- FR4 (BR4 + SQL Transaction) ----------------
        public int RecordSale(int lotId, int buyerId, decimal salePrice, decimal commissionRate, DateTime saleDate, string performedBy = "System")
        {
            if (commissionRate < 0 || commissionRate > 1)
                throw new InvalidOperationRuleException("Commission rate must be between 0 and 1 (e.g., 0.05 for 5%).");

            var lot = _dao.GetLotForSale(lotId)
                ?? throw new RecordNotFoundException($"Produce lot {lotId} was not found.");

            if (lot.Status == "Sold")
                throw new InvalidOperationRuleException($"Produce lot {lotId} is already sold.");

            // BR4: Sale price cannot be lower than reserve price
            if (salePrice < lot.ReservePrice)
                throw new PriceBelowReserveException(
                    $"BR4 Violation: Sale price ({salePrice:F2}) cannot be lower than reserve price ({lot.ReservePrice:F2}).");

            if (!_dao.BuyerExists(buyerId))
                throw new RecordNotFoundException($"Buyer with ID {buyerId} was not found.");

            decimal commissionAmt = Math.Round(salePrice * commissionRate, 2);
            return _dao.RecordSaleTransaction(lotId, buyerId, salePrice, commissionAmt, saleDate, performedBy);
        }

        // ---------------- FR5 ----------------
        public (decimal Revenue, decimal InputCost, decimal Commission, decimal NetProfit) GetCycleProfit(int cycleId)
        {
            return _dao.GetCycleProfit(cycleId)
                ?? throw new RecordNotFoundException($"Crop cycle {cycleId} was not found.");
        }

        // ---------------- Reports R1–R3 ----------------
        public List<(string CropName, decimal TotalHarvestQty, decimal TotalAcres, decimal YieldPerAcre)> GetYieldPerAcreReport()
            => _dao.GetYieldPerAcreReport();

        public List<(int CycleId, string FarmerName, string PlotName, string CropName, string Status, decimal InputCost, decimal Revenue, decimal Commission, decimal NetProfit)> GetCostVsRevenueReport()
            => _dao.GetCostVsRevenueReport();

        public List<(string CropName, int TotalCycles, decimal TotalRevenue, decimal TotalInputCost, decimal TotalCommission, decimal TotalNetProfit)> GetMostProfitableCropsReport()
            => _dao.GetMostProfitableCropsReport();

        // ---------------- Extra 1: Automated Harvest & Safety Alerts ----------------
        public List<(int CycleId, string PlotName, string CropName, DateTime ExpectedHarvestDate, int DaysRemaining, string AlertType)> GetActiveAlerts()
        {
            var raw = _dao.GetUpcomingOrOverdueCycles();
            var alerts = new List<(int, string, string, DateTime, int, string)>();
            foreach (var row in raw)
            {
                string alertType = row.DaysRemaining <= 0 ? "HARVEST OVERDUE" : row.DaysRemaining <= 7 ? "HARVEST SOON" : "PESTICIDE LOCKOUT (14d)";
                alerts.Add((row.CycleId, row.PlotName, row.CropName, row.ExpectedHarvestDate, row.DaysRemaining, alertType));
            }
            return alerts;
        }

        // ---------------- Extra 2: Audit Logging ----------------
        public List<AuditLog> GetRecentAuditLogs(int top = 20) => _dao.GetRecentAuditLogs(top);

        // ---------------- Extra 3: Smart Yield & Price Analytics ----------------
        public (decimal CycleYieldPerAcre, decimal CropAvgYieldPerAcre, decimal VariancePercent) GetYieldBenchmark(int cycleId)
        {
            var info = _dao.GetCycleYieldInfo(cycleId)
                ?? throw new RecordNotFoundException($"Harvested crop cycle {cycleId} was not found.");

            decimal avgYield = _dao.GetCropAvgYieldPerAcre(info.CropId);
            decimal variance = avgYield == 0 ? 0 : Math.Round(((info.CycleYieldPerAcre - avgYield) / avgYield) * 100m, 2);
            return (info.CycleYieldPerAcre, avgYield, variance);
        }

        public decimal GetSuggestedReservePrice(int cycleId, decimal lotQuantity, decimal targetMarginPercent)
        {
            if (lotQuantity <= 0)
                throw new InvalidOperationRuleException("Lot quantity must be greater than zero.");

            if (targetMarginPercent < 0)
                throw new InvalidOperationRuleException("Target profit margin cannot be negative.");

            var info = _dao.GetCycleCostInfo(cycleId)
                ?? throw new RecordNotFoundException($"Crop cycle {cycleId} was not found.");

            if (info.HarvestedQty <= 0)
                throw new InvalidOperationRuleException($"Cycle {cycleId} has no harvested quantity yet.");

            decimal allocatedCost = info.TotalInputCost * (lotQuantity / info.HarvestedQty);
            return Math.Round(allocatedCost * (1m + targetMarginPercent / 100m), 2);
        }
    }
}