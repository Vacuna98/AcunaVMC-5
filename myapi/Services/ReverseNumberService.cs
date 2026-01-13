using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class ReverseNumberService
    {
        public string Reverse(string numbers)
        {
            if (!numbers.All(char.IsDigit))
                return "Error: Numbers only.";

            var reversed = new string(numbers.Reverse().ToArray());
            return $"You entered {numbers}, reversed is {reversed}";
        }
    }
}