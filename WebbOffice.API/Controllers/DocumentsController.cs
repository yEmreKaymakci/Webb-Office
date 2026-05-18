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
}
