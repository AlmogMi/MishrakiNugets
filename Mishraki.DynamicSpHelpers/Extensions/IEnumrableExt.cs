using Mishraki.DynamicSpHelpers.Oracle;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Extensions
{
    public static class IEnumrableExt
    {

        public static List<OracleParameter> ToOracleParameterList(this IEnumerable<object> Olist) =>
        (from obj in Olist
         let Iobj = obj as IDBParameter
         select new OracleParameter
         {
             ParameterName = "P_" + Iobj.VariableName,
             Value = Iobj.VariableValue,
         }).ToList();


    }
}
