using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище курьеров в оперативной памяти
/// </summary>
public sealed class InMemoryCourierRepository()
    : InMemoryRepositoryBase<Courier>(x => x.Id, (x, id) => x.Id = id), ICourierRepository;