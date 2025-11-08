using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("summary")]
[Index("DocumentId", Name = "idx_document_id")]
[Index("IsFavorite", Name = "idx_favorite")]
[Index("Type", Name = "idx_type")]
public partial class Summary
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Brief, Detailed, KeyConcepts
    /// </summary>
    [StringLength(50)]
    public string Type { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int? WordCount { get; set; }

    public bool? IsFavorite { get; set; }

    public int? RegenerationCount { get; set; }

    [StringLength(100)]
    public string? AiModelUsed { get; set; }

    public int DocumentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? GeneratedAt { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("Summaries")]
    public virtual Document Document { get; set; } = null!;
}
