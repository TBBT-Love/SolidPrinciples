using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple.After
{
    public class Mp3FileAfter : IPlayable
    {
        public void Play()
        {
            Console.WriteLine("Mp3 file has been played!!");
        }
    }
}
