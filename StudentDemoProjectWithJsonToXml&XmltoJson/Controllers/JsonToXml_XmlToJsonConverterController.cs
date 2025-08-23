using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using System.Xml;
using Newtonsoft.Json;
using Formatting = Newtonsoft.Json.Formatting;

namespace StudentDemoProjectWithJsonToXml_XmltoJson.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JsonToXml_XmlToJsonConverterController : ControllerBase
    {
        [HttpPost("xmltojson")]
        [Consumes("application/xml")]
        [Produces("application/json")]
        public async Task<IActionResult> ConvertXmlToJson()
        {
            using var reader = new StreamReader(Request.Body);
            var xmlString = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(xmlString))
            {
                return BadRequest("XML input is empty.");
            }

            try
            {
                XDocument doc = XDocument.Parse(xmlString);

                string json = JsonConvert.SerializeXNode(doc, Formatting.Indented);

                return Content(json, "application/json");
            }
            catch (System.Xml.XmlException ex)
            {
                return BadRequest($"Invalid XML format: {ex.Message}");
            }
        }
        [HttpPost("jsontoxml")]
        [Consumes("application/json")]
        [Produces("application/xml")]
        public async Task<IActionResult> ConvertJsonToXml()
        {
            using var reader = new StreamReader(Request.Body);
            var jsonString = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return BadRequest("JSON input is empty.");
            }

            try
            {
                XNode xml = JsonConvert.DeserializeXNode(jsonString, "root");

                if (xml == null)
                {
                    return BadRequest("Could not convert JSON to XML.");
                }

                return Content(xml.ToString(), "application/xml");
            }
            catch (JsonReaderException ex)
            {
                return BadRequest($"Invalid JSON format: {ex.Message}");
            }
        }

    }
}
