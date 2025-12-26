using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple.Before
{
        public interface IMediaFile
        {
            void Play();
            void ApplySubtitle(); // Not all files have subtitles!
        }
}
