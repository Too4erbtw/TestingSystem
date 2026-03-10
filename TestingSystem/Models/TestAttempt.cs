using System;
using System.Collections.Generic;
using System.Text;

namespace TestingSystem.Models
{
    class TestAttempt
    {
        public int Id { get; set; }
        public decimal Score {  get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int? UserId { get; set; }
        public int TestId { get; set; }
        public virtual Test Test { get; set; }
        public virtual User? User { get; set; }
        public virtual ICollection<AttemptAnswer> Answers { get; set; } = new List<AttemptAnswer>();
    }
}
