using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    public abstract class TestBase
    {
        [TestInitialize]
        public void ResetBeforeEachTest()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear();
        }

        [TestCleanup]
        public void ResetAfterEachTest()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear();
        }
    }
}