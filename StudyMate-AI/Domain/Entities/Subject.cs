using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudyMate_AI.Domain.Entities;

[Table("subject")]
[Index("OrderIndex", Name = "idx_order")]
[Index("UserId", Name = "idx_user_id")]
public partial class Subject
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    /// <summary>
    /// Código hexadecimal: #3B82F6
    /// </summary>
    [StringLength(20)]
    public string? Color { get; set; }

    /// <summary>
    /// Emoji o nombre de icono
    /// </summary>
    [StringLength(50)]
    public string? Icon { get; set; }

    public int? OrderIndex { get; set; }

    public int UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    public bool? IsArchived { get; set; }

    [InverseProperty("Subject")]
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    [ForeignKey("UserId")]
    [InverseProperty("Subjects")]
    public virtual User User { get; set; } = null!;
}
