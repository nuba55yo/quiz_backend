using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Quiz.Infrastructure.Persistence.Entities;

[Index("attempt_id", "question_id", Name = "attempt_answers_attempt_id_question_id_key", IsUnique = true)]
[Index("attempt_id", Name = "ix_attempt_answers_attempt")]
[Index("question_id", Name = "ix_attempt_answers_question")]
public partial class attempt_answer
{
    [Key]
    public Guid attempt_answer_id { get; set; }

    public Guid attempt_id { get; set; }

    public Guid question_id { get; set; }

    public Guid selected_option_id { get; set; }

    public bool is_correct { get; set; }

    public int earned_score { get; set; }

    public DateTime answered_at { get; set; }

    [ForeignKey("attempt_id")]
    [InverseProperty("attempt_answers")]
    public virtual attempt attempt { get; set; } = null!;

    [ForeignKey("question_id")]
    [InverseProperty("attempt_answers")]
    public virtual question question { get; set; } = null!;

    [ForeignKey("selected_option_id")]
    [InverseProperty("attempt_answers")]
    public virtual option selected_option { get; set; } = null!;
}
