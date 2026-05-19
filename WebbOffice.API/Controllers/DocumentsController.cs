using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebbOffice.API.Data;
using WebbOffice.API.Models;

namespace WebbOffice.API.Controllers;

/// <summary>
/// Handles CRUD operations for saved documents.
/// POST /api/documents  — save a new document
/// GET  /api/documents  — list all saved documents (newest first)
/// GET  /api/documents/{id} — fetch a single document by id
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DocumentsController(WebbOfficeDbContext db, ILogger<DocumentsController> logger) : ControllerBase
{
    // -------------------------------------------------------------------------
    // POST api/documents
    // -------------------------------------------------------------------------

    /// <summary>
    /// Accepts a JSON document payload from the frontend editor and persists it.
    /// </summary>
    /// <param name="payload">Raw JSON element forwarded from the rich-text editor.</param>
    /// <returns>The newly created document record including its generated id.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(SavedDocument), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveDocument([FromBody] JsonElement payload)
    {
        if (payload.ValueKind == JsonValueKind.Undefined || payload.ValueKind == JsonValueKind.Null)
        {
            return BadRequest(new { error = "Request body cannot be null or empty." });
        }

        var document = new SavedDocument
        {
            DateTime = DateTime.UtcNow,
            Data     = payload.GetRawText()
        };

        db.SavedDocuments.Add(document);
        await db.SaveChangesAsync();

        logger.LogInformation("Document saved — id={Id}, datetime={DateTime}", document.Id, document.DateTime);

        return CreatedAtAction(nameof(GetDocument), new { id = document.Id }, document);
    }

    // -------------------------------------------------------------------------
    // GET api/documents
    // -------------------------------------------------------------------------

    /// <summary>Returns all saved documents ordered by newest first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SavedDocument>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDocuments()
    {
        var docs = await db.SavedDocuments
            .OrderByDescending(d => d.DateTime)
            .ToListAsync();

        return Ok(docs);
    }

    // -------------------------------------------------------------------------
    // GET api/documents/{id}
    // -------------------------------------------------------------------------

    /// <summary>Returns a single document by its primary key.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SavedDocument), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(int id)
    {
        var doc = await db.SavedDocuments.FindAsync(id);
        return doc is null ? NotFound(new { error = $"Document with id={id} not found." }) : Ok(doc);
    }
    // -------------------------------------------------------------------------
    // GET api/documents/{id}/export
    // -------------------------------------------------------------------------

    /// <summary>
    /// Exports a saved document in the specified format (pdf, docx, html, txt).
    /// </summary>
    /// <param name="id">Primary key of the document.</param>
    /// <param name="format">Target format: 'pdf', 'docx', 'html', or 'txt'.</param>
    [HttpGet("{id:int}/export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportDocument(int id, [FromQuery] string format = "html")
    {
        var doc = await db.SavedDocuments.FindAsync(id);
        if (doc is null)
        {
            return NotFound(new { error = $"Document with id={id} not found." });
        }

        format = format.ToLowerInvariant().Trim();
        string title = "Doküman";
        string htmlContent = "";
        string textContent = "";

        try
        {
            using var jsonDoc = JsonDocument.Parse(doc.Data);
            var root = jsonDoc.RootElement;
            
            if (root.TryGetProperty("title", out var titleProp))
                title = titleProp.GetString() ?? "Doküman";
            
            if (root.TryGetProperty("html", out var htmlProp))
                htmlContent = htmlProp.GetString() ?? "";
            
            if (root.TryGetProperty("text", out var textProp))
                textContent = textProp.GetString() ?? "";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error parsing document JSON for export — id={Id}", id);
            // Fallback: use raw document data if JSON parsing failed
            htmlContent = doc.Data;
            textContent = doc.Data;
        }

        // Clean filename ( Turkish character replacement and removing invalid chars )
        string cleanTitle = string.Concat(title.Select(c => "abcçdefgğhıijklmnoöprsştuüvyzABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ0123456789- ".Contains(c) ? c : '_')).Trim();
        if (string.IsNullOrEmpty(cleanTitle)) cleanTitle = "dokuman";

        switch (format)
        {
            case "txt":
                var txtBytes = System.Text.Encoding.UTF8.GetBytes(textContent);
                return File(txtBytes, "text/plain; charset=utf-8", $"{cleanTitle}.txt");

            case "html":
                string fullHtml = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>{title}</title>
    <link href=""https://fonts.googleapis.com/css2?family=Inter:wght@400;600&display=swap"" rel=""stylesheet"">
    <style>
        body {{
            font-family: 'Inter', sans-serif;
            line-height: 1.6;
            color: #334155;
            max-width: 800px;
            margin: 40px auto;
            padding: 0 20px;
        }}
        h1, h2, h3, h4 {{ color: #0f172a; margin-top: 1.5em; }}
        blockquote {{
            border-left: 4px solid #3b82f6;
            padding-left: 16px;
            margin-left: 0;
            color: #64748b;
            font-style: italic;
        }}
        pre {{
            background: #f1f5f9;
            padding: 16px;
            border-radius: 8px;
            overflow-x: auto;
        }}
        a {{ color: #2563eb; text-decoration: none; }}
        a:hover {{ text-decoration: underline; }}
    </style>
</head>
<body>
    <h1>{title}</h1>
    <hr style=""border: 0; border-top: 1px solid #e2e8f0; margin-bottom: 30px;"">
    <div class=""content"">
        {htmlContent}
    </div>
</body>
</html>";
                var htmlBytes = System.Text.Encoding.UTF8.GetBytes(fullHtml);
                return File(htmlBytes, "text/html; charset=utf-8", $"{cleanTitle}.html");

            case "docx":
                // MS Word HTML-based docx format wrapper
                string wordHtml = $@"<html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns='http://www.w3.org/TR/REC-html40'>
<head>
    <title>{title}</title>
    <!--[if gte mso 9]>
    <xml>
        <o:DocumentProperties>
            <o:Author>Webb Office</o:Author>
            <o:Title>{title}</o:Title>
        </o:DocumentProperties>
        <w:WordDocument>
            <w:View>Print</w:View>
            <w:Zoom>100</w:Zoom>
            <w:DoNotOptimizeForBrowser/>
        </w:WordDocument>
    </xml>
    <![endif]-->
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; }}
        blockquote {{ border-left: 4px solid #3b82f6; padding-left: 12px; color: #555; }}
    </style>
</head>
<body>
    <h1>{title}</h1>
    <hr/>
    <div>{htmlContent}</div>
</body>
</html>";
                var docxBytes = System.Text.Encoding.UTF8.GetBytes(wordHtml);
                return File(docxBytes, "application/msword", $"{cleanTitle}.doc");

            case "pdf":
                // PDF exports are best generated on the client side using html2pdf.js
                // But as a fallback we stream the structured HTML marked as application/octet-stream
                // so it can be handled by browsers or downloaded as print-ready HTML file.
                string pdfHtml = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>{title}</title>
    <style>
        body {{ font-family: system-ui, -apple-system, sans-serif; line-height: 1.6; padding: 40px; }}
        h1 {{ color: #111827; }}
        @media print {{
            body {{ padding: 0; }}
        }}
    </style>
</head>
<body onload=""window.print()"">
    <h1>{title}</h1>
    <hr>
    <div>{htmlContent}</div>
</body>
</html>";
                var pdfHtmlBytes = System.Text.Encoding.UTF8.GetBytes(pdfHtml);
                return File(pdfHtmlBytes, "text/html", $"{cleanTitle}_print.html");

            default:
                return BadRequest(new { error = $"Unsupported format: '{format}'. Supported formats: txt, html, docx, pdf." });
        }
    }
}

