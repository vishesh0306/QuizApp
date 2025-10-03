using Microsoft.EntityFrameworkCore;

namespace quizApp.Models.Entities
{
    
    public class QuizDbContext : DbContext
    {
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options)
        {
        }

        public DbSet<QuizQuestions> QuizQuestions { get; set; }
    }

}