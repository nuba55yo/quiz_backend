using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Quiz.Infrastructure.Persistence.Entities;

[Index("exam_version_id", "question_no", Name = "ix_questions_exam_no")]
[Index("exam_version_id", "question_no", Name = "questions_exam_version_id_question_no_key", IsUnique = true)]
public partial class question
{
    [Key]
    public Guid question_id { get; set; }

    public Guid exam_version_id { get; set; }

    public int question_no { get; set; }

    public string question_text { get; set; } = null!;

    [StringLength(20)]
    public string question_type { get; set; } = null!;

    public int score { get; set; }

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    [InverseProperty("question")]
    public virtual ICollection<attempt_answer> attempt_answers { get; set; } = new List<attempt_answer>();

    [ForeignKey("exam_version_id")]
    [InverseProperty("questions")]
    public virtual exam_version exam_version { get; set; } = null!;

    [InverseProperty("question")]
    public virtual ICollection<option> options { get; set; } = new List<option>();
}
