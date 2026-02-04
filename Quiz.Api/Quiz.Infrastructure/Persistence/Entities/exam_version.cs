using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Quiz.Infrastructure.Persistence.Entities;

[Index("exam_id", "version_no", Name = "exam_versions_exam_id_version_no_key", IsUnique = true)]
[Index("exam_id", "status", Name = "ix_exam_versions_exam_status")]
public partial class exam_version
{
    [Key]
    public Guid exam_version_id { get; set; }

    public Guid exam_id { get; set; }

    public int version_no { get; set; }

    [StringLength(20)]
    public string status { get; set; } = null!;

    public DateTime? published_at { get; set; }

    public DateTime created_at { get; set; }

    [InverseProperty("exam_version")]
    public virtual ICollection<attempt> attempts { get; set; } = new List<attempt>();

    [ForeignKey("exam_id")]
    [InverseProperty("exam_versions")]
    public virtual exam exam { get; set; } = null!;

    [InverseProperty("exam_version")]
    public virtual ICollection<question> questions { get; set; } = new List<question>();
}
