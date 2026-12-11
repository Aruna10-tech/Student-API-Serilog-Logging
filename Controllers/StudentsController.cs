
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // Sample student records
        private static readonly List<Student> students = new List<Student>
        {
            new Student { StudentId = 1, Name = "Arun", Department = "CSE" },
            new Student { StudentId = 2, Name = "Priya", Department = "IT" },
            new Student { StudentId = 3, Name = "Kumar", Department = "ECE" }
        };

        // GET: api/students
        [HttpGet]
        public ActionResult<List<Student>> GetAllStudents()
        {
            _logger.LogInformation("All students retrieved successfully");
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            try
            {
                var student = students.FirstOrDefault(
                    s => s.StudentId == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found", id);

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving student ID {StudentId}", id);

                return StatusCode(500, "Internal Server Error");
            }
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            try
            {
                if (student.StudentId <= 0 ||
                    string.IsNullOrWhiteSpace(student.Name) ||
                    string.IsNullOrWhiteSpace(student.Department))
                {
                    return BadRequest("Valid student details are required");
                }

                if (students.Any(s => s.StudentId == student.StudentId))
                {
                    _logger.LogWarning(
                        "Duplicate student ID {StudentId}", student.StudentId);

                    return Conflict("Student ID already exists");
                }

                students.Add(student);

                _logger.LogInformation(
                    "Student with ID {StudentId} added successfully",
                    student.StudentId);

                return CreatedAtAction(
                    nameof(GetStudent),
                    new { id = student.StudentId },
                    student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding student");
                return StatusCode(500, "Internal Server Error");
            }
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            try
            {
                var student = students.FirstOrDefault(
                    s => s.StudentId == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} not found for update", id);

                    return NotFound("Student not found");
                }

                if (string.IsNullOrWhiteSpace(updatedStudent.Name) ||
                    string.IsNullOrWhiteSpace(updatedStudent.Department))
                {
                    return BadRequest("Valid student details are required");
                }

                student.Name = updatedStudent.Name;
                student.Department = updatedStudent.Department;

                _logger.LogInformation(
                    "Student with ID {StudentId} updated successfully", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating student ID {StudentId}", id);

                return StatusCode(500, "Internal Server Error");
            }
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            try
            {
                var student = students.FirstOrDefault(
                    s => s.StudentId == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} not found for deletion", id);

                    return NotFound("Student not found");
                }

                students.Remove(student);

                _logger.LogInformation(
                    "Student with ID {StudentId} deleted successfully", id);

                return Ok("Student deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting student ID {StudentId}", id);

                return StatusCode(500, "Internal Server Error");
            }
        }

        // GET: api/students/error-demo
        [HttpGet("error-demo")]
        public IActionResult ErrorDemo()
        {
            try
            {
                throw new InvalidOperationException(
                    "Simulated unexpected error");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error occurred in ErrorDemo");

                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}
