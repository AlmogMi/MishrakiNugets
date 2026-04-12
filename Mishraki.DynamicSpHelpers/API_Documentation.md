# Mishraki.DynamicSpHelpers — API Documentation

This page documents public types and public methods/properties for the Mishraki.DynamicSpHelpers assembly. Use the included generator script to produce this file automatically (see tools/Generate-ApiDocs.ps1), or use the sections below to paste manual documentation into your Azure Wiki.

---

## Table of Contents

- Overview
- How to generate docs
- Namespaces and public types
  - Attributes
  - Extensions
  - Helpers
  - Oracle
  - Shared / Root types
- CHANGELOG / Notes

---

## Overview

Mishraki.DynamicSpHelpers provides helpers to adapt parameters for stored procedures, Oracle conversions, and various extensions.

- Package: Mishraki.DynamicSpHelpers
- Version: (replace with package version)
- Assembly: Mishraki.DynamicSpHelpers.dll

---

## How to generate docs (recommended)

1. Build the project (so DLL and XML comment file are created).
2. Run the generator script included in this repo:
   - Open PowerShell in the project folder and run:
     .\tools\Generate-ApiDocs.ps1 -AssemblyPath .\bin\Debug\Mishraki.DynamicSpHelpers.dll -XmlPath .\bin\Debug\Mishraki.DynamicSpHelpers.xml -OutPath .\API_Documentation.md
3. The script will replace this file with auto-generated documentation including XML summaries.

---

## Namespaces and Public Types

Below are documentation sections per folder/namespace. Replace placeholders with real summaries, signatures and examples. If you used the generator, these sections will be auto-filled.

---

### Attributes

#### IsNumberFormatAttr
- Namespace: Attributes
- Summary: (paste XML summary or write description)
- Usage:
  - Indicates that a string property should be treated as a numeric format when converting for Oracle parameters.
- Public members:
  - IsNumberFormatAttr() — Constructor
  - (list other public properties/methods)

Example
```
[IsNumberFormatAttr]
public string Amount { get; set; }
```
#### NoNeedInOracleAttr
- Namespace: Attributes
- Summary: (description)
- Usage:
  - Marks a member so it is ignored when building Oracle parameters.
- Public members:
  - NoNeedInOracleAttr()

---

### Extensions

#### IEnumrableExt
- Namespace: Extensions
- Summary: Extension helpers for IEnumerable-based transformations.
- Public methods:
  - ToSomeForm<T>(this IEnumerable<T> items, ...) — Summary, parameters, return value
  - (fill in actual method signatures)

#### PropertyInfoExt
- Namespace: Extensions
- Summary: Helpers for System.Reflection.PropertyInfo.
- Public methods:
  - GetCustomAttributeOrDefault(this PropertyInfo, Type attrType)
  - (list actual extension methods)

#### TypeExt
- Namespace: Extensions
- Summary: Type inspection and helper methods.
- Public methods:
  - IsNullable(this Type t) : bool
  - GetUnderlyingType(this Type t) : Type
  - (fill actual signatures)

---

### Helpers

#### ParameterAdapter
- Namespace: Helpers
- Summary:
  - Converts objects and model properties into DB/Oracle parameters for stored procedures dynamically.
- Public methods:
  - IEnumerable<IDbDataParameter> Adapt(object model, IDbCommand command)
    - Parameters:
      - model: object containing properties to convert into parameters
      - command: IDbCommand used to create parameters (driver-specific)
    - Returns: collection of created parameters ready to be added to the command
  - (other public methods/properties)

Example
```
var parameters = ParameterAdapter.Adapt(myModel, myCommand);
foreach (var p in parameters) myCommand.Parameters.Add(p);
```

---

### Oracle

#### IDBParameter
- Namespace: Oracle
- Summary:
  - Interface describing a minimal DB parameter wrapper used by the library.
- Public members:
  - string Name { get; }
  - object Value { get; }
  - DbType? Type { get; }
  - (list other interface members)

#### OracleParamConvert
- Namespace: Oracle
- Summary:
  - Conversion helpers specific to Oracle.ManagedDataAccess types.
- Public methods:
  - ConvertToOracleParameter(object value, string name, out OracleParameter param)
    - Summary, parameters, return type
  - (fill actual method signatures)

---

### Shared / Root types

#### Class1
- Namespace: (root)
- Summary: (if Class1 is a placeholder class, note that)
- Public members:
  - (list public methods/properties or delete if unused)

---

## Method documentation template (use this when writing method docs)

#### MethodName(Signature)
- Summary: Short description.
- Parameters:
  - param1 (Type) — description
  - param2 (Type) — description
- Returns: ReturnType — description
- Exceptions:
  - ExceptionType — when thrown
- Example:
```
var result = SomeClass.MethodName(arg1, arg2);
```

---

## Notes and examples

- Add small end-to-end examples showing how to use ParameterAdapter with Oracle or another DB provider.
- If you rely on XML comments, ensure the .xml file is built by enabling XML documentation in project settings.

---

## CHANGELOG

- v1.0.0 — Initial API surface.