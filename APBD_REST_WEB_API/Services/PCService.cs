using APBD_REST_WEB_API.Data;
using APBD_REST_WEB_API.DTOs;
using APBD_REST_WEB_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_REST_WEB_API.Services;

public class PCService : IPCService
{
    private AppDbContext _context;

    public PCService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PCResponseItem>> GetAll()
    {
        var pcs = await _context.PCs
            .OrderBy(e => e.Id)
            .Select(e => new PCResponseItem
            {
                Id = e.Id,
                Name = e.Name,
                Weight = e.Weight,
                Warranty = e.Warranty,
                CreatedAt = e.CreatedAt,
                Stock = e.Stock
            }).ToListAsync();

        return pcs;
    }

    public async Task<PCDetailsResponse?> GetWithComponents(int id)
    {
        var details = await _context.PCs
            .Where(e => e.Id == id)
            .Select(e => new PCDetailsResponse
            {
                Id = e.Id,
                Name = e.Name,
                Weight = e.Weight,
                Warranty = e.Warranty,
                CreatedAt = e.CreatedAt,
                Stock = e.Stock,
                Components = e.PCComponents.Select(en => new PCComponentDetailsResponse
                {
                    Amount = en.Amount,
                    Component = new ComponentDetailsResponse
                    {
                        Code = en.Component.Code,
                        Name = en.Component.Name,
                        Description = en.Component.Description,
                        Manufacturer = new ComponentManufacturerDetailsResponse
                        {
                            Id = en.Component.ComponentManufacturer.Id,
                            Abbreviation = en.Component.ComponentManufacturer.Abbreviation,
                            FullName = en.Component.ComponentManufacturer.FullName,
                            FoundationDate = en.Component.ComponentManufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDetailsResponse
                        {
                            Id = en.Component.ComponentType.Id,
                            Abbreviation = en.Component.ComponentType.Abbreviation,
                            Name = en.Component.ComponentType.Name
                        }
                    }
                }).ToList()
            }).FirstOrDefaultAsync();

        return details;
    }

    public async Task<PCResponseItem> Create(CreatePCRequest request)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PCResponseItem
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> Update(int id, UpdatePCRequest request)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null) return false;

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}