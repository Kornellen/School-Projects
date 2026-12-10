using System;
using System.Collections.Generic;
using System.Text;

namespace _09_mobilne.Models
{
    public class Question
    {
        public required string Content { get; set; }
        public required string[] Answers { get; set; }
        public int CorrectAnswerIdx { get; set; }
    }
}
