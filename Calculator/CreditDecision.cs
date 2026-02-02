
namespace Calculator
{
    public class CreditDecision
    {
        public static string GetDecision(int creditScore)
        {
            return MakeCreditDecision(creditScore);
        }

        // Remainder of class omitted for brevity
        public static string MakeCreditDecision(int creditScore)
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
