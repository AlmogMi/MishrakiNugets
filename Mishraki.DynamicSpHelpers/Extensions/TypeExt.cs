using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Extensions
{
    internal static class TypeExt
    {

        internal static bool IsBasicType(this Type type) =>
        type.IsPrimitive || type == typeof(string) || type == typeof(decimal) ||
        type.IsEnum || type == typeof(DateTime) || type.IsArray;


 
    }
}
