using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Attributes
{   

    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Property, AllowMultiple = false)]
    public class IsNumberFormatAttr : Attribute
    {
        public bool IsNumberNeeded { get; set; } = false;

        public IsNumberFormatAttr(bool numberNeeded) => IsNumberNeeded = numberNeeded;
    }
}
