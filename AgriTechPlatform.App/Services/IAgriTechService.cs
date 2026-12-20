using AgriTechPlatform.App.Entity;

namespace AgriTechPlatform.App.Services
{
    public interface IAgriTechService
    {
        // FR1: Register Farmers, Plots, Crops, and Buyers
        int RegisterFarmer(Farmer farmer, string performedBy = "System");
        int RegisterPlot(Plot plot, string performedBy = "System");
        int RegisterCrop(Crop crop, string performedBy = "System");
        int RegisterBuyer(Buyer buyer, string performedBy = "System");

        List<Farmer> GetAllFarmers();
        List<Plot> GetAllPlots();
        List<Crop> GetAllCrops();
        List<Input> GetAllInputs();
        List<Buyer> GetAllBuyers();

        // FR2: Plan Crop Cycles & Log Input Usage (BR1 & BR2 enforced)
        int PlanCropCycle(CropCycle cycle, string performedBy = "System");
        void MarkCycleSown(int cycleId, string performedBy = "System");
        int LogInputUsage(InputUsage usage, string performedBy = "System");
        List<CropCycle> GetAllCropCycles();

        // FR3: Record Harvest & List Produce Lots (BR3 enforced)
        void RecordHarvest(int cycleId, DateTime actualHarvestDate, decimal harvestedQty, string performedBy = "System");
        int ListProduceLot(ProduceLot lot, string performedBy = "System");
        List<ProduceLot> GetListedProduceLots();
        List<ProduceLot> GetAllProduceLots();

        // FR4: Record Sale with Commission (BR4 enforced, SQL Transaction)
        int RecordSale(int lotId, int buyerId, decimal salePrice, decimal commissionRate, DateTime saleDate, string performedBy = "System");

        // FR5: Profit Analysis per Crop Cycle
        (decimal Revenue, decimal InputCost, decimal Commission, decimal NetProfit) GetCycleProfit(int cycleId);

        // Reports R1–R3
        List<(string CropName, decimal TotalHarvestQty, decimal TotalAcres, decimal YieldPerAcre)> GetYieldPerAcreReport();
        List<(int CycleId, string FarmerName, string PlotName, string CropName, string Status, decimal InputCost, decimal Revenue, decimal Commission, decimal NetProfit)> GetCostVsRevenueReport();
        List<(string CropName, int TotalCycles, decimal TotalRevenue, decimal TotalInputCost, decimal TotalCommission, decimal TotalNetProfit)> GetMostProfitableCropsReport();

        // Extra 1: Automated Harvest & Safety Alerts
        List<(int CycleId, string PlotName, string CropName, DateTime ExpectedHarvestDate, int DaysRemaining, string AlertType)> GetActiveAlerts();

        // Extra 2: Audit Logging
        List<AuditLog> GetRecentAuditLogs(int top = 20);

        // Extra 3: Smart Yield & Price Analytics
        (decimal CycleYieldPerAcre, decimal CropAvgYieldPerAcre, decimal VariancePercent) GetYieldBenchmark(int cycleId);
        decimal GetSuggestedReservePrice(int cycleId, decimal lotQuantity, decimal targetMarginPercent);
    }
}