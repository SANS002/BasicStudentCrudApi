using Microsoft.AspNetCore.Mvc;
using BasicStudentCrudApi.Models;
using Microsoft.EntityFrameworkCore;
namespace BasicStudentCrudApi.Db
{
    public class ApplicationDbContext : DbContext {
        public ApplicationDbContext(DbContextOptions <ApplicationDbContext>options):base(options)
        {
            
        }

        public DbSet<StudentModel>Students{ get; set; }
    }

}