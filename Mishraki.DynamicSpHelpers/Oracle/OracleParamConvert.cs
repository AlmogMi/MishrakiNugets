 using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Oracle
{
    /// <summary>
    /// The IConvertible constraint supposed to accept only 
    /// Boolean, SByte, Byte, Int16, UInt16, Int32, UInt32, Int64, UInt64,
    /// Single, Double, Decimal, DateTime, Char, and String
    /// </summary>
    /// <typeparam name="T"></typeparam>    
    /// 
    /// <summary>
    /// Represents a parameter convertor for Oracle database.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value.</typeparam>
    internal class OracleParamConvert<T> : IDBParameter //where T : struct
    {
        /// <summary>
        /// The IConvertible constraint supposed to accept only 
        /// Boolean, SByte, Byte, Int16, UInt16, Int32, UInt32, Int64, UInt64,
        /// Single, Double, Decimal, DateTime, Char, and String
        /// </summary>
        /// <typeparam name="T"></typeparam>

        public T VariableValue { get; set; }
        public string VariableName { get; set; }
        public ParameterDirection Direction { get; set; }

        object IDBParameter.VariableValue => this.VariableValue;


        public OracleParamConvert()
        {

        }
        public OracleParamConvert(string name, T value)
        {

            VariableName = name;
            VariableValue = value;
        }




    }
}
