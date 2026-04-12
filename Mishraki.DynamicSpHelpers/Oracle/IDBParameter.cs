using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Oracle
{
    internal interface IDBParameter
    {
        object VariableValue { get; }
        string VariableName { get; }

    }
}
