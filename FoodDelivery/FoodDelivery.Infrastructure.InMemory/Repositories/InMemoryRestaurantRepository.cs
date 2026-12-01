using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище ресторанов в оперативной памяти
/// </summary>
public sealed class InMemoryRestaurantRepository()
    : InMemoryRepositoryBase<Restaurant>(x => x.Id, (x, id) => x.Id = id), IRestaurantRepository;