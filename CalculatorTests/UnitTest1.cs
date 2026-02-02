using Calculator;
using NUnit.Framework;
namespace CalculatorTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Sum_ValidOperators_ReturnCorrectSum()
        {

            int result = Operaciones.Sumar(2, 7);
            Assert.That(result, Is.EqualTo(9));
        }

        [Test]
        public void Division_ValidValues_ReturnsCorrectResult()
        {
            var result = Operaciones.Division(10m, 2m);

            Assert.That(result, Is.EqualTo(5m));
        }

        [Test]
        public void Division_WithDecimals_ReturnsCorrectResult()
        {
            var result = Operaciones.Division(7m, 2m);

            Assert.That(result, Is.EqualTo(3.5m));
        }
        [Test]
        public void Division_NegativeNumbers_ReturnsCorrectResult()
        {
            var result = Operaciones.Division(-10m, 2m);

            Assert.That(result, Is.EqualTo(-5m));
        }

        [Test]
        public void Division_ZeroDividend_ReturnsZero()
        {
            var result = Operaciones.Division(0m, 5m);

            Assert.That(result, Is.EqualTo(0m));
        }

        [Test]
        public void Division_DivisorZero_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                Operaciones.Division(10m, 0m));

            Assert.That(ex!.Message, Is.EqualTo("El divisor no puede ser cero"));
        }
    }
}
