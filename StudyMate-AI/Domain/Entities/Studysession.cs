using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("studysession")]
[Index("DocumentId", Name = "DocumentId")]
[Index("ActivityType", Name = "idx_activity_type")]
[Index("UserId", Name = "idx_user_id")]
public partial class Studysession
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? DocumentId { get; set; }

    /// <summary>
    /// Flashcards, Quiz, Reading, etc.
    /// </summary>
    [StringLength(50)]
    public string ActivityType { get; set; } = null!;

    public int? DurationMinutes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndedAt { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("Studysessions")]
    public virtual Document? Document { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Studysessions")]
    public virtual User User { get; set; } = null!;
}
