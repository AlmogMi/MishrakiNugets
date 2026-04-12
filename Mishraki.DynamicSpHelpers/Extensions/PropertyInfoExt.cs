using Mishraki.DynamicSpHelpers.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Extensions
{
    /// <summary>
    /// Represents an extension method that checks whether a property is needed in Oracle.
    /// </summary>
    internal static class PropertyInfoExt
    {
        /// <summary>
        /// Checks whether a property is needed in Oracle.
        /// </summary>
        /// <param name="oa">The property to check.</param>
        /// <returns>A value indicating whether the property is needed in Oracle.</returns>
        internal static bool IsNeededInOracle(this PropertyInfo oa) =>//, ParameterInfo p) =>
            (oa.GetCustomAttribute<NoNeedInOracleAttr>() == null ||
             oa.GetCustomAttribute<NoNeedInOracleAttr>().IsNeeded == true);

        /// <summary>
        /// Checks whether a parameter is needed in Oracle.
        /// </summary>
        /// <param name="oa">The parameter to check.</param>
        /// <returns>A value indicating whether the parameter is needed in Oracle.</returns>
        internal static bool IsNeededInOracle(this ParameterInfo oa) =>//, PropertyInfo p) =>
            (oa.GetCustomAttribute<NoNeedInOracleAttr>() == null ||
             oa.GetCustomAttribute<NoNeedInOracleAttr>().IsNeeded == true);

        /// <summary>
        /// Checks whether a property has a number format.
        /// </summary>
        /// <param name="pi">The property to check.</param>
        /// <returns>A value indicating whether the property has a number format.</returns>
        internal static bool IsNumberFormat(this PropertyInfo pi) =>
            (pi.GetCustomAttribute<IsNumberFormatAttr>() != null &&
            pi.GetCustomAttribute<IsNumberFormatAttr>().IsNumberNeeded);

    }
}
