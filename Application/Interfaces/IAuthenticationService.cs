using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Google.Apis.Auth;

namespace Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<GoogleJsonWebSignature.Payload?> ValidateGoogleAuthenticationToken(string token);
        Task<MetaUserDto?> ValidateMetaAuthenticationToken(string token);
        string GenerateJwtToken(int userId);
    }
}
