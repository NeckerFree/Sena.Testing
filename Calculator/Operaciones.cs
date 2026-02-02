namespace Calculator
{
    public static class Operaciones
    {
        public static int Sumar(int x, int y)
        {
            return x + y;
        }

        public static decimal Division(decimal dividendo, decimal divisor)
        {
            if (divisor == 0)
            {
                throw new ArgumentException("El divisor no puede ser cero");
            }
            return dividendo / divisor;
        }
    }
}
