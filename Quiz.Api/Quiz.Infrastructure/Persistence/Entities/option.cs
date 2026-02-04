using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Quiz.Infrastructure.Persistence.Entities;

[Index("question_id", "option_no", Name = "ix_options_question_no")]
[Index("question_id", "option_no", Name = "options_question_id_option_no_key", IsUnique = true)]
public partial class option
{
    [Key]
    public Guid option_id { get; set; }

    public Guid question_id { get; set; }

    public int option_no { get; set; }

    [StringLength(500)]
    public string option_text { get; set; } = null!;

    public bool is_correct { get; set; }

    public DateTime created_at { get; set; }

    [InverseProperty("selected_option")]
    public virtual ICollection<attempt_answer> attempt_answers { get; set; } = new List<attempt_answer>();

    [ForeignKey("question_id")]
    [InverseProperty("options")]
    public virtual question question { get; set; } = null!;
}
