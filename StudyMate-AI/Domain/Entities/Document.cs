using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("document")]
[Index("ProcessingStatus", Name = "idx_processing_status")]
[Index("SubjectId", Name = "idx_subject_id")]
public partial class Document
{
    [Key]
    public int Id { get; set; }

    [StringLength(500)]
    public string FileName { get; set; } = null!;

    [StringLength(500)]
    public string OriginalFileName { get; set; } = null!;

    /// <summary>
    /// PDF, DOCX, PPTX, TXT
    /// </summary>
    [StringLength(20)]
    public string FileType { get; set; } = null!;

    [StringLength(1000)]
    public string FileUrl { get; set; } = null!;

    public string? ExtractedText { get; set; }

    [Column("FileSizeKB")]
    public int? FileSizeKb { get; set; }

    public int? PageCount { get; set; }

    [StringLength(10)]
    public string? Language { get; set; }

    /// <summary>
    /// Pending, Completed, Failed
    /// </summary>
    [StringLength(50)]
    public string? ProcessingStatus { get; set; }

    [Column(TypeName = "text")]
    public string? ProcessingError { get; set; }

    public int SubjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UploadedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ProcessedAt { get; set; }

    [InverseProperty("Document")]
    public virtual ICollection<Conceptmap> Conceptmaps { get; set; } = new List<Conceptmap>();

    [InverseProperty("Document")]
    public virtual ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();

    [InverseProperty("Document")]
    public virtual ICollection<Mindmap> Mindmaps { get; set; } = new List<Mindmap>();

    [InverseProperty("Document")]
    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

    [InverseProperty("Document")]
    public virtual ICollection<Studysession> Studysessions { get; set; } = new List<Studysession>();

    [ForeignKey("SubjectId")]
    [InverseProperty("Documents")]
    public virtual Subject Subject { get; set; } = null!;

    [InverseProperty("Document")]
    public virtual ICollection<Summary> Summaries { get; set; } = new List<Summary>();
}
