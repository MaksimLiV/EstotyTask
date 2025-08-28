using NUnit.Framework;
using AltTester.AltTesterSDK.Driver;

public class TestCountIncrease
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
    public void TestCountValueIncreasesWhenButtonPressed()
    {
        // Найти кнопку и текстовый элемент с счетчиком
        var countButton = altDriver.FindObject(By.NAME, "SubmitButton");
        var countText = altDriver.FindObject(By.NAME, "Count");
        
        // Получить начальное значение счетчика
        string initialCountText = countText.GetText();
        int initialCount;
        Assert.IsTrue(int.TryParse(initialCountText, out initialCount), 
            "Count text should contain a valid integer");
        
        // Нажать на кнопку
        countButton.Click();
        
        // Подождать небольшую задержку для обновления UI
        System.Threading.Thread.Sleep(300);
        
        // Получить новое значение счетчика
        string newCountText = countText.GetText();
        int newCount;
        Assert.IsTrue(int.TryParse(newCountText, out newCount), 
            "Count text should contain a valid integer after button press");
        
        // Проверить, что значение увеличилось
        Assert.AreEqual(initialCount + 1, newCount, 
            "Count value should increase by 1 when button is pressed");
    }
}