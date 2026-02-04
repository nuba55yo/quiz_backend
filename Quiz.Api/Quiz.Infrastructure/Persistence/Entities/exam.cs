using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Quiz.Infrastructure.Persistence.Entities;

[Index("exam_code", Name = "exams_exam_code_key", IsUnique = true)]
public partial class exam
{
    [Key]
    public Guid exam_id { get; set; }

    [StringLength(50)]
    public string exam_code { get; set; } = null!;

    [StringLength(200)]
    public string title { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    [InverseProperty("exam")]
    public virtual ICollection<exam_version> exam_versions { get; set; } = new List<exam_version>();
}
