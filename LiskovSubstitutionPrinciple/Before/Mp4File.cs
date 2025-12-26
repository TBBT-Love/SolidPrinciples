using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple.Before
{
    public class Mp4File : IMediaFile
    {
        public void Play() => Console.WriteLine("Playing Video...");
        public void ApplySubtitle() => Console.WriteLine("Subtitles added.");
    }
}
