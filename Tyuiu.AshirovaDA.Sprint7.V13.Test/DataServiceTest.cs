using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Tyuiu.AshirovaDA.Sprint7.V13.Lib;

namespace Tyuiu.AshirovaDA.Sprint7.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void FilterByDevelopedTest()
        {
            var ds = new DataService();
            var data = new List<Country>
            {
                new Country { Name = "A", IsDeveloped = true },
                new Country { Name = "B", IsDeveloped = false }
            };
            var res = ds.FilterByDeveloped(data, true);
            Assert.AreEqual(1, res.Count);
        }

        [TestMethod]
        public void AveragePopulationTest()
        {
            var ds = new DataService();
            var data = new List<Country>
            {
                new Country { Population = 100 },
                new Country { Population = 200 }
            };
            var avg = ds.GetAveragePopulation(data);
            Assert.AreEqual(150, avg);
        }
    }
}