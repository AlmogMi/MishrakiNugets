# Mishraki.DynamicSpHelpers

**Mishraki.DynamicSpHelpers** is a .NET Framework 4.6.1 library designed to simplify and automate the process of mapping .NET objects and method parameters to Oracle database stored procedure parameters. It provides utilities for parameter conversion, attribute-driven customization, and extension methods for seamless integration with Oracle's managed data access.

---

## Features

- **Automatic Parameter Mapping:** Convert object properties and method parameters to Oracle parameters with minimal code.
- **Attribute-Driven Customization:** Control which properties/parameters are mapped and how, using custom attributes.
- **Type Handling:** Supports primitive types, enums, nullable types, and custom formatting.
- **Extension Methods:** Easily convert collections to Oracle parameter lists.
- **ExpandoObject Support:** Dynamically build parameter lists from `ExpandoObject` instances.

---

## Installation

Add the project or DLL reference to your .NET Framework 4.6.1 solution.

---

## Usage

### 1. Mapping Object Properties to Oracle Parameters

Suppose you have a POCO class:

You can convert an instance to a list of Oracle parameters:

### 2. Mapping Method Parameters

For a method:

### 4. Enum Formatting

You can control how enums are serialized using the `[IsNumberFormatAttr]`:

When mapped, the enum will be converted to its numeric value if the attribute is set.

---

## Attributes

- **NoNeedInOracleAttr**  
  Apply to properties or parameters to exclude them from Oracle parameter mapping.

- **IsNumberFormatAttr**  
  Apply to enums or properties to force numeric serialization.

---

## Extension Methods

- **IsBasicType**  
  Checks if a type is a primitive, string, decimal, enum, DateTime, or array.

- **ToOracleParameterList**  
  Converts a collection of objects implementing `IDBParameter` to a `List<OracleParameter>`.

---

## Advanced: Custom Parameter Conversion

You can use `OracleParamConvert<T>` directly for custom scenarios:

---

## Requirements

- .NET Framework 4.6.1
- Oracle.ManagedDataAccess (for OracleParameter)

---

## License

Copyright © IAI

---

## Contributing

Pull requests and suggestions are welcome.

---

## Contact

For questions or support, please contact the project maintainer.