using AgriTechPlatform.App.Dao;
using AgriTechPlatform.App.Entity;
using AgriTechPlatform.App.Exceptions;
using AgriTechPlatform.App.Services;
using Moq;
using NUnit.Framework;

namespace AgriTechPlatform.Tests
{
    [TestFixture]
    public class AgriTechServiceTests
    {
        private Mock<IAgriTechDao> _mockDao = null!;
        private IAgriTechService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _mockDao = new Mock<IAgriTechDao>();
            _service = new AgriTechServiceImpl(_mockDao.Object);
        }

        // ---------------- FR1: Master Data Registration ----------------
        [Test]
        public void RegisterFarmer_ValidFarmer_ReturnsIdAndWritesAudit()
        {
            var farmer = new Farmer { FullName = "Ravi Kumar", Phone = "9876543210", Email = "ravi@farm.com", Village = "Coimbatore" };
            _mockDao.Setup(d => d.InsertFarmer(farmer)).Returns(10);

            int id = _service.RegisterFarmer(farmer, "Admin");

            Assert.That(id, Is.EqualTo(10));
            _mockDao.Verify(d => d.WriteAudit("REGISTER", "Farmer", 10, "Admin", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void RegisterFarmer_MissingFullName_ThrowsInvalidOperationRuleException()
        {
            var farmer = new Farmer { FullName = "", Phone = "9876543210", Email = "test@farm.com", Village = "Salem" };

            Assert.Throws<InvalidOperationRuleException>(() => _service.RegisterFarmer(farmer));
            _mockDao.Verify(d => d.InsertFarmer(It.IsAny<Farmer>()), Times.Never);
        }

        [Test]
        public void RegisterFarmer_MissingEmail_ThrowsInvalidOperationRuleException()
        {
            var farmer = new Farmer { FullName = "Ravi", Phone = "9876543210", Email = "", Village = "Salem" };

            Assert.Throws<InvalidOperationRuleException>(() => _service.RegisterFarmer(farmer));
            _mockDao.Verify(d => d.InsertFarmer(It.IsAny<Farmer>()), Times.Never);
        }

        [Test]
        public void RegisterPlot_ValidPlot_ReturnsIdAndWritesAudit()
        {
            var plot = new Plot { FarmerId = 1, PlotName = "South Field", AreaAcres = 3.5m, SoilType = "Red", Location = "Madurai" };
            _mockDao.Setup(d => d.FarmerExists(1)).Returns(true);
            _mockDao.Setup(d => d.InsertPlot(plot)).Returns(7);

            int id = _service.RegisterPlot(plot, "Farmer");

            Assert.That(id, Is.EqualTo(7));
            _mockDao.Verify(d => d.WriteAudit("REGISTER", "Plot", 7, "Farmer", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void RegisterPlot_NonExistentFarmer_ThrowsRecordNotFoundException()
        {
            var plot = new Plot { FarmerId = 999, PlotName = "North Field", AreaAcres = 5, SoilType = "Loamy", Location = "Erode" };
            _mockDao.Setup(d => d.FarmerExists(999)).Returns(false);

            Assert.Throws<RecordNotFoundException>(() => _service.RegisterPlot(plot));
        }

        [Test]
        public void RegisterPlot_ZeroArea_ThrowsInvalidOperationRuleException()
        {
            var plot = new Plot { FarmerId = 1, PlotName = "Zero Field", AreaAcres = 0, SoilType = "Clay", Location = "Trichy" };

            Assert.Throws<InvalidOperationRuleException>(() => _service.RegisterPlot(plot));
        }

        [Test]
        public void RegisterCrop_ValidCrop_ReturnsIdAndWritesAudit()
        {
            var crop = new Crop { CropName = "Chilli", Category = "Spice", ExpectedDurationDays = 120, Unit = "kg" };
            _mockDao.Setup(d => d.InsertCrop(crop)).Returns(9);

            int id = _service.RegisterCrop(crop, "Agronomist");

            Assert.That(id, Is.EqualTo(9));
            _mockDao.Verify(d => d.WriteAudit("REGISTER", "Crop", 9, "Agronomist", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void RegisterCrop_InvalidDuration_ThrowsInvalidOperationRuleException()
        {
            var crop = new Crop { CropName = "Wheat", Category = "Grain", ExpectedDurationDays = 0, Unit = "kg" };

            Assert.Throws<InvalidOperationRuleException>(() => _service.RegisterCrop(crop));
        }

        [Test]
        public void RegisterBuyer_ValidBuyer_ReturnsIdAndWritesAudit()
        {
            var buyer = new Buyer
            {
                BuyerName = "Arun Traders",
                CompanyName = "Arun Agro Pvt Ltd",
                Phone = "9876543210",
                Email = "arun@example.com",
                City = "Madurai"
            };
            _mockDao.Setup(d => d.InsertBuyer(buyer)).Returns(12);

            int id = _service.RegisterBuyer(buyer, "Admin");

            Assert.That(id, Is.EqualTo(12));
            _mockDao.Verify(d => d.WriteAudit("REGISTER", "Buyer", 12, "Admin", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void RegisterBuyer_MissingPhone_ThrowsInvalidOperationRuleException()
        {
            var buyer = new Buyer { BuyerName = "Arun", CompanyName = "Arun Agro", Phone = "", Email = "arun@example.com", City = "Madurai" };

            Assert.Throws<InvalidOperationRuleException>(() => _service.RegisterBuyer(buyer));
            _mockDao.Verify(d => d.InsertBuyer(It.IsAny<Buyer>()), Times.Never);
        }

        // ---------------- FR2 & BR1: Crop Cycle Planning ----------------
        [Test]
        public void PlanCropCycle_ExpectedHarvestBeforeStart_ThrowsInvalidOperationRuleException()
        {
            var cycle = new CropCycle
            {
                PlotId = 1,
                CropId = 1,
                StartDate = new DateTime(2026, 6, 10),
                ExpectedHarvestDate = new DateTime(2026, 6, 1)
            };

            Assert.Throws<InvalidOperationRuleException>(() => _service.PlanCropCycle(cycle));
        }

        [Test]
        public void PlanCropCycle_NonExistentPlot_ThrowsRecordNotFoundException()
        {
            var cycle = new CropCycle
            {
                PlotId = 999,
                CropId = 1,
                StartDate = new DateTime(2026, 10, 1),
                ExpectedHarvestDate = new DateTime(2026, 12, 20)
            };
            _mockDao.Setup(d => d.PlotExists(999)).Returns(false);

            Assert.Throws<RecordNotFoundException>(() => _service.PlanCropCycle(cycle));
        }

        [Test]
        public void PlanCropCycle_NonExistentCrop_ThrowsRecordNotFoundException()
        {
            var cycle = new CropCycle
            {
                PlotId = 1,
                CropId = 999,
                StartDate = new DateTime(2026, 10, 1),
                ExpectedHarvestDate = new DateTime(2026, 12, 20)
            };
            _mockDao.Setup(d => d.PlotExists(1)).Returns(true);
            _mockDao.Setup(d => d.CropExists(999)).Returns(false);

            Assert.Throws<RecordNotFoundException>(() => _service.PlanCropCycle(cycle));
        }

        [Test]
        public void PlanCropCycle_OverlappingDatesOnSamePlot_ThrowsOverlappingCropCycleException()
        {
            var cycle = new CropCycle
            {
                PlotId = 1,
                CropId = 2,
                StartDate = new DateTime(2026, 6, 1),
                ExpectedHarvestDate = new DateTime(2026, 9, 1)
            };
            _mockDao.Setup(d => d.PlotExists(1)).Returns(true);
            _mockDao.Setup(d => d.CropExists(2)).Returns(true);
            _mockDao.Setup(d => d.HasOverlappingCycle(1, cycle.StartDate, cycle.ExpectedHarvestDate)).Returns(true);

            Assert.Throws<OverlappingCropCycleException>(() => _service.PlanCropCycle(cycle));
            _mockDao.Verify(d => d.InsertCropCycle(It.IsAny<CropCycle>()), Times.Never);
        }

        [Test]
        public void PlanCropCycle_NoOverlap_ReturnsCycleIdAndWritesAudit()
        {
            var cycle = new CropCycle
            {
                PlotId = 1,
                CropId = 2,
                StartDate = new DateTime(2026, 10, 1),
                ExpectedHarvestDate = new DateTime(2026, 12, 20)
            };
            _mockDao.Setup(d => d.PlotExists(1)).Returns(true);
            _mockDao.Setup(d => d.CropExists(2)).Returns(true);
            _mockDao.Setup(d => d.HasOverlappingCycle(1, cycle.StartDate, cycle.ExpectedHarvestDate)).Returns(false);
            _mockDao.Setup(d => d.InsertCropCycle(cycle)).Returns(42);

            int id = _service.PlanCropCycle(cycle, "Farmer");

            Assert.That(id, Is.EqualTo(42));
            _mockDao.Verify(d => d.WriteAudit("PLAN_CYCLE", "CropCycle", 42, "Farmer", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void MarkCycleSown_ValidPlannedCycle_SucceedsAndWritesAudit()
        {
            _mockDao.Setup(d => d.MarkCycleSown(5)).Returns(true);

            _service.MarkCycleSown(5, "Farmer");

            _mockDao.Verify(d => d.MarkCycleSown(5), Times.Once);
            _mockDao.Verify(d => d.WriteAudit(It.IsAny<string>(), "CropCycle", 5, "Farmer", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void MarkCycleSown_InvalidOrAlreadySownCycle_ThrowsInvalidOperationRuleException()
        {
            _mockDao.Setup(d => d.MarkCycleSown(5)).Returns(false);

            Assert.Throws<InvalidOperationRuleException>(() => _service.MarkCycleSown(5));
        }

        // ---------------- FR2 & BR2: Input Usage & Pesticide Lockout ----------------
        [Test]
        public void LogInputUsage_ZeroQuantity_ThrowsInvalidOperationRuleException()
        {
            var usage = new InputUsage { CycleId = 1, InputId = 3, Quantity = 0, AppliedDate = new DateTime(2026, 12, 1) };

            Assert.Throws<InvalidOperationRuleException>(() => _service.LogInputUsage(usage));
            _mockDao.Verify(d => d.InsertInputUsage(It.IsAny<InputUsage>(), It.IsAny<decimal>()), Times.Never);
        }

        [Test]
        public void LogInputUsage_RestrictedPesticideWithin14Days_ThrowsRestrictedPesticideException()
        {
            var usage = new InputUsage { CycleId = 1, InputId = 3, Quantity = 2, AppliedDate = new DateTime(2026, 12, 10) };
            _mockDao.Setup(d => d.GetCycleExpectedHarvestDate(1)).Returns(new DateTime(2026, 12, 20)); // 10 days before harvest
            _mockDao.Setup(d => d.GetInputDetails(3)).Returns((500m, true));

            Assert.Throws<RestrictedPesticideException>(() => _service.LogInputUsage(usage));
            _mockDao.Verify(d => d.InsertInputUsage(It.IsAny<InputUsage>(), It.IsAny<decimal>()), Times.Never);
        }

        [Test]
        public void LogInputUsage_RestrictedPesticideExactly14DaysBefore_SucceedsAndCalculatesCost()
        {
            var usage = new InputUsage { CycleId = 1, InputId = 3, Quantity = 2.5m, AppliedDate = new DateTime(2026, 12, 6) };
            _mockDao.Setup(d => d.GetCycleExpectedHarvestDate(1)).Returns(new DateTime(2026, 12, 20)); // exactly 14 days
            _mockDao.Setup(d => d.GetInputDetails(3)).Returns((200m, true));
            _mockDao.Setup(d => d.InsertInputUsage(usage, 500m)).Returns(77);

            int id = _service.LogInputUsage(usage, "Agronomist");

            Assert.That(id, Is.EqualTo(77));
            _mockDao.Verify(d => d.InsertInputUsage(usage, 500m), Times.Once);
        }

        [Test]
        public void LogInputUsage_NonRestrictedInputWithin14Days_Succeeds()
        {
            var usage = new InputUsage { CycleId = 1, InputId = 2, Quantity = 3m, AppliedDate = new DateTime(2026, 12, 15) };
            _mockDao.Setup(d => d.GetCycleExpectedHarvestDate(1)).Returns(new DateTime(2026, 12, 20)); // 5 days before harvest
            _mockDao.Setup(d => d.GetInputDetails(2)).Returns((100m, false)); // not restricted
            _mockDao.Setup(d => d.InsertInputUsage(usage, 300m)).Returns(88);

            int id = _service.LogInputUsage(usage, "Agronomist");

            Assert.That(id, Is.EqualTo(88));
            _mockDao.Verify(d => d.InsertInputUsage(usage, 300m), Times.Once);
        }

        // ---------------- FR3 & BR3: Harvest & Produce Lot Listing ----------------
        [Test]
        public void RecordHarvest_NegativeQuantity_ThrowsInvalidOperationRuleException()
        {
            Assert.Throws<InvalidOperationRuleException>(() => _service.RecordHarvest(1, DateTime.Today, -10));
        }

        [Test]
        public void RecordHarvest_DateBeforeStartDate_ThrowsInvalidOperationRuleException()
        {
            _mockDao.Setup(d => d.GetAllCropCycles()).Returns(new List<CropCycle>
            {
                new CropCycle { CycleId = 1, StartDate = new DateTime(2026, 6, 10), Status = "Sown" }
            });

            Assert.Throws<InvalidOperationRuleException>(() =>
                _service.RecordHarvest(1, new DateTime(2026, 6, 1), 500m));
        }

        [Test]
        public void RecordHarvest_WhenCycleAlreadySold_ThrowsInvalidOperationRuleException()
        {
            _mockDao.Setup(d => d.GetAllCropCycles()).Returns(new List<CropCycle>
            {
                new CropCycle { CycleId = 1, StartDate = new DateTime(2026, 6, 1), Status = "Sold" }
            });

            Assert.Throws<InvalidOperationRuleException>(() =>
                _service.RecordHarvest(1, new DateTime(2026, 9, 1), 500m, "Farmer"));
        }

        [Test]
        public void RecordHarvest_ValidSownCycle_WritesAudit()
        {
            var harvestDate = new DateTime(2026, 9, 15);
            _mockDao.Setup(d => d.GetAllCropCycles()).Returns(new List<CropCycle>
            {
                new CropCycle { CycleId = 3, StartDate = new DateTime(2026, 6, 1), Status = "Sown" }
            });

            _service.RecordHarvest(3, harvestDate, 800m, "Farmer");

            _mockDao.Verify(d => d.WriteAudit(It.IsAny<string>(), "CropCycle", 3, "Farmer", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void ListProduceLot_ZeroQuantity_ThrowsInvalidOperationRuleException()
        {
            var lot = new ProduceLot { CycleId = 1, LotCode = "LOT-003", Quantity = 0, ReservePrice = 1000, ListedDate = DateTime.Today };

            Assert.Throws<InvalidOperationRuleException>(() => _service.ListProduceLot(lot));
        }

        [Test]
        public void ListProduceLot_NegativeReservePrice_ThrowsInvalidOperationRuleException()
        {
            var lot = new ProduceLot { CycleId = 1, LotCode = "LOT-004", Quantity = 100, ReservePrice = -500, ListedDate = DateTime.Today };

            Assert.Throws<InvalidOperationRuleException>(() => _service.ListProduceLot(lot));
        }

        [Test]
        public void ListProduceLot_QuantityExceedsAvailableHarvest_ThrowsInsufficientHarvestException()
        {
            var lot = new ProduceLot { CycleId = 1, LotCode = "LOT-001", Quantity = 600, ReservePrice = 12000, ListedDate = DateTime.Today };
            _mockDao.Setup(d => d.GetCycleHarvestedQty(1)).Returns(1000m);
            _mockDao.Setup(d => d.GetTotalListedQtyForCycle(1)).Returns(500m); // only 500 left

            Assert.Throws<InsufficientHarvestException>(() => _service.ListProduceLot(lot));
            _mockDao.Verify(d => d.InsertProduceLot(It.IsAny<ProduceLot>()), Times.Never);
        }

        [Test]
        public void ListProduceLot_WithinAvailableHarvest_ReturnsLotId()
        {
            var lot = new ProduceLot { CycleId = 1, LotCode = "LOT-002", Quantity = 400, ReservePrice = 8000, ListedDate = DateTime.Today };
            _mockDao.Setup(d => d.GetCycleHarvestedQty(1)).Returns(1000m);
            _mockDao.Setup(d => d.GetTotalListedQtyForCycle(1)).Returns(500m);
            _mockDao.Setup(d => d.InsertProduceLot(lot)).Returns(15);

            int id = _service.ListProduceLot(lot, "Farmer");

            Assert.That(id, Is.EqualTo(15));
        }

        // ---------------- FR4 & BR4: Sales & Commission ----------------
        [Test]
        public void RecordSale_NegativeSalePrice_ThrowsInvalidOperationRuleException()
        {
            Assert.Throws<InvalidOperationRuleException>(() =>
                _service.RecordSale(1, 2, -100m, 0.05m, DateTime.Today));
        }

        [Test]
        public void RecordSale_InvalidCommissionRate_ThrowsInvalidOperationRuleException()
        {
            Assert.Throws<InvalidOperationRuleException>(() =>
                _service.RecordSale(1, 2, 12000m, 1.5m, DateTime.Today));
        }

        [Test]
        public void RecordSale_PriceBelowReserve_ThrowsPriceBelowReserveException()
        {
            _mockDao.Setup(d => d.GetLotForSale(1)).Returns((10, 10000m, "Listed"));

            Assert.Throws<PriceBelowReserveException>(() =>
                _service.RecordSale(1, 2, 9500m, 0.05m, DateTime.Today));
            _mockDao.Verify(d => d.RecordSaleTransaction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void RecordSale_AlreadySoldLot_ThrowsInvalidOperationRuleException()
        {
            _mockDao.Setup(d => d.GetLotForSale(1)).Returns((10, 10000m, "Sold"));

            Assert.Throws<InvalidOperationRuleException>(() =>
                _service.RecordSale(1, 2, 12000m, 0.05m, DateTime.Today));
        }

        [Test]
        public void RecordSale_NonExistentBuyer_ThrowsRecordNotFoundException()
        {
            _mockDao.Setup(d => d.GetLotForSale(1)).Returns((10, 10000m, "Listed"));
            _mockDao.Setup(d => d.BuyerExists(999)).Returns(false);

            Assert.Throws<RecordNotFoundException>(() =>
                _service.RecordSale(1, 999, 12000m, 0.05m, DateTime.Today));
        }

        [Test]
        public void RecordSale_ValidSale_CalculatesCommissionAndCallsTransaction()
        {
            _mockDao.Setup(d => d.GetLotForSale(1)).Returns((10, 10000m, "Listed"));
            _mockDao.Setup(d => d.BuyerExists(2)).Returns(true);
            _mockDao.Setup(d => d.RecordSaleTransaction(1, 2, 12000m, 600m, It.IsAny<DateTime>(), "Buyer")).Returns(99);

            int saleId = _service.RecordSale(1, 2, 12000m, 0.05m, DateTime.Today, "Buyer");

            Assert.That(saleId, Is.EqualTo(99));
            _mockDao.Verify(d => d.RecordSaleTransaction(1, 2, 12000m, 600m, It.IsAny<DateTime>(), "Buyer"), Times.Once);
        }

        // ---------------- FR5, Alerts & Analytics ----------------
        [Test]
        public void GetCycleProfit_ExistingCycle_ReturnsBreakdown()
        {
            _mockDao.Setup(d => d.GetCycleProfit(1)).Returns((15000m, 4000m, 750m, 10250m));

            var result = _service.GetCycleProfit(1);

            Assert.That(result.Revenue, Is.EqualTo(15000m));
            Assert.That(result.NetProfit, Is.EqualTo(10250m));
        }

        [Test]
        public void GetActiveAlerts_MapsAlertTypesCorrectly()
        {
            _mockDao.Setup(d => d.GetUpcomingOrOverdueCycles()).Returns(new List<(int, string, string, DateTime, int)>
            {
                (1, "Plot A", "Rice", DateTime.Today.AddDays(-2), -2),
                (2, "Plot B", "Wheat", DateTime.Today.AddDays(5), 5),
                (3, "Plot C", "Corn", DateTime.Today.AddDays(12), 12)
            });

            var alerts = _service.GetActiveAlerts();

            Assert.That(alerts, Has.Count.EqualTo(3));
            Assert.That(alerts[0].AlertType, Is.EqualTo("HARVEST OVERDUE"));
            Assert.That(alerts[1].AlertType, Is.EqualTo("HARVEST SOON"));
            Assert.That(alerts[2].AlertType, Is.EqualTo("PESTICIDE LOCKOUT (14d)"));
        }

        [Test]
        public void GetSuggestedReservePrice_ValidCycle_ReturnsCostPlusMargin()
        {
            // Total input cost = 4000 for 1000kg; lot = 500kg (allocated cost = 2000); +25% margin = 2500
            _mockDao.Setup(d => d.GetCycleCostInfo(1)).Returns((1000m, 4000m));

            decimal suggested = _service.GetSuggestedReservePrice(1, 500m, 25m);

            Assert.That(suggested, Is.EqualTo(2500.00m));
        }

        [Test]
        public void GetSuggestedReservePrice_NegativeMargin_ThrowsInvalidOperationRuleException()
        {
            Assert.Throws<InvalidOperationRuleException>(() =>
                _service.GetSuggestedReservePrice(1, 500m, -5m));
        }

        [Test]
        public void GetYieldBenchmark_NonExistentCycle_ThrowsRecordNotFoundException()
        {
            _mockDao.Setup(d => d.GetAllCropCycles()).Returns(new List<CropCycle>());

            Assert.Throws<RecordNotFoundException>(() => _service.GetYieldBenchmark(999));
        }

        [Test]
        public void GetAllMasterData_DelegatesToDao()
        {
            _mockDao.Setup(d => d.GetAllFarmers()).Returns(new List<Farmer>());
            _mockDao.Setup(d => d.GetAllPlots()).Returns(new List<Plot>());
            _mockDao.Setup(d => d.GetAllCrops()).Returns(new List<Crop>());
            _mockDao.Setup(d => d.GetAllInputs()).Returns(new List<Input>());
            _mockDao.Setup(d => d.GetAllBuyers()).Returns(new List<Buyer>());
            _mockDao.Setup(d => d.GetListedProduceLots()).Returns(new List<ProduceLot>());

            Assert.That(_service.GetAllFarmers(), Is.Not.Null);
            Assert.That(_service.GetAllPlots(), Is.Not.Null);
            Assert.That(_service.GetAllCrops(), Is.Not.Null);
            Assert.That(_service.GetAllInputs(), Is.Not.Null);
            Assert.That(_service.GetAllBuyers(), Is.Not.Null);
            Assert.That(_service.GetListedProduceLots(), Is.Not.Null);
        }

        [Test]
        public void GetReportsAndAuditLogs_DelegateToDao()
        {
            _mockDao.Setup(d => d.GetRecentAuditLogs(20)).Returns(new List<AuditLog>());
            _mockDao.Setup(d => d.GetYieldPerAcreReport()).Returns(new List<(string, decimal, decimal, decimal)>());
            _mockDao.Setup(d => d.GetCostVsRevenueReport()).Returns(new List<(int, string, string, string, string, decimal, decimal, decimal, decimal)>());

            Assert.That(_service.GetRecentAuditLogs(20), Is.Not.Null);
            Assert.That(_service.GetYieldPerAcreReport(), Is.Not.Null);
            Assert.That(_service.GetCostVsRevenueReport(), Is.Not.Null);
        }
    }
}