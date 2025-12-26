using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    internal class Validator
    {
        public bool IsValid(string message)
        {
            return !string.IsNullOrWhiteSpace(message);
        }
    }
}
