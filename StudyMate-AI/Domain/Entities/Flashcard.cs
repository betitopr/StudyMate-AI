using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("flashcard")]
[Index("Difficulty", Name = "idx_difficulty")]
[Index("DocumentId", Name = "idx_document_id")]
[Index("NextReviewDate", Name = "idx_next_review")]
public partial class Flashcard
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "text")]
    public string Question { get; set; } = null!;

    [Column(TypeName = "text")]
    public string Answer { get; set; } = null!;

    /// <summary>
    /// Easy, Medium, Hard
    /// </summary>
    [StringLength(20)]
    public string Difficulty { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? NextReviewDate { get; set; }

    public int? ReviewCount { get; set; }

    public float? EaseFactor { get; set; }

    public int? IntervalDays { get; set; }

    public bool? IsManuallyEdited { get; set; }

    public int DocumentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastReviewedAt { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("Flashcards")]
    public virtual Document Document { get; set; } = null!;

    [InverseProperty("Flashcard")]
    public virtual ICollection<Flashcardreview> Flashcardreviews { get; set; } = new List<Flashcardreview>();
}
