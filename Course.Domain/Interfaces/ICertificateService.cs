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
    public interface ICertificateService
    {
        Task<BaseResponse<Certificate>> GenerateCertificateAsync(string userId, int courseId);
        Task<BaseResponse<Certificate>> GetCertificateByIdAsync(int certificateId);
        Task<PaginatedResponse<Certificate>> GetUserCertificatesAsync(string userId, PaginatedRequest Request);
        Task<BaseResponse<Certificate>> VerifyCertificateAsync(string certificateCode);
        Task<BaseResponse<string>> DeleteCertificateAsync(int id);
        Task<BaseResponse<string>> UpdateCertificateAsync(CertificateDTO certificateDTO);
    }
}
