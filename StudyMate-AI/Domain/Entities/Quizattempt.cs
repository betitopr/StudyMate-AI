using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("quizattempt")]
[Index("UserId", Name = "UserId")]
[Index("IsLatest", Name = "idx_is_latest")]
[Index("QuizId", "UserId", Name = "idx_quiz_user")]
public partial class Quizattempt
{
    [Key]
    public int Id { get; set; }

    public int QuizId { get; set; }

    public int UserId { get; set; }

    public int Score { get; set; }

    public int CorrectAnswers { get; set; }

    public int TotalQuestions { get; set; }

    /// <summary>
    /// JSON con todas las respuestas del usuario
    /// </summary>
    [Column(TypeName = "text")]
    public string? AnswersJson { get; set; }

    public int AttemptNumber { get; set; }

    public int? TimeSpentSeconds { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompletedAt { get; set; }

    public bool? IsLatest { get; set; }

    [ForeignKey("QuizId")]
    [InverseProperty("Quizattempts")]
    public virtual Quiz Quiz { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Quizattempts")]
    public virtual User User { get; set; } = null!;
}
