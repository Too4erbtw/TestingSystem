using System;
using System.Collections.Generic;
using System.Text;

namespace TestingSystem.Models
{
    class AttemptAnswer
    {
        public int Id { get; set; }
        public int AttemptId { get; set; }
        public virtual TestAttempt Attempt { get; set; }
        public int QuestionId { get; set; }
        public virtual Question Question { get; set; }
        public int? SelectedOptionId { get; set; }
        public virtual QuestionOption? SelectedOption { get; set; }
        public string? TextAnswer { get; set; }

    }
}
