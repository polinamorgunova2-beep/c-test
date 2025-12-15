using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyProject;

[TestClass]
public class ModuloTests
{
    [TestMethod]
    public void Modulo_ShouldReturnCorrectRemainder()
    {
       
        double a = 10.0;
        double b = 3.0;
        double expected = 1.0;
        
       
        double result = MathOperations.Modulo(a, b);
        
       
        Assert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Modulo_ShouldReturnZeroWhenDivisible()
    {
     
        double a = 9.0;
        double b = 3.0;
        double expected = 0.0;
        
       
        double result = MathOperations.Modulo(a, b);
        
       
        Assert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Modulo_WithNegativeDividend_ShouldReturnCorrectRemainder()
    {
       
        double a = -10.0;
        double b = 3.0;
        double expected = -1.0;
        
       
        double result = MathOperations.Modulo(a, b);
        
       
        Assert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Modulo_WithNegativeDivisor_ShouldReturnCorrectRemainder()
    {
      
        double a = 10.0;
        double b = -3.0;
        double expected = 1.0;
        
        
        double result = MathOperations.Modulo(a, b);
        
     
        Assert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Modulo_WithBothNegative_ShouldReturnCorrectRemainder()
    {
       
        double a = -10.0;
        double b = -3.0;
        double expected = -1.0;
        
      
        double result = MathOperations.Modulo(a, b);
        
    
        Assert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Modulo_WithFractionalNumbers_ShouldReturnCorrectRemainder()
    {
      
        double a = 10.5;
        double b = 3.2;
        double expected = 0.9; // 10.5 % 3.2 = 0.9
        
    
        double result = MathOperations.Modulo(a, b);
        
    
        Assert.AreEqual(expected, result, 0.0001); // Используем delta для сравнения double
    }
    
    [TestMethod]
    public void Modulo_WithLargeNumbers_ShouldReturnCorrectRemainder()
    {
      
        double a = 1000000.0;
        double b = 7.0;
        double expected = 0.0; // 1000000 делится на 7 без остатка (142857.142857...)
        
       
        double result = MathOperations.Modulo(a, b);
        
      
        Assert.AreEqual(expected, result, 0.000001);
    }
}