using AgriTechPlatform.App.Entity;
using AgriTechPlatform.App.Util;
using Microsoft.Data.SqlClient;

namespace AgriTechPlatform.App.Dao
{
    public class AgriTechDaoImpl : IAgriTechDao
    {
        private readonly string _connectionString;

        public AgriTechDaoImpl()
        {
            _connectionString = PropertyUtil.GetConnectionString();
        }

        public AgriTechDaoImpl(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }

        public void WriteAudit(string action, string entity, int? recordId, string performedBy, string details)
        {
            using var conn = OpenConnection();
            WriteAuditInternal(conn, null, action, entity, recordId, performedBy, details);
        }

        private static void WriteAuditInternal(SqlConnection conn, SqlTransaction? tx, string action, string entity, int? recordId, string performedBy, string details)
        {
            const string sql = @"
                INSERT INTO AuditLogs (ActionName, EntityName, RecordId, PerformedBy, Details)
                VALUES (@ActionName, @EntityName, @RecordId, @PerformedBy, @Details);";

            using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@ActionName", action);
            cmd.Parameters.AddWithValue("@EntityName", entity);
            cmd.Parameters.AddWithValue("@RecordId", (object?)recordId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PerformedBy", string.IsNullOrWhiteSpace(performedBy) ? "System" : performedBy);
            cmd.Parameters.AddWithValue("@Details", details);
            cmd.ExecuteNonQuery();
        }

        public List<AuditLog> GetRecentAuditLogs(int top = 20)
        {
            var list = new List<AuditLog>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT TOP (@Top) AuditId, ActionName, EntityName, RecordId, PerformedBy, Details, LoggedAt
                FROM AuditLogs
                ORDER BY AuditId DESC;", conn);
            cmd.Parameters.AddWithValue("@Top", top);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AuditLog(
                    r.GetInt32(0), r.GetString(1), r.GetString(2),
                    r.IsDBNull(3) ? null : r.GetInt32(3),
                    r.GetString(4), r.GetString(5), r.GetDateTime(6)));
            }
            return list;
        }

        public int InsertFarmer(Farmer farmer)
        {
            const string sql = @"
                INSERT INTO Farmers (FullName, Phone, Email, Village)
                OUTPUT INSERTED.FarmerId
                VALUES (@FullName, @Phone, @Email, @Village);";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", farmer.FullName.Trim());
            cmd.Parameters.AddWithValue("@Phone", farmer.Phone.Trim());
            cmd.Parameters.AddWithValue("@Email", farmer.Email.Trim());
            cmd.Parameters.AddWithValue("@Village", farmer.Village.Trim());
            return (int)cmd.ExecuteScalar();
        }

        public bool FarmerExists(int farmerId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Farmers WHERE FarmerId = @FarmerId", conn);
            cmd.Parameters.AddWithValue("@FarmerId", farmerId);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public List<Farmer> GetAllFarmers()
        {
            var list = new List<Farmer>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT FarmerId, FullName, Phone, Email, Village, CreatedAt FROM Farmers ORDER BY FarmerId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Farmer(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetDateTime(5)));
            return list;
        }

        public int InsertPlot(Plot plot)
        {
            const string sql = @"
                INSERT INTO Plots (FarmerId, PlotName, AreaAcres, SoilType, Location)
                OUTPUT INSERTED.PlotId
                VALUES (@FarmerId, @PlotName, @AreaAcres, @SoilType, @Location);";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FarmerId", plot.FarmerId);
            cmd.Parameters.AddWithValue("@PlotName", plot.PlotName.Trim());
            cmd.Parameters.AddWithValue("@AreaAcres", plot.AreaAcres);
            cmd.Parameters.AddWithValue("@SoilType", plot.SoilType.Trim());
            cmd.Parameters.AddWithValue("@Location", plot.Location.Trim());
            return (int)cmd.ExecuteScalar();
        }

        public bool PlotExists(int plotId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Plots WHERE PlotId = @PlotId", conn);
            cmd.Parameters.AddWithValue("@PlotId", plotId);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public List<Plot> GetAllPlots()
        {
            var list = new List<Plot>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT PlotId, FarmerId, PlotName, AreaAcres, SoilType, Location FROM Plots ORDER BY PlotId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Plot(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetDecimal(3), r.GetString(4), r.GetString(5)));
            return list;
        }

        public int InsertCrop(Crop crop)
        {
            const string sql = @"
                INSERT INTO Crops (CropName, Category, ExpectedDurationDays, Unit)
                OUTPUT INSERTED.CropId
                VALUES (@CropName, @Category, @Duration, @Unit);";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CropName", crop.CropName.Trim());
            cmd.Parameters.AddWithValue("@Category", crop.Category.Trim());
            cmd.Parameters.AddWithValue("@Duration", crop.ExpectedDurationDays);
            cmd.Parameters.AddWithValue("@Unit", string.IsNullOrWhiteSpace(crop.Unit) ? "kg" : crop.Unit.Trim());
            return (int)cmd.ExecuteScalar();
        }

        public bool CropExists(int cropId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Crops WHERE CropId = @CropId", conn);
            cmd.Parameters.AddWithValue("@CropId", cropId);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public List<Crop> GetAllCrops()
        {
            var list = new List<Crop>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT CropId, CropName, Category, ExpectedDurationDays, Unit FROM Crops ORDER BY CropId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Crop(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.GetString(4)));
            return list;
        }

        public int InsertBuyer(Buyer buyer)
        {
            const string sql = @"
                INSERT INTO Buyers (BuyerName, CompanyName, Phone, Email, City)
                OUTPUT INSERTED.BuyerId
                VALUES (@BuyerName, @CompanyName, @Phone, @Email, @City);";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BuyerName", buyer.BuyerName.Trim());
            cmd.Parameters.AddWithValue("@CompanyName", (object?)buyer.CompanyName?.Trim() ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", buyer.Phone.Trim());
            cmd.Parameters.AddWithValue("@Email", buyer.Email.Trim());
            cmd.Parameters.AddWithValue("@City", buyer.City.Trim());
            return (int)cmd.ExecuteScalar();
        }

        public bool BuyerExists(int buyerId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Buyers WHERE BuyerId = @BuyerId", conn);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public List<Buyer> GetAllBuyers()
        {
            var list = new List<Buyer>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT BuyerId, BuyerName, CompanyName, Phone, Email, City FROM Buyers ORDER BY BuyerId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Buyer(r.GetInt32(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5)));
            return list;
        }

        public List<Input> GetAllInputs()
        {
            var list = new List<Input>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT InputId, InputName, InputType, UnitCost, Unit, IsRestrictedPesticide FROM Inputs ORDER BY InputId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Input(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), r.GetString(4), r.GetBoolean(5)));
            return list;
        }

        public (decimal UnitCost, bool IsRestricted)? GetInputDetails(int inputId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT UnitCost, IsRestrictedPesticide FROM Inputs WHERE InputId = @InputId", conn);
            cmd.Parameters.AddWithValue("@InputId", inputId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return (r.GetDecimal(0), r.GetBoolean(1));
        }

        public bool HasOverlappingCycle(int plotId, DateTime startDate, DateTime expectedHarvestDate)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM CropCycles
                WHERE PlotId = @PlotId
                  AND @StartDate <= ISNULL(ActualHarvestDate, ExpectedHarvestDate)
                  AND @ExpectedHarvestDate >= StartDate;";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PlotId", plotId);
            cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
            cmd.Parameters.AddWithValue("@ExpectedHarvestDate", expectedHarvestDate.Date);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public int InsertCropCycle(CropCycle cycle)
        {
            const string sql = @"
                INSERT INTO CropCycles (PlotId, CropId, StartDate, ExpectedHarvestDate, Status)
                OUTPUT INSERTED.CycleId
                VALUES (@PlotId, @CropId, @StartDate, @ExpectedHarvestDate, 'Planned');";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PlotId", cycle.PlotId);
            cmd.Parameters.AddWithValue("@CropId", cycle.CropId);
            cmd.Parameters.AddWithValue("@StartDate", cycle.StartDate.Date);
            cmd.Parameters.AddWithValue("@ExpectedHarvestDate", cycle.ExpectedHarvestDate.Date);
            return (int)cmd.ExecuteScalar();
        }

        public bool MarkCycleSown(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("UPDATE CropCycles SET Status = 'Sown' WHERE CycleId = @CycleId AND Status = 'Planned'", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public DateTime? GetCycleExpectedHarvestDate(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT ExpectedHarvestDate FROM CropCycles WHERE CycleId = @CycleId", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            var res = cmd.ExecuteScalar();
            return res == null ? null : Convert.ToDateTime(res);
        }

        public int InsertInputUsage(InputUsage usage, decimal totalCost)
        {
            const string sql = @"
                INSERT INTO InputUsages (CycleId, InputId, Quantity, AppliedDate, TotalCost)
                OUTPUT INSERTED.UsageId
                VALUES (@CycleId, @InputId, @Quantity, @AppliedDate, @TotalCost);";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CycleId", usage.CycleId);
            cmd.Parameters.AddWithValue("@InputId", usage.InputId);
            cmd.Parameters.AddWithValue("@Quantity", usage.Quantity);
            cmd.Parameters.AddWithValue("@AppliedDate", usage.AppliedDate.Date);
            cmd.Parameters.AddWithValue("@TotalCost", totalCost);
            return (int)cmd.ExecuteScalar();
        }

        public List<CropCycle> GetAllCropCycles()
        {
            var list = new List<CropCycle>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT CycleId, PlotId, CropId, StartDate, ExpectedHarvestDate, ActualHarvestDate, HarvestedQty, Status FROM CropCycles ORDER BY CycleId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CropCycle(
                    r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetDateTime(3), r.GetDateTime(4),
                    r.IsDBNull(5) ? null : r.GetDateTime(5), r.GetDecimal(6), r.GetString(7)));
            }
            return list;
        }

        public bool UpdateHarvest(int cycleId, DateTime actualHarvestDate, decimal harvestedQty)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                UPDATE CropCycles
                SET ActualHarvestDate = @Date, HarvestedQty = @Qty, Status = 'Harvested'
                WHERE CycleId = @CycleId;", conn);
            cmd.Parameters.AddWithValue("@Date", actualHarvestDate.Date);
            cmd.Parameters.AddWithValue("@Qty", harvestedQty);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public decimal? GetCycleHarvestedQty(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT HarvestedQty FROM CropCycles WHERE CycleId = @CycleId", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            var res = cmd.ExecuteScalar();
            return res == null ? null : Convert.ToDecimal(res);
        }

        public decimal GetTotalListedQtyForCycle(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM ProduceLots WHERE CycleId = @CycleId", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        public int InsertProduceLot(ProduceLot lot)
        {
            const string sql = @"
                INSERT INTO ProduceLots (CycleId, LotCode, Quantity, ReservePrice, Status, ListedDate)
                OUTPUT INSERTED.LotId
                VALUES (@CycleId, @LotCode, @Quantity, @ReservePrice, 'Listed', @ListedDate);";

            using var conn = OpenConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CycleId", lot.CycleId);
            cmd.Parameters.AddWithValue("@LotCode", lot.LotCode.Trim());
            cmd.Parameters.AddWithValue("@Quantity", lot.Quantity);
            cmd.Parameters.AddWithValue("@ReservePrice", lot.ReservePrice);
            cmd.Parameters.AddWithValue("@ListedDate", lot.ListedDate.Date);
            return (int)cmd.ExecuteScalar();
        }

        public List<ProduceLot> GetListedProduceLots()
        {
            var list = new List<ProduceLot>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT LotId, CycleId, LotCode, Quantity, ReservePrice, Status, ListedDate FROM ProduceLots WHERE Status = 'Listed' ORDER BY LotId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ProduceLot(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetDecimal(3), r.GetDecimal(4), r.GetString(5), r.GetDateTime(6)));
            return list;
        }

        public List<ProduceLot> GetAllProduceLots()
        {
            var list = new List<ProduceLot>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT LotId, CycleId, LotCode, Quantity, ReservePrice, Status, ListedDate FROM ProduceLots ORDER BY LotId", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ProduceLot(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetDecimal(3), r.GetDecimal(4), r.GetString(5), r.GetDateTime(6)));
            return list;
        }

        public (int CycleId, decimal ReservePrice, string Status)? GetLotForSale(int lotId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand("SELECT CycleId, ReservePrice, Status FROM ProduceLots WHERE LotId = @LotId", conn);
            cmd.Parameters.AddWithValue("@LotId", lotId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return (r.GetInt32(0), r.GetDecimal(1), r.GetString(2));
        }

        public int RecordSaleTransaction(int lotId, int buyerId, decimal salePrice, decimal commissionAmt, DateTime saleDate, string performedBy)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                int cycleId;
                using (var cCmd = new SqlCommand("SELECT CycleId FROM ProduceLots WHERE LotId = @LotId", conn, tx))
                {
                    cCmd.Parameters.AddWithValue("@LotId", lotId);
                    cycleId = (int)cCmd.ExecuteScalar();
                }

                int saleId;
                using (var insCmd = new SqlCommand(@"
                    INSERT INTO Sales (LotId, BuyerId, SalePrice, CommissionAmt, SaleDate)
                    OUTPUT INSERTED.SaleId
                    VALUES (@LotId, @BuyerId, @SalePrice, @CommissionAmt, @SaleDate);", conn, tx))
                {
                    insCmd.Parameters.AddWithValue("@LotId", lotId);
                    insCmd.Parameters.AddWithValue("@BuyerId", buyerId);
                    insCmd.Parameters.AddWithValue("@SalePrice", salePrice);
                    insCmd.Parameters.AddWithValue("@CommissionAmt", commissionAmt);
                    insCmd.Parameters.AddWithValue("@SaleDate", saleDate.Date);
                    saleId = (int)insCmd.ExecuteScalar();
                }

                using (var updLot = new SqlCommand("UPDATE ProduceLots SET Status = 'Sold' WHERE LotId = @LotId", conn, tx))
                {
                    updLot.Parameters.AddWithValue("@LotId", lotId);
                    updLot.ExecuteNonQuery();
                }

                using (var checkRemaining = new SqlCommand("SELECT COUNT(1) FROM ProduceLots WHERE CycleId = @CycleId AND Status = 'Listed'", conn, tx))
                {
                    checkRemaining.Parameters.AddWithValue("@CycleId", cycleId);
                    if ((int)checkRemaining.ExecuteScalar() == 0)
                    {
                        using var updCycle = new SqlCommand("UPDATE CropCycles SET Status = 'Sold' WHERE CycleId = @CycleId", conn, tx);
                        updCycle.Parameters.AddWithValue("@CycleId", cycleId);
                        updCycle.ExecuteNonQuery();
                    }
                }

                WriteAuditInternal(conn, tx, "RECORD_SALE", "Sale", saleId, performedBy,
                    $"Sold Lot {lotId} to Buyer {buyerId} for {salePrice:F2} (Commission: {commissionAmt:F2}).");

                tx.Commit();
                return saleId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public (decimal Revenue, decimal InputCost, decimal Commission, decimal NetProfit)? GetCycleProfit(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT TotalRevenue, TotalInputCost, TotalCommission, NetProfit
                FROM vw_CropCycleProfitability
                WHERE CycleId = @CycleId;", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return (r.GetDecimal(0), r.GetDecimal(1), r.GetDecimal(2), r.GetDecimal(3));
        }

        public List<(string CropName, decimal TotalHarvestQty, decimal TotalAcres, decimal YieldPerAcre)> GetYieldPerAcreReport()
        {
            var list = new List<(string, decimal, decimal, decimal)>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT c.CropName, SUM(cc.HarvestedQty), SUM(p.AreaAcres),
                       CAST(SUM(cc.HarvestedQty) / NULLIF(SUM(p.AreaAcres), 0) AS DECIMAL(12,2))
                FROM CropCycles cc
                INNER JOIN Crops c ON cc.CropId = c.CropId
                INNER JOIN Plots p ON cc.PlotId = p.PlotId
                WHERE cc.HarvestedQty > 0
                GROUP BY c.CropName
                ORDER BY 4 DESC;", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add((r.GetString(0), r.GetDecimal(1), r.GetDecimal(2), r.GetDecimal(3)));
            return list;
        }

        public List<(int CycleId, string FarmerName, string PlotName, string CropName, string Status, decimal InputCost, decimal Revenue, decimal Commission, decimal NetProfit)> GetCostVsRevenueReport()
        {
            var list = new List<(int, string, string, string, string, decimal, decimal, decimal, decimal)>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT CycleId, FarmerName, PlotName, CropName, Status, TotalInputCost, TotalRevenue, TotalCommission, NetProfit
                FROM vw_CropCycleProfitability
                ORDER BY CycleId;", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetDecimal(5), r.GetDecimal(6), r.GetDecimal(7), r.GetDecimal(8)));
            return list;
        }

        public List<(string CropName, int TotalCycles, decimal TotalRevenue, decimal TotalInputCost, decimal TotalCommission, decimal TotalNetProfit)> GetMostProfitableCropsReport()
        {
            var list = new List<(string, int, decimal, decimal, decimal, decimal)>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT CropName, COUNT(CycleId), SUM(TotalRevenue), SUM(TotalInputCost), SUM(TotalCommission), SUM(NetProfit)
                FROM vw_CropCycleProfitability
                GROUP BY CropName
                ORDER BY 6 DESC;", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add((r.GetString(0), r.GetInt32(1), r.GetDecimal(2), r.GetDecimal(3), r.GetDecimal(4), r.GetDecimal(5)));
            return list;
        }

        public List<(int CycleId, string PlotName, string CropName, DateTime ExpectedHarvestDate, int DaysRemaining)> GetUpcomingOrOverdueCycles()
        {
            var list = new List<(int, string, string, DateTime, int)>();
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT cc.CycleId, p.PlotName, c.CropName, cc.ExpectedHarvestDate,
                       DATEDIFF(DAY, CAST(GETDATE() AS DATE), cc.ExpectedHarvestDate) AS DaysRemaining
                FROM CropCycles cc
                INNER JOIN Plots p ON cc.PlotId = p.PlotId
                INNER JOIN Crops c ON cc.CropId = c.CropId
                WHERE cc.Status IN ('Planned', 'Sown')
                  AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), cc.ExpectedHarvestDate) <= 14
                ORDER BY DaysRemaining ASC;", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDateTime(3), r.GetInt32(4)));
            return list;
        }

        public (int CropId, decimal CycleYieldPerAcre)? GetCycleYieldInfo(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT cc.CropId, cc.HarvestedQty / NULLIF(p.AreaAcres, 0)
                FROM CropCycles cc
                INNER JOIN Plots p ON cc.PlotId = p.PlotId
                WHERE cc.CycleId = @CycleId AND cc.HarvestedQty > 0;", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return (r.GetInt32(0), Math.Round(r.GetDecimal(1), 2));
        }

        public decimal GetCropAvgYieldPerAcre(int cropId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT AVG(cc.HarvestedQty / NULLIF(p.AreaAcres, 0))
                FROM CropCycles cc
                INNER JOIN Plots p ON cc.PlotId = p.PlotId
                WHERE cc.CropId = @CropId AND cc.HarvestedQty > 0;", conn);
            cmd.Parameters.AddWithValue("@CropId", cropId);
            return Math.Round(Convert.ToDecimal(cmd.ExecuteScalar()), 2);
        }

        public (decimal HarvestedQty, decimal TotalInputCost)? GetCycleCostInfo(int cycleId)
        {
            using var conn = OpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT cc.HarvestedQty, ISNULL((SELECT SUM(TotalCost) FROM InputUsages WHERE CycleId = cc.CycleId), 0)
                FROM CropCycles cc
                WHERE cc.CycleId = @CycleId;", conn);
            cmd.Parameters.AddWithValue("@CycleId", cycleId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return (r.GetDecimal(0), r.GetDecimal(1));
        }
    }
}