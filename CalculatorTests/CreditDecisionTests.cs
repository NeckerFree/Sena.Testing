using Calculator;
using Moq;

namespace CalculatorTests
{
    [TestFixture]
    public class CreditDecisionTests
    {
        [TestCase(100, "Declined")]
        [TestCase(549, "Declined")]
        [TestCase(550, "Maybe")]
        [TestCase(674, "Maybe")]
        [TestCase(676, "We look forward to doing business with you!")]
        public void MakeCreditDecision_Always_ReturnsExpectedResult(int creditScore, string expectedResult)
        { 
            var result = CreditDecision.MakeCreditDecision(creditScore);
            Assert.That(result, Is.EqualTo(expectedResult));
        }


        [TestCase(100, "Declined")]
        [TestCase(549, "Declined")]
        [TestCase(550, "Maybe")]
        [TestCase(674, "Maybe")]
        [TestCase(676, "We look forward to doing business with you!")]
        public void MakeCreditDecision_Always_ReturnsExpectedResultMock(int creditScore, string expectedResult)
        {
            Mock<ICreditDecisionService> mockCreditDecisionService;
            mockCreditDecisionService = new Mock<ICreditDecisionService>(MockBehavior.Strict);

            mockCreditDecisionService.Setup(p => p.GetDecision(creditScore)).Returns(expectedResult);
            CreditDecisionWithMock systemUnderTest;

            systemUnderTest = new CreditDecisionWithMock(mockCreditDecisionService.Object);
            var result = systemUnderTest.GetDecision(creditScore);

            Assert.That(result, Is.EqualTo(expectedResult));

            mockCreditDecisionService.Verify(s=>s.GetDecision(creditScore), Times.Once());
        }
    }
}
