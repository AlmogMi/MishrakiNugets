using Mishraki.DynamicSpHelpers.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mishraki.DynamicSpHelpers.Converters
{
    public class SerializeNull2EmptyConverter<T> : JsonConverter
    {
        private readonly object _defaultStringValue = string.Empty;
        private readonly object _defaultIntValue = 0;
        private readonly object _defaultDoubleValue = 0.0;
        private readonly object _defaultDecimalValue = 0.0m;
        //private readonly object _defaultDateTimeValue = null;

        //public SerializeNull2EmptyConverter()
        //{
        //    _userDetailsColumn = userDetailsCol;
        //}

        public override bool CanConvert(Type objectType) =>
            objectType == typeof(T);

        /// <summary>
        /// Execute when des_is->T
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="objectType"></param>
        /// <param name="existingValue"></param>
        /// <param name="serializer"></param>
        /// <returns></returns>
        public override object ReadJson(JsonReader reader,Type objectType,object existingValue,JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject jsonObject = JObject.Load(reader);
            object target = Activator.CreateInstance(objectType); // should i create explicit object?

            foreach (PropertyInfo property in objectType.GetProperties())
            {
                if (property.GetCustomAttribute<SerializeNull2EmptyAttr>() != null
                    && property.PropertyType == typeof(string))
                {
                    string propName = property.Name;
                    JToken token = jsonObject[propName];

                    if (token != null && token.Type == JTokenType.Null)
                    {
                        property.SetValue(target, "");
                    }
                    else
                    {
                        property.SetValue(target, token.ToObject(property.PropertyType));
                    }
                }
                else
                {
                    property.SetValue(target, jsonObject[property.Name]?.ToObject(property.PropertyType));
                }
            }

            return target;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="value"></param>
        /// <param name="serializer"></param>
        public override void WriteJson(JsonWriter writer,object value,JsonSerializer serializer)
        {
            DataTable dataTable = (DataTable)value;
            var listOfObjects = new JArray();

            foreach (DataRow row in dataTable.Rows)
            {
                var jobject = new JObject();

                foreach (DataColumn column in dataTable.Columns)
                {
                    object cellValue = row[column];

                    if (cellValue == DBNull.Value)
                    {
                        cellValue =
                            column.DataType == typeof(string) ? _defaultStringValue :
                            column.DataType == typeof(int) ? _defaultIntValue :
                            column.DataType == typeof(double) ? _defaultDoubleValue :
                            column.DataType == typeof(decimal) ? _defaultDecimalValue :
                            //column.DataType == typeof(DateTime) ? _defaultDateTimeValue :
                            cellValue;
                    }

                    jobject[column.ColumnName] = JToken.FromObject(cellValue);
                }

                listOfObjects.Add(jobject);
            }

            listOfObjects.WriteTo(writer);

            //Type objectType = value.GetType();
            //var jsonObj = new JObject(
            //    from prop in objectType.GetProperties()
            //    let propValue = prop.GetValue(value)
            //    select new JProperty(
            //        prop.Name,
            //        propValue == null &&
            //        prop.GetCustomAttribute<SerializeNull2EmptyAttribute>() != null &&
            //        prop.IsDefined(typeof(SerializeNull2EmptyAttribute), false) ?
            //            JToken.FromObject(propValue, serializer) :
            //            JToken.FromObject(propValue, serializer)
            //    )
            //);
            //jsonObj.WriteTo(writer);
        }
    }
}
