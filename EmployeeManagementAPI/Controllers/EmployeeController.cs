using EmployeeManagementAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public EmployeeController(EmployeeDbContext employeeDbContext)
        {
            this._employeeDbContext = employeeDbContext;
        }



        [HttpGet("GetAllEmployees")]
        public IActionResult GetAllEmployees()
        {
            try
            {
                var employees = (from emp in _employeeDbContext.Employees
                                 join des in _employeeDbContext.Designations
                                 on emp.designationId equals des.designationId
                                 join dept in _employeeDbContext.Departments
                                 on des.departmentId equals dept.departmentId
                                 select new
                                 {
                                     emp.employeeId,
                                     emp.name,
                                     emp.contactNo,
                                     emp.email,
                                     emp.city,
                                     
                                     emp.pincode,
                                     emp.altContactNo,
                                     emp.address,
                                     emp.role,
                                     emp.createdDate,
                                     emp.modifiedDate,

                                     // Joined fields
                                     des.designationName,
                                     dept.departmentName
                                 }).ToList(); ;

                if (!employees.Any())
                    return NotFound("No employees found");

                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpGet("GetEmployeeById/{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            try
            {
                var employee = (from emp in _employeeDbContext.Employees
                                join des in _employeeDbContext.Designations
                                on emp.designationId equals des.designationId
                                join dept in _employeeDbContext.Departments
                                on des.departmentId equals dept.departmentId
                                where emp.employeeId == id
                                select new
                                {
                                    emp.employeeId,
                                    emp.name,
                                    emp.contactNo,
                                    emp.email,
                                    emp.city,
                                    emp.state,
                                    emp.pincode,
                                    emp.altContactNo,
                                    emp.address,
                                    emp.role,
                                    emp.createdDate,
                                    emp.modifiedDate,

                                    des.designationName,
                                    dept.departmentName,
                                    des.designationId
                                }).FirstOrDefault();

                if (employee == null)
                    return NotFound($"Employee with ID {id} not found");

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }
        [HttpPost("Login")]
        public IActionResult EmployeeLogin([FromBody] EmployeeLoginDto loginDto)
        {
            try
            {
                if (loginDto == null ||
                    string.IsNullOrEmpty(loginDto.Email) ||
                    string.IsNullOrEmpty(loginDto.ContactNo))
                {
                    return BadRequest("Email and Contact Number are required");
                }

                var employee = _employeeDbContext.Employees
                    .FirstOrDefault(e =>
                        e.email.ToLower() == loginDto.Email.ToLower() &&
                        e.contactNo == loginDto.ContactNo);

                if (employee == null)
                    return Unauthorized(new { Message = "Invalid email or contact number" });

                return Ok(new
                {
                    Message = "Login successful",
                    Data = new
                    {
                        EmployeeId = employee.employeeId,
                        Name = employee.name,
                        Email = employee.email,
                        ContactNo = employee.contactNo,
                        DesignationId = employee.designationId,
                        Role = employee.role
                        
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpPost("AddEmployee")]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            try
            {
                if (employee == null)
                    return BadRequest("Invalid employee data");

                // Check unique contact number
                bool contactExists = _employeeDbContext.Employees
                    .Any(e => e.contactNo == employee.contactNo);

                if (contactExists)
                    return Conflict("Contact number already exists");

                // Check unique email
                bool emailExists = _employeeDbContext.Employees
                    .Any(e => e.email.ToLower() == employee.email.ToLower());

                if (emailExists)
                    return Conflict("Email already exists");

                employee.createdDate = DateTime.UtcNow;
                employee.modifiedDate = DateTime.UtcNow;

                _employeeDbContext.Employees.Add(employee);
                _employeeDbContext.SaveChanges();

                return Created("Employee added successfully", employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpPut("UpdateEmployee/{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            try
            {
                var existingEmployee = _employeeDbContext.Employees
                    .FirstOrDefault(e => e.employeeId == id);

                if (existingEmployee == null)
                    return NotFound("Employee not found");

                // Check unique contact (excluding current employee)
                bool contactExists = _employeeDbContext.Employees
                    .Any(e => e.contactNo == employee.contactNo && e.employeeId != id);

                if (contactExists)
                    return Conflict("Contact number already exists");

                // Check unique email
                bool emailExists = _employeeDbContext.Employees
                    .Any(e => e.email.ToLower() == employee.email.ToLower() && e.employeeId != id);

                if (emailExists)
                    return Conflict("Email already exists");

                existingEmployee.name = employee.name;
                existingEmployee.contactNo = employee.contactNo;
                existingEmployee.email = employee.email;
                existingEmployee.city = employee.city;
                existingEmployee.state = employee.state;
                existingEmployee.role = employee.role;
                existingEmployee.pincode = employee.pincode;
                existingEmployee.altContactNo = employee.altContactNo;
                existingEmployee.address = employee.address;
                existingEmployee.designationId = employee.designationId;
                existingEmployee.modifiedDate = DateTime.UtcNow;

                _employeeDbContext.SaveChanges();

                return Created("Employee updated successfully", existingEmployee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpDelete("DeleteEmployee/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                var employee = _employeeDbContext.Employees
                    .FirstOrDefault(e => e.employeeId == id);

                if (employee == null)
                    return NotFound("Employee not found");

                _employeeDbContext.Employees.Remove(employee);
                _employeeDbContext.SaveChanges();

                return Created("Employee deleted successfully", employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }


        [HttpGet("GetEmployeesAdvanced")]
        public IActionResult GetEmployeesAdvanced(
    string? search,
    string? sortBy = "name",
    string? sortOrder = "asc",
    int pageNumber = 1,
    int pageSize = 5)
        {
            try
            {
                var query = _employeeDbContext.Employees.AsQueryable();

                // 🔎 Filtering
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(e =>
                        e.name.Contains(search) ||
                        e.email.Contains(search) ||
                        e.city.Contains(search));
                }

                // 🔃 Sorting
                switch (sortBy.ToLower())
                {
                    case "name":
                        query = sortOrder.ToLower() == "desc"
                            ? query.OrderByDescending(e => e.name)
                            : query.OrderBy(e => e.name);
                        break;

                    case "createddate":
                        query = sortOrder.ToLower() == "desc"
                            ? query.OrderByDescending(e => e.createdDate)
                            : query.OrderBy(e => e.createdDate);
                        break;

                    default:
                        query = query.OrderBy(e => e.name);
                        break;
                }

                // 📄 Pagination
                var totalRecords = query.Count();

                var employees = query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(new
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = employees
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }




        // [HttpGet("GetEmployeesAdvancedSearch/{search?}/{departmentId?}/{designationId?}/{role?}")]
        [HttpGet("GetEmployeesAdvancedSearch")]
        public IActionResult GetEmployeesAdvancedSearch(
    string? search ,
    string? departmentId,
    string? designationId,
    string? role,
   // string? sortBy = "name",
  //  string? sortOrder = "asc",
    int pageNumber = 1,
    int pageSize = 10)
        {
            try
            {
                var query = from emp in _employeeDbContext.Employees
                            join des in _employeeDbContext.Designations
                                on emp.designationId equals des.designationId
                            join dept in _employeeDbContext.Departments
                                on des.departmentId equals dept.departmentId
                            select new
                            {
                                emp.employeeId,
                                emp.name,
                                emp.contactNo,
                                emp.email,
                                emp.city,
                                emp.pincode,
                                emp.altContactNo,
                                emp.address,
                                emp.role,
                                emp.createdDate,
                                emp.modifiedDate,
                                des.designationId,
                                des.designationName,
                                dept.departmentId,
                                dept.departmentName
                            };

                // 🔎 Search
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(x => x.name.Contains(search));
                }

                // 🏢 Department Filter
               // if (departmentId.HasValue && departmentId.Value > 0)
               if(!string.IsNullOrWhiteSpace(departmentId) && departmentId != "All")
                {
                    int deptId = Convert.ToInt32(departmentId);
                    query = query.Where(x => x.departmentId == deptId);
                }


                // 🎯 Designation Filter
               if (!string.IsNullOrWhiteSpace(designationId) && designationId != "All")
               {
                    int desId = Convert.ToInt32(designationId);
                    query = query.Where(x => x.designationId == desId);
                }

                // 👤 Role Filter
                if (!string.IsNullOrEmpty(role) && role != "All")
                {
                    query = query.Where(x => x.role == role);
                }

                // ↕ Sorting
                //switch (sortBy?.ToLower())
                //{
                //    case "name":
                //        query = sortOrder == "desc"
                //            ? query.OrderByDescending(x => x.name)
                //            : query.OrderBy(x => x.name);
                //        break;

                //    case "createddate":
                //        query = sortOrder == "desc"
                //            ? query.OrderByDescending(x => x.createdDate)
                //            : query.OrderBy(x => x.createdDate);
                //        break;

                //    default:
                //        query = query.OrderBy(x => x.name);
                //        break;
                //}

                // 📄 Pagination
                var totalRecords = query.Count();

                var data = query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                if (!data.Any())
                    return NotFound("No employees found");

                return Ok(new
                {
                    totalRecords,
                    pageNumber,
                    pageSize,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }

        [HttpPost("GetAllEmployeesBySearchList")]
        public IActionResult GetAllEmployeesBySearchList(List<string> searchList)
        {
            try
            {
                if (searchList == null || !searchList.Any())
                    return BadRequest("Search list cannot be empty");

                var employees = (from emp in _employeeDbContext.Employees
                                 join des in _employeeDbContext.Designations
                                    on emp.designationId equals des.designationId
                                 join dept in _employeeDbContext.Departments
                                    on des.departmentId equals dept.departmentId
                                 where searchList.Contains(emp.name)
                                 select new
                                 {
                                     emp.employeeId,
                                     emp.name,
                                     emp.contactNo,
                                     emp.email,
                                     emp.city,
                                     emp.pincode,
                                     emp.altContactNo,
                                     emp.address,
                                     emp.role,
                                     emp.createdDate,
                                     emp.modifiedDate,
                                     des.designationName,
                                     dept.departmentName
                                 }).ToList();

                if (!employees.Any())
                    return NotFound("No employees found");

                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error {ex.Message}");
            }
        }
    }
}
