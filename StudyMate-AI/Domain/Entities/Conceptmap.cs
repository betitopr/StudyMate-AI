using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("conceptmap")]
[Index("DocumentId", Name = "idx_document_id")]
public partial class Conceptmap
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Title { get; set; } = null!;

    /// <summary>
    /// Nodos del mapa conceptual
    /// </summary>
    public string NodesJson { get; set; } = null!;

    /// <summary>
    /// Relaciones entre nodos
    /// </summary>
    public string EdgesJson { get; set; } = null!;

    [StringLength(1000)]
    public string? ImageUrl { get; set; }

    public int? NodeCount { get; set; }

    public int? EdgeCount { get; set; }

    [StringLength(10)]
    public string? JsonSchemaVersion { get; set; }

    [StringLength(100)]
    public string? AiModelUsed { get; set; }

    public int DocumentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? GeneratedAt { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("Conceptmaps")]
    public virtual Document Document { get; set; } = null!;
}
