using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Models;
using CourseManagment.CORE.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Interfaces
{
    public interface ICompanyService
    {
        Task<BaseResponse<int>> CreateCompanyAsync(CompanyDTO companyDto);

        Task<BaseResponse<Company>> GetCompanyByIdAsync(int id);

        Task<PaginatedResponse<Company>> GetAllCompaniesAsync(PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateCompanyAsync(CompanyDTO companyDTO);

        Task<BaseResponse<string>> DeleteCompanyAsync(int id);
    }
}
