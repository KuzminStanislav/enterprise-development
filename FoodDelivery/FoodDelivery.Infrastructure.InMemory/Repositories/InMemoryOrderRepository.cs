using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище заказов в оперативной памяти
/// </summary>
public sealed class InMemoryOrderRepository()
    : InMemoryRepositoryBase<Order>(x => x.Id, (x, id) => x.Id = id), IOrderRepository;