using AgriTechPlatform.App.Dao;
using AgriTechPlatform.App.Entity;
using AgriTechPlatform.App.Exceptions;
using AgriTechPlatform.App.Services;

namespace AgriTechPlatform.App.Main
{
    public static class MainModule
    {
        private static IAgriTechService _service = new AgriTechServiceImpl(new AgriTechDaoImpl());
        private static string _currentRole = "Admin";

        public static void Run(IAgriTechService? service = null)
        {
            if (service != null)
                _service = service;

            Console.WriteLine("==========================================================");
            Console.WriteLine("  AgriTech Precision Farming & Farm-to-Market Platform    ");
            Console.WriteLine("==========================================================");

            SelectRole();
            ShowStartupAlerts();

            bool exit = false;
            while (!exit)
            {
                try
                {
                    Console.WriteLine($"\n--- Main Menu [Role: {_currentRole}] ---");
                    var menuItems = GetMenuItemsForRole();

                    for (int i = 0; i < menuItems.Count; i++)
                        Console.WriteLine($" {i + 1,2}. {menuItems[i].Label}");
                    Console.WriteLine("  0. Exit");

                    string choice = ReadNonEmptyString("Enter your choice: ");
                    if (choice == "0")
                    {
                        exit = true;
                        continue;
                    }

                    if (int.TryParse(choice, out int index) && index >= 1 && index <= menuItems.Count)
                        menuItems[index - 1].Handler();
                    else
                        Console.WriteLine("Invalid option. Please try again.");
                }
                catch (OverlappingCropCycleException ex)
                {
                    Console.WriteLine($"\n[RULE ERROR] {ex.Message}");
                }
                catch (RestrictedPesticideException ex)
                {
                    Console.WriteLine($"\n[RULE ERROR] {ex.Message}");
                }
                catch (InsufficientHarvestException ex)
                {
                    Console.WriteLine($"\n[RULE ERROR] {ex.Message}");
                }
                catch (PriceBelowReserveException ex)
                {
                    Console.WriteLine($"\n[RULE ERROR] {ex.Message}");
                }
                catch (RecordNotFoundException ex)
                {
                    Console.WriteLine($"\n[NOT FOUND] {ex.Message}");
                }
                catch (InvalidOperationRuleException ex)
                {
                    Console.WriteLine($"\n[VALIDATION ERROR] {ex.Message}");
                }
                catch (AgriTechException ex)
                {
                    Console.WriteLine($"\n[APP ERROR] {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[UNEXPECTED ERROR] {ex.Message}");
                }
            }

            Console.WriteLine("\nGoodbye! Exiting AgriTech Platform.");
        }

        private static List<(string Label, Action Handler)> GetMenuItemsForRole()
        {
            var items = new List<(string Label, Action Handler)>();

            if (_currentRole is "Farmer" or "Admin")
            {
                items.Add(("Register Farmer", RegisterFarmerUI));
                items.Add(("Register Plot", RegisterPlotUI));
                items.Add(("Plan Crop Cycle", PlanCropCycleUI));
                items.Add(("Mark Crop Cycle as Sown", MarkCycleSownUI));
                items.Add(("Record Harvest", RecordHarvestUI));
                items.Add(("List Produce Lot", ListProduceLotUI));
                items.Add(("Analyse Crop Cycle Profit", AnalyseProfitUI));
            }
            if (_currentRole is "Agronomist" or "Admin")
            {
                items.Add(("Register Crop", RegisterCropUI));
                items.Add(("Log Input Usage", LogInputUsageUI));
                items.Add(("View Yield Benchmark", ShowYieldBenchmarkUI));
            }
            if (_currentRole is "Buyer" or "Admin")
            {
                items.Add(("Register Buyer", RegisterBuyerUI));
                items.Add(("View Listed Produce Lots", ShowListedLots));
                items.Add(("Record Sale of Lot", RecordSaleUI));
            }

            items.Add(("Report: Yield per Acre per Crop", ShowR1Report));
            items.Add(("Report: Cost vs Revenue per Crop Cycle", ShowR2Report));
            items.Add(("Report: Most Profitable Crops", ShowR3Report));
            items.Add(("View Active Harvest & Safety Alerts", ShowStartupAlerts));

            if (_currentRole == "Admin")
                items.Add(("View Recent Audit Logs", ShowAuditLogs));

            items.Add(("Switch Role", SelectRole));
            return items;
        }

        private static void SelectRole()
        {
            Console.WriteLine("\nSelect Role:");
            Console.WriteLine("1. Farmer");
            Console.WriteLine("2. Agronomist");
            Console.WriteLine("3. Buyer");
            Console.WriteLine("4. Admin (All Features)");

            string input = Console.ReadLine()?.Trim() ?? "4";
            _currentRole = input switch
            {
                "1" => "Farmer",
                "2" => "Agronomist",
                "3" => "Buyer",
                _ => "Admin"
            };
            Console.WriteLine($"Active role set to: {_currentRole}");
        }

        private static void ShowStartupAlerts()
        {
            try
            {
                var alerts = _service.GetActiveAlerts();
                if (alerts.Count == 0)
                {
                    Console.WriteLine("\n[ALERTS] No urgent harvest or pesticide lockout alerts right now.");
                    return;
                }

                Console.WriteLine("\n=== AUTOMATED HARVEST & SAFETY ALERTS ===");
                foreach (var a in alerts)
                {
                    Console.WriteLine($"  [{a.AlertType}] Cycle #{a.CycleId} | {a.PlotName} ({a.CropName}) | Harvest: {a.ExpectedHarvestDate:yyyy-MM-dd} ({a.DaysRemaining} day(s) left)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ALERTS WARNING] Could not load alerts: {ex.Message}");
            }
        }

        // ---------------- UI Operations ----------------
        private static void RegisterFarmerUI()
        {
            var farmer = new Farmer
            {
                FullName = ReadNonEmptyString("Full Name: "),
                Phone = ReadNonEmptyString("Phone: "),
                Email = ReadNonEmptyString("Email: "),
                Village = ReadNonEmptyString("Village: ")
            };
            int id = _service.RegisterFarmer(farmer, _currentRole);
            Console.WriteLine($"Success! Registered Farmer with ID: {id}");
        }

        private static void RegisterPlotUI()
        {
            Console.WriteLine("\nExisting Farmers:");
            foreach (var f in _service.GetAllFarmers())
                Console.WriteLine($"  ID {f.FarmerId}: {f.FullName} ({f.Village})");

            var plot = new Plot
            {
                FarmerId = ReadPositiveInt("Farmer ID: "),
                PlotName = ReadNonEmptyString("Plot Name: "),
                AreaAcres = ReadPositiveDecimal("Area (acres): "),
                SoilType = ReadNonEmptyString("Soil Type: "),
                Location = ReadNonEmptyString("Location: ")
            };
            int id = _service.RegisterPlot(plot, _currentRole);
            Console.WriteLine($"Success! Registered Plot with ID: {id}");
        }

        private static void RegisterCropUI()
        {
            var crop = new Crop
            {
                CropName = ReadNonEmptyString("Crop Name: "),
                Category = ReadNonEmptyString("Category: "),
                ExpectedDurationDays = ReadPositiveInt("Expected Duration (days): "),
                Unit = ReadOptionalString("Unit (default 'kg'): ", "kg")
            };
            int id = _service.RegisterCrop(crop, _currentRole);
            Console.WriteLine($"Success! Registered Crop with ID: {id}");
        }

        private static void RegisterBuyerUI()
        {
            var buyer = new Buyer
            {
                BuyerName = ReadNonEmptyString("Buyer Name: "),
                CompanyName = ReadOptionalString("Company Name (optional): "),
                Phone = ReadNonEmptyString("Phone: "),
                Email = ReadNonEmptyString("Email: "),
                City = ReadNonEmptyString("City: ")
            };
            int id = _service.RegisterBuyer(buyer, _currentRole);
            Console.WriteLine($"Success! Registered Buyer with ID: {id}");
        }

        private static void PlanCropCycleUI()
        {
            Console.WriteLine("\nExisting Plots:");
            foreach (var p in _service.GetAllPlots())
                Console.WriteLine($"  ID {p.PlotId}: {p.PlotName} ({p.AreaAcres} ac, Farmer #{p.FarmerId})");

            Console.WriteLine("\nExisting Crops:");
            foreach (var c in _service.GetAllCrops())
                Console.WriteLine($"  ID {c.CropId}: {c.CropName} ({c.ExpectedDurationDays} days)");

            var cycle = new CropCycle
            {
                PlotId = ReadPositiveInt("Plot ID: "),
                CropId = ReadPositiveInt("Crop ID: "),
                StartDate = ReadDate("Start Date (yyyy-MM-dd): "),
                ExpectedHarvestDate = ReadDate("Expected Harvest Date (yyyy-MM-dd): ")
            };
            int id = _service.PlanCropCycle(cycle, _currentRole);
            Console.WriteLine($"Success! Planned Crop Cycle with ID: {id}");
        }

        private static void MarkCycleSownUI()
        {
            ShowCropCycles();
            int cycleId = ReadPositiveInt("Cycle ID to mark as Sown: ");
            _service.MarkCycleSown(cycleId, _currentRole);
            Console.WriteLine($"Success! Cycle #{cycleId} is now Sown.");
        }

        private static void LogInputUsageUI()
        {
            ShowCropCycles();
            Console.WriteLine("\nAvailable Inputs:");
            foreach (var i in _service.GetAllInputs())
                Console.WriteLine($"  ID {i.InputId}: {i.InputName} ({i.InputType}) - {i.UnitCost:F2}/{i.Unit} {(i.IsRestrictedPesticide ? "[RESTRICTED]" : "")}");

            var usage = new InputUsage
            {
                CycleId = ReadPositiveInt("Crop Cycle ID: "),
                InputId = ReadPositiveInt("Input ID: "),
                Quantity = ReadPositiveDecimal("Quantity: "),
                AppliedDate = ReadDate("Applied Date (yyyy-MM-dd): ")
            };
            int id = _service.LogInputUsage(usage, _currentRole);
            Console.WriteLine($"Success! Logged Input Usage with ID: {id}");
        }

        private static void RecordHarvestUI()
        {
            ShowCropCycles();
            int cycleId = ReadPositiveInt("Crop Cycle ID: ");
            DateTime harvestDate = ReadDate("Actual Harvest Date (yyyy-MM-dd): ");
            decimal qty = ReadPositiveDecimal("Harvested Quantity: ");

            _service.RecordHarvest(cycleId, harvestDate, qty, _currentRole);
            Console.WriteLine($"Success! Harvest recorded for Cycle #{cycleId}.");
        }

        private static void ListProduceLotUI()
        {
            ShowCropCycles();
            int cycleId = ReadPositiveInt("Harvested Crop Cycle ID: ");
            string lotCode = ReadNonEmptyString("Lot Code (e.g., LOT-2026-017): ");
            decimal qty = ReadPositiveDecimal("Lot Quantity: ");

            decimal margin = ReadPositiveDecimal("Target Profit Margin % for suggested reserve price (e.g., 25): ");
            decimal suggested = _service.GetSuggestedReservePrice(cycleId, qty, margin);
            Console.WriteLine($"  [ANALYTICS] Suggested Reserve Price ({margin}% margin): {suggested:F2}");

            decimal reservePrice = ReadPositiveDecimal("Reserve Price to set: ");

            var lot = new ProduceLot
            {
                CycleId = cycleId,
                LotCode = lotCode,
                Quantity = qty,
                ReservePrice = reservePrice,
                ListedDate = DateTime.Today
            };
            int id = _service.ListProduceLot(lot, _currentRole);
            Console.WriteLine($"Success! Listed Produce Lot with ID: {id}");
        }

        private static void RecordSaleUI()
        {
            ShowListedLots();
            Console.WriteLine("\nBuyers:");
            foreach (var b in _service.GetAllBuyers())
                Console.WriteLine($"  ID {b.BuyerId}: {b.BuyerName} ({b.City})");

            int lotId = ReadPositiveInt("Produce Lot ID: ");
            int buyerId = ReadPositiveInt("Buyer ID: ");
            decimal salePrice = ReadPositiveDecimal("Sale Price: ");
            decimal commPercent = ReadPositiveDecimal("Commission % (e.g., 5): ");
            DateTime saleDate = ReadDate("Sale Date (yyyy-MM-dd): ");

            int saleId = _service.RecordSale(lotId, buyerId, salePrice, commPercent / 100m, saleDate, _currentRole);
            decimal commission = Math.Round(salePrice * (commPercent / 100m), 2);
            Console.WriteLine($"Success! Sale #{saleId} recorded. Commission: {commission:F2}, Net to Farmer (before input cost): {salePrice - commission:F2}");
        }

        private static void AnalyseProfitUI()
        {
            ShowCropCycles();
            int cycleId = ReadPositiveInt("Crop Cycle ID: ");
            var (rev, cost, comm, net) = _service.GetCycleProfit(cycleId);
            Console.WriteLine($"\n--- Profit Breakdown for Cycle #{cycleId} ---");
            Console.WriteLine($"  Total Revenue   : {rev,12:F2}");
            Console.WriteLine($"  Total Input Cost: {cost,12:F2}");
            Console.WriteLine($"  Total Commission: {comm,12:F2}");
            Console.WriteLine($"  Net Profit      : {net,12:F2}");
        }

        private static void ShowYieldBenchmarkUI()
        {
            ShowCropCycles();
            int cycleId = ReadPositiveInt("Harvested Crop Cycle ID: ");
            var (cycleYield, avgYield, variance) = _service.GetYieldBenchmark(cycleId);
            Console.WriteLine($"\n--- Yield Benchmark for Cycle #{cycleId} ---");
            Console.WriteLine($"  This Cycle Yield/Acre : {cycleYield:F2}");
            Console.WriteLine($"  Crop Avg Yield/Acre   : {avgYield:F2}");
            Console.WriteLine($"  Variance vs Average   : {(variance >= 0 ? "+" : "")}{variance:F2}%");
        }

        private static void ShowR1Report()
        {
            Console.WriteLine("\n=== Yield per Acre per Crop ===");
            foreach (var r in _service.GetYieldPerAcreReport())
                Console.WriteLine($"  {r.CropName,-12} | Harvest: {r.TotalHarvestQty,10:F2} | Acres: {r.TotalAcres,6:F2} | Yield/Acre: {r.YieldPerAcre,10:F2}");
        }

        private static void ShowR2Report()
        {
            Console.WriteLine("\n=== Cost vs Revenue per Crop Cycle ===");
            foreach (var r in _service.GetCostVsRevenueReport())
                Console.WriteLine($"  #{r.CycleId,-2} | {r.CropName,-10} | {r.Status,-9} | Cost: {r.InputCost,9:F2} | Rev: {r.Revenue,10:F2} | Comm: {r.Commission,8:F2} | Profit: {r.NetProfit,10:F2}");
        }

        private static void ShowR3Report()
        {
            Console.WriteLine("\n=== Most Profitable Crops ===");
            foreach (var r in _service.GetMostProfitableCropsReport())
                Console.WriteLine($"  {r.CropName,-12} | Cycles: {r.TotalCycles} | Rev: {r.TotalRevenue,10:F2} | Cost: {r.TotalInputCost,9:F2} | Profit: {r.TotalNetProfit,10:F2}");
        }

        private static void ShowCropCycles()
        {
            Console.WriteLine("\nCrop Cycles:");
            foreach (var c in _service.GetAllCropCycles())
                Console.WriteLine($"  ID {c.CycleId}: Plot #{c.PlotId} | Crop #{c.CropId} | {c.StartDate:yyyy-MM-dd} to {c.ExpectedHarvestDate:yyyy-MM-dd} | Qty: {c.HarvestedQty:F2} | [{c.Status}]");
        }

        private static void ShowListedLots()
        {
            var lots = _service.GetListedProduceLots();
            Console.WriteLine("\nListed Produce Lots:");
            if (lots.Count == 0)
            {
                Console.WriteLine("  (No lots currently listed.)");
                return;
            }
            foreach (var l in lots)
                Console.WriteLine($"  ID {l.LotId}: {l.LotCode} | Cycle #{l.CycleId} | Qty: {l.Quantity:F2} | Reserve: {l.ReservePrice:F2}");
        }

        private static void ShowAuditLogs()
        {
            Console.WriteLine("\n=== Recent Audit Logs ===");
            foreach (var log in _service.GetRecentAuditLogs(20))
                Console.WriteLine($"  [{log.LoggedAt:yyyy-MM-dd HH:mm}] {log.PerformedBy,-10} | {log.ActionName,-14} | {log.EntityName} #{log.RecordId} | {log.Details}");
        }

        // ---------------- Safe Input Helpers ----------------
        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        private static string ReadOptionalString(string prompt, string defaultValue = "")
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? defaultValue : input.Trim();
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val > 0) return val;
                Console.WriteLine("Please enter a valid positive whole number.");
            }
        }

        private static decimal ReadPositiveDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal val) && val > 0) return val;
                Console.WriteLine("Please enter a valid positive number.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime dt)) return dt.Date;
                Console.WriteLine("Please enter a valid date (e.g., 2026-12-25).");
            }
        }
    }
}