using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Attributes
{
    public class NoNeedInOracleAttr : Attribute
    {
        public bool IsNeeded { get; set; } = false;

        public NoNeedInOracleAttr(bool oracleNeeded = false) =>
            IsNeeded = oracleNeeded;


    }
}
