using JulenissensGavelager.core.Repository;
using JulenissensGavelager.core.Model;
using JulenissensGavelager.core.Service;
using Xunit;

namespace JulenissensGavelager.Tests;

public class GiftServiceTest
{
    private GiftService SetGiftService()
    {
        IGiftRepository repository = new FakeGiftRepository();

        repository.CreateGiftAsync(new Gift("Test Gift 1", 10.0, Guid.NewGuid())).Wait();
        repository.CreateGiftAsync(new Gift("Test Gift 2", 20.0, Guid.NewGuid())).Wait();
        repository.CreateGiftAsync(new Gift("Test Gift 3", 30.0, Guid.NewGuid())).Wait();

        GiftService service = new GiftService(repository);
        return service;
    }

    [Fact]
    public async Task GetGifts_Returns_All_Gifts()
    {
        // Arrange
        var service = SetGiftService();

        // Act
        var gifts = await service.GetAllGiftsAsync();

        // Assert
        Assert.Equal(3, gifts.Count);
    }

    [Fact]
    public async Task GetGiftById_Returns_Correct_Gift()
    {
        // Arrange
        var service = SetGiftService();
        var gifts = await service.GetAllGiftsAsync();
        var giftId = gifts.First().Id;

        // Act
        var gift = await service.GetGiftByIdAsync(giftId);

        // Assert
        Assert.NotNull(gift);
        Assert.Equal(giftId, gift.Id);
    }

    [Fact]
    public async Task CreateGift_Adds_New_Gift()
    {
        // Arrange
        var service = SetGiftService();
        var newGift = new Gift("New Test Gift", 40.0, Guid.NewGuid());

        // Act
        var createdGift = await service.CreateGiftAsync(newGift);
        var gifts = await service.GetAllGiftsAsync();

        // Assert
        Assert.Equal(4, gifts.Count);
        Assert.Contains(gifts, g => g.Id == createdGift.Id);
    }
    [Fact]
    public async Task UpdateGift_Updates_Existing_Gift()
    {
        // Arrange
        var service = SetGiftService();
        var gifts = await service.GetAllGiftsAsync();
        var giftToUpdate = gifts.First();
        var updatedGift = new Gift("Updated Test Gift", 50.0, Guid.NewGuid());

        // Act
        var result = await service.UpdateGiftAsync(giftToUpdate.Id, updatedGift);
        var updatedGifts = await service.GetAllGiftsAsync();

        // Assert
        Assert.Equal(3, updatedGifts.Count);
        Assert.Contains(updatedGifts, g => g.Id == updatedGift.Id);
        Assert.NotEqual(giftToUpdate.Name, updatedGift.Name);
    }
    [Fact]
    public async Task DeleteGift_Removes_Existing_Gift()
    {
        // Arrange
        var service = SetGiftService();
        var gifts = await service.GetAllGiftsAsync();
        var giftToDelete = gifts.First();

        // Act
        var result = await service.DeleteGiftAsync(giftToDelete.Id);
        var updatedGifts = await service.GetAllGiftsAsync();

        // Assert
        Assert.Equal(2, updatedGifts.Count);
        Assert.DoesNotContain(updatedGifts, g => g.Id == giftToDelete.Id);
    }
}