namespace Calculator
{
    public interface ICreditDecisionService
    {
        string  GetDecision(int creditScore);
        string MakeCreditDecision(int creditScore);
    }
}
