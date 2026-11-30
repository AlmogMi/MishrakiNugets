using System;
using System.Data;
using System.Data.Odbc;
using System.IO;
using Newtonsoft.Json;

namespace Mishraki.StarburstHelper
{
    /// <summary>
    /// Optional JSON conversion helpers. Fully independent of ExecuteReader() and
    /// ExecuteAndProcess() - use any of these, none of these, or mix freely.
    /// Nothing in StarburstHelper requires JSON; these are pure add-ons.
    /// </summary>
    public static class StarburstJsonExtensions
    {
        /// <summary>
        /// Converts a DataTable to a JSON string. Loads the full result into memory -
        /// use only for small/medium result sets (the same ones you'd safely pass to ExecuteQuery()).
        /// </summary>
        /// <param name="table">The DataTable to convert (e.g. result of ExecuteQuery()).</param>
        /// <param name="indented">True for human-readable formatted JSON, false for compact JSON. Default: false.</param>
        /// <returns>JSON string representing the table's rows as an array of objects.</returns>
        /// <example>
        /// DataTable table = helper.ExecuteQuery("SELECT * FROM hive.default.users LIMIT 100");
        /// string json = table.ToJson();
        /// string prettyJson = table.ToJson(indented: true);
        /// </example>
        public static string ToJson(this DataTable table, bool indented = false)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            var formatting = indented ? Formatting.Indented : Formatting.None;
            return JsonConvert.SerializeObject(table, formatting);
        }

        /// <summary>
        /// Converts a DataSet (one or more DataTables) to a JSON string. Loads the full
        /// result into memory - use only for small/medium result sets.
        /// </summary>
        /// <param name="dataSet">The DataSet to convert (e.g. result of ExecuteQueryDataSet()).</param>
        /// <param name="indented">True for human-readable formatted JSON, false for compact JSON. Default: false.</param>
        /// <returns>JSON string representing all tables in the DataSet.</returns>
        /// <example>
        /// DataSet ds = helper.ExecuteQueryDataSet("SELECT * FROM hive.default.orders");
        /// string json = ds.ToJson();
        /// </example>
        public static string ToJson(this DataSet dataSet, bool indented = false)
        {
            if (dataSet == null) throw new ArgumentNullException(nameof(dataSet));
            var formatting = indented ? Formatting.Indented : Formatting.None;
            return JsonConvert.SerializeObject(dataSet, formatting);
        }

        /// <summary>
        /// Streams a large query result directly to a JSON file on disk, one row at a time.
        /// Internally uses ExecuteReader() - never holds the full result set in memory,
        /// regardless of how many millions of rows are returned.
        /// This is the recommended way to export large datasets to JSON.
        /// </summary>
        /// <param name="helper">The StarburstHelper instance.</param>
        /// <param name="query">The SQL SELECT query to execute.</param>
        /// <param name="filePath">Full path of the JSON file to write (will be created or overwritten).</param>
        /// <returns>Total number of rows written to the file.</returns>
        /// <example>
        /// // Export every row, no filtering
        /// using (var helper = new StarburstHelper())
        /// {
        ///     long written = helper.ExecuteAndProcessToJsonFile(
        ///         "SELECT * FROM hive.default.huge_table",
        ///         @"C:\exports\huge_table.json");
        ///
        ///     Console.WriteLine($"Wrote {written} rows to disk");
        /// }
        /// </example>
        public static long ExecuteAndProcessToJsonFile(this StarburstHelper helper, string query, string filePath)
        {
            return ExecuteAndProcessToJsonFile(helper, query, filePath, null, null);
        }

        /// <summary>
        /// Streams a large query result directly to a JSON file on disk, one row at a time,
        /// with an optional filter/transform callback per row. Internally uses ExecuteReader() -
        /// never holds the full result set in memory, regardless of how many millions of rows are returned.
        /// </summary>
        /// <param name="helper">The StarburstHelper instance.</param>
        /// <param name="query">The SQL SELECT query to execute.</param>
        /// <param name="filePath">Full path of the JSON file to write (will be created or overwritten).</param>
        /// <param name="rowFilter">
        /// Optional. Called once per row before writing. Return true to include the row in the
        /// output file, false to skip it. Pass null to include every row (same as the simpler overload).
        /// </param>
        /// <returns>Total number of rows written to the file (rows skipped by rowFilter are not counted).</returns>
        /// <example>
        /// // Example 1: write every row, no skipping (rowFilter = null)
        /// using (var helper = new StarburstHelper())
        /// {
        ///     long written = helper.ExecuteAndProcessToJsonFile(
        ///         "SELECT * FROM hive.default.orders",
        ///         @"C:\exports\all_orders.json",
        ///         null);
        /// }
        ///
        /// // Example 2: skip rows - only write orders above 1000
        /// using (var helper = new StarburstHelper())
        /// {
        ///     long written = helper.ExecuteAndProcessToJsonFile(
        ///         "SELECT * FROM hive.default.orders",
        ///         @"C:\exports\large_orders.json",
        ///         row =>
        ///         {
        ///             decimal amount = Convert.ToDecimal(row["amount"]);
        ///             return amount > 1000; // false = this row is skipped, not written
        ///         });
        /// }
        ///
        /// // Example 3: stop early - stop once a condition is met
        /// using (var helper = new StarburstHelper())
        /// {
        ///     bool stop = false;
        ///     long written = helper.ExecuteAndProcessToJsonFile(
        ///         "SELECT * FROM hive.default.orders ORDER BY order_date DESC",
        ///         @"C:\exports\recent_orders.json",
        ///         row =>
        ///         {
        ///             if (stop) return false;
        ///             DateTime date = Convert.ToDateTime(row["order_date"]);
        ///             if (date < DateTime.Now.AddDays(-30))
        ///             {
        ///                 stop = true; // signal: this and all following rows are skipped
        ///                 return false;
        ///             }
        ///             return true;
        ///         });
        /// }
        /// </example>
        public static long ExecuteAndProcessToJsonFile(
            this StarburstHelper helper,
            string query,
            string filePath,
            Func<IDataRecord, bool> rowFilter)
        {
            return ExecuteAndProcessToJsonFile(helper, query, filePath, rowFilter, null);
        }

        /// <summary>
        /// Streams a large query result directly to a JSON file on disk, one row at a time,
        /// with an optional filter and parameterized query. Internally uses ExecuteReader() -
        /// never holds the full result set in memory.
        /// </summary>
        /// <param name="helper">The StarburstHelper instance.</param>
        /// <param name="query">The SQL SELECT query with ? placeholders.</param>
        /// <param name="filePath">Full path of the JSON file to write (will be created or overwritten).</param>
        /// <param name="rowFilter">Optional. Return true to include the row, false to skip it. Pass null to include every row.</param>
        /// <param name="parameters">Parameters to bind to the query.</param>
        /// <returns>Total number of rows written to the file.</returns>
        /// <example>
        /// // Parameterized query + filter combined
        /// using (var helper = new StarburstHelper())
        /// {
        ///     long written = helper.ExecuteAndProcessToJsonFile(
        ///         "SELECT * FROM hive.default.orders WHERE region = ?",
        ///         @"C:\exports\region_orders.json",
        ///         row => Convert.ToDecimal(row["amount"]) > 500,
        ///         new OdbcParameter("@region", "North"));
        /// }
        /// </example>
        public static long ExecuteAndProcessToJsonFile(
            this StarburstHelper helper,
            string query,
            string filePath,
            Func<IDataRecord, bool> rowFilter,
            params OdbcParameter[] parameters)
        {
            if (helper == null) throw new ArgumentNullException(nameof(helper));
            if (string.IsNullOrWhiteSpace(query)) throw new ArgumentNullException(nameof(query));
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentNullException(nameof(filePath));

            long written = 0;

            using (var writer = new StreamWriter(filePath, append: false))
            using (var jsonWriter = new JsonTextWriter(writer))
            {
                jsonWriter.WriteStartArray();

                using (OdbcDataReader reader = helper.ExecuteReader(query, parameters))
                {
                    while (reader.Read())
                    {
                        if (rowFilter != null && !rowFilter(reader))
                            continue;

                        jsonWriter.WriteStartObject();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            jsonWriter.WritePropertyName(reader.GetName(i));
                            jsonWriter.WriteValue(reader.IsDBNull(i) ? null : reader.GetValue(i));
                        }
                        jsonWriter.WriteEndObject();

                        written++;
                    }
                }

                jsonWriter.WriteEndArray();
            }

            return written;
        }
    }
}
