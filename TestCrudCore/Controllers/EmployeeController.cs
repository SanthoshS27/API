using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TestCrudCore.Data;
using TestCrudCore.Models.Request;
using TestCrudCore.Models.Respones;

namespace TestCrudCore.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly DapperContext _dapperContext;

        public EmployeeController(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeCreateRequest employeeCreateRequest)
        {
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteScalarAsync<int>(
                "Sp_insert",
                new
                {
                    employeeCreateRequest.Name,
                    employeeCreateRequest.Age,
                    employeeCreateRequest.Address
                },
                commandType: CommandType.StoredProcedure
                );

            return Ok(new
            {
                Message = "Employee Created",
                Data = result
            });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(EmployeeUpdateRequest employeeUpdate)
        {
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(
                "Sp_Update",
                new
                {
                    employeeUpdate.Id,
                    employeeUpdate.Name,
                    employeeUpdate.Age,
                    employeeUpdate.Address
                },
                commandType: CommandType.StoredProcedure
                );
            return Ok(new
            {
                Message = "Employee Updated",
                Data = result
            });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteEmployee(int Id)
        {
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(
                "Sp_Delete",
                new
                {
                    Id = Id
                },
                commandType: CommandType.StoredProcedure
                );
            return Ok(new
            {
                Message = "Employee Deleted",
                Data = result
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployee(int PageNumber = 1, int PageSize = 10)
        {
            using var Connection = _dapperContext.CreateConnection();
            var result = await Connection.QueryAsync<EmployeeRespones>(
                "Sp_GetAll",
                new
                {
                    PageNumber = PageNumber,
                    PageSize = PageSize
                },
                commandType: CommandType.StoredProcedure
                );

            return Ok(new
            {
                Message = "Employee List",
                Data = result

            });
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetEmployeeById(int Id)
        {
            using var Connection = _dapperContext.CreateConnection();
            var result = await Connection.QueryFirstOrDefaultAsync<EmployeeRespones>(
                "Sp_GetById",
                new
                {
                    Id = Id
                },
                commandType: CommandType.StoredProcedure
                );
            return Ok(new
            {
                Message = "Employee Found",
                Data = result
            });
        }
    }
}
