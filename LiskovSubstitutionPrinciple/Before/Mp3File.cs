using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple.Before
{
    public class Mp3File : IMediaFile
    {
        public void Play() => Console.WriteLine("Playing Audio...");

        public void ApplySubtitle()
        {
            // VIOLATION: An MP3 is audio-only. 
            // We are forced to throw an error or do nothing.
            throw new NotSupportedException("MP3 files don't support subtitles!");
        }
    }
}
