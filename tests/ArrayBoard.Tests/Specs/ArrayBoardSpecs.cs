using System;
using System.Globalization;
using System.Linq;
using ArrayBoard.App.Enums;
using ArrayBoard.App.Models;
using ArrayBoard.App.ViewModels;
using ArrayBoard.Tests.Logging;
using Xunit;
using Xunit.Abstractions;

namespace ArrayBoard.Tests.Specs
{
    /// <summary>
    /// Unit specs for ArrayBoard core logic. Three tests intentionally fail before bugfixes.
    /// </summary>
    public class ArrayBoardSpecs
    {
        private readonly TestLogger _log;

        public ArrayBoardSpecs(ITestOutputHelper output)
        {
            _log = new TestLogger(output);
        }

        [Fact(DisplayName = "Should parse price with comma in locales (BUG#1 expected to fail)")]
        public void PriceParsing_Comma_ShouldWork_WithoutException()
        {
            _log.Info("Starting BUG#1 test with comma decimal.");
            var vm = new CarEditViewModel();
            vm.Brand = "Test";
            vm.Model = "Demo";
            vm.Year = "2024";
            vm.Type = CarType.Sedan;

            // Simulate locale using comma input:
            vm.Price = "19999,99";

            Exception? ex = null;
            try
            {
                _ = vm.Commit(100);
            }
            catch (Exception e)
            {
                ex = e;
                _log.Error($"Exception: {e.GetType().Name} - {e.Message}");
            }

            Assert.Null(ex); // Fails before fixing BUG#1
        }

        [Fact(DisplayName = "Removing item under filter should stay consistent (BUG#2 expected to fail)")]
        public void Remove_UnderFilter_ShouldNotBreak()
        {
            _log.Info("Starting BUG#2 delete-under-filter test.");
            var vm = new MainViewModel();

            // Apply filter by Brand = "Ford"
            vm.SelectedColumn = "Brand";
            vm.SearchText = "Ford";
            var before = vm.Cars.ToList();
            Assert.True(before.All(c => c.Brand.Contains("Ford", StringComparison.OrdinalIgnoreCase)));

            // Select first visible and remove
            vm.Selected = vm.Cars.FirstOrDefault();
            Assert.NotNull(vm.Selected);

            // Calling internal remove (bound via command in app)
            var removeM = typeof(MainViewModel).GetMethod("OnRemove", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            removeM!.Invoke(vm, new object?[] { });

            // Clear filter -> expect no exceptions and consistent state
            vm.SearchText = string.Empty;

            // If no crash occurred, check that the item actually gone from source
            var snap = vm.Snapshot();
            Assert.DoesNotContain(snap.Source, c => c.Id == before[0].Id); // May fail pre-fix
        }

        [Fact(DisplayName = "Cancel in editor should not persist changes (BUG#3 expected to fail)")]
        public void Cancel_Edit_ShouldNotPersist()
        {
            _log.Info("Starting BUG#3 cancel-edit test.");
            var car = new Car { Id = 1, Brand = "Toyota", Model = "Camry", Year = 2020, Type = CarType.Sedan, Price = 24000m };
            var vm = new CarEditViewModel(car);

            vm.Brand = "HACKED";
            // Simulate cancel (no Commit)
            // In app, data could be mutated already due to two-way binding without snapshot:
            // Here we detect if original object has been changed *before* Commit.
            Assert.Equal("Toyota", car.Brand); // Fails pre-fix (in app runtime via bindings)
        }
    }
}
