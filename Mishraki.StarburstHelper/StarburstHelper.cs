//using System;
//using System.Data;
//using System.Data.Odbc;
//using System.Configuration;
//using System.Text;

//namespace Mishraki.StarburstHelper
//{
//    /// <summary>
//    /// Helper class for connecting to and executing queries against Starburst data warehouse.
//    /// Supports Test and Production environments with automatic environment detection.
//    /// Supports both DSN-based and manual connection strings.
//    /// Optimized for large datasets with streaming support.
//    /// </summary>
//    public class StarburstHelper : IDisposable
//    {
//        #region Constants

//        private const string DEFAULT_APP_USERNAME = "appavi_bi";

//        // DSN names for each environment
//        private const string TEST_DSN = "Starburst_avi_test";
//        private const string PROD_DSN = "Starburst_avi_prod";

//        // Manual connection settings (fallback if DSN not available)
//        private const string TEST_SERVER = "itci-starburst-01";
//        private const string PROD_SERVER = "starburst-starburst.apps.itc-ocp-mdp.maman.iai";
//        private const int TEST_PORT = 8443;
//        private const int PROD_PORT = 443;

//        // Default catalog and schema
//        private const string DEFAULT_CATALOG = "hive";
//        private const string DEFAULT_SCHEMA = "default";

//        // Environment variable names for credentials
//        private const string ENV_USERNAME = "STARBURST_USERNAME";
//        private const string ENV_PASSWORD = "STARBURST_PASSWORD";

//        // Config keys
//        private const string CONFIG_ENVIRONMENT_KEY = "StarburstEnvironment";
//        private const string CONFIG_USE_DSN_KEY = "StarburstUseDSN";
//        private const string CONFIG_CATALOG_KEY = "StarburstCatalog";
//        private const string CONFIG_SCHEMA_KEY = "StarburstSchema";
//        private const string CONFIG_SSL_TRUSTSTORE_KEY = "StarburstSSLTrustStore";
//        private const string CONFIG_SSL_TRUSTSTORE_PASSWORD_KEY = "StarburstSSLTrustStorePassword";

//        #endregion

//        #region Fields

//        private readonly string _connectionString;
//        private readonly bool _isProduction;
//        private readonly bool _useDSN;
//        private readonly string _catalog;
//        private readonly string _schema;
//        private OdbcConnection _connection;
//        private bool _disposed = false;

//        #endregion

//        #region Properties

//        /// <summary>
//        /// Gets whether the helper is connected to the Production environment.
//        /// </summary>
//        public bool IsProduction => _isProduction;

//        /// <summary>
//        /// Gets the current environment name (Test or Production).
//        /// </summary>
//        public string Environment => _isProduction ? "Production" : "Test";

//        /// <summary>
//        /// Gets whether DSN mode is being used.
//        /// </summary>
//        public bool UsingDSN => _useDSN;

//        /// <summary>
//        /// Gets the catalog being used (e.g., "hive").
//        /// </summary>
//        public string Catalog => _catalog;

//        /// <summary>
//        /// Gets the schema being used (e.g., "default").
//        /// </summary>
//        public string Schema => _schema;

//        /// <summary>
//        /// Gets or sets the default command timeout in seconds (default: 30).
//        /// For large queries, increase this value.
//        /// </summary>
//        public int CommandTimeout { get; set; } = 30;

//        /// <summary>
//        /// Gets or sets the default fetch size for data readers (default: 10000).
//        /// Larger values improve performance for big result sets but use more memory.
//        /// </summary>
//        public int DefaultFetchSize { get; set; } = 10000;

//        #endregion

//        #region Constructors

//        /// <summary>
//        /// Initializes a new instance of StarburstHelper with automatic environment detection.
//        /// Environment is determined by the "StarburstEnvironment" appSettings key.
//        /// Connection mode (DSN vs Manual) is determined by "StarburstUseDSN" key.
//        /// Credentials are read from environment variables: STARBURST_USERNAME and STARBURST_PASSWORD.
//        /// </summary>
//        public StarburstHelper()
//        {
//            _isProduction = DetectEnvironment();
//            _useDSN = DetectUseDSN();
//            _catalog = GetConfigValue(CONFIG_CATALOG_KEY, DEFAULT_CATALOG);
//            _schema = GetConfigValue(CONFIG_SCHEMA_KEY, DEFAULT_SCHEMA);
//            _connectionString = BuildConnectionString();
//        }

//        /// <summary>
//        /// Initializes a new instance of StarburstHelper with explicit environment specification.
//        /// </summary>
//        /// <param name="useProduction">True for Production environment, False for Test.</param>
//        /// <param name="useDSN">True to use DSN connection, False for manual connection string.</param>
//        public StarburstHelper(bool useProduction, bool useDSN = true)
//        {
//            _isProduction = useProduction;
//            _useDSN = useDSN;
//            _catalog = GetConfigValue(CONFIG_CATALOG_KEY, DEFAULT_CATALOG);
//            _schema = GetConfigValue(CONFIG_SCHEMA_KEY, DEFAULT_SCHEMA);
//            _connectionString = BuildConnectionString();
//        }

//        /// <summary>
//        /// Initializes a new instance of StarburstHelper with full configuration control.
//        /// </summary>
//        /// <param name="useProduction">True for Production environment, False for Test.</param>
//        /// <param name="useDSN">True to use DSN connection, False for manual connection string.</param>
//        /// <param name="catalog">Catalog name (default: "hive").</param>
//        /// <param name="schema">Schema name (default: "default").</param>
//        public StarburstHelper(bool useProduction, bool useDSN, string catalog, string schema)
//        {
//            _isProduction = useProduction;
//            _useDSN = useDSN;
//            _catalog = string.IsNullOrWhiteSpace(catalog) ? DEFAULT_CATALOG : catalog;
//            _schema = string.IsNullOrWhiteSpace(schema) ? DEFAULT_SCHEMA : schema;
//            _connectionString = BuildConnectionString();
//        }

//        #endregion

//        #region Public Methods - Query Execution (DataTable/DataSet)

//        /// <summary>
//        /// Executes a SELECT query and returns the results as a DataTable.
//        /// Note: For very large result sets, consider using ExecuteReader() for better memory efficiency.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query to execute.</param>
//        /// <returns>DataTable containing the query results.</returns>
//        /// <exception cref="ArgumentNullException">Thrown when query is null or empty.</exception>
//        /// <exception cref="StarburstException">Thrown when query execution fails.</exception>
//        public DataTable ExecuteQuery(string query)
//        {
//            return ExecuteQuery(query, null);
//        }

//        /// <summary>
//        /// Executes a parameterized SELECT query and returns the results as a DataTable.
//        /// Note: For very large result sets, consider using ExecuteReader() for better memory efficiency.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
//        /// <param name="parameters">Array of parameters to bind to the query.</param>
//        /// <returns>DataTable containing the query results.</returns>
//        /// <exception cref="ArgumentNullException">Thrown when query is null or empty.</exception>
//        /// <exception cref="StarburstException">Thrown when query execution fails.</exception>
//        public DataTable ExecuteQuery(string query, params OdbcParameter[] parameters)
//        {
//            ValidateQuery(query);

//            DataTable dataTable = new DataTable();

//            try
//            {
//                EnsureConnection();

//                using (OdbcCommand command = CreateCommand(query, parameters))
//                using (OdbcDataAdapter adapter = new OdbcDataAdapter(command))
//                {
//                    adapter.Fill(dataTable);
//                }

//                return dataTable;
//            }
//            catch (OdbcException ex)
//            {
//                throw new StarburstException($"Failed to execute query in {Environment} environment.", query, ex);
//            }
//            catch (Exception ex)
//            {
//                throw new StarburstException($"Unexpected error executing query in {Environment} environment.", query, ex);
//            }
//        }

//        /// <summary>
//        /// Executes a SELECT query and returns the results as a DataSet.
//        /// Useful for queries that return multiple result sets.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query to execute.</param>
//        /// <returns>DataSet containing the query results.</returns>
//        public DataSet ExecuteQueryDataSet(string query)
//        {
//            return ExecuteQueryDataSet(query, null);
//        }

//        /// <summary>
//        /// Executes a parameterized SELECT query and returns the results as a DataSet.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
//        /// <param name="parameters">Array of parameters to bind to the query.</param>
//        /// <returns>DataSet containing the query results.</returns>
//        public DataSet ExecuteQueryDataSet(string query, params OdbcParameter[] parameters)
//        {
//            ValidateQuery(query);

//            DataSet dataSet = new DataSet();

//            try
//            {
//                EnsureConnection();

//                using (OdbcCommand command = CreateCommand(query, parameters))
//                using (OdbcDataAdapter adapter = new OdbcDataAdapter(command))
//                {
//                    adapter.Fill(dataSet);
//                }

//                return dataSet;
//            }
//            catch (OdbcException ex)
//            {
//                throw new StarburstException($"Failed to execute query in {Environment} environment.", query, ex);
//            }
//            catch (Exception ex)
//            {
//                throw new StarburstException($"Unexpected error executing query in {Environment} environment.", query, ex);
//            }
//        }

//        #endregion

//        #region Public Methods - Streaming (Large Datasets)

//        /// <summary>
//        /// Executes a query and returns an OdbcDataReader for streaming large result sets.
//        /// IMPORTANT: The caller is responsible for disposing the returned OdbcDataReader.
//        /// This is the most memory-efficient way to process large datasets.
//        /// 
//        /// Usage:
//        /// using (var reader = helper.ExecuteReader(query))
//        /// {
//        ///     while (reader.Read())
//        ///     {
//        ///         // Process each row
//        ///         var value = reader["column_name"];
//        ///     }
//        /// }
//        /// </summary>
//        /// <param name="query">The SQL SELECT query to execute.</param>
//        /// <returns>OdbcDataReader for streaming results. Must be disposed by caller.</returns>
//        /// <exception cref="ArgumentNullException">Thrown when query is null or empty.</exception>
//        /// <exception cref="StarburstException">Thrown when query execution fails.</exception>
//        public OdbcDataReader ExecuteReader(string query)
//        {
//            return ExecuteReader(query, null);
//        }

//        /// <summary>
//        /// Executes a parameterized query and returns an OdbcDataReader for streaming large result sets.
//        /// IMPORTANT: The caller is responsible for disposing the returned OdbcDataReader.
//        /// This is the most memory-efficient way to process large datasets.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
//        /// <param name="parameters">Array of parameters to bind to the query.</param>
//        /// <returns>OdbcDataReader for streaming results. Must be disposed by caller.</returns>
//        /// <exception cref="ArgumentNullException">Thrown when query is null or empty.</exception>
//        /// <exception cref="StarburstException">Thrown when query execution fails.</exception>
//        public OdbcDataReader ExecuteReader(string query, params OdbcParameter[] parameters)
//        {
//            ValidateQuery(query);

//            try
//            {
//                EnsureConnection();

//                OdbcCommand command = CreateCommand(query, parameters);
//                // CommandBehavior.SequentialAccess for better memory efficiency with large columns
//                return command.ExecuteReader(CommandBehavior.SequentialAccess);
//            }
//            catch (OdbcException ex)
//            {
//                throw new StarburstException($"Failed to execute reader query in {Environment} environment.", query, ex);
//            }
//            catch (Exception ex)
//            {
//                throw new StarburstException($"Unexpected error executing reader query in {Environment} environment.", query, ex);
//            }
//        }

//        /// <summary>
//        /// Executes a query and processes each row with a callback function.
//        /// This is memory-efficient and easy to use for large datasets.
//        /// The callback receives each row as an IDataRecord.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query to execute.</param>
//        /// <param name="rowProcessor">Callback function to process each row. Return false to stop processing.</param>
//        /// <returns>Total number of rows processed.</returns>
//        /// <exception cref="ArgumentNullException">Thrown when query or rowProcessor is null.</exception>
//        /// <exception cref="StarburstException">Thrown when query execution fails.</exception>
//        public long ExecuteAndProcess(string query, Func<IDataRecord, bool> rowProcessor)
//        {
//            return ExecuteAndProcess(query, rowProcessor, null);
//        }

//        /// <summary>
//        /// Executes a parameterized query and processes each row with a callback function.
//        /// This is memory-efficient and easy to use for large datasets.
//        /// </summary>
//        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
//        /// <param name="rowProcessor">Callback function to process each row. Return false to stop processing.</param>
//        /// <param name="parameters">Array of parameters to bind to the query.</param>
//        /// <returns>Total number of rows processed.</returns>
//        public long ExecuteAndProcess(string query, Func<IDataRecord, bool> rowProcessor, params OdbcParameter[] parameters)
//        {
//            if (rowProcessor == null)
//            {
//                throw new ArgumentNullException(nameof(rowProcessor), "Row processor callback cannot be null.");
//            }

//            ValidateQuery(query);

//            long rowCount = 0;

//            try
//            {
//                using (OdbcDataReader reader = ExecuteReader(query, parameters))
//                {
//                    while (reader.Read())
//                    {
//                        rowCount++;

//                        // Call the processor; if it returns false, stop processing
//                        if (!rowProcessor(reader))
//                        {
//                            break;
//                        }
//                    }
//                }

//                return rowCount;
//            }
//            catch (OdbcException ex)
//            {
//                throw new StarburstException($"Failed to execute and process query in {Environment} environment.", query, ex);
//            }
//            catch (Exception ex)
//            {
//                throw new StarburstException($"Unexpected error executing and processing query in {Environment} environment.", query, ex);
//            }
//        }

//        #endregion

//        #region Public Methods - Non-Query Commands

//        /// <summary>
//        /// Executes a non-query command (INSERT, UPDATE, DELETE) and returns the number of affected rows.
//        /// </summary>
//        /// <param name="command">The SQL command to execute.</param>
//        /// <returns>The number of rows affected by the command.</returns>
//        public int ExecuteNonQuery(string command)
//        {
//            return ExecuteNonQuery(command, null);
//        }

//        /// <summary>
//        /// Executes a parameterized non-query command (INSERT, UPDATE, DELETE) and returns the number of affected rows.
//        /// </summary>
//        /// <param name="command">The SQL command with parameter placeholders (?).</param>
//        /// <param name="parameters">Array of parameters to bind to the command.</param>
//        /// <returns>The number of rows affected by the command.</returns>
//        public int ExecuteNonQuery(string command, params OdbcParameter[] parameters)
//        {
//            ValidateQuery(command);

//            try
//            {
//                EnsureConnection();

//                using (OdbcCommand cmd = CreateCommand(command, parameters))
//                {
//                    return cmd.ExecuteNonQuery();
//                }
//            }
//            catch (OdbcException ex)
//            {
//                throw new StarburstException($"Failed to execute non-query command in {Environment} environment.", command, ex);
//            }
//            catch (Exception ex)
//            {
//                throw new StarburstException($"Unexpected error executing non-query command in {Environment} environment.", command, ex);
//            }
//        }

//        #endregion

//        #region Public Methods - Scalar Queries

//        /// <summary>
//        /// Executes a query and returns a single scalar value (first column of first row).
//        /// Useful for COUNT, SUM, MAX, MIN queries or retrieving a single value.
//        /// </summary>
//        /// <param name="query">The SQL query to execute.</param>
//        /// <returns>The scalar value returned by the query, or null if no results.</returns>
//        public object ExecuteScalar(string query)
//        {
//            return ExecuteScalar(query, null);
//        }

//        /// <summary>
//        /// Executes a parameterized query and returns a single scalar value (first column of first row).
//        /// </summary>
//        /// <param name="query">The SQL query with parameter placeholders (?).</param>
//        /// <param name="parameters">Array of parameters to bind to the query.</param>
//        /// <returns>The scalar value returned by the query, or null if no results.</returns>
//        public object ExecuteScalar(string query, params OdbcParameter[] parameters)
//        {
//            ValidateQuery(query);

//            try
//            {
//                EnsureConnection();

//                using (OdbcCommand command = CreateCommand(query, parameters))
//                {
//                    return command.ExecuteScalar();
//                }
//            }
//            catch (OdbcException ex)
//            {
//                throw new StarburstException($"Failed to execute scalar query in {Environment} environment.", query, ex);
//            }
//            catch (Exception ex)
//            {
//                throw new StarburstException($"Unexpected error executing scalar query in {Environment} environment.", query, ex);
//            }
//        }

//        /// <summary>
//        /// Executes a parameterized query and returns a single scalar value cast to the specified type.
//        /// </summary>
//        /// <typeparam name="T">The type to cast the result to.</typeparam>
//        /// <param name="query">The SQL query with parameter placeholders (?).</param>
//        /// <param name="parameters">Array of parameters to bind to the query.</param>
//        /// <returns>The scalar value cast to type T, or default(T) if result is null.</returns>
//        public T ExecuteScalar<T>(string query, params OdbcParameter[] parameters)
//        {
//            object result = ExecuteScalar(query, parameters);

//            if (result == null || result == DBNull.Value)
//            {
//                return default(T);
//            }

//            return (T)Convert.ChangeType(result, typeof(T));
//        }

//        #endregion

//        #region Public Methods - Connection Management

//        /// <summary>
//        /// Tests the connection to Starburst and returns true if successful.
//        /// </summary>
//        /// <returns>True if connection is successful, false otherwise.</returns>
//        public bool TestConnection()
//        {
//            try
//            {
//                EnsureConnection();
//                return _connection.State == ConnectionState.Open;
//            }
//            catch
//            {
//                return false;
//            }
//        }

//        /// <summary>
//        /// Tests the connection and returns detailed connection information.
//        /// </summary>
//        /// <param name="errorMessage">Output parameter containing error details if connection fails.</param>
//        /// <returns>True if connection is successful, false otherwise.</returns>
//        public bool TestConnection(out string errorMessage)
//        {
//            errorMessage = null;

//            try
//            {
//                EnsureConnection();

//                if (_connection.State == ConnectionState.Open)
//                {
//                    string mode = _useDSN ? "DSN" : "Manual";
//                    string dsn = _isProduction ? PROD_DSN : TEST_DSN;
//                    errorMessage = $"Successfully connected to {Environment} environment using {mode} mode" +
//                                 (_useDSN ? $" (DSN: {dsn})" : "") +
//                                 $". Catalog: {_catalog}, Schema: {_schema}";
//                    return true;
//                }
//                else
//                {
//                    errorMessage = $"Connection is in {_connection.State} state.";
//                    return false;
//                }
//            }
//            catch (Exception ex)
//            {
//                errorMessage = $"Connection failed: {ex.Message}";
//                return false;
//            }
//        }

//        /// <summary>
//        /// Closes the current connection if open.
//        /// </summary>
//        public void CloseConnection()
//        {
//            if (_connection != null && _connection.State != ConnectionState.Closed)
//            {
//                _connection.Close();
//            }
//        }

//        #endregion

//        #region Private Methods

//        private bool DetectEnvironment()
//        {
//            string envConfig = ConfigurationManager.AppSettings[CONFIG_ENVIRONMENT_KEY];

//            if (string.IsNullOrWhiteSpace(envConfig))
//            {
//                // Default to Test if not specified
//                return false;
//            }

//            string envValue = envConfig.Trim().ToLowerInvariant();
//            return envValue == "production" || envValue == "prod";
//        }

//        private bool DetectUseDSN()
//        {
//            string dsnConfig = ConfigurationManager.AppSettings[CONFIG_USE_DSN_KEY];

//            if (string.IsNullOrWhiteSpace(dsnConfig))
//            {
//                // Default to DSN mode (true)
//                return true;
//            }

//            return dsnConfig.Trim().ToLowerInvariant() == "true";
//        }

//        private string GetConfigValue(string key, string defaultValue)
//        {
//            string value = ConfigurationManager.AppSettings[key];
//            return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
//        }

//        private string BuildConnectionString()
//        {
//            if (_useDSN)
//            {
//                return BuildDSNConnectionString();
//            }
//            else
//            {
//                return BuildManualConnectionString();
//            }
//        }

//        private string BuildDSNConnectionString()
//        {
//            // Get credentials from environment variables
//            string username = System.Environment.GetEnvironmentVariable(ENV_USERNAME,EnvironmentVariableTarget.Machine);
//            string password = System.Environment.GetEnvironmentVariable(ENV_PASSWORD, EnvironmentVariableTarget.Machine);

//            if (string.IsNullOrWhiteSpace(username))
//            {
//                throw new StarburstException(
//                    $"Environment variable '{ENV_USERNAME}' is not set. " +
//                    "Please set the Starburst username in your environment variables.",
//                    null,
//                    null
//                );
//            }

//            if (string.IsNullOrWhiteSpace(password))
//            {
//                throw new StarburstException(
//                    $"Environment variable '{ENV_PASSWORD}' is not set. " +
//                    "Please set the Starburst password in your environment variables.",
//                    null,
//                    null
//                );
//            }

//            string dsn = _isProduction ? PROD_DSN : TEST_DSN;

//            StringBuilder connStr = new StringBuilder();
//            connStr.AppendFormat("DSN={0};", dsn);
//            connStr.AppendFormat("UID={0};", username);
//            connStr.AppendFormat("PWD={0};", password);

//            return connStr.ToString();
//        }

//        private string BuildManualConnectionString()
//        {
//            // Get credentials from environment variables
//            string username = System.Environment.GetEnvironmentVariable(ENV_USERNAME, EnvironmentVariableTarget.Machine);
//            string password = System.Environment.GetEnvironmentVariable(ENV_PASSWORD, EnvironmentVariableTarget.Machine);

//            if (string.IsNullOrWhiteSpace(username))
//            {
//                throw new StarburstException(
//                    $"Environment variable '{ENV_USERNAME}' is not set. " +
//                    "Please set the Starburst username in your environment variables.",
//                    null,
//                    null
//                );
//            }

//            if (string.IsNullOrWhiteSpace(password))
//            {
//                throw new StarburstException(
//                    $"Environment variable '{ENV_PASSWORD}' is not set. " +
//                    "Please set the Starburst password in your environment variables.",
//                    null,
//                    null
//                );
//            }

//            string server = _isProduction ? PROD_SERVER : TEST_SERVER;
//            int port = _isProduction ? PROD_PORT : TEST_PORT;

//            // Get SSL trust store settings from config (optional)
//            string trustStorePath = GetConfigValue(CONFIG_SSL_TRUSTSTORE_KEY, null);
//            string trustStorePassword = GetConfigValue(CONFIG_SSL_TRUSTSTORE_PASSWORD_KEY, null);

//            StringBuilder connStr = new StringBuilder();
//            connStr.Append("Driver={Starburst ODBC Driver};");
//            connStr.AppendFormat("Host={0};", server);
//            connStr.AppendFormat("Port={0};", port);
//            connStr.AppendFormat("Catalog={0};", _catalog);
//            connStr.AppendFormat("Schema={0};", _schema);
//            connStr.Append("AuthenticationType=LDAP Authentication;");
//            connStr.AppendFormat("UID={0};", username);
//            connStr.AppendFormat("PWD={0};", password);
//            connStr.Append("SSL=1;");

//            // SSL Mode - verify-ca is recommended for production
//            connStr.Append("SSLMode=verify-ca;");

//            // Add trust store if configured
//            if (!string.IsNullOrWhiteSpace(trustStorePath))
//            {
//                connStr.AppendFormat("SSLTrustStorePath={0};", trustStorePath);

//                if (!string.IsNullOrWhiteSpace(trustStorePassword))
//                {
//                    connStr.AppendFormat("SSLTrustStorePassword={0};", trustStorePassword);
//                }
//            }

//            return connStr.ToString();
//        }

//        private void EnsureConnection()
//        {
//            if (_connection == null)
//            {
//                _connection = new OdbcConnection(_connectionString);
//            }

//            if (_connection.State != ConnectionState.Open)
//            {
//                try
//                {
//                    _connection.Open();
//                }
//                catch (OdbcException ex)
//                {
//                    string mode = _useDSN ? "DSN" : "manual";
//                    string target = _useDSN 
//                        ? (_isProduction ? PROD_DSN : TEST_DSN)
//                        : (_isProduction ? PROD_SERVER : TEST_SERVER);

//                    throw new StarburstException(
//                        $"Failed to open connection to {Environment} environment using {mode} mode ({target}). " +
//                        "Please verify credentials are set in environment variables and the server/DSN is accessible.",
//                        null,
//                        ex
//                    );
//                }
//            }
//        }

//        private OdbcCommand CreateCommand(string commandText, OdbcParameter[] parameters)
//        {
//            OdbcCommand command = new OdbcCommand(commandText, _connection);
//            command.CommandTimeout = CommandTimeout;

//            if (parameters != null && parameters.Length > 0)
//            {
//                command.Parameters.AddRange(parameters);
//            }

//            return command;
//        }

//        private void ValidateQuery(string query)
//        {
//            if (string.IsNullOrWhiteSpace(query))
//            {
//                throw new ArgumentNullException(nameof(query), "Query or command cannot be null or empty.");
//            }
//        }

//        #endregion

//        #region IDisposable Implementation

//        /// <summary>
//        /// Releases all resources used by the StarburstHelper.
//        /// </summary>
//        public void Dispose()
//        {
//            Dispose(true);
//            GC.SuppressFinalize(this);
//        }

//        protected virtual void Dispose(bool disposing)
//        {
//            if (!_disposed)
//            {
//                if (disposing)
//                {
//                    if (_connection != null)
//                    {
//                        if (_connection.State != ConnectionState.Closed)
//                        {
//                            _connection.Close();
//                        }
//                        _connection.Dispose();
//                        _connection = null;
//                    }
//                }

//                _disposed = true;
//            }
//        }

//        ~StarburstHelper()
//        {
//            Dispose(false);
//        }

//        #endregion
//    }
//}



using System;
using System.Data;
using System.Data.Odbc;
using System.Configuration;
using System.Text;

namespace Mishraki.StarburstHelper
{
    /// <summary>
    /// Helper class for connecting to and executing queries against Starburst data warehouse.
    /// Supports Test and Production environments with automatic environment detection.
    /// Optimized for large datasets with streaming support.
    /// </summary>
    public sealed class StarburstHelper : IDisposable
    {
        private const string DEFAULT_APP_USERNAME = "appavi_bi";
        private const string TEST_DSN = "Starburst_avi_test";
        private const string PROD_DSN = "Starburst_avi_prod";
        private const string TEST_SERVER = "itci-starburst-01";
        private const string PROD_SERVER = "starburst-starburst.apps.itc-ocp-mdp.maman.iai";
        private const int TEST_PORT = 8443;
        private const int PROD_PORT = 443;
        private const string DEFAULT_CATALOG = "hive";
        private const string DEFAULT_SCHEMA = "default";
        private const string ENV_USERNAME = "STARBURST_USERNAME";
        private const string ENV_PASSWORD = "STARBURST_PASSWORD";
        private const string CONFIG_ENVIRONMENT_KEY = "StarburstEnvironment";
        private const string CONFIG_USE_DSN_KEY = "StarburstUseDSN";
        private const string CONFIG_CATALOG_KEY = "StarburstCatalog";
        private const string CONFIG_SCHEMA_KEY = "StarburstSchema";
        private const string CONFIG_SSL_TRUSTSTORE_KEY = "StarburstSSLTrustStore";
        private const string CONFIG_SSL_TRUSTSTORE_PASSWORD_KEY = "StarburstSSLTrustStorePassword";

        private readonly string _connectionString;
        private readonly bool _isProduction;
        private readonly bool _useDSN;
        private readonly string _catalog;
        private readonly string _schema;
        private OdbcConnection _connection;
        private bool _disposed;

        /// <summary>
        /// Gets whether the helper is connected to the Production environment.
        /// </summary>
        public bool IsProduction => _isProduction;

        /// <summary>
        /// Gets the current environment name (Test or Production).
        /// </summary>
        public string Environment => _isProduction ? "Production" : "Test";

        /// <summary>
        /// Gets whether DSN mode is being used.
        /// </summary>
        public bool UsingDSN => _useDSN;

        /// <summary>
        /// Gets the catalog being used (e.g., "hive").
        /// </summary>
        public string Catalog => _catalog;

        /// <summary>
        /// Gets the schema being used (e.g., "default").
        /// </summary>
        public string Schema => _schema;

        /// <summary>
        /// Gets or sets the default command timeout in seconds (default: 30).
        /// For large queries, increase this value.
        /// </summary>
        public int CommandTimeout { get; set; } = 30;

        /// <summary>
        /// Gets or sets the default fetch size for data readers (default: 10000).
        /// Larger values improve performance for big result sets but use more memory.
        /// </summary>
        public int DefaultFetchSize { get; set; } = 10000;

        /// <summary>
        /// Initializes a new instance of StarburstHelper with automatic environment detection.
        /// Environment is determined by the "StarburstEnvironment" appSettings key.
        /// Connection mode (DSN vs Manual) is determined by "StarburstUseDSN" key.
        /// Credentials are read from environment variables: STARBURST_USERNAME and STARBURST_PASSWORD.
        /// </summary>
        public StarburstHelper()
        {
            _isProduction = DetectEnvironment();
            _useDSN = DetectUseDSN();
            _catalog = GetConfigValue(CONFIG_CATALOG_KEY, DEFAULT_CATALOG);
            _schema = GetConfigValue(CONFIG_SCHEMA_KEY, DEFAULT_SCHEMA);
            _connectionString = BuildConnectionString();
        }

        /// <summary>
        /// Initializes a new instance of StarburstHelper with explicit environment specification.
        /// </summary>
        /// <param name="useProduction">True for Production environment, False for Test.</param>
        /// <param name="useDSN">True to use DSN connection, False for manual connection string.</param>
        public StarburstHelper(bool useProduction, bool useDSN = true)
        {
            _isProduction = useProduction;
            _useDSN = useDSN;
            _catalog = GetConfigValue(CONFIG_CATALOG_KEY, DEFAULT_CATALOG);
            _schema = GetConfigValue(CONFIG_SCHEMA_KEY, DEFAULT_SCHEMA);
            _connectionString = BuildConnectionString();
        }

        /// <summary>
        /// Initializes a new instance of StarburstHelper with full configuration control.
        /// </summary>
        /// <param name="useProduction">True for Production environment, False for Test.</param>
        /// <param name="useDSN">True to use DSN connection, False for manual connection string.</param>
        /// <param name="catalog">Catalog name (default: "hive").</param>
        /// <param name="schema">Schema name (default: "default").</param>
        public StarburstHelper(bool useProduction, bool useDSN, string catalog, string schema)
        {
            _isProduction = useProduction;
            _useDSN = useDSN;
            _catalog = string.IsNullOrWhiteSpace(catalog) ? DEFAULT_CATALOG : catalog;
            _schema = string.IsNullOrWhiteSpace(schema) ? DEFAULT_SCHEMA : schema;
            _connectionString = BuildConnectionString();
        }

        /// <summary>
        /// Executes a SELECT query and returns the results as a DataTable.
        /// Note: For very large result sets, consider using ExecuteReader() for better memory efficiency.
        /// </summary>
        /// <param name="query">The SQL SELECT query to execute.</param>
        /// <returns>DataTable containing the query results.</returns>
        public DataTable ExecuteQuery(string query) => ExecuteQuery(query, null);

        /// <summary>
        /// Executes a parameterized SELECT query and returns the results as a DataTable.
        /// Note: For very large result sets, consider using ExecuteReader() for better memory efficiency.
        /// </summary>
        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
        /// <param name="parameters">Array of parameters to bind to the query.</param>
        /// <returns>DataTable containing the query results.</returns>
        public DataTable ExecuteQuery(string query, params OdbcParameter[] parameters)
        {
            ValidateQuery(query);
            var dataTable = new DataTable();
            try
            {
                EnsureConnection();
                using (var command = CreateCommand(query, parameters))
                using (var adapter = new OdbcDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
                return dataTable;
            }
            catch (OdbcException ex)
            {
                throw new StarburstException($"Failed to execute query in {Environment} environment.", query, ex);
            }
            catch (Exception ex)
            {
                throw new StarburstException($"Unexpected error executing query in {Environment} environment.", query, ex);
            }
        }

        /// <summary>
        /// Executes a SELECT query and returns the results as a DataSet.
        /// Useful for queries that return multiple result sets.
        /// </summary>
        /// <param name="query">The SQL SELECT query to execute.</param>
        /// <returns>DataSet containing the query results.</returns>
        public DataSet ExecuteQueryDataSet(string query) => ExecuteQueryDataSet(query, null);

        /// <summary>
        /// Executes a parameterized SELECT query and returns the results as a DataSet.
        /// </summary>
        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
        /// <param name="parameters">Array of parameters to bind to the query.</param>
        /// <returns>DataSet containing the query results.</returns>
        public DataSet ExecuteQueryDataSet(string query, params OdbcParameter[] parameters)
        {
            ValidateQuery(query);
            var dataSet = new DataSet();
            try
            {
                EnsureConnection();
                using (var command = CreateCommand(query, parameters))
                using (var adapter = new OdbcDataAdapter(command))
                {
                    adapter.Fill(dataSet);
                }
                return dataSet;
            }
            catch (OdbcException ex)
            {
                throw new StarburstException($"Failed to execute query in {Environment} environment.", query, ex);
            }
            catch (Exception ex)
            {
                throw new StarburstException($"Unexpected error executing query in {Environment} environment.", query, ex);
            }
        }

        /// <summary>
        /// Executes a query and returns an OdbcDataReader for streaming large result sets.
        /// IMPORTANT: The caller is responsible for disposing the returned OdbcDataReader.
        /// This is the most memory-efficient way to process large datasets.
        /// </summary>
        /// <param name="query">The SQL SELECT query to execute.</param>
        /// <returns>OdbcDataReader for streaming results. Must be disposed by caller.</returns>
        public OdbcDataReader ExecuteReader(string query) => ExecuteReader(query, null);

        /// <summary>
        /// Executes a parameterized query and returns an OdbcDataReader for streaming large result sets.
        /// IMPORTANT: The caller is responsible for disposing the returned OdbcDataReader.
        /// This is the most memory-efficient way to process large datasets.
        /// </summary>
        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
        /// <param name="parameters">Array of parameters to bind to the query.</param>
        /// <returns>OdbcDataReader for streaming results. Must be disposed by caller.</returns>
        public OdbcDataReader ExecuteReader(string query, params OdbcParameter[] parameters)
        {
            ValidateQuery(query);
            try
            {
                EnsureConnection();
                var command = CreateCommand(query, parameters);
                return command.ExecuteReader(CommandBehavior.SequentialAccess);
            }
            catch (OdbcException ex)
            {
                throw new StarburstException($"Failed to execute reader query in {Environment} environment.", query, ex);
            }
            catch (Exception ex)
            {
                throw new StarburstException($"Unexpected error executing reader query in {Environment} environment.", query, ex);
            }
        }

        /// <summary>
        /// Executes a query and processes each row with a callback function.
        /// This is memory-efficient and easy to use for large datasets.
        /// The callback receives each row as an IDataRecord.
        /// </summary>
        /// <param name="query">The SQL SELECT query to execute.</param>
        /// <param name="rowProcessor">Callback function to process each row. Return false to stop processing.</param>
        /// <returns>Total number of rows processed.</returns>
        public long ExecuteAndProcess(string query, Func<IDataRecord, bool> rowProcessor) =>
            ExecuteAndProcess(query, rowProcessor, null);

        /// <summary>
        /// Executes a parameterized query and processes each row with a callback function.
        /// This is memory-efficient and easy to use for large datasets.
        /// </summary>
        /// <param name="query">The SQL SELECT query with parameter placeholders (?).</param>
        /// <param name="rowProcessor">Callback function to process each row. Return false to stop processing.</param>
        /// <param name="parameters">Array of parameters to bind to the query.</param>
        /// <returns>Total number of rows processed.</returns>
        public long ExecuteAndProcess(string query, Func<IDataRecord, bool> rowProcessor, params OdbcParameter[] parameters)
        {
            if (rowProcessor == null)
                throw new ArgumentNullException(nameof(rowProcessor));

            ValidateQuery(query);
            long rowCount = 0;
            try
            {
                using (var reader = ExecuteReader(query, parameters))
                {
                    while (reader.Read())
                    {
                        rowCount++;
                        if (!rowProcessor(reader))
                            break;
                    }
                }
                return rowCount;
            }
            catch (OdbcException ex)
            {
                throw new StarburstException($"Failed to execute and process query in {Environment} environment.", query, ex);
            }
            catch (Exception ex)
            {
                throw new StarburstException($"Unexpected error executing and processing query in {Environment} environment.", query, ex);
            }
        }

        /// <summary>
        /// Executes a non-query command (INSERT, UPDATE, DELETE) and returns the number of affected rows.
        /// </summary>
        /// <param name="command">The SQL command to execute.</param>
        /// <returns>The number of rows affected by the command.</returns>
        public int ExecuteNonQuery(string command) => ExecuteNonQuery(command, null);

        /// <summary>
        /// Executes a parameterized non-query command (INSERT, UPDATE, DELETE) and returns the number of affected rows.
        /// </summary>
        /// <param name="command">The SQL command with parameter placeholders (?).</param>
        /// <param name="parameters">Array of parameters to bind to the command.</param>
        /// <returns>The number of rows affected by the command.</returns>
        public int ExecuteNonQuery(string command, params OdbcParameter[] parameters)
        {
            ValidateQuery(command);
            try
            {
                EnsureConnection();
                using (var cmd = CreateCommand(command, parameters))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (OdbcException ex)
            {
                throw new StarburstException($"Failed to execute non-query command in {Environment} environment.", command, ex);
            }
            catch (Exception ex)
            {
                throw new StarburstException($"Unexpected error executing non-query command in {Environment} environment.", command, ex);
            }
        }

        /// <summary>
        /// Executes a query and returns a single scalar value (first column of first row).
        /// Useful for COUNT, SUM, MAX, MIN queries or retrieving a single value.
        /// </summary>
        /// <param name="query">The SQL query to execute.</param>
        /// <returns>The scalar value returned by the query, or null if no results.</returns>
        public object ExecuteScalar(string query) => ExecuteScalar(query, null);

        /// <summary>
        /// Executes a parameterized query and returns a single scalar value (first column of first row).
        /// </summary>
        /// <param name="query">The SQL query with parameter placeholders (?).</param>
        /// <param name="parameters">Array of parameters to bind to the query.</param>
        /// <returns>The scalar value returned by the query, or null if no results.</returns>
        public object ExecuteScalar(string query, params OdbcParameter[] parameters)
        {
            ValidateQuery(query);
            try
            {
                EnsureConnection();
                using (var command = CreateCommand(query, parameters))
                {
                    return command.ExecuteScalar();
                }
            }
            catch (OdbcException ex)
            {
                throw new StarburstException($"Failed to execute scalar query in {Environment} environment.", query, ex);
            }
            catch (Exception ex)
            {
                throw new StarburstException($"Unexpected error executing scalar query in {Environment} environment.", query, ex);
            }
        }

        /// <summary>
        /// Executes a parameterized query and returns a single scalar value cast to the specified type.
        /// </summary>
        /// <typeparam name="T">The type to cast the result to.</typeparam>
        /// <param name="query">The SQL query with parameter placeholders (?).</param>
        /// <param name="parameters">Array of parameters to bind to the query.</param>
        /// <returns>The scalar value cast to type T, or default(T) if result is null.</returns>
        public T ExecuteScalar<T>(string query, params OdbcParameter[] parameters)
        {
            var result = ExecuteScalar(query, parameters);
            return result == null || result == DBNull.Value
                ? default(T)
                : (T)Convert.ChangeType(result, typeof(T));
        }    

        /// <summary>
        /// Tests the connection to Starburst and returns true if successful.
        /// </summary>
        /// <returns>True if connection is successful, false otherwise.</returns>
        public bool TestConnection()
        {
            try
            {
                EnsureConnection();
                return _connection?.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Tests the connection and returns detailed connection information.
        /// </summary>
        /// <param name="errorMessage">Output parameter containing error details if connection fails.</param>
        /// <returns>True if connection is successful, false otherwise.</returns>
        public bool TestConnection(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                EnsureConnection();
                if (_connection?.State == ConnectionState.Open)
                {
                    var mode = _useDSN ? "DSN" : "Manual";
                    var dsn = _isProduction ? PROD_DSN : TEST_DSN;
                    errorMessage = $"Successfully connected to {Environment} environment using {mode} mode" +
                                 (_useDSN ? $" (DSN: {dsn})" : "") +
                                 $". Catalog: {_catalog}, Schema: {_schema}";
                    return true;
                }
                errorMessage = $"Connection is in {_connection?.State} state.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Connection failed: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Closes the current connection if open.
        /// </summary>
        public void CloseConnection()
        {
            if (_connection?.State != ConnectionState.Closed)
                _connection?.Close();
        }

        private bool DetectEnvironment()
        {
            var envConfig = ConfigurationManager.AppSettings[CONFIG_ENVIRONMENT_KEY];
            if (string.IsNullOrWhiteSpace(envConfig))
                return false;
            var envValue = envConfig.Trim().ToLowerInvariant();
            return envValue == "production" || envValue == "prod";
        }

        private bool DetectUseDSN()
        {
            var dsnConfig = ConfigurationManager.AppSettings[CONFIG_USE_DSN_KEY];
            return string.IsNullOrWhiteSpace(dsnConfig) || dsnConfig.Trim().ToLowerInvariant() == "true";
        }

        private string GetConfigValue(string key, string defaultValue)
        {
            var value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private string BuildConnectionString() => _useDSN ? BuildDSNConnectionString() : BuildManualConnectionString();

        private string BuildDSNConnectionString()
        {
            var username = System.Environment.GetEnvironmentVariable(ENV_USERNAME, EnvironmentVariableTarget.Machine);
            var password = System.Environment.GetEnvironmentVariable(ENV_PASSWORD, EnvironmentVariableTarget.Machine);

            if (string.IsNullOrWhiteSpace(username))
                throw new StarburstException($"Environment variable '{ENV_USERNAME}' is not set. Please set the Starburst username in your environment variables.", null, null);

            if (string.IsNullOrWhiteSpace(password))
                throw new StarburstException($"Environment variable '{ENV_PASSWORD}' is not set. Please set the Starburst password in your environment variables.", null, null);

            var dsn = _isProduction ? PROD_DSN : TEST_DSN;
            return $"DSN={dsn};UID={username};PWD={password};";
        }

        private string BuildManualConnectionString()
        {
            var username = System.Environment.GetEnvironmentVariable(ENV_USERNAME, EnvironmentVariableTarget.Machine);
            var password = System.Environment.GetEnvironmentVariable(ENV_PASSWORD, EnvironmentVariableTarget.Machine);

            if (string.IsNullOrWhiteSpace(username))
                throw new StarburstException($"Environment variable '{ENV_USERNAME}' is not set. Please set the Starburst username in your environment variables.", null, null);

            if (string.IsNullOrWhiteSpace(password))
                throw new StarburstException($"Environment variable '{ENV_PASSWORD}' is not set. Please set the Starburst password in your environment variables.", null, null);

            var server = _isProduction ? PROD_SERVER : TEST_SERVER;
            var port = _isProduction ? PROD_PORT : TEST_PORT;
            var trustStorePath = GetConfigValue(CONFIG_SSL_TRUSTSTORE_KEY, null);
            var trustStorePassword = GetConfigValue(CONFIG_SSL_TRUSTSTORE_PASSWORD_KEY, null);

            var connStr = new StringBuilder();
            connStr.Append($"Driver={{Starburst ODBC Driver}};Host={server};Port={port};");
            connStr.Append($"Catalog={_catalog};Schema={_schema};");
            connStr.Append($"AuthenticationType=LDAP Authentication;UID={username};PWD={password};");
            connStr.Append("SSL=1;SSLMode=verify-ca;");

            if (!string.IsNullOrWhiteSpace(trustStorePath))
            {
                connStr.Append($"SSLTrustStorePath={trustStorePath};");
                if (!string.IsNullOrWhiteSpace(trustStorePassword))
                    connStr.Append($"SSLTrustStorePassword={trustStorePassword};");
            }

            return connStr.ToString();
        }

        private void EnsureConnection()
        {
            if (_connection == null)
                _connection = new OdbcConnection(_connectionString);

            if (_connection.State != ConnectionState.Open)
            {
                try
                {
                    _connection.Open();
                }
                catch (OdbcException ex)
                {
                    var mode = _useDSN ? "DSN" : "manual";
                    var target = _useDSN ? (_isProduction ? PROD_DSN : TEST_DSN) : (_isProduction ? PROD_SERVER : TEST_SERVER);
                    throw new StarburstException($"Failed to open connection to {Environment} environment using {mode} mode ({target}). Please verify credentials are set in environment variables and the server/DSN is accessible.", null, ex);
                }
            }
        }

        private OdbcCommand CreateCommand(string commandText, OdbcParameter[] parameters)
        {
            var command = new OdbcCommand(commandText, _connection) { CommandTimeout = CommandTimeout };
            if (parameters?.Length > 0)
                command.Parameters.AddRange(parameters);
            return command;
        }

        private void ValidateQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentNullException(nameof(query), "Query or command cannot be null or empty.");
        }

        public void Dispose()
        {
            if (_disposed) return;
            _connection?.Close();
            _connection?.Dispose();
            _connection = null;
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}