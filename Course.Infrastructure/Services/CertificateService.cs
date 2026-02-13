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
    public class CertificateService : ICertificateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public CertificateService(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<BaseResponse<Certificate>> GenerateCertificateAsync(string userId, int courseId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return await BaseResponse<Certificate>.FailureAsync("User not found");

            var existingCertificate = await _unitOfWork.Certificates.GetOneAsync(
                c => c.UserId == userId && c.CourseId == courseId);

            if (existingCertificate != null)
                return await BaseResponse<Certificate>.SuccessAsync(existingCertificate);

            var certificate = new Certificate
            {
                UserId = userId,
                CourseId = courseId,
                CertificateCode = GenerateCertificateCode(),
                GeneratedAt = DateTime.UtcNow,
                DownloadUrl = $"/api/certificates/download/{Guid.NewGuid()}"
            };

            await _unitOfWork.Certificates.CreateAsync(certificate);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<Certificate>.SuccessAsync(certificate);
        }

        public async Task<BaseResponse<Certificate>> GetCertificateByIdAsync(int certificateId)
        {
            var certificate = await _unitOfWork.Certificates.GetOneAsync(c => c.CertificateId == certificateId);
            if (certificate == null)
                return await BaseResponse<Certificate>.FailureAsync("Certificate Not Found");

            return await BaseResponse<Certificate>.SuccessAsync(certificate);
        }

        public async Task<PaginatedResponse<Certificate>> GetUserCertificatesAsync(string userId, PaginatedRequest Request)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var query = _unitOfWork.Certificates.GetQueryable(c => c.UserId == userId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<Certificate>> VerifyCertificateAsync(string certificateCode)
        {
            var certificate = await _unitOfWork.Certificates.GetOneAsync(c => c.CertificateCode == certificateCode);
            if (certificate == null)
                return await BaseResponse<Certificate>.FailureAsync("Certificate Not Found");

            return await BaseResponse<Certificate>.SuccessAsync(certificate);
        }

        public async Task<BaseResponse<string>> DeleteCertificateAsync(int id)
        {
            var certificate = await _unitOfWork.Certificates.GetOneAsync(c => c.CertificateId == id);
            if (certificate == null)
                return await BaseResponse<string>.FailureAsync("Certificate Not Found");

            _unitOfWork.Certificates.Delete(certificate);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Certificate Deleted Successfully");
        }

        public async Task<BaseResponse<string>> UpdateCertificateAsync(CertificateDTO certificateDTO)
        {
            var certificate = certificateDTO.Adapt<Certificate>();
            _unitOfWork.Certificates.Update(certificate);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Certificate Updated Successfully");
        }

        private string GenerateCertificateCode()
        {
            return $"CERT-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}