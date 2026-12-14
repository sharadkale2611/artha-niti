using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface ITenantService
{
    Task<List<TenantResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TenantResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<TenantResponseDto> CreateAsync(
        TenantCreateDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        int id,
        TenantUpdateDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<TenantResponseDto?> UploadLogoAsync(
    int id,
    IFormFile logo,
    CancellationToken cancellationToken = default);

    Task<OrganizationProfileResponseDto?> GetMyOrganizationAsync(
    CancellationToken cancellationToken = default);

    Task<OrganizationProfileResponseDto> CreateMyOrganizationAsync(
        OrganizationProfileCreateDto dto,
        CancellationToken cancellationToken = default);

    Task<OrganizationProfileResponseDto?> UpdateMyOrganizationAsync(
        OrganizationProfileUpdateDto dto,
        CancellationToken cancellationToken = default);
}

