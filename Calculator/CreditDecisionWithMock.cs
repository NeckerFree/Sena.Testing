
namespace Calculator
{
    public class CreditDecisionWithMock : ICreditDecisionService
    {
        ICreditDecisionService creditDecisionService;

        public CreditDecisionWithMock(ICreditDecisionService creditDecisionService)
        {
            this.creditDecisionService = creditDecisionService;
        }
        public string GetDecision(int creditScore)
        {
            return creditDecisionService.GetDecision(creditScore);
        }

        // Remainder of class omitted for brevity
        public string MakeCreditDecision(int creditScore)
        {
            if (creditScore < 550)
                return "Declined";
            else if (creditScore <= 675)
                return "Maybe";
            else
                return "We look forward to doing business with you!";
        }
    }
}
