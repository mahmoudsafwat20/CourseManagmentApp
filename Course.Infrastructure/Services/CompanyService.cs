using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Interfaces;
using Course.Domain.Models;
using Course.Infrastructure.Extensions;
using CourseManagment.CORE.DTOs.Request;
using Mapster;
using System;
using System.Threading.Tasks;

namespace Course.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompanyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<int>> CreateCompanyAsync(CompanyDTO companyDto)
        {
            var company = companyDto.Adapt<Company>();
            company.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Companies.CreateAsync(company);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<int>.SuccessAsync(company.CompanyId);
        }

        public async Task<BaseResponse<Company>> GetCompanyByIdAsync(int id)
        {
            var company = await _unitOfWork.Companies.GetOneAsync(c => c.CompanyId == id);
            if (company == null)
                return await BaseResponse<Company>.FailureAsync("Company Not Found");

            return await BaseResponse<Company>.SuccessAsync(company);
        }

        public async Task<PaginatedResponse<Company>> GetAllCompaniesAsync(PaginatedRequest Request)
        {
            var query = _unitOfWork.Companies.GetQueryable();

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateCompanyAsync(CompanyDTO companyDTO)
        {
            var company = companyDTO.Adapt<Company>();
            _unitOfWork.Companies.Update(company);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Company Updated Successfully");
        }

        public async Task<BaseResponse<string>> DeleteCompanyAsync(int id)
        {
            var company = await _unitOfWork.Companies.GetOneAsync(c => c.CompanyId == id);
            if (company == null)
                return await BaseResponse<string>.FailureAsync("Company Not Found");

            _unitOfWork.Companies.Delete(company);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Company Deleted Successfully");
        }
    }
}