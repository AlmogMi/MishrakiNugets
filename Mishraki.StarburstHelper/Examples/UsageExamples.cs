using System;
using System.Data;
using System.Data.Odbc;
using System.Collections.Generic;

namespace Mishraki.StarburstHelper.Examples
{
    /// <summary>
    /// Comprehensive examples demonstrating how to use the StarburstHelper library.
    /// Includes examples for large dataset handling and streaming.
    /// </summary>
    public class UsageExamples
    {
        #region Basic Examples

        /// <summary>
        /// Example 1: Basic query execution returning a DataTable (DSN mode - default)
        /// </summary>
        public void Example1_BasicQueryDSN()
        {
            // Uses DSN by default, auto-detects environment from config
            using (var helper = new StarburstHelper())
            {
                string query = "SELECT * FROM hive.default.users LIMIT 10";
                DataTable results = helper.ExecuteQuery(query);

                foreach (DataRow row in results.Rows)
                {
                    Console.WriteLine($"User: {row["username"]}");
                }
            }
        }

        /// <summary>
        /// Example 2: Parameterized query to prevent SQL injection
        /// </summary>
        public void Example2_ParameterizedQuery()
        {
            using (var helper = new StarburstHelper())
            {
                string query = "SELECT * FROM hive.default.users WHERE department = ? AND active = ?";

                OdbcParameter[] parameters = new OdbcParameter[]
                {
                    new OdbcParameter("@department", "Engineering"),
                    new OdbcParameter("@active", true)
                };

                DataTable results = helper.ExecuteQuery(query, parameters);

                Console.WriteLine($"Found {results.Rows.Count} active engineering users");
            }
        }

        /// <summary>
        /// Example 3: Execute scalar query (get single value)
        /// </summary>
        public void Example3_ScalarQuery()
        {
            using (var helper = new StarburstHelper())
            {
                // Get count of records
                string countQuery = "SELECT COUNT(*) FROM hive.default.orders WHERE order_date >= ?";

                OdbcParameter[] parameters = new OdbcParameter[]
                {
                    new OdbcParameter("@date", DateTime.Now.AddDays(-30))
                };

                int orderCount = helper.ExecuteScalar<int>(countQuery, parameters);
                Console.WriteLine($"Orders in last 30 days: {orderCount}");

                // Get max value
                string maxQuery = "SELECT MAX(total_amount) FROM hive.default.orders";
                decimal maxAmount = helper.ExecuteScalar<decimal>(maxQuery);
                Console.WriteLine($"Largest order: ${maxAmount}");
            }
        }

        /// <summary>
        /// Example 4: Execute INSERT/UPDATE/DELETE commands
        /// </summary>
        public void Example4_NonQuery()
        {
            using (var helper = new StarburstHelper())
            {
                // INSERT
                string insertQuery = "INSERT INTO hive.default.audit_log (action, user_id, timestamp) VALUES (?, ?, ?)";

                OdbcParameter[] insertParams = new OdbcParameter[]
                {
                    new OdbcParameter("@action", "LOGIN"),
                    new OdbcParameter("@user_id", 12345),
                    new OdbcParameter("@timestamp", DateTime.Now)
                };

                int rowsInserted = helper.ExecuteNonQuery(insertQuery, insertParams);
                Console.WriteLine($"Inserted {rowsInserted} row(s)");

                // UPDATE
                string updateQuery = "UPDATE hive.default.users SET last_login = ? WHERE user_id = ?";

                OdbcParameter[] updateParams = new OdbcParameter[]
                {
                    new OdbcParameter("@timestamp", DateTime.Now),
                    new OdbcParameter("@user_id", 12345)
                };

                int rowsUpdated = helper.ExecuteNonQuery(updateQuery, updateParams);
                Console.WriteLine($"Updated {rowsUpdated} row(s)");
            }
        }

        #endregion

        #region Large Dataset Examples

        /// <summary>
        /// Example 5: Stream large dataset using ExecuteReader (RECOMMENDED for big results)
        /// Memory-efficient - processes one row at a time
        /// </summary>
        public void Example5_StreamLargeDataset()
        {
            using (var helper = new StarburstHelper())
            {
                // Set timeout for large query
                helper.CommandTimeout = 300; // 5 minutes

                string query = "SELECT * FROM hive.default.large_table WHERE created_date >= ?";

                OdbcParameter[] parameters = new OdbcParameter[]
                {
                    new OdbcParameter("@date", DateTime.Now.AddYears(-1))
                };

                // ExecuteReader returns a streaming reader - very memory efficient
                using (OdbcDataReader reader = helper.ExecuteReader(query, parameters))
                {
                    long rowCount = 0;

                    while (reader.Read())
                    {
                        rowCount++;

                        // Process each row individually
                        string id = reader["id"].ToString();
                        string name = reader["name"].ToString();
                        DateTime created = (DateTime)reader["created_date"];

                        // Do something with the data
                        ProcessRow(id, name, created);

                        // Optional: Progress reporting
                        if (rowCount % 10000 == 0)
                        {
                            Console.WriteLine($"Processed {rowCount} rows...");
                        }
                    }

                    Console.WriteLine($"Total rows processed: {rowCount}");
                }
            }
        }

        /// <summary>
        /// Example 6: Process large dataset with callback (EASIEST for developers)
        /// Even simpler than ExecuteReader - library handles reader disposal
        /// </summary>
        public void Example6_ProcessLargeDatasetWithCallback()
        {
            using (var helper = new StarburstHelper())
            {
                helper.CommandTimeout = 300;

                string query = "SELECT user_id, email, total_purchases FROM hive.default.customer_analytics";

                // Simple callback approach - very easy to use
                long totalRows = helper.ExecuteAndProcess(query, row =>
                {
                    // Process each row
                    int userId = Convert.ToInt32(row["user_id"]);
                    string email = row["email"].ToString();
                    decimal totalPurchases = Convert.ToDecimal(row["total_purchases"]);

                    // Your business logic here
                    if (totalPurchases > 1000)
                    {
                        SendPromotionalEmail(userId, email);
                    }

                    // Return true to continue, false to stop early
                    return true;
                });

                Console.WriteLine($"Processed {totalRows} customers");
            }
        }

        /// <summary>
        /// Example 7: Export large dataset to CSV file
        /// Memory-efficient streaming approach
        /// </summary>
        public void Example7_ExportLargeDatasetToCSV()
        {
            using (var helper = new StarburstHelper())
            {
                helper.CommandTimeout = 600; // 10 minutes for very large export

                string query = "SELECT * FROM hive.default.transactions WHERE year = 2024";
                string csvPath = @"C:\exports\transactions_2024.csv";

                using (var writer = new System.IO.StreamWriter(csvPath))
                using (OdbcDataReader reader = helper.ExecuteReader(query))
                {
                    // Write header
                    List<string> headers = new List<string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        headers.Add(reader.GetName(i));
                    }
                    writer.WriteLine(string.Join(",", headers));

                    // Write data rows
                    long rowCount = 0;
                    while (reader.Read())
                    {
                        List<string> values = new List<string>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            values.Add(EscapeCSV(reader[i]?.ToString() ?? ""));
                        }
                        writer.WriteLine(string.Join(",", values));

                        rowCount++;
                        if (rowCount % 100000 == 0)
                        {
                            Console.WriteLine($"Exported {rowCount} rows...");
                        }
                    }

                    Console.WriteLine($"Export complete: {rowCount} rows written to {csvPath}");
                }
            }
        }

        /// <summary>
        /// Example 8: Batch process large dataset in chunks
        /// Useful when you need to process data in batches (e.g., bulk inserts)
        /// </summary>
        public void Example8_BatchProcessing()
        {
            using (var helper = new StarburstHelper())
            {
                helper.CommandTimeout = 300;

                string query = "SELECT * FROM hive.default.pending_orders";
                int batchSize = 1000;
                List<Order> batch = new List<Order>(batchSize);
                long totalProcessed = 0;

                using (OdbcDataReader reader = helper.ExecuteReader(query))
                {
                    while (reader.Read())
                    {
                        // Add to batch
                        batch.Add(new Order
                        {
                            OrderId = Convert.ToInt32(reader["order_id"]),
                            CustomerId = Convert.ToInt32(reader["customer_id"]),
                            Amount = Convert.ToDecimal(reader["amount"])
                        });

                        // Process batch when full
                        if (batch.Count >= batchSize)
                        {
                            ProcessOrderBatch(batch);
                            totalProcessed += batch.Count;
                            Console.WriteLine($"Processed batch: {totalProcessed} orders total");
                            batch.Clear();
                        }
                    }

                    // Process remaining items
                    if (batch.Count > 0)
                    {
                        ProcessOrderBatch(batch);
                        totalProcessed += batch.Count;
                    }
                }

                Console.WriteLine($"All done: {totalProcessed} orders processed");
            }
        }

        #endregion

        #region Connection Mode Examples

        /// <summary>
        /// Example 9: Explicitly use DSN mode
        /// </summary>
        public void Example9_ExplicitDSN()
        {
            // Force DSN mode for Production
            using (var helper = new StarburstHelper(useProduction: true, useDSN: true))
            {
                Console.WriteLine($"Environment: {helper.Environment}");
                Console.WriteLine($"Using DSN: {helper.UsingDSN}");
                Console.WriteLine($"Catalog: {helper.Catalog}, Schema: {helper.Schema}");

                DataTable results = helper.ExecuteQuery("SELECT COUNT(*) as total FROM hive.default.users");
                Console.WriteLine($"Total users: {results.Rows[0]["total"]}");
            }
        }

        /// <summary>
        /// Example 10: Use Manual connection mode (no DSN)
        /// </summary>
        public void Example10_ManualConnection()
        {
            // Force manual connection mode for Test
            using (var helper = new StarburstHelper(useProduction: false, useDSN: false))
            {
                Console.WriteLine($"Environment: {helper.Environment}");
                Console.WriteLine($"Using DSN: {helper.UsingDSN}");

                string errorMessage;
                if (helper.TestConnection(out errorMessage))
                {
                    Console.WriteLine(errorMessage);

                    // Run queries
                    var results = helper.ExecuteQuery("SELECT * FROM hive.default.test_data LIMIT 5");
                    Console.WriteLine($"Retrieved {results.Rows.Count} rows");
                }
                else
                {
                    Console.WriteLine($"Connection failed: {errorMessage}");
                }
            }
        }

        /// <summary>
        /// Example 11: Custom catalog and schema
        /// </summary>
        public void Example11_CustomCatalogSchema()
        {
            // Use custom catalog and schema
            using (var helper = new StarburstHelper(
                useProduction: false,
                useDSN: true,
                catalog: "iceberg",
                schema: "analytics"))
            {
                Console.WriteLine($"Catalog: {helper.Catalog}, Schema: {helper.Schema}");

                // Query will use iceberg.analytics as default
                DataTable results = helper.ExecuteQuery("SELECT * FROM customer_metrics LIMIT 10");

                foreach (DataRow row in results.Rows)
                {
                    Console.WriteLine($"Customer: {row["customer_id"]}");
                }
            }
        }

        #endregion

        #region Advanced Examples

        /// <summary>
        /// Example 12: Custom timeout for long-running queries
        /// </summary>
        public void Example12_CustomTimeout()
        {
            using (var helper = new StarburstHelper())
            {
                // Set timeout to 10 minutes for very large aggregation
                helper.CommandTimeout = 600;

                string query = @"
                    SELECT 
                        department,
                        COUNT(*) as employee_count,
                        AVG(salary) as avg_salary,
                        SUM(total_sales) as total_sales
                    FROM hive.default.employees_with_sales
                    GROUP BY department
                    ORDER BY total_sales DESC";

                DataTable results = helper.ExecuteQuery(query);

                foreach (DataRow row in results.Rows)
                {
                    Console.WriteLine($"{row["department"]}: {row["employee_count"]} employees, " +
                                    $"Avg Salary: ${row["avg_salary"]}, Total Sales: ${row["total_sales"]}");
                }
            }
        }

        /// <summary>
        /// Example 13: Comprehensive error handling
        /// </summary>
        public void Example13_ErrorHandling()
        {
            using (var helper = new StarburstHelper())
            {
                try
                {
                    string query = "SELECT * FROM hive.default.users WHERE user_id = ?";

                    OdbcParameter[] parameters = new OdbcParameter[]
                    {
                        new OdbcParameter("@user_id", 12345)
                    };

                    DataTable results = helper.ExecuteQuery(query, parameters);

                    if (results.Rows.Count == 0)
                    {
                        Console.WriteLine("No user found with that ID");
                    }
                    else
                    {
                        Console.WriteLine($"Found user: {results.Rows[0]["username"]}");
                    }
                }
                catch (StarburstException ex)
                {
                    Console.WriteLine($"Starburst Error: {ex.Message}");
                    if (!string.IsNullOrEmpty(ex.Query))
                    {
                        Console.WriteLine($"Failed Query: {ex.Query}");
                    }

                    LogError(ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    LogError(ex);
                }
            }
        }

        /// <summary>
        /// Example 14: Reusable helper instance for multiple queries
        /// Connection is reused efficiently
        /// </summary>
        public void Example14_ReuseConnection()
        {
            using (var helper = new StarburstHelper())
            {
                // Multiple queries using the same connection
                var users = helper.ExecuteQuery("SELECT * FROM hive.default.users LIMIT 5");
                Console.WriteLine($"Query 1: {users.Rows.Count} users");

                var orders = helper.ExecuteQuery("SELECT * FROM hive.default.orders LIMIT 10");
                Console.WriteLine($"Query 2: {orders.Rows.Count} orders");

                var count = helper.ExecuteScalar<int>("SELECT COUNT(*) FROM hive.default.products");
                Console.WriteLine($"Query 3: {count} products");

                // Connection is automatically closed when disposing
            }
        }

        /// <summary>
        /// Example 15: Early termination of large result set
        /// Stop processing when condition is met
        /// </summary>
        public void Example15_EarlyTermination()
        {
            using (var helper = new StarburstHelper())
            {
                string query = "SELECT * FROM hive.default.transactions ORDER BY amount DESC";

                long processedRows = helper.ExecuteAndProcess(query, row =>
                {
                    decimal amount = Convert.ToDecimal(row["amount"]);

                    // Process high-value transactions
                    if (amount > 10000)
                    {
                        int transactionId = Convert.ToInt32(row["transaction_id"]);
                        FlagForReview(transactionId, amount);
                        return true; // Continue processing
                    }
                    else
                    {
                        // Stop when we hit transactions below threshold
                        // (since ordered by amount DESC)
                        Console.WriteLine("Reached threshold, stopping early");
                        return false; // Stop processing
                    }
                });

                Console.WriteLine($"Processed {processedRows} high-value transactions");
            }
        }

        #endregion

        #region Helper Methods

        private void ProcessRow(string id, string name, DateTime created)
        {
            // Your row processing logic
        }

        private void SendPromotionalEmail(int userId, string email)
        {
            // Email sending logic
        }

        private string EscapeCSV(string value)
        {
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        private void ProcessOrderBatch(List<Order> orders)
        {
            // Batch processing logic (e.g., bulk insert to another DB)
        }

        private void FlagForReview(int transactionId, decimal amount)
        {
            // Flag transaction for manual review
        }

        private void LogError(Exception ex)
        {
            Console.Error.WriteLine($"[ERROR] {DateTime.Now}: {ex}");
        }

        #endregion

        #region Helper Classes

        private class Order
        {
            public int OrderId { get; set; }
            public int CustomerId { get; set; }
            public decimal Amount { get; set; }
        }

        #endregion
    }
}
