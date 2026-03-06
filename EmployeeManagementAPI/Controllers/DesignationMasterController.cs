using EmployeeManagementAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public DesignationMasterController(EmployeeDbContext employeeDbContext)
        {
            this._employeeDbContext = employeeDbContext;
        }

        [HttpGet("getAllDesignations")]
        public IActionResult GetAllDesignations()
        {
            try
            {
                //var designations = _employeeDbContext.Designations.ToList();

                var designations = (from desig in _employeeDbContext.Designations
                                   join dept in _employeeDbContext.Departments
                                   on desig.departmentId equals dept.departmentId
                                   select new
                                   {
                                       desig.departmentId,
                                       desig.designationId,
                                       desig.designationName,
                                       dept.departmentName
                                   }).ToList();

                if (designations.Count == 0)
                    return Ok("No designations found");

                return Ok(designations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }


        [HttpPost("AddDesignation")]
        public IActionResult AddDesignation([FromBody] Designation designation)
        {
            try
            {
                if (designation == null)
                    return BadRequest("Invalid designation data");

                // Check whether department exists
                var departmentExists = _employeeDbContext.Departments
                    .Any(d => d.departmentId == designation.departmentId);

                if (!departmentExists)
                    return NotFound("Department not found with this departmentId");

                // Check whether designation already exists in same department
                bool exist = _employeeDbContext.Designations
                    .Any(d => d.designationName.ToLower() == designation.designationName.ToLower()
                           && d.departmentId == designation.departmentId);

                if (exist)
                    return Ok("Designation already exists in this department");

                _employeeDbContext.Designations.Add(designation);
                _employeeDbContext.SaveChanges();

                return Created("Designation added successfully", designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }


        [HttpPut("UpdateDesignation/{designationId}")]
        public IActionResult UpdateDesignation([FromBody] Designation designation, int designationId)
        {
            try
            {
                var designationAvailable = _employeeDbContext.Designations
                    .SingleOrDefault(d => d.designationId == designationId);

                if (designationAvailable == null)
                    return NotFound("Designation not found with this designationId");

                // Optional: check if department exists before updating
                var departmentExists = _employeeDbContext.Departments
                    .Any(d => d.departmentId == designation.departmentId);

                if (!departmentExists)
                    return NotFound("Department not found with this departmentId");

                designationAvailable.designationName = designation.designationName;
                designationAvailable.departmentId = designation.departmentId;

                _employeeDbContext.SaveChanges();

                return Created("Designation updated successfully", designationAvailable);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpDelete("DeleteDesignation/{id}")]
        public IActionResult DeleteDesignation(int id)
        {
            try
            {
                var designationAvailable = _employeeDbContext.Designations
                    .SingleOrDefault(d => d.designationId == id);

                if (designationAvailable == null)
                    return NotFound("Designation not found with this designationId");

                _employeeDbContext.Designations.Remove(designationAvailable);
                _employeeDbContext.SaveChanges();

                return Created("Designation deleted successfully", designationAvailable);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }
    }
}
