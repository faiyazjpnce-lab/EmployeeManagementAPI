using EmployeeManagementAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public DepartmentMasterController(EmployeeDbContext employeeDbContext)
        {
            this._employeeDbContext = employeeDbContext;
        }

        [HttpGet("getAllDepartments")]
        public IActionResult GetAllDepartments()
        {
            try
            {
                var depts = _employeeDbContext.Departments.ToList();
                if (depts.Count == 0)
                    return Ok("No employees found");
                return Ok(depts);
            }
            catch (Exception ex)
            {
                //  return StatusCode(500, "Internal server error " +ex.Message);
                return StatusCode(500, $"Internal server error {ex.Message}");
            }

        }

        [HttpPost("AddDepartment")]
        public IActionResult AddDepartment([FromBody] Department department)
        {
            try
            {
                if (department == null)
                    return BadRequest("Invalid department data");

                //check whether department name is already existed or not
                bool exist = _employeeDbContext.Departments.Any(d => d.departmentName.ToLower() == department.departmentName.ToLower());
                if (exist)
                    return Ok("Department already exist");
                _employeeDbContext.Departments.Add(department);
                _employeeDbContext.SaveChanges();
                return Created("Department added successfully",department);
            }
            catch (Exception ex) {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }

        }

        [HttpPut("UpdateDepartment/{departmentId}")]
        public IActionResult UpdateDepartment([FromBody] Department department, int departmentId)
        {
            try
            {
                //first need to find whether department with the said deptid is available or not to update
                var departmentAvailable = _employeeDbContext.Departments.SingleOrDefault(d => d.departmentId == departmentId);
                if (departmentAvailable == null)
                    return NotFound("Department not found with this departmenId");
                departmentAvailable.departmentName = department.departmentName;
                departmentAvailable.isActive = department.isActive;
                _employeeDbContext.SaveChanges();
                return Created("Department updated successfully",departmentAvailable);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpDelete("DeleteDepartment/{id}")]
        public IActionResult DeleteDepartment(int id)
        {
            try
            {
                //first need to find whether department with the said deptid is available or not to update
                var departmentAvailable = _employeeDbContext.Departments.SingleOrDefault(d => d.departmentId == id);
                if (departmentAvailable == null)
                    return NotFound("Department not found with this departmenId");
                _employeeDbContext.Departments.Remove(departmentAvailable);
                _employeeDbContext.SaveChanges();
                return Created("Department deleted successfully",departmentAvailable);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }


    }
}
    