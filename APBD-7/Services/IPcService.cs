using APBD_7.DTOs;

namespace APBD_7.Services;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllAsync();
    Task<PcWithComponentsDto?> GetByIdWithComponentsAsync(int id);
    Task<PcDto> CreateAsync(PcCreateDto dto);
    Task<PcDto?> UpdateAsync(int id, PcUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
