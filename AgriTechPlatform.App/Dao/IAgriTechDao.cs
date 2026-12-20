using AgriTechPlatform.App.Entity;

namespace AgriTechPlatform.App.Dao
{
    public interface IAgriTechDao
    {
        // Audit
        void WriteAudit(string action, string entity, int? recordId, string performedBy, string details);
        List<AuditLog> GetRecentAuditLogs(int top = 20);

        // Master Data (FR1)
        int InsertFarmer(Farmer farmer);
        bool FarmerExists(int farmerId);
        List<Farmer> GetAllFarmers();

        int InsertPlot(Plot plot);
        bool PlotExists(int plotId);
        List<Plot> GetAllPlots();

        int InsertCrop(Crop crop);
        bool CropExists(int cropId);
        List<Crop> GetAllCrops();

        int InsertBuyer(Buyer buyer);
        bool BuyerExists(int buyerId);
        List<Buyer> GetAllBuyers();

        List<Input> GetAllInputs();
        (decimal UnitCost, bool IsRestricted)? GetInputDetails(int inputId);

        // Crop Cycles & Inputs (FR2)
        bool HasOverlappingCycle(int plotId, DateTime startDate, DateTime expectedHarvestDate);
        int InsertCropCycle(CropCycle cycle);
        bool MarkCycleSown(int cycleId);
        DateTime? GetCycleExpectedHarvestDate(int cycleId);
        int InsertInputUsage(InputUsage usage, decimal totalCost);
        List<CropCycle> GetAllCropCycles();

        // Harvest & Lots (FR3)
        bool UpdateHarvest(int cycleId, DateTime actualHarvestDate, decimal harvestedQty);
        decimal? GetCycleHarvestedQty(int cycleId);
        decimal GetTotalListedQtyForCycle(int cycleId);
        int InsertProduceLot(ProduceLot lot);
        List<ProduceLot> GetListedProduceLots();
        List<ProduceLot> GetAllProduceLots();

        // Sales (FR4 - Transactional)
        int RecordSaleTransaction(int lotId, int buyerId, decimal salePrice, decimal commissionAmt, DateTime saleDate, string performedBy);
        (int CycleId, decimal ReservePrice, string Status)? GetLotForSale(int lotId);

        // Profit & Reports (FR5, R1–R3)
        (decimal Revenue, decimal InputCost, decimal Commission, decimal NetProfit)? GetCycleProfit(int cycleId);
        List<(string CropName, decimal TotalHarvestQty, decimal TotalAcres, decimal YieldPerAcre)> GetYieldPerAcreReport();
        List<(int CycleId, string FarmerName, string PlotName, string CropName, string Status, decimal InputCost, decimal Revenue, decimal Commission, decimal NetProfit)> GetCostVsRevenueReport();
        List<(string CropName, int TotalCycles, decimal TotalRevenue, decimal TotalInputCost, decimal TotalCommission, decimal TotalNetProfit)> GetMostProfitableCropsReport();

        // Alerts & Analytics
        List<(int CycleId, string PlotName, string CropName, DateTime ExpectedHarvestDate, int DaysRemaining)> GetUpcomingOrOverdueCycles();
        (int CropId, decimal CycleYieldPerAcre)? GetCycleYieldInfo(int cycleId);
        decimal GetCropAvgYieldPerAcre(int cropId);
        (decimal HarvestedQty, decimal TotalInputCost)? GetCycleCostInfo(int cycleId);
    }
}