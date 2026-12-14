using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorsCheatSheet.Models;

namespace TutorsCheatSheet.Pages.Math.OGE
{
    public class Math_OGE_6Model : PageModel
    {
        public Fraction frac1_original { get; set; }
        public Fraction frac2_original { get; set; }

        public Fraction frac1_normilized { get; set; }
        public Fraction frac2_normilized { get; set; }

        public Fraction frac_final_plus { get; set; }
        public Fraction frac_final_minus { get; set; }
        public Fraction frac_final_mult { get; set; }
        public Fraction frac_final_div { get; set; }
        public void OnGet()
        {
            frac1_original = new Fraction();
            frac2_original = new Fraction();

            frac1_normilized = new Fraction(frac1_original);
            frac2_normilized = new Fraction(frac2_original);
            Fraction.normilize(frac1_normilized, frac2_normilized);

            frac_final_plus = new Fraction(frac1_normilized);
            frac_final_plus.Nominator += frac2_normilized.Nominator;

            frac_final_minus = new Fraction(frac1_normilized);
            frac_final_minus.Nominator -= frac2_normilized.Nominator;

            frac_final_mult = new Fraction(frac1_original);
            frac_final_mult.Nominator *= frac2_original.Nominator;
            frac_final_mult.Denominator *= frac2_normilized.Denominator;

            frac_final_div = new Fraction(frac1_original);
            frac_final_div.Nominator *= frac2_original.Denominator;
            frac_final_div.Denominator *= frac2_original.Nominator;
        }
    }
}
