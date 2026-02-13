using Course.Domain.DTOs.Request;
using Course.Domain.Interfaces;
using CourseManagment.CORE.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Coures.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CompanyDTO dto)
            => Ok(await _companyService.CreateCompanyAsync(dto));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _companyService.GetCompanyByIdAsync(id));

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] PaginatedRequest request)
            => Ok(await _companyService.GetAllCompaniesAsync(request));

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CompanyDTO dto)
            => Ok(await _companyService.UpdateCompanyAsync(dto));

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _companyService.DeleteCompanyAsync(id));
    }
}