using AirCanada.eHR.Onboarding.Entities.Travel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Tests.Entities
{
    [TestClass]
    public class RelationsEnumerationTests
    {
        [TestMethod]
        public void GetAllByCategory_ReturnsDictionary()
        {
            var byCategory = Relations.GetAllByCategory();

            Assert.IsTrue(byCategory.Count > 0);

            Assert.IsTrue(byCategory.ContainsKey("Child"));

            var parentCodes = byCategory["Parent"].ToList();
            Assert.IsNotNull(parentCodes);

            CollectionAssert.Contains(parentCodes, "FATHER");
        }
    }
}
