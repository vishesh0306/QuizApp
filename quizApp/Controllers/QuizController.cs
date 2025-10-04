using Microsoft.AspNetCore.Mvc;
using quizApp.Data;
using quizApp.Models.DTO;
using quizApp.Models.Entities;

namespace quizApp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class QuizController : ControllerBase
    {
        private readonly QuizDbContext dbContext;

        public QuizController(QuizDbContext context)
        {
            dbContext = context;
        }

        [HttpGet("questions")]
        public IActionResult GetQuestions()
        {
            var questions = dbContext.QuizQuestions.ToList();
            return Ok(questions);
        }


        [HttpPost("questions")]
        public IActionResult AddQuestion(QuizQuestionsDto questionDto)
        {
            var question = new QuizQuestions()
            {
                Id = Guid.NewGuid(),
                QuestionText = questionDto.QuestionText,
                OptionA = questionDto.OptionA,
                OptionB = questionDto.OptionB,
                OptionC = questionDto.OptionC,
                OptionD = questionDto.OptionD,
                CorrectOption = questionDto.CorrectOption
            };

            dbContext.QuizQuestions.Add(question);
            dbContext.SaveChanges();

            return Ok(question);

            // return CreatedAtAction(nameof(GetQuestions), new { id = question.Id }, question);
        }





    }
}