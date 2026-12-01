using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет заказами на доставку еды и связывает их с клиентом и рестораном
/// </summary>
/// <param name="repository">Репозиторий заказов</param>
/// <param name="customerRepository">Репозиторий клиентов</param>
/// <param name="restaurantRepository">Репозиторий ресторанов</param>
public sealed class OrderService(
    IOrderRepository repository,
    ICustomerRepository customerRepository,
    IRestaurantRepository restaurantRepository) : IOrderService
{
    /// <summary>
    /// Возвращает все заказы из хранилища
    /// </summary>
    /// <returns>Список заказов</returns>
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Находит заказ по его идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Данные заказа</returns>
    public async Task<OrderDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Оформляет новый заказ и подставляет связанные сущности клиента и ресторана
    /// </summary>
    /// <param name="dto">Данные создаваемого заказа</param>
    /// <returns>Созданный заказ</returns>
    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        var customer = await customerRepository.GetByIdAsync(dto.CustomerId)
            ?? new Customer { Id = dto.CustomerId, Name = string.Empty, Phone = string.Empty, DeliveryAddress = string.Empty };
        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? new Restaurant { Id = dto.RestaurantId, Name = string.Empty, Address = string.Empty, WorkingHours = string.Empty };

        var entity = new Order
        {
            CustomerId = dto.CustomerId,
            RestaurantId = dto.RestaurantId,
            CourierId = dto.CourierId,
            Customer = customer,
            Restaurant = restaurant,
            DeliveryAddress = dto.DeliveryAddress,
            OrderTime = dto.OrderTime,
            DeliveryTime = dto.DeliveryTime,
            TotalAmount = dto.TotalAmount
        };

        await repository.AddAsync(entity);
        return Map(entity);
    }

    /// <summary>
    /// Обновляет параметры существующего заказа
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="dto">Новые данные заказа</param>
    /// <returns>Статус обновления заказа</returns>
    public async Task<bool> UpdateAsync(int id, CreateOrderDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;

        existing.CustomerId = dto.CustomerId;
        existing.RestaurantId = dto.RestaurantId;
        existing.CourierId = dto.CourierId;
        existing.DeliveryAddress = dto.DeliveryAddress;
        existing.OrderTime = dto.OrderTime;
        existing.DeliveryTime = dto.DeliveryTime;
        existing.TotalAmount = dto.TotalAmount;

        await repository.UpdateAsync(existing);
        return true;
    }

    /// <summary>
    /// Удаляет заказ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Статус удаления заказа</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        await repository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Формирует объект заказа из доменной сущности
    /// </summary>
    private static OrderDto Map(Order x) =>
        new(
            x.Id,
            x.CustomerId,
            x.RestaurantId,
            x.CourierId ?? 0,
            x.DeliveryAddress,
            x.OrderTime,
            x.DeliveryTime,
            x.TotalAmount);
}