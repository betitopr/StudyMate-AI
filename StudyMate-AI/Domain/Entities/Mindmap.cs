using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("mindmap")]
[Index("DocumentId", Name = "idx_document_id")]
public partial class Mindmap
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Title { get; set; } = null!;

    /// <summary>
    /// Estructura JSON del mapa mental
    /// </summary>
    public string NodesJson { get; set; } = null!;

    [StringLength(1000)]
    public string? ImageUrl { get; set; }

    [StringLength(50)]
    public string? ColorScheme { get; set; }

    public int? NodeCount { get; set; }

    [StringLength(10)]
    public string? JsonSchemaVersion { get; set; }

    [StringLength(100)]
    public string? AiModelUsed { get; set; }

    public int DocumentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? GeneratedAt { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("Mindmaps")]
    public virtual Document Document { get; set; } = null!;
}
