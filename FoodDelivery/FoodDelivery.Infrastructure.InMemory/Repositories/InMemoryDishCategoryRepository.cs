using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище категорий блюд в оперативной памяти
/// </summary>
public sealed class InMemoryDishCategoryRepository()
    : InMemoryRepositoryBase<DishCategory>(x => x.Id, (x, id) => x.Id = id), IDishCategoryRepository;