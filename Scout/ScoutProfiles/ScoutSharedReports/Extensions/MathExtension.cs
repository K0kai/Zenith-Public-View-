namespace ScoutProfiles.Extensions
{
    public static class MathExtension
    {
        public static uint GCD(uint a, uint b)
        {
            while (a != 0 && b != 0)
            {
                if (a > b)
                    a %= b;
                else
                    b %= a;
            }

            return a | b;
        }

        public static uint RelativeHundred(uint n)
        {
            var digits = n.ToString().Length;
            return (uint)Math.Pow(n, digits - 1);
        }
    }
}
