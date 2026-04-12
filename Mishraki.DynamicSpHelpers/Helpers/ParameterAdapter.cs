using Mishraki.DynamicSpHelpers.Extensions;
using Mishraki.DynamicSpHelpers.Oracle;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

    /// <summary>
    /// Provides utility methods for adapting parameters and retrieving initial properties of an object.
    /// </summary>
namespace Mishraki.DynamicSpHelpers.Helpers
{
    /// <summary>
    /// Represents a utility class for adapting parameters and retrieving initial properties of an object.
    /// </summary>
    public static class ParameterAdapter
    {
        #region Same Function, For-each implementing form
        //public static List<object> GetAllInitProps<T>(T instance)
        //{
        //    List<object> listOfProps = new List<object>();

        //    foreach (PropertyInfo p in instance.GetType().GetProperties())
        //    {
        //        //bool b;

        //        //if ( p.GetCustomAttribute<IsOracleNeeded>() == null || 
        //        //        p.GetCustomAttribute<IsOracleNeeded>().IsNeeded == true)
        //        //{
        //        //    b = true;
        //        //}


        //        if ((!(p.GetValue(instance) is null)) &&
        //            (p.GetCustomAttribute<NoNeedInOracle>().IsNeededInOracle(p)))
        //        {
        //            Type pType = (p.GetValue(instance).GetType());

        //            var pValue = p.GetValue(instance);

        //            var type = typeof(OracleParamConvert<>).MakeGenericType((Type)pValue.GetType());
        //            var a_Context = Activator.CreateInstance(type, p.Name, pValue);

        //            listOfProps.Add(a_Context);
        //        }
        //    }
        //    return listOfProps;
        //}
        #endregion
        /// <summary>
        /// Returns an <see cref="IEnumerable{object}"/> representing the initial properties of the given instance.
        /// </summary>
        /// <typeparam name="T">The type of the instance.</typeparam>
        /// <param name="instance">The instance whose initial properties are being retrieved.</param>
        /// <returns>An <see cref="IEnumerable{object}"/> representing the initial properties of the instance.</returns>
        public static IEnumerable<object> GetAllInitProps<T>(T instance) =>
            (from prop in instance.GetType().GetProperties()
             where (//!(prop.GetValue(instance) is null) && 
                    //prop.GetValue(instance).GetType().IsBasicType() &&
                    (prop.IsNeededInOracle()))
             let pValue = prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) &&
                          prop.GetValue(instance) is null ?
                            (Nullable.GetUnderlyingType(prop.PropertyType) == typeof(DateTime) ? string.Empty : Activator.CreateInstance(Nullable.GetUnderlyingType(prop.PropertyType)))
                            :
                                (prop.PropertyType.IsEnum ?
                                    (prop.IsNumberFormat() ? ((int)prop.GetValue(instance)).ToString() : prop.GetValue(instance).ToString())
                                    :
                                /*(prop.PropertyType == typeof(bool) ? prop.GetValue(instance).ConvertTo<int>() :*/ prop.GetValue(instance)) //)

             let type = typeof(OracleParamConvert<>).MakeGenericType(pValue?.GetType())
             select Activator.CreateInstance(type, prop.Name, pValue)).ToList();


        /// <summary>
        /// Adapts the given parameters to the required format for a data access layer (DAL) and returns a list of objects.
        /// </summary>
        /// <param name="args">The parameters to be adapted.</param>
        /// <returns>A list of objects representing the adapted parameters.</returns>
        public static List<object> Adapt2DalParams(params object[] args)
        {
            StackFrame sf = new StackFrame(1);
            MethodBase method = sf.GetMethod();
            ParameterInfo[] parameters = method.GetParameters();

            //List<object> list4ClassParams = new List<object>();

            Dictionary<ParameterInfo, object> nameAndValProp = new Dictionary<ParameterInfo, object>();

            for (int leaps = 0, i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].ParameterType.IsBasicType() && parameters[i].IsNeededInOracle())
                {
                    nameAndValProp.Add(parameters[i], args[i - leaps]);
                }
                else
                {
                    ++leaps;
                }
            }

            return (from p in nameAndValProp
                    let type = typeof(OracleParamConvert<>).MakeGenericType(p.Value.GetType())
                    select Activator.CreateInstance(type, p.Key.Name, p.Value)).ToList();
        }

        /// <summary>
        /// Converts an <see cref="ExpandoObject"/> to an <see cref="IEnumerable{object}"/> of objects representing the properties and their values.
        /// </summary>
        /// <param name="expando">The <see cref="ExpandoObject"/> to convert.</param>
        /// <returns>An <see cref="IEnumerable{object}"/> of objects representing the properties and their values.</returns>
        public static IEnumerable<object> ToIEnumrableParameters(ExpandoObject expando)
        {
            var dict = (IDictionary<string, object>)expando;

            foreach (var kvp in dict)
            {
                yield return CreateParam(kvp.Key, kvp.Value);
            }
        }

        /// <summary>
        /// Creates a parameter object with the given name and value.
        /// </summary>
        /// <param name="name">The name of the parameter.</param>
        /// <param name="value">The value of the parameter.</param>
        /// <returns>A parameter object with the given name and value.</returns>
        private static object CreateParam(string name, object value)
        {
            return new OracleParamConvert<object>(name, value ?? DBNull.Value);
        }


    }
}
