# StarburstHelper - Quick Start Guide

## 5-Minute Setup

### Step 1: Install the Package
```powershell
Install-Package YourCompany.StarburstHelper
```

### Step 2: Set Environment Variables
Run this in PowerShell:
```powershell
[Environment]::SetEnvironmentVariable("STARBURST_USERNAME", "your-ldap-username", "User")
[Environment]::SetEnvironmentVariable("STARBURST_PASSWORD", "your-ldap-password", "User")
```

**Important:** Restart Visual Studio after setting environment variables!

### Step 3: Configure ODBC DSN (Recommended)

**Windows ODBC Data Source Administrator:**
1. Press `Win + R`, type `odbcad32`, press Enter
2. Go to "System DSN" tab
3. Click "Add" button
4. Select "Starburst ODBC Driver"
5. Create two DSNs:
   - Name: `Starburst_avi_test` → Point to test server
   - Name: `Starburst_avi_prod` → Point to production server

**OR Skip DSN and Use Manual Mode** (see Step 4 alternative)

### Step 4A: Configure Your Project (DSN Mode - Recommended)
Add to your `app.config` or `web.config`:
```xml
<configuration>
  <appSettings>
    <add key="StarburstEnvironment" value="Test" />
    <add key="StarburstUseDSN" value="true" />
  </appSettings>
</configuration>
```

### Step 4B: Configure Your Project (Manual Mode - No DSN Required)
```xml
<configuration>
  <appSettings>
    <add key="StarburstEnvironment" value="Test" />
    <add key="StarburstUseDSN" value="false" />
    <!-- Optional SSL settings -->
    <add key="StarburstSSLTrustStore" value="C:\certs\trino.truststore.jks" />
    <add key="StarburstSSLTrustStorePassword" value="MySecretPwd" />
  </appSettings>
</configuration>
```

### Step 5: Start Coding!

**Small Datasets:**
```csharp
using YourCompany.Data.Starburst;
using System.Data;

using (var helper = new StarburstHelper())
{
    DataTable results = helper.ExecuteQuery("SELECT * FROM hive.default.users LIMIT 10");
    
    foreach (DataRow row in results.Rows)
    {
        Console.WriteLine(row["username"]);
    }
}
```

**Large Datasets (RECOMMENDED):**
```csharp
using (var helper = new StarburstHelper())
{
    // Simple callback approach - processes millions of rows efficiently
    long totalRows = helper.ExecuteAndProcess(
        "SELECT * FROM hive.default.large_table", 
        row => {
            string id = row["id"].ToString();
            string name = row["name"].ToString();
            
            // Process each row
            ProcessRow(id, name);
            
            return true; // Continue (return false to stop early)
        });
    
    Console.WriteLine($"Processed {totalRows} rows");
}
```

## Common Tasks

### Count Records
```csharp
using (var helper = new StarburstHelper())
{
    int count = helper.ExecuteScalar<int>("SELECT COUNT(*) FROM hive.default.users");
    Console.WriteLine($"Total users: {count}");
}
```

### Filter with Parameters (Prevent SQL Injection)
```csharp
using (var helper = new StarburstHelper())
{
    string query = "SELECT * FROM hive.default.users WHERE department = ? AND active = ?";
    
    var results = helper.ExecuteQuery(query, 
        new OdbcParameter("@dept", "Engineering"),
        new OdbcParameter("@active", true));
}
```

### Insert Data
```csharp
using (var helper = new StarburstHelper())
{
    string insert = "INSERT INTO hive.default.logs (message, timestamp) VALUES (?, ?)";
    
    int rows = helper.ExecuteNonQuery(insert,
        new OdbcParameter("@msg", "User logged in"),
        new OdbcParameter("@time", DateTime.Now));
}
```

### Stream Large Dataset to CSV
```csharp
using (var helper = new StarburstHelper())
{
    helper.CommandTimeout = 600; // 10 minutes
    
    using (var writer = new System.IO.StreamWriter(@"C:\exports\data.csv"))
    using (var reader = helper.ExecuteReader("SELECT * FROM hive.default.transactions"))
    {
        while (reader.Read())
        {
            writer.WriteLine($"{reader["id"]},{reader["amount"]},{reader["date"]}");
        }
    }
}
```

## Environment Switching

### Using Config File (Recommended)
```xml
<!-- In app.config, change this value -->
<add key="StarburstEnvironment" value="Production" />  <!-- or "Test" -->
```

### Using Code (Override Config)
```csharp
// Force Test environment with DSN
using (var helper = new StarburstHelper(useProduction: false, useDSN: true))
{
    // Uses Test DSN
}

// Force Production with manual connection
using (var helper = new StarburstHelper(useProduction: true, useDSN: false))
{
    // Uses manual connection to Production
}
```

## Custom Catalog and Schema

```csharp
// Use iceberg catalog instead of hive
using (var helper = new StarburstHelper(
    useProduction: false, 
    useDSN: true, 
    catalog: "iceberg", 
    schema: "analytics"))
{
    // Queries use iceberg.analytics by default
    var results = helper.ExecuteQuery("SELECT * FROM customer_metrics");
}
```

## Performance Tips

### For Small Datasets (< 100,000 rows)
```csharp
// Use ExecuteQuery - simple and convenient
DataTable results = helper.ExecuteQuery("SELECT * FROM table LIMIT 1000");
```

### For Large Datasets (> 100,000 rows)
```csharp
// Option 1: ExecuteAndProcess (EASIEST for developers)
helper.ExecuteAndProcess("SELECT * FROM huge_table", row => {
    ProcessRow(row);
    return true;
});

// Option 2: ExecuteReader (More control)
using (var reader = helper.ExecuteReader("SELECT * FROM huge_table"))
{
    while (reader.Read())
    {
        ProcessRow(reader);
    }
}
```

### For Very Long Queries
```csharp
using (var helper = new StarburstHelper())
{
    helper.CommandTimeout = 600; // 10 minutes
    var results = helper.ExecuteQuery("SELECT * FROM complex_aggregation");
}
```

## Error Handling

```csharp
using (var helper = new StarburstHelper())
{
    try
    {
        var results = helper.ExecuteQuery("SELECT * FROM hive.default.users");
        // Process results
    }
    catch (StarburstException ex)
    {
        Console.WriteLine($"Database Error: {ex.Message}");
        Console.WriteLine($"Failed Query: {ex.Query}");
        // Log exception
    }
}
```

## Troubleshooting

| Problem | Solution |
|---------|----------|
| "Environment variable not set" | Set STARBURST_USERNAME and STARBURST_PASSWORD, restart Visual Studio |
| "DSN not found" | Create DSN in ODBC Administrator or use manual mode (UseDSN=false) |
| "Connection timeout" | Check network, firewall, verify server is accessible |
| "Out of memory" | Use ExecuteReader() or ExecuteAndProcess() instead of ExecuteQuery() |
| SSL errors | Verify trust store path in config or in your DSN settings |

## DSN vs Manual Mode

### When to Use DSN (Recommended)
- **Pros:** Simple, centralized configuration, admins control connection settings
- **Cons:** Requires DSN setup on each machine
- **Use when:** You have IT support to configure DSNs on all machines

### When to Use Manual Mode
- **Pros:** Portable, no DSN setup required, connection string in code
- **Cons:** More configuration in app.config
- **Use when:** You want full control or can't create DSNs

## Next Steps

- Read the full [README.md](README.md) for complete documentation
- Check [UsageExamples.cs](UsageExamples.cs) for 15+ code examples
- Review API reference for all available methods

## Support

Contact your development team lead or create a support ticket for assistance.

## Quick Reference Card

```csharp
// Initialize (auto-detect from config)
using (var helper = new StarburstHelper())
{
    // Small datasets
    DataTable dt = helper.ExecuteQuery("SELECT * FROM table");
    
    // Large datasets (callback)
    helper.ExecuteAndProcess("SELECT * FROM huge", row => {
        Process(row);
        return true;
    });
    
    // Large datasets (reader)
    using (var reader = helper.ExecuteReader("SELECT * FROM huge"))
    {
        while (reader.Read()) { /* process */ }
    }
    
    // Scalar
    int count = helper.ExecuteScalar<int>("SELECT COUNT(*) FROM table");
    
    // Insert/Update/Delete
    int rows = helper.ExecuteNonQuery("INSERT INTO table VALUES (?, ?)", 
        new OdbcParameter("@p1", value1),
        new OdbcParameter("@p2", value2));
}
```
