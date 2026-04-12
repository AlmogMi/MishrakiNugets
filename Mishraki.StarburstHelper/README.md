# StarburstHelper - C# Library for Starburst Data Warehouse

A production-ready, enterprise-grade helper library for connecting to and querying Starburst data warehouse from .NET Framework 4.6.1 applications. Optimized for large datasets with streaming support.

## Features

- ✅ **Dual Connection Modes** - DSN-based (simple) or Manual (portable)
- ✅ **Large Dataset Support** - Streaming with `ExecuteReader()` and `ExecuteAndProcess()`
- ✅ **Automatic Environment Detection** - Switches between Test and Production
- ✅ **Configurable Catalog/Schema** - Defaults to `hive/default`, fully customizable
- ✅ **SSL/TLS Support** - Supports both `.jks` and `.pem` certificate formats
- ✅ **Secure Credential Management** - Environment variables only (never hardcoded)
- ✅ **Multiple Query Types** - SELECT, INSERT/UPDATE/DELETE, scalar queries
- ✅ **Parameterized Queries** - Built-in SQL injection protection
- ✅ **Memory Efficient** - Process millions of rows without memory issues
- ✅ **Connection Pooling** - Automatic connection reuse
- ✅ **Error Handling** - Custom exceptions with query context
- ✅ **IntelliSense Support** - Full XML documentation

## Prerequisites

1. **Starburst ODBC Driver** installed on the machine

2. **.NET Framework 4.6.1** or higher

3. **Environment Variables** set on the machine:
   - `STARBURST_USERNAME` - Your LDAP username
   - `STARBURST_PASSWORD` - Your LDAP password

4. **ODBC DSN Configuration** (if using DSN mode):
   - Test: `Starburst_avi_test`
   - Production: `Starburst_avi_prod`

## Installation

### Install from Your Private NuGet Repository

```powershell
Install-Package YourCompany.StarburstHelper
```

## Configuration

### 1. Set Environment Variables

**Windows (PowerShell - User level):**
```powershell
[Environment]::SetEnvironmentVariable("STARBURST_USERNAME", "your-username", "User")
[Environment]::SetEnvironmentVariable("STARBURST_PASSWORD", "your-password", "User")
```

**Important:** Restart your IDE after setting environment variables!

### 2. Configure app.config or web.config

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings>
    <!-- Environment: "Test" (default) or "Production"/"Prod" -->
    <add key="StarburstEnvironment" value="Test" />
    
    <!-- Connection Mode: "true" for DSN (default), "false" for Manual -->
    <add key="StarburstUseDSN" value="true" />
    
    <!-- Optional: Custom catalog (default: "hive") -->
    <add key="StarburstCatalog" value="hive" />
    
    <!-- Optional: Custom schema (default: "default") -->
    <add key="StarburstSchema" value="default" />
    
    <!-- Optional: SSL Trust Store (for manual mode) -->
    <!-- Supports both .jks and .pem formats -->
    <add key="StarburstSSLTrustStore" value="C:\certs\trino.truststore.jks" />
    <add key="StarburstSSLTrustStorePassword" value="MySecretPwd" />
  </appSettings>
</configuration>
```

## Connection Modes

### DSN Mode (Recommended - Simplest)

Uses pre-configured ODBC Data Source Names:
- **Test:** `DSN=Starburst_avi_test`
- **Production:** `DSN=Starburst_avi_prod`

System administrators configure the DSN with server, port, SSL settings, etc.

```csharp
// Uses DSN mode by default
using (var helper = new StarburstHelper())
{
    // Automatically uses Test or Production DSN based on config
    var results = helper.ExecuteQuery("SELECT * FROM hive.default.users");
}
```

### Manual Mode (Portable)

Builds the full connection string without requiring DSN configuration:

```csharp
// Force manual mode
using (var helper = new StarburstHelper(useProduction: false, useDSN: false))
{
    var results = helper.ExecuteQuery("SELECT * FROM hive.default.users");
}
```

## Environment Configuration

### Test Environment
- **DSN:** `Starburst_avi_test`
- **Manual Server:** `itci-starburst-01`
- **Port:** `8443`
- **App User:** `appavi_bi`

### Production Environment
- **DSN:** `Starburst_avi_prod`
- **Manual Server:** `starburst-starburst.apps.itc-ocp-mdp.maman.iai`
- **Port:** `443`
- **App User:** `appavi_bi`

### SSL/TLS Security
- **SSL:** Enabled
- **Authentication:** LDAP Authentication
- **Certificate Formats:** Both `.jks` (Java KeyStore) and `.pem` supported
- **SSL Mode:** `verify-ca` (recommended for production)

## Usage Examples

### Basic Query

```csharp
using YourCompany.Data.Starburst;

using (var helper = new StarburstHelper())
{
    string query = "SELECT * FROM hive.default.users LIMIT 10";
    DataTable results = helper.ExecuteQuery(query);
    
    foreach (DataRow row in results.Rows)
    {
        Console.WriteLine($"User: {row["username"]}");
    }
}
```

### Parameterized Query (Recommended)

```csharp
using (var helper = new StarburstHelper())
{
    string query = "SELECT * FROM hive.default.users WHERE department = ? AND active = ?";
    
    OdbcParameter[] parameters = new OdbcParameter[]
    {
        new OdbcParameter("@department", "Engineering"),
        new OdbcParameter("@active", true)
    };
    
    DataTable results = helper.ExecuteQuery(query, parameters);
}
```

### Large Dataset - Streaming (RECOMMENDED)

For queries returning millions of rows, use `ExecuteReader()` for memory efficiency:

```csharp
using (var helper = new StarburstHelper())
{
    helper.CommandTimeout = 300; // 5 minutes for large query
    
    string query = "SELECT * FROM hive.default.large_table WHERE year = 2024";
    
    // Stream results one row at a time - very memory efficient
    using (OdbcDataReader reader = helper.ExecuteReader(query))
    {
        while (reader.Read())
        {
            string id = reader["id"].ToString();
            string name = reader["name"].ToString();
            
            // Process each row
            ProcessRow(id, name);
        }
    }
}
```

### Large Dataset - Callback Method (EASIEST)

The simplest way for developers to handle large datasets:

```csharp
using (var helper = new StarburstHelper())
{
    string query = "SELECT user_id, email, total_purchases FROM hive.default.customers";
    
    // Process with a simple callback - library handles everything
    long totalRows = helper.ExecuteAndProcess(query, row =>
    {
        int userId = Convert.ToInt32(row["user_id"]);
        string email = row["email"].ToString();
        decimal purchases = Convert.ToDecimal(row["total_purchases"]);
        
        // Your logic here
        if (purchases > 1000)
        {
            SendEmail(userId, email);
        }
        
        return true; // Continue processing (return false to stop early)
    });
    
    Console.WriteLine($"Processed {totalRows} customers");
}
```

### Export Large Dataset to CSV

```csharp
using (var helper = new StarburstHelper())
{
    helper.CommandTimeout = 600; // 10 minutes
    
    string query = "SELECT * FROM hive.default.transactions WHERE year = 2024";
    
    using (var writer = new System.IO.StreamWriter(@"C:\exports\data.csv"))
    using (OdbcDataReader reader = helper.ExecuteReader(query))
    {
        // Write headers
        for (int i = 0; i < reader.FieldCount; i++)
        {
            writer.Write(reader.GetName(i));
            if (i < reader.FieldCount - 1) writer.Write(",");
        }
        writer.WriteLine();
        
        // Write data rows
        long rowCount = 0;
        while (reader.Read())
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                writer.Write(reader[i]?.ToString() ?? "");
                if (i < reader.FieldCount - 1) writer.Write(",");
            }
            writer.WriteLine();
            
            if (++rowCount % 100000 == 0)
            {
                Console.WriteLine($"Exported {rowCount} rows...");
            }
        }
    }
}
```

### Scalar Query

```csharp
using (var helper = new StarburstHelper())
{
    // Get count
    int count = helper.ExecuteScalar<int>("SELECT COUNT(*) FROM hive.default.orders");
    
    // Get max value
    decimal maxAmount = helper.ExecuteScalar<decimal>(
        "SELECT MAX(amount) FROM hive.default.orders WHERE date >= ?",
        new OdbcParameter("@date", DateTime.Now.AddDays(-30))
    );
}
```

### Insert/Update/Delete

```csharp
using (var helper = new StarburstHelper())
{
    string insert = "INSERT INTO hive.default.audit_log (action, user_id, timestamp) VALUES (?, ?, ?)";
    
    int rowsAffected = helper.ExecuteNonQuery(insert,
        new OdbcParameter("@action", "LOGIN"),
        new OdbcParameter("@user_id", 12345),
        new OdbcParameter("@timestamp", DateTime.Now)
    );
}
```

### Custom Catalog and Schema

```csharp
// Use custom catalog and schema
using (var helper = new StarburstHelper(
    useProduction: false, 
    useDSN: true, 
    catalog: "iceberg", 
    schema: "analytics"))
{
    // Query uses iceberg.analytics by default
    DataTable results = helper.ExecuteQuery("SELECT * FROM customer_metrics LIMIT 10");
}
```

## API Reference

### Constructors

- **`StarburstHelper()`** - Auto-detect environment and connection mode from config
- **`StarburstHelper(bool useProduction, bool useDSN)`** - Specify environment and mode
- **`StarburstHelper(bool useProduction, bool useDSN, string catalog, string schema)`** - Full control

### Properties

- **`bool IsProduction`** - Returns true if connected to Production
- **`string Environment`** - Returns "Test" or "Production"
- **`bool UsingDSN`** - Returns true if using DSN mode
- **`string Catalog`** - Current catalog (e.g., "hive")
- **`string Schema`** - Current schema (e.g., "default")
- **`int CommandTimeout`** - Query timeout in seconds (default: 30)
- **`int DefaultFetchSize`** - Fetch size for data readers (default: 10000)

### Methods - Small Datasets (DataTable)

- **`DataTable ExecuteQuery(string query)`**
- **`DataTable ExecuteQuery(string query, params OdbcParameter[] parameters)`**
- **`DataSet ExecuteQueryDataSet(string query)`**
- **`DataSet ExecuteQueryDataSet(string query, params OdbcParameter[] parameters)`**

### Methods - Large Datasets (Streaming)

- **`OdbcDataReader ExecuteReader(string query)`** - Memory-efficient streaming
- **`OdbcDataReader ExecuteReader(string query, params OdbcParameter[] parameters)`**
- **`long ExecuteAndProcess(string query, Func<IDataRecord, bool> rowProcessor)`** - Easiest way
- **`long ExecuteAndProcess(string query, Func<IDataRecord, bool> rowProcessor, params OdbcParameter[] parameters)`**

### Methods - Commands

- **`int ExecuteNonQuery(string command)`** - INSERT/UPDATE/DELETE
- **`int ExecuteNonQuery(string command, params OdbcParameter[] parameters)`**

### Methods - Scalar

- **`object ExecuteScalar(string query)`**
- **`object ExecuteScalar(string query, params OdbcParameter[] parameters)`**
- **`T ExecuteScalar<T>(string query, params OdbcParameter[] parameters)`** - Type-safe

### Methods - Connection

- **`bool TestConnection()`**
- **`bool TestConnection(out string errorMessage)`**
- **`void CloseConnection()`**

## Best Practices

### 1. Choose the Right Method for Dataset Size

```csharp
// Small results (< 10,000 rows): Use ExecuteQuery
DataTable small = helper.ExecuteQuery("SELECT * FROM users LIMIT 100");

// Medium results (10,000 - 100,000 rows): Use ExecuteQuery or ExecuteReader
DataTable medium = helper.ExecuteQuery("SELECT * FROM orders WHERE date >= ?", param);

// Large results (> 100,000 rows): Always use ExecuteReader or ExecuteAndProcess
using (var reader = helper.ExecuteReader("SELECT * FROM large_table"))
{
    while (reader.Read()) { /* process */ }
}

// Easiest for large results: ExecuteAndProcess
helper.ExecuteAndProcess("SELECT * FROM huge_table", row => {
    ProcessRow(row);
    return true;
});
```

### 2. Always Use `using` Statement

```csharp
using (var helper = new StarburstHelper())
{
    // Your code
} // Automatically closes connection and releases resources
```

### 3. Use Parameterized Queries

```csharp
// ❌ DON'T: SQL Injection vulnerable
string query = $"SELECT * FROM users WHERE id = {userId}";

// ✅ DO: Safe from SQL injection
string query = "SELECT * FROM users WHERE id = ?";
helper.ExecuteQuery(query, new OdbcParameter("@id", userId));
```

### 4. Set Appropriate Timeouts for Large Queries

```csharp
helper.CommandTimeout = 600; // 10 minutes for very large aggregations
```

### 5. Dispose DataReaders When Using ExecuteReader

```csharp
using (var reader = helper.ExecuteReader(query))
{
    while (reader.Read())
    {
        // Process
    }
} // Reader disposed here
```

## Performance Tips

### For Large Datasets (> 1 million rows)

1. **Use `ExecuteReader()` or `ExecuteAndProcess()`** - Don't load everything into memory
2. **Increase `CommandTimeout`** - Large queries need more time
3. **Process in batches** - If inserting/updating, batch your operations
4. **Use LIMIT for testing** - Test queries with LIMIT first
5. **Consider pagination** - Use LIMIT/OFFSET for UI pagination

### Example: Process 10 Million Rows Efficiently

```csharp
using (var helper = new StarburstHelper())
{
    helper.CommandTimeout = 1800; // 30 minutes
    
    long processed = helper.ExecuteAndProcess(
        "SELECT * FROM hive.default.huge_table", 
        row => {
            ProcessRow(row);
            return true;
        }
    );
    
    Console.WriteLine($"Processed {processed} rows");
}
```

## Troubleshooting

### Connection Issues

| Problem | Solution |
|---------|----------|
| "Environment variable not set" | Set STARBURST_USERNAME and STARBURST_PASSWORD, restart IDE |
| "DSN not found" | Create DSN using ODBC Data Source Administrator |
| "Connection timeout" | Check network, firewall, and verify server is accessible |
| "SSL errors" | Verify trust store path and password in config |

### Performance Issues

| Problem | Solution |
|---------|----------|
| "Out of memory" | Use ExecuteReader() instead of ExecuteQuery() |
| "Query timeout" | Increase CommandTimeout property |
| "Slow query" | Add LIMIT for testing, optimize query, check indexes |

### SSL Certificate Issues

```xml
<!-- For .jks files (Java KeyStore) -->
<add key="StarburstSSLTrustStore" value="C:\certs\trino.truststore.jks" />
<add key="StarburstSSLTrustStorePassword" value="password" />

<!-- For .pem files -->
<add key="StarburstSSLTrustStore" value="C:\certs\cacerts.pem" />
<!-- No password needed for .pem -->
```

## Security Considerations

1. **Never hardcode credentials** - Always use environment variables
2. **Use parameterized queries** - Prevent SQL injection
3. **Encrypt config sections** - Encrypt sensitive app.config sections
4. **Audit access** - Log all database operations
5. **Limit permissions** - Use accounts with minimum required privileges
6. **SSL enabled** - Always use encrypted connections
7. **Rotate credentials** - Regularly update passwords

## When to Use Which Feature

| Use Case | Method | Why |
|----------|--------|-----|
| Small result set (< 10K rows) | `ExecuteQuery()` | Simple, returns DataTable |
| Count/Sum/Max queries | `ExecuteScalar<T>()` | Returns single value |
| Insert/Update/Delete | `ExecuteNonQuery()` | Returns affected rows |
| Large result set (> 100K rows) | `ExecuteReader()` | Memory efficient |
| Large set with easy API | `ExecuteAndProcess()` | Easiest for developers |
| Export to file | `ExecuteReader()` | Stream to file |
| Batch processing | `ExecuteReader()` + batching | Process in chunks |

## Version History

### Version 1.0.0 (Current Release)
- DSN and Manual connection modes
- Large dataset support with streaming
- ExecuteReader() for memory-efficient processing
- ExecuteAndProcess() callback method for ease of use
- Configurable catalog and schema (defaults: hive/default)
- Support for both .jks and .pem SSL certificates
- Environment variable-based credentials
- Full parameterized query support
- Comprehensive error handling
- Complete XML documentation

## Support

For issues, questions, or feature requests, contact your development team lead.

## License

Internal use only - Property of YourCompany
