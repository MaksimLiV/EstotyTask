using NUnit.Framework;
using AltTester.AltTesterSDK.Driver;

public class TestTenButtonPresses
{
    //Important! If your test file is inside a folder that contains an .asmdef file, please make sure that the assembly definition references NUnit.
    public AltDriver altDriver;
    
    //Before any test it connects with the socket
    [OneTimeSetUp]
    public void SetUp()
    {
        altDriver = new AltDriver();
        altDriver.LoadScene("SampleScene");
    }

    //At the end of the test closes the connection with the socket
    [OneTimeTearDown]
    public void TearDown()
    {
        altDriver.Stop();
    }

    [Test]
    public void TestCountValueIsExactly10After10ButtonPresses()
    {
        // Найти кнопку и текстовый элемент с счетчиком
        var countButton = altDriver.FindObject(By.NAME, "SubmitButton");
        var countText = altDriver.FindObject(By.NAME, "Count");
        
        // Получить начальное значение (может быть не 0)
        string initialCountText = countText.GetText();
        int initialCount;
        Assert.IsTrue(int.TryParse(initialCountText, out initialCount), 
            "Count text should contain a valid integer");
        
        // Нажать кнопку 10 раз
        for (int i = 0; i < 10; i++)
        {
            countButton.Click();
            // Небольшая задержка между нажатиями для стабильности
            System.Threading.Thread.Sleep(150);
        }
        
        // Подождать обновления UI
        System.Threading.Thread.Sleep(500);
        
        // Получить финальное значение счетчика
        string finalCountText = countText.GetText();
        int finalCount;
        Assert.IsTrue(int.TryParse(finalCountText, out finalCount), 
            "Count text should contain a valid integer after 10 button presses");
        
        // Проверить, что значение равно начальному + 10
        Assert.AreEqual(initialCount + 10, finalCount, 
            "Count value should be exactly initial value + 10 after pressing button 10 times");
    }
}