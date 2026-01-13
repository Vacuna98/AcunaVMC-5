using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class ReverseAlphabetService
    {
        public string Reverse(string input)
        {
            if (!input.All(char.IsLetterOrDigit))
                return "Error: Only letters and numbers please";

            var reversed = new string(input.Reverse().ToArray());
            return $"You entered {input}, reversed is {reversed}";
        }
    }
}