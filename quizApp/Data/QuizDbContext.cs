using Microsoft.EntityFrameworkCore;
using quizApp.Models.Entities;

namespace quizApp.Data
{
    
    public class QuizDbContext : DbContext
    {
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options)
        {
        }

        public DbSet<QuizQuestions> QuizQuestions { get; set; }
    }

}