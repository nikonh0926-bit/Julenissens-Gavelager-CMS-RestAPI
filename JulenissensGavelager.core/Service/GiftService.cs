using JulenissensGavelager.core.Model;
using JulenissensGaveLager.core.Repository;

namespace JulenissensGaveLager.Service;

public class GiftService(IGiftRepository repository)
{
    public async Task<List<Gift>> GetAllGiftsAsync()
    {
        return await repository.GetAllGiftsAsync();
    }

    public async Task<Gift?> GetGiftByIdAsync(Guid id)
    {
        return await repository.GetGiftByIdAsync(id);
    }

    public async Task<Gift> CreateGiftAsync(Gift gift)
    {
        return await repository.CreateGiftAsync(gift);
    }

    public async Task<Gift> UpdateGiftAsync(Guid oldGuid, Gift gift)
    {
        return await repository.UpdateGiftAsync(oldGuid, gift);
    }

    public async Task<bool> DeleteGiftAsync(Guid id)
    {
        return await repository.DeleteGiftAsync(id);
    }
}