using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerCalc
{
    public class PowerCalculator
    {
        public double CalculatePower(int alap, int hatvany)
        {

            


            if(alap == 0) return 0;
            if(hatvany == 0 && alap == 0) return 1;
            if (hatvany == 0) return 1;
            int szam = alap;
            for (int i = 0; i < hatvany; i++)
            {
                szam += alap;

            }
            return szam;
        }
        static void Main(string[] args)
        {
            PowerCalculator calc = new PowerCalculator();
            Console.WriteLine(calc.CalculatePower(2, -2));
           

        }
    }
}
