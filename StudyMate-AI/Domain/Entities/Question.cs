using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("question")]
[Index("OrderIndex", Name = "idx_order")]
[Index("QuizId", Name = "idx_quiz_id")]
public partial class Question
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "text")]
    public string QuestionText { get; set; } = null!;

    /// <summary>
    /// MultipleChoice, TrueFalse, ShortAnswer
    /// </summary>
    [StringLength(50)]
    public string QuestionType { get; set; } = null!;

    [Column(TypeName = "text")]
    public string CorrectAnswer { get; set; } = null!;

    /// <summary>
    /// JSON con las opciones para multiple choice
    /// </summary>
    [Column(TypeName = "text")]
    public string? OptionsJson { get; set; }

    [Column(TypeName = "text")]
    public string? Explanation { get; set; }

    public int? Points { get; set; }

    public int OrderIndex { get; set; }

    public int QuizId { get; set; }

    [ForeignKey("QuizId")]
    [InverseProperty("Questions")]
    public virtual Quiz Quiz { get; set; } = null!;
}
