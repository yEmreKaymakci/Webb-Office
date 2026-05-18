using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebbOffice.API.Models;

/// <summary>
/// Represents a saved document stored in the SavedDocuments table.
/// </summary>
[Table("SavedDocuments")]
public class SavedDocument
{
    /// <summary>Primary key — auto-incremented by MySQL.</summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>Timestamp when the document was saved (UTC).</summary>
    [Required]
    [Column("datetime", TypeName = "datetime")]
    public DateTime DateTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Full document payload from the frontend editor serialised as JSON.
    /// Stored as MySQL JSON column for efficient querying.
    /// </summary>
    [Required]
    [Column("data", TypeName = "json")]
    public string Data { get; set; } = "{}";
}
