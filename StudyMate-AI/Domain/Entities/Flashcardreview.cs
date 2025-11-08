using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("flashcardreview")]
[Index("FlashcardId", Name = "idx_flashcard_id")]
[Index("ReviewedAt", Name = "idx_reviewed_at")]
[Index("UserId", Name = "idx_user_id")]
public partial class Flashcardreview
{
    [Key]
    public int Id { get; set; }

    public int FlashcardId { get; set; }

    public int UserId { get; set; }

    /// <summary>
    /// Easy, Medium, Hard, Again
    /// </summary>
    [StringLength(20)]
    public string Rating { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ReviewedAt { get; set; }

    [ForeignKey("FlashcardId")]
    [InverseProperty("Flashcardreviews")]
    public virtual Flashcard Flashcard { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Flashcardreviews")]
    public virtual User User { get; set; } = null!;
}
