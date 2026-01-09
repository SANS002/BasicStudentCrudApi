using Microsoft.AspNetCore.Mvc;
using BasicStudentCrudApi.Models;
using BasicStudentCrudApi.Db; 
namespace BasicStudentCrudApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase {

        private readonly ApplicationDbContext _db;
        public StudentController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create([FromBody] StudentModel student)
        {
            _db.Students.Add(student);
            _db.SaveChanges();
            return Ok(student);
        }

        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            List <StudentModel> Students = new List<StudentModel>();
            Students = _db.Students.ToList();
            return Ok(Students);
        }

        [HttpGet]
        [Route("GetById")]
        public IActionResult GetById(int id)
        {
            StudentModel student = _db.Students.FirstOrDefault(student => student.Id == id);
            return Ok(student);
        }

        [HttpPut]
        [Route("Update")]
        public IActionResult Update([FromBody] StudentModel student)
        {
            _db.Students.Update(student);
            _db.SaveChanges();
            return Ok(student);
        }


        [HttpDelete]
        [Route("Delete")]
        public IActionResult DeleteById(int id)
        {
            StudentModel student = _db.Students.FirstOrDefault(student => student.Id == id);
            _db.Students.Remove(student);
            _db.SaveChanges();
            return Ok(student);
        }
    }
    
        
}

