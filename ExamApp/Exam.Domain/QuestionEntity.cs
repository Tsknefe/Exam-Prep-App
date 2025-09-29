using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Domain
{
    public class QuestionEntity
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";

        public int ExamId { get; set; }

    }
}
