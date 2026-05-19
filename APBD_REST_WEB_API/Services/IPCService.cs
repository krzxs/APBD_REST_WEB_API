using APBD_REST_WEB_API.DTOs;

namespace APBD_REST_WEB_API.Services;

public interface IPCService
{
    Task<List<PCResponseItem>> GetAll();
    Task<PCDetailsResponse?> GetWithComponents(int id);
    Task<PCResponseItem> Create(CreatePCRequest request);
    Task<bool> Update(int id, UpdatePCRequest request);
    Task<bool> Delete(int id);
}