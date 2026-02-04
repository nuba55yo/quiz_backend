using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Quiz.Infrastructure.Persistence.Entities;

[Index("exam_version_id", "submitted_at", Name = "ix_attempts_exam_submitted")]
[Index("full_name", Name = "ix_attempts_full_name")]
public partial class attempt
{
    [Key]
    public Guid attempt_id { get; set; }

    public Guid exam_version_id { get; set; }

    [StringLength(200)]
    public string full_name { get; set; } = null!;

    public int total_questions { get; set; }

    public int total_score { get; set; }

    public DateTime started_at { get; set; }

    public DateTime? submitted_at { get; set; }

    public int? duration_seconds { get; set; }

    [StringLength(50)]
    public string? client_ip { get; set; }

    [StringLength(255)]
    public string? user_agent { get; set; }

    [InverseProperty("attempt")]
    public virtual ICollection<attempt_answer> attempt_answers { get; set; } = new List<attempt_answer>();

    [ForeignKey("exam_version_id")]
    [InverseProperty("attempts")]
    public virtual exam_version exam_version { get; set; } = null!;
}
