using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple.After
{
    public class Mp4FileAfter : IPlayable, ISubtitle
    {
        public void ApplySubtitle()
        {
            Console.WriteLine("Subtitles has been added to the music file!!!");
        }

        public void Play()
        {
            Console.WriteLine("Mp4 music file has been played!!!");
        }
    }
}
