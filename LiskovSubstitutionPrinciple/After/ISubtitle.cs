using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple.After
{
    public interface ISubtitle
    {
        void ApplySubtitle(); // Not all files have subtitles!
    }
}
