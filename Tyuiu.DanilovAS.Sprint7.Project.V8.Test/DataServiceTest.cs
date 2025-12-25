using System.Globalization;
using Tyuiu.DanilovAS.Sprint7.Project.V8.Lib;
namespace Tyuiu.DanilovAS.Sprint7.Project.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestLoadFromFileData()
        {
            DataService ds = new DataService();
            string file = $@"C:\Users\shura\OneDrive\Рабочий стол\Test.csv";
            string[] waitArray = new string[] { "1", "2", "3", "4", "5" };
            string[,] resultArray = ds.LoadFromFileData(file);
            CollectionAssert.AreEqual(waitArray, resultArray);
        }
    }
}
