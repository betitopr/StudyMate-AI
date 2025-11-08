using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("user")]
[Index("Email", Name = "Email", IsUnique = true)]
[Index("GoogleId", Name = "GoogleId", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// ID único de Google OAuth
    /// </summary>
    public string GoogleId { get; set; } = null!;

    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    public string? ProfilePicture { get; set; }

    /// <summary>
    /// Universidad, Secundaria, Profesional
    /// </summary>
    [StringLength(50)]
    public string? EducationLevel { get; set; }

    [StringLength(50)]
    public string? Role { get; set; }

    [StringLength(50)]
    public string? PlanType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastLoginAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastActivityAt { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Flashcardreview> Flashcardreviews { get; set; } = new List<Flashcardreview>();

    [InverseProperty("User")]
    public virtual ICollection<Quizattempt> Quizattempts { get; set; } = new List<Quizattempt>();

    [InverseProperty("User")]
    public virtual ICollection<Studysession> Studysessions { get; set; } = new List<Studysession>();

    [InverseProperty("User")]
    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
