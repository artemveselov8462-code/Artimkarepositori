using System;

namespace CSharpProject1
{
    public class Class1
    {
        public decimal CalculatePrice(decimal price,decimal discount)
        {
            if (price < 0 || discount < 0 || discount >100)
                throw new ArgumentException();
            return Math.Round(price - (price*(discount/100m)));
        }
    }
}