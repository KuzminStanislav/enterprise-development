using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище клиентов в оперативной памяти
/// </summary>
public sealed class InMemoryCustomerRepository()
	: InMemoryRepositoryBase<Customer>(x => x.Id, (x, id) => x.Id = id), ICustomerRepository;