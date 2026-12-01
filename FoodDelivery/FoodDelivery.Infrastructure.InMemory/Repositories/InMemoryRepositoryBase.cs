namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Базовый репозиторий для хранения сущностей
/// </summary>
/// <typeparam name="T">Тип доменной сущности</typeparam>
/// <param name="getId">Функция получения идентификатора сущности</param>
/// <param name="setId">Действие присвоения нового идентификатора сущности</param>
public abstract class InMemoryRepositoryBase<T>(Func<T, int> getId, Action<T, int> setId)
    where T : class
{
    private readonly Lock _syncRoot = new();

    /// <summary>
    /// Внутренний список хранимых сущностей
    /// </summary>
    protected readonly List<T> Items = [];

    /// <summary>
    /// Возвращает все сущности из коллекции
    /// </summary>
    /// <returns>Список всех сущностей</returns>
    public Task<IReadOnlyList<T>> GetAllAsync()
    {
        lock (_syncRoot)
        {
            return Task.FromResult<IReadOnlyList<T>>([.. Items]);
        }
    }

    /// <summary>
    /// Находит сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность</returns>
    public Task<T?> GetByIdAsync(int id)
    {
        lock (_syncRoot)
        {
            return Task.FromResult(Items.FirstOrDefault(x => getId(x) == id));
        }
    }

    /// <summary>
    /// Добавляет сущность в коллекцию и назначает ей следующий идентификатор
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    /// <returns>Задача выполнения операции</returns>
    public Task AddAsync(T entity)
    {
        lock (_syncRoot)
        {
            var nextId = Items.Count == 0 ? 1 : Items.Max(getId) + 1;
            setId(entity, nextId);
            Items.Add(entity);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Обновляет данные существующей сущности в коллекции
    /// </summary>
    /// <param name="entity">Сущность с обновлёнными значениями</param>
    /// <returns>Задача выполнения операции</returns>
    public Task UpdateAsync(T entity)
    {
        lock (_syncRoot)
        {
            var id = getId(entity);
            var index = Items.FindIndex(x => getId(x) == id);
            if (index >= 0)
            {
                Items[index] = entity;
            }

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Удаляет сущность из коллекции по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности</param>
    /// <returns>Задача выполнения операции</returns>
    public Task DeleteAsync(int id)
    {
        lock (_syncRoot)
        {
            Items.RemoveAll(x => getId(x) == id);
            return Task.CompletedTask;
        }
    }
}