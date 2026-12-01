using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище блюд в оперативной памяти
/// </summary>
public sealed class InMemoryDishRepository()
    : InMemoryRepositoryBase<Dish>(x => x.Id, (x, id) => x.Id = id), IDishRepository;