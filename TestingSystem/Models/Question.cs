using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using System.Text;
using TestingSystem.Models.Enums;

namespace TestingSystem.Models
{
    class Question
    {
        public int Id { get; set; }
        public QuestionsType Type { get; set; }
        public string Text { get; set; }
        public int Order { get; set; }
        public int TestId { get; set; }
        public virtual Test Test { get; set; }
        public virtual ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
        public virtual ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>(0);
    }
}
