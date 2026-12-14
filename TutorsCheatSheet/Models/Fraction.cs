namespace TutorsCheatSheet.Models
{
    public class Fraction
    {
        public int Nominator { get; set; }
        public int Denominator { get; set; }

        public Fraction()
        {
            int[] dens = { 1, 2, 3, 4, 6, 8, 12, 24 };
            Random random = new Random();
            Denominator = dens[random.Next(0, dens.Length)];
            Nominator = random.Next(1, Denominator+2);
        }

        public Fraction(Fraction origin)
        {
            Nominator = origin.Nominator;
            Denominator= origin.Denominator;
        }

        public static int find_NOD(int a, int b)
        {
            int c = a % b;
            if (c == 0)
            {
                return b;
            }
            else
            {
                return find_NOD(b, c);
            }
        }

        public static void normilize(Fraction a, Fraction b)
        {
            int NOD = find_NOD(Math.Max(a.Denominator, b.Denominator), Math.Min(a.Denominator, b.Denominator));
            int c = a.Denominator;
            a.Denominator *= b.Denominator / NOD;
            a.Nominator *= b.Denominator / NOD;
            b.Denominator *= c / NOD;
            b.Nominator *= c / NOD;

        }

        public float get()
        {
            return ((float)Nominator) / Denominator;
        }
    }
}
