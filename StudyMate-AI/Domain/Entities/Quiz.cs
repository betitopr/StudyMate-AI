using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("quiz")]
[Index("DocumentId", Name = "idx_document_id")]
public partial class Quiz
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Title { get; set; } = null!;

    public int TotalQuestions { get; set; }

    public int DocumentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? GeneratedAt { get; set; }

    public bool? IsActive { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("Quizzes")]
    public virtual Document Document { get; set; } = null!;

    [InverseProperty("Quiz")]
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    [InverseProperty("Quiz")]
    public virtual ICollection<Quizattempt> Quizattempts { get; set; } = new List<Quizattempt>();
}
