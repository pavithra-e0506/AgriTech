USE AgriTechDB;
GO

-- 1. Farmers (5 rows)
INSERT INTO Farmers (FullName, Phone, Email, Village) VALUES
(N'Ramesh Kumar',   '9876543210', 'ramesh.kumar@agritech.in',   N'Pollachi'),
(N'Suresh Patel',   '9876543211', 'suresh.patel@agritech.in',   N'Udumalpet'),
(N'Lakshmi Devi',   '9876543212', 'lakshmi.devi@agritech.in',   N'Coimbatore'),
(N'Arunachalam M',  '9876543213', 'arunachalam@agritech.in',    N'Kinathukadavu'),
(N'Meenakshi S',    '9876543214', 'meenakshi.s@agritech.in',    N'Mettupalayam');
GO

-- 2. Plots (6 rows)
INSERT INTO Plots (FarmerId, PlotName, AreaAcres, SoilType, Location) VALUES
(1, N'North Acre',   4.50, N'Red Loam',     N'Pollachi West'),
(1, N'River Belt',   3.00, N'Alluvial',     N'Pollachi East'),
(2, N'East Ridge',   5.00, N'Black Cotton', N'Udumalpet North'),
(3, N'Valley Field', 2.50, N'Clay Loam',    N'Coimbatore South'),
(4, N'Hill Terrace', 3.50, N'Sandy Loam',   N'Kinathukadavu'),
(5, N'Canal Side',   4.00, N'Alluvial',     N'Mettupalayam');
GO

-- 3. Crops (5 rows)
INSERT INTO Crops (CropName, Category, ExpectedDurationDays, Unit) VALUES
(N'Paddy',      N'Grain',     120, 'kg'),
(N'Tomato',     N'Vegetable',  90, 'kg'),
(N'Maize',      N'Grain',     110, 'kg'),
(N'Groundnut',  N'Oilseed',   105, 'kg'),
(N'Cotton',     N'Fiber',     150, 'kg');
GO

-- 4. Inputs (6 rows — includes 2 restricted pesticides for BR2 testing)
INSERT INTO Inputs (InputName, InputType, UnitCost, Unit, IsRestrictedPesticide) VALUES
(N'Hybrid Paddy Seed',    'Seed',       120.00, 'kg',    0),
(N'Urea Fertilizer',      'Fertilizer',  18.00, 'kg',    0),
(N'DAP Fertilizer',       'Fertilizer',  30.00, 'kg',    0),
(N'Neem Bio-Spray',       'Pesticide',  250.00, 'litre', 0),
(N'Chlorpyrifos 20EC',    'Pesticide',  480.00, 'litre', 1),
(N'Monocrotophos 36SL',   'Pesticide',  520.00, 'litre', 1);
GO

-- 5. Buyers (5 rows)
INSERT INTO Buyers (BuyerName, CompanyName, Phone, Email, City) VALUES
(N'Karthik Raja',    N'GreenHarvest Foods',   '9123456701', 'karthik@greenharvest.in', N'Coimbatore'),
(N'Priya Nair',      N'FreshMart Agro',       '9123456702', 'priya@freshmart.in',      N'Kochi'),
(N'Vikram Shetty',   N'Deccan Grain Traders', '9123456703', 'vikram@deccangrain.in',   N'Bengaluru'),
(N'Anitha Krishnan', N'Southern Organics',    '9123456704', 'anitha@southorganics.in', N'Madurai'),
(N'Deepak Verma',    N'Kisan Direct Supply',  '9123456705', 'deepak@kisandirect.in',   N'Chennai');
GO

-- 6. CropCycles (10 rows covering Sold, Harvested, Sown, Planned)
-- Cycle 9 uses DATEADD(DAY, 10, ...) so it always triggers a live startup alert
INSERT INTO CropCycles (PlotId, CropId, StartDate, ExpectedHarvestDate, ActualHarvestDate, HarvestedQty, Status) VALUES
(1, 1, '2026-01-05', '2026-05-05', '2026-05-04', 9000.00, 'Sold'),
(2, 2, '2026-01-10', '2026-04-10', '2026-04-09', 7500.00, 'Sold'),
(3, 3, '2026-01-15', '2026-05-05', '2026-05-06', 8200.00, 'Sold'),
(4, 4, '2026-02-01', '2026-05-17', '2026-05-16', 3200.00, 'Sold'),
(5, 5, '2026-01-20', '2026-06-19', '2026-06-18', 2800.00, 'Sold'),
(6, 1, '2026-02-10', '2026-06-10', '2026-06-11', 8400.00, 'Sold'),
(1, 2, '2026-06-01', '2026-08-30', '2026-08-29', 9200.00, 'Sold'),
(2, 3, '2026-05-15', '2026-09-02', '2026-09-01', 6400.00, 'Harvested'),
(3, 4, '2026-10-01', DATEADD(DAY, 10, CAST(GETDATE() AS DATE)), NULL, 0.00, 'Sown'),
(4, 1, '2026-12-01', '2027-03-31', NULL,            0.00, 'Planned');
GO

-- 7. InputUsages (15 rows — junction table data)
INSERT INTO InputUsages (CycleId, InputId, Quantity, AppliedDate, TotalCost) VALUES
(1, 1,  50.00, '2026-01-06',  6000.00),
(1, 2, 100.00, '2026-02-10',  1800.00),
(2, 3,  80.00, '2026-01-20',  2400.00),
(2, 4,   5.00, '2026-03-10',  1250.00),
(3, 2, 120.00, '2026-02-15',  2160.00),
(3, 5,   2.00, '2026-03-15',   960.00),
(4, 3,  60.00, '2026-02-12',  1800.00),
(4, 4,   4.00, '2026-04-01',  1000.00),
(5, 2, 150.00, '2026-02-20',  2700.00),
(5, 6,   3.00, '2026-04-15',  1560.00),
(6, 1,  45.00, '2026-02-12',  5400.00),
(6, 2,  90.00, '2026-03-20',  1620.00),
(7, 3, 100.00, '2026-06-15',  3000.00),
(8, 2, 110.00, '2026-06-10',  1980.00),
(9, 3,  75.00, '2026-10-15',  2250.00);
GO

-- 8. ProduceLots (16 rows — leaves LOT-2026-015 Listed for live demo)
INSERT INTO ProduceLots (CycleId, LotCode, Quantity, ReservePrice, Status, ListedDate) VALUES
(1, 'LOT-2026-001', 4500.00,  90000.00, 'Sold',   '2026-05-06'),
(1, 'LOT-2026-002', 4500.00,  92000.00, 'Sold',   '2026-05-06'),
(2, 'LOT-2026-003', 3500.00,  70000.00, 'Sold',   '2026-04-11'),
(2, 'LOT-2026-004', 4000.00,  82000.00, 'Sold',   '2026-04-11'),
(3, 'LOT-2026-005', 4200.00,  63000.00, 'Sold',   '2026-05-08'),
(3, 'LOT-2026-006', 4000.00,  60000.00, 'Sold',   '2026-05-08'),
(4, 'LOT-2026-007', 1600.00,  80000.00, 'Sold',   '2026-05-18'),
(4, 'LOT-2026-008', 1600.00,  82000.00, 'Sold',   '2026-05-18'),
(5, 'LOT-2026-009', 1400.00,  84000.00, 'Sold',   '2026-06-20'),
(5, 'LOT-2026-010', 1400.00,  86000.00, 'Sold',   '2026-06-20'),
(6, 'LOT-2026-011', 4200.00,  84000.00, 'Sold',   '2026-06-13'),
(6, 'LOT-2026-012', 4200.00,  85000.00, 'Sold',   '2026-06-13'),
(7, 'LOT-2026-013', 4600.00,  92000.00, 'Sold',   '2026-08-31'),
(7, 'LOT-2026-014', 4600.00,  94000.00, 'Sold',   '2026-08-31'),
(8, 'LOT-2026-015', 3000.00,  45000.00, 'Listed', '2026-09-03'),
(8, 'LOT-2026-016', 2000.00,  30000.00, 'Sold',   '2026-09-03');
GO

-- 9. Sales (15 rows)
INSERT INTO Sales (LotId, BuyerId, SalePrice, CommissionAmt, SaleDate) VALUES
(1,  1,  98000.00, 4900.00, '2026-05-08'),
(2,  2, 100000.00, 5000.00, '2026-05-09'),
(3,  1,  78000.00, 3900.00, '2026-04-12'),
(4,  4,  90000.00, 4500.00, '2026-04-13'),
(5,  3,  68000.00, 3400.00, '2026-05-10'),
(6,  5,  65000.00, 3250.00, '2026-05-11'),
(7,  4,  88000.00, 4400.00, '2026-05-19'),
(8,  2,  91000.00, 4550.00, '2026-05-20'),
(9,  3,  92000.00, 4600.00, '2026-06-22'),
(10, 5,  95000.00, 4750.00, '2026-06-23'),
(11, 1,  91000.00, 4550.00, '2026-06-14'),
(12, 2,  93000.00, 4650.00, '2026-06-15'),
(13, 4, 102000.00, 5100.00, '2026-09-01'),
(14, 5, 104000.00, 5200.00, '2026-09-02'),
(16, 3,  34000.00, 1700.00, '2026-09-04');
GO