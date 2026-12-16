using JulenissensGavelager.core.Model;

namespace JulenissensGavelager.core.Repository;

public interface IGiftRepository
{
    Task<List<Gift>> GetAllGiftsAsync();
    Task<Gift?> GetGiftByIdAsync(Guid id);
    Task<Gift> CreateGiftAsync(Gift gift);
    Task<Gift> UpdateGiftAsync(Guid oldGuid, Gift gift);
    Task<bool> DeleteGiftAsync(Guid id);
}