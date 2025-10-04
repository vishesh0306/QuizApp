namespace quizApp.Models.DTO
{
    public class QuizQuestionsDto
    {
        public Guid Id { get; set; }
        public required string QuestionText { get; set; }
        public required string OptionA { get; set; }
        public required string OptionB { get; set; }
        public required string OptionC { get; set; }
        public required string OptionD { get; set; }
        public required string CorrectOption { get; set; }
    }
}