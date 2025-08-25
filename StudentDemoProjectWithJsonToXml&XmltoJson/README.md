# Student Demo Project: JSON to XML & XML to JSON Converter

This document provides a detailed explanation of the `StudentDemoProjectWithJsonToXml&XmltoJson` project. This is a simple utility API that provides endpoints for converting data between JSON and XML formats.

## 1. Project Overview

This project is a practical example of how to create a simple, focused utility API using ASP.NET Core. It's not a full-fledged student management system like the other projects. Instead, it provides a service that can be used by other applications. The key features are:

-   An endpoint to convert an XML payload to JSON.
-   An endpoint to convert a JSON payload to XML.
-   Usage of the powerful `Newtonsoft.Json` library for the conversion logic.
-   Usage of `[Consumes]` and `[Produces]` attributes to clearly define the expected content types for the API endpoints.

## 2. .NET Version

This project is built using **.NET 8.0**.

### How to Install .NET 8.0

You can download the .NET 8.0 SDK from the official website:

[https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

## 3. NuGet Packages

This project uses the following key NuGet package:

| Package           | Version | Purpose                                                                                                                                              |
| ----------------- | ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Newtonsoft.Json` | 13.0.3  | A popular and feature-rich third-party library for working with JSON. In this project, it's used for its excellent JSON to XML and XML to JSON conversion capabilities. |

It also includes `Swashbuckle.AspNetCore` for API documentation.

### How to Install the Packages

```bash
dotnet restore
```

## 4. API Endpoints

This API provides two endpoints:

| Method | URL                                                 | Description               |
| ------ | --------------------------------------------------- | ------------------------- |
| `POST` | `/api/JsonToXml_XmlToJsonConverter/xmltojson`         | Convert XML to JSON.      |
| `POST` | `/api/JsonToXml_XmlToJsonConverter/jsontoxml`         | Convert JSON to XML.      |

## 5. How to Use the API

You can use a tool like Postman or the Swagger UI to test these endpoints.

### Convert XML to JSON

-   **Method**: `POST`
-   **URL**: `/api/JsonToXml_XmlToJsonConverter/xmltojson`
-   **Headers**:
    -   `Content-Type`: `application/xml`
    -   `Accept`: `application/json`
-   **Body**: Your XML payload.

**Example Request Body (XML):**

```xml
<student>
  <firstName>John</firstName>
  <lastName>Doe</lastName>
  <email>john.doe@example.com</email>
</student>
```

**Example Response Body (JSON):**

```json
{
  "student": {
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com"
  }
}
```

### Convert JSON to XML

-   **Method**: `POST`
-   **URL**: `/api/JsonToXml_XmlToJsonConverter/jsontoxml`
-   **Headers**:
    -   `Content-Type`: `application/json`
    -   `Accept`: `application/xml`
-   **Body**: Your JSON payload.

**Example Request Body (JSON):**

```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane.doe@example.com"
}
```

**Example Response Body (XML):**

```xml
<root>
  <firstName>Jane</firstName>
  <lastName>Doe</lastName>
  <email>jane.doe@example.com</email>
</root>
```

## 6. Code Explanation

### `Controllers/JsonToXml_XmlToJsonConverterController.cs`

This controller contains the logic for the two conversion endpoints.

```csharp
// Import necessary namespaces.
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using Newtonsoft.Json;

namespace StudentDemoProjectWithJsonToXml_XmltoJson.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JsonToXml_XmlToJsonConverterController : ControllerBase
    {
        [HttpPost("xmltojson")]
        // This attribute specifies that this action expects the request body to be in XML format.
        [Consumes("application/xml")]
        // This attribute specifies that this action will produce a response in JSON format.
        [Produces("application/json")]
        public async Task<IActionResult> ConvertXmlToJson()
        {
            // Read the raw XML string from the request body.
            using var reader = new StreamReader(Request.Body);
            var xmlString = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(xmlString))
            {
                return BadRequest("XML input is empty.");
            }

            try
            {
                // Parse the XML string into an XDocument object.
                XDocument doc = XDocument.Parse(xmlString);

                // Use Newtonsoft.Json to serialize the XDocument to a JSON string.
                string json = JsonConvert.SerializeXNode(doc, Formatting.Indented);

                // Return the JSON string with the correct content type.
                return Content(json, "application/json");
            }
            catch (System.Xml.XmlException ex)
            {
                // If the XML is invalid, return a 400 Bad Request response.
                return BadRequest($"Invalid XML format: {ex.Message}");
            }
        }

        [HttpPost("jsontoxml")]
        // This attribute expects the request body to be in JSON format.
        [Consumes("application/json")]
        // This attribute produces a response in XML format.
        [Produces("application/xml")]
        public async Task<IActionResult> ConvertJsonToXml()
        {
            // Read the raw JSON string from the request body.
            using var reader = new StreamReader(Request.Body);
            var jsonString = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return BadRequest("JSON input is empty.");
            }

            try
            {
                // Use Newtonsoft.Json to deserialize the JSON string into an XNode (XML) object.
                // The "root" parameter provides a root element if the JSON doesn't have one.
                XNode xml = JsonConvert.DeserializeXNode(jsonString, "root");

                if (xml == null)
                {
                    return BadRequest("Could not convert JSON to XML.");
                }

                // Return the XML string with the correct content type.
                return Content(xml.ToString(), "application/xml");
            }
            catch (JsonReaderException ex)
            {
                // If the JSON is invalid, return a 400 Bad Request response.
                return BadRequest($"Invalid JSON format: {ex.Message}");
            }
        }
    }
}
```
