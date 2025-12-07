using Microsoft.AspNetCore.Mvc;
using RedisImplementation.Service;

namespace RedisImplementation.Controller;

[ApiController]
[Route("api/employees")]
public class EmployeeController(IEmployeeService employeeService, IEmailService emailService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await employeeService.GetAllEmployeesAsync();
        
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await employeeService.GetEmployeeByIdAsync(id);
        
        return Ok(result);
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendMail()
    {
        var response = await emailService.SendUsingSmtp();
        
        return Ok(response);
    }
}