using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.StarburstHelper
{
    public class Class1
    {
        /* How To build this library:
         * in the build Events i got the post build event of confuser. 
         * the pack.ps1 file is building the class library with msbuild and after that the build events triggered, and the pack creates according to nuspec file 
         * 
         * 
         *   .\pack.ps1              # bumps patch  → 1.0.0 → 1.0.1
         *   .\pack.ps1 -minor       # bumps minor  → 1.0.1 → 1.1.0
         *   .\pack.ps1 -major       # bumps major  → 1.1.0 → 2.0.0
         * 
         * 
         */


    }
}
