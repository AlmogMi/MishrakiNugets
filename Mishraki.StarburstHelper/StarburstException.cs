//using System;
//using System.Runtime.Serialization;

//namespace Mishraki.StarburstHelper
//{
//    /// <summary>
//    /// Provides detailed error information including the query that caused the error.
//    /// </summary>
//    [Serializable]
//    public class StarburstException : Exception
//    {
//        /// <summary>
//        /// Gets the SQL query or command that caused the exception.
//        /// </summary>
//        public string Query { get; private set; }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class.
//        /// </summary>
//        public StarburstException() : base()
//        {
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with a specified error message.
//        /// </summary>
//        /// <param name="message">The message that describes the error.</param>
//        public StarburstException(string message) : base(message)
//        {
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with a specified error message 
//        /// and a reference to the inner exception that is the cause of this exception.
//        /// </summary>
//        /// <param name="message">The error message that explains the reason for the exception.</param>
//        /// <param name="innerException">The exception that is the cause of the current exception.</param>
//        public StarburstException(string message, Exception innerException) 
//            : base(message, innerException)
//        {
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with a specified error message,
//        /// the query that caused the error, and a reference to the inner exception.
//        /// </summary>
//        /// <param name="message">The error message that explains the reason for the exception.</param>
//        /// <param name="query">The SQL query or command that caused the exception.</param>
//        /// <param name="innerException">The exception that is the cause of the current exception.</param>
//        public StarburstException(string message, string query, Exception innerException) 
//            : base(message, innerException)
//        {
//            Query = query;
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with serialized data.
//        /// </summary>
//        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
//        /// <param name="context">The StreamingContext that contains contextual information.</param>
//        protected StarburstException(SerializationInfo info, StreamingContext context) 
//            : base(info, context)
//        {
//            if (info != null)
//            {
//                Query = info.GetString("Query");
//            }
//        }

//        /// <summary>
//        /// Sets the SerializationInfo with information about the exception.
//        /// </summary>
//        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
//        /// <param name="context">The StreamingContext that contains contextual information.</param>
//        public override void GetObjectData(SerializationInfo info, StreamingContext context)
//        {
//            base.GetObjectData(info, context);

//            if (info != null)
//            {
//                info.AddValue("Query", Query);
//            }
//        }

//        /// <summary>
//        /// Returns a string representation of the exception including the query if available.
//        /// </summary>
//        /// <returns>A string that represents the current exception.</returns>
//        public override string ToString()
//        {
//            string baseString = base.ToString();

//            if (!string.IsNullOrWhiteSpace(Query))
//            {
//                return $"{baseString}\nQuery: {Query}";
//            }

//            return baseString;
//        }
//    }
//}


//using System;
//using System.Runtime.Serialization;

//namespace Mishraki.StarburstHelper
//{
//    /// <summary>
//    /// Provides detailed error information including the query that caused the error.
//    /// </summary>
//    [Serializable]
//    public class StarburstException : Exception
//    {
//        /// <summary>
//        /// Gets the SQL query or command that caused the exception.
//        /// </summary>
//        public string Query { get; private set; }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class.
//        /// </summary>
//        public StarburstException() : base()
//        {
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with a specified error message.
//        /// </summary>
//        /// <param name="message">The message that describes the error.</param>
//        public StarburstException(string message) : base(message)
//        {
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with a specified error message 
//        /// and a reference to the inner exception that is the cause of this exception.
//        /// </summary>
//        /// <param name="message">The error message that explains the reason for the exception.</param>
//        /// <param name="innerException">The exception that is the cause of the current exception.</param>
//        public StarburstException(string message, Exception innerException)
//            : base(message, innerException)
//        {
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with a specified error message,
//        /// the query that caused the error, and a reference to the inner exception.
//        /// </summary>
//        /// <param name="message">The error message that explains the reason for the exception.</param>
//        /// <param name="query">The SQL query or command that caused the exception.</param>
//        /// <param name="innerException">The exception that is the cause of the current exception.</param>
//        public StarburstException(string message, string query, Exception innerException)
//            : base(message, innerException)
//        {
//            Query = query;
//        }

//        /// <summary>
//        /// Initializes a new instance of the StarburstException class with serialized data.
//        /// </summary>
//        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
//        /// <param name="context">The StreamingContext that contains contextual information.</param>
//        protected StarburstException(SerializationInfo info, StreamingContext context)
//            : base(info, context)
//        {
//            if (info != null)
//            {
//                Query = info.GetString("Query");
//            }
//        }

//        /// <summary>
//        /// Sets the SerializationInfo with information about the exception.
//        /// </summary>
//        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
//        /// <param name="context">The StreamingContext that contains contextual information.</param>
//        public override void GetObjectData(SerializationInfo info, StreamingContext context)
//        {
//            base.GetObjectData(info, context);

//            if (info != null)
//            {
//                info.AddValue("Query", Query);
//            }
//        }

//        /// <summary>
//        /// Returns a string representation of the exception including the query if available.
//        /// </summary>
//        /// <returns>A string that represents the current exception.</returns>
//        public override string ToString()
//        {
//            string baseString = base.ToString();

//            if (!string.IsNullOrWhiteSpace(Query))
//            {
//                return $"{baseString}\nQuery: {Query}";
//            }

//            return baseString;
//        }
//    }
//}



using System;
using System.Runtime.Serialization;

namespace Mishraki.StarburstHelper
{
    /// <summary>
    /// Provides detailed error information including the query that caused the error.
    /// </summary>
    [Serializable]
    public class StarburstException : Exception
    {
        /// <summary>
        /// Gets the SQL query or command that caused the exception.
        /// </summary>
        public string Query { get; private set; }

        /// <summary>
        /// Initializes a new instance of the StarburstException class.
        /// </summary>
        public StarburstException() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the StarburstException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public StarburstException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the StarburstException class with a specified error message 
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public StarburstException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the StarburstException class with a specified error message,
        /// the query that caused the error, and a reference to the inner exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="query">The SQL query or command that caused the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public StarburstException(string message, string query, Exception innerException)
            : base(message, innerException)
        {
            Query = query;
        }

        /// <summary>
        /// Initializes a new instance of the StarburstException class with serialized data.
        /// </summary>
        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
        /// <param name="context">The StreamingContext that contains contextual information.</param>
        protected StarburstException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            if (info != null)
            {
                Query = info.GetString("Query");
            }
        }

        /// <summary>
        /// Sets the SerializationInfo with information about the exception.
        /// </summary>
        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
        /// <param name="context">The StreamingContext that contains contextual information.</param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            if (info != null)
            {
                info.AddValue("Query", Query);
            }
        }

        /// <summary>
        /// Returns a string representation of the exception including the query if available.
        /// </summary>
        /// <returns>A string that represents the current exception.</returns>
        public override string ToString()
        {
            string baseString = base.ToString();

            if (!string.IsNullOrWhiteSpace(Query))
            {
                return $"{baseString}\nQuery: {Query}";
            }

            return baseString;
        }
    }
}
