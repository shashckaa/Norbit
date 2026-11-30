using System;
using System.Collections;
using System.Collections.Generic;

namespace NorbitPractice.Collections;

/// <summary>
/// Представляет универсальный стек на основе массива.
/// </summary>
/// <typeparam name="T">Тип элементов стека.</typeparam>
public class SmartStack<T> : IEnumerable<T>
{
    #region Поля и свойства

    /// <summary>
    /// Начальная ёмкость стека.
    /// </summary>
    private const int DefaultCapacity = 4;

    /// <summary>
    /// Массив для хранения элементов.
    /// </summary>
    private T[] _items;


    /// <summary>
    /// Количество элементов в стеке.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Ёмкость внутреннего массива.
    /// </summary>
    public int Capacity => _items.Length;

    #endregion

    #region Конструкторы

    /// <summary>
    /// Создаёт стек с ёмкостью 4 элемента.
    /// </summary>
    public SmartStack() : this(DefaultCapacity)
    {
    }

    /// <summary>
    /// Создаёт стек с указанной ёмкостью.
    /// </summary>
    /// <param name="capacity">Начальная ёмкость.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Передана отрицательная ёмкость.
    /// </exception>
    public SmartStack(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity),
                "Ёмкость не может быть отрицательной.");
        }

        _items = new T[capacity];
    }

    /// <summary>
    /// Создаёт стек из последовательности элементов.
    /// </summary>
    /// <param name="items">Исходная последовательность.</param>
    /// <exception cref="ArgumentNullException">
    /// Передана пустая ссылка.
    /// </exception>
    public SmartStack(IEnumerable<T> items) : this()
    {
        PushRange(items);
        Array.Resize(ref _items, Count);
    }

    #endregion

    #region Операции со стеком

    /// <summary>
    /// Добавляет элемент на вершину стека.
    /// </summary>
    /// <param name="item">Добавляемый элемент.</param>
    public void Push(T item)
    {
        if (Count == Capacity)
        {
            IncreaseCapacity();
        }

        _items[Count] = item;
        Count++;
    }

    /// <summary>
    /// Добавляет элементы последовательности в стек.
    /// Последний элемент становится вершиной.
    /// </summary>
    /// <param name="items">
    /// Добавляемая последовательность.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Передана пустая ссылка.
    /// </exception>
    public void PushRange(IEnumerable<T> items)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        foreach (T item in items)
        {
            Push(item);
        }
    }

    /// <summary>
    /// Удаляет и возвращает вершину стека.
    /// </summary>
    /// <returns>Удалённый элемент.</returns>
    /// <exception cref="InvalidOperationException">
    /// Стек не содержит элементов.
    /// </exception>
    public T Pop()
    {
        T item = Peek();
        Count--;
        _items[Count] = default!;

        return item;
    }

    /// <summary>
    /// Возвращает вершину без удаления.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">
    /// Стек не содержит элементов.
    /// </exception>
    public T Peek()
    {
        EnsureNotEmpty();

        return _items[Count - 1];
    }

    /// <summary>
    /// Проверяет наличие элемента в стеке.
    /// </summary>
    /// <param name="item">Искомый элемент.</param>
    /// <returns>Признак наличия элемента.</returns>
    public bool Contains(T item)
    {
        return Array.IndexOf(_items, item, 0, Count) >= 0;
    }


    /// <summary>
    /// Предоставляет доступ к элементу по глубине.
    /// </summary>
    /// <param name="depth">Глубина от вершины.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Глубина находится за границами стека.
    /// </exception>
    public T this[int depth]
    {
        get
        {
            return _items[GetArrayIndex(depth)];
        }

        set
        {
            _items[GetArrayIndex(depth)] = value;
        }
    }

    #endregion

    #region Перечисление элементов

    /// <summary>
    /// Перечисляет элементы от вершины к основанию.
    /// </summary>
    /// <returns>Обобщённый перечислитель.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        for (var index = Count - 1; index >= 0; index--)
        {
            yield return _items[index];
        }
    }

    /// <summary>
    /// Возвращает необобщённый перечислитель.
    /// </summary>
    /// <returns>Перечислитель элементов.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #endregion

    /// <summary>
    /// Увеличивает ёмкость внутреннего массива.
    /// </summary>
    private void IncreaseCapacity()
    {
        int newCapacity = Capacity == 0
            ? DefaultCapacity
            : checked(Capacity * 2);

        Array.Resize(ref _items, newCapacity);
    }

    #region Валидация

    /// <summary>
    /// Проверяет, что стек не пуст.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Стек не содержит элементов.
    /// </exception>
    private void EnsureNotEmpty()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }
    }

    /// <summary>
    /// Преобразует глубину в индекс внутреннего массива.
    /// </summary>
    /// <param name="depth">Глубина элемента.</param>
    /// <returns>Индекс элемента в массиве.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Глубина находится за границами стека.
    /// </exception>
    private int GetArrayIndex(int depth)
    {
        if (depth < 0 || depth >= Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(depth),
                "Глубина находится за границами стека.");
        }

        return Count - 1 - depth;
    }

    #endregion
}
