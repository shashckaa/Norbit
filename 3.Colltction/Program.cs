using System;
using System.Collections;
using System.Collections.Generic;

namespace NorbitPractice.Collections;

/// <summary>
/// Проверяет работу умного стека.
/// </summary>
public static class Program
{
    /// <summary>
    /// Количество пройденных проверок.
    /// </summary>
    private static int s_passed;

    /// <summary>
    /// Запускает автоматические проверки.
    /// </summary>
    private static void Main()
    {
        CheckConstructors();
        CheckStackOperations();
        CheckIndexerAndEnumeration();
        CheckNullableAndEmptyStack();
        CheckSelfPushRange();
        CheckDeferredSequence();

        Console.WriteLine($"Всего пройдено: {s_passed}");
    }

    #region Проверки стека

    /// <summary>
    /// Проверяет конструкторы стека.
    /// </summary>
    private static void CheckConstructors()
    {
        var zero = new SmartStack<int>(0);
        var empty = new SmartStack<int>(Array.Empty<int>());
        var fromItems = new SmartStack<int>(new[] { 1, 2, 3 });

        var cases = new[]
        {
            (new SmartStack<int>(), 0, 4,
                "Конструктор без параметров"),
            (new SmartStack<int>(2), 0, 2, "Заданная ёмкость"),
            (zero, 0, 0, "Нулевая ёмкость"),
            (empty, 0, 0, "Пустая последовательность"),
            (fromItems, 3, 3, "Из последовательности")
        };

        foreach (var (stack, count, capacity, name) in cases)
        {
            Check(HasState(stack, count, capacity), name);
        }

        Sequence(fromItems, new[] { 3, 2, 1 },
            "Порядок конструктора");
        zero.Push(9);
        Check(zero.Peek() == 9 && zero.Count == 1 &&
            zero.Capacity > 0, "Добавление при нулевой ёмкости");
        empty.Push(1);
        Check(empty.Pop() == 1, "Push после пустой коллекции");
        Throws<ArgumentOutOfRangeException>(
            (() => new SmartStack<int>(-1),
                "Отрицательная ёмкость"));
        Throws<ArgumentNullException>(
            (() => new SmartStack<int>((IEnumerable<int>)null!),
                "Null в конструкторе"));
    }

    /// <summary>
    /// Проверяет добавление, удаление и поиск элементов.
    /// </summary>
    private static void CheckStackOperations()
    {
        var stack = new SmartStack<int>();

        for (var number = 1; number <= 4; number++)
        {
            stack.Push(number);
        }

        Check(HasState(stack, 4, 4), "Заполнение массива");
        stack.Push(5);
        Check(HasState(stack, 5, 8), "Удвоение ёмкости");
        Check(stack.Peek() == 5 && stack.Count == 5,
            "Peek не удаляет элемент");
        stack.PushRange(new[] { 6, 7, 8, 9 });
        Check(HasState(stack, 9, 16), "PushRange с расширением");
        Sequence(stack, new[] { 9, 8, 7, 6, 5, 4, 3, 2, 1 },
            "Порядок PushRange и IEnumerable<T>");
        stack.PushRange(Array.Empty<int>());
        Check(HasState(stack, 9, 16), "Пустой PushRange");
        Throws<ArgumentNullException>(
            (() => stack.PushRange(null!), "Null в PushRange"));
        int removed = stack.Pop();
        Check(removed == 9 && HasState(stack, 8, 16),
            "Pop без уменьшения ёмкости");
        CheckContains(stack, "Contains после удаления",
            (9, false), (1, true));
        CheckContains(stack, "Свободные ячейки не считаются",
            (0, false));
        stack.Push(0);
        CheckContains(stack, "Добавленное значение default",
            (0, true));
        stack.Pop();
    }

    /// <summary>
    /// Проверяет индексатор и необобщённый обход.
    /// </summary>
    private static void CheckIndexerAndEnumeration()
    {
        var stack = new SmartStack<int>(
            new[] { 1, 2, 3, 4, 5, 6, 7, 8 });

        Check(stack[0] == 8 && stack[7] == 1, "Индексатор");
        stack[0] = 80;
        Check(stack.Peek() == 80, "Изменение через индексатор");
        Throws<ArgumentOutOfRangeException>(
            (() => { _ = stack[-1]; }, "Отрицательная глубина"),
            (() => { _ = stack[stack.Count]; },
                "Граница чтения"),
            (() => stack[stack.Count] = 0, "Граница записи"));

        IEnumerator enumerator =
            ((IEnumerable)stack).GetEnumerator();
        Check(enumerator.MoveNext() &&
            object.Equals(enumerator.Current, 80),
            "IEnumerable");
        (enumerator as IDisposable)?.Dispose();
    }

    /// <summary>
    /// Проверяет пустой стек и ссылочные значения.
    /// </summary>
    private static void CheckNullableAndEmptyStack()
    {
        var stack = new SmartStack<string?>();
        CheckContains(stack, "Null в свободной ячейке",
            (null, false));
        stack.Push(null);
        stack.Push("test");
        CheckContains(stack, "Ссылочные типы и null",
            (null, true), ("test", true));
        stack.Pop();
        Check(stack.Pop() is null && !stack.Contains(null),
            "Удаление ссылочных значений");
        Throws<InvalidOperationException>(
            (() => stack.Pop(), "Pop пустого стека"),
            (() => stack.Peek(), "Peek пустого стека"));
        Throws<ArgumentOutOfRangeException>(
            (() => { _ = stack[0]; },
                "Индексатор пустого стека"));
        Sequence(stack, Array.Empty<string?>(),
            "Перечисление пустого стека");
    }

    /// <summary>
    /// Проверяет добавление стека в самого себя.
    /// </summary>
    private static void CheckSelfPushRange()
    {
        var stack = new SmartStack<int>(new[] { 1, 2, 3 });
        stack.PushRange(stack);
        Sequence(stack, new[] { 1, 2, 3, 3, 2, 1 },
            "PushRange самого стека");
        Check(HasState(stack, 6, 6),
            "Ёмкость при самодобавлении");
    }

    /// <summary>
    /// Проверяет однократный обход последовательности.
    /// </summary>
    private static void CheckDeferredSequence()
    {
        var calls = 0;
        IEnumerable<int> GetItems()
        {
            calls++;
            yield return 11;
            yield return 22;
        }

        var stack = new SmartStack<int>(GetItems());
        Check(calls == 1 && stack.Capacity == 2,
            "Однократный обход отложенной последовательности");
        stack.PushRange(GetItems());
        Check(calls == 2 && stack.Count == 4,
            "Однократный обход в PushRange");
        Sequence(stack, new[] { 22, 11, 22, 11 },
            "Порядок отложенной последовательности");
    }

    #endregion

    #region Общие методы проверок

    /// <summary>
    /// Сравнивает количество и ёмкость с ожидаемыми.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    /// <param name="stack">Проверяемый стек.</param>
    /// <param name="count">Ожидаемое количество.</param>
    /// <param name="capacity">Ожидаемая ёмкость.</param>
    /// <returns>Признак совпадения состояния.</returns>
    private static bool HasState<T>(
        SmartStack<T> stack, int count, int capacity)
    {
        return stack.Count == count &&
            stack.Capacity == capacity;
    }

    /// <summary>
    /// Проверяет результаты поиска нескольких элементов.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    /// <param name="stack">Проверяемый стек.</param>
    /// <param name="name">Название проверки.</param>
    /// <param name="cases">Элементы и результаты поиска.</param>
    private static void CheckContains<T>(
        SmartStack<T> stack, string name,
        params (T Item, bool Expected)[] cases)
    {
        foreach (var (item, expected) in cases)
        {
            if (stack.Contains(item) != expected)
            {
                Check(false, name);
            }
        }

        Check(true, name);
    }

    /// <summary>
    /// Проверяет условие и выводит результат.
    /// </summary>
    /// <param name="condition">Проверяемое условие.</param>
    /// <param name="name">Название проверки.</param>
    private static void Check(bool condition, string name)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"FAIL: {name}");
        }

        s_passed++;
        Console.WriteLine($"OK: {name}");
    }

    /// <summary>
    /// Проверяет несколько ожидаемых исключений одного типа.
    /// </summary>
    /// <typeparam name="TException">Тип исключения.</typeparam>
    /// <param name="cases">Действия и названия проверок.</param>
    private static void Throws<TException>(
        params (Action Action, string Name)[] cases)
        where TException : Exception
    {
        foreach (var (action, name) in cases)
        {
            try
            {
                action();
            }
            catch (TException exception)
            {
                Check(exception.GetType() == typeof(TException),
                    name);
                continue;
            }

            Check(false, name);
        }
    }

    /// <summary>
    /// Сравнивает последовательность с ожидаемым массивом.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    /// <param name="actual">Проверяемые элементы.</param>
    /// <param name="expected">Ожидаемые элементы.</param>
    /// <param name="name">Название проверки.</param>
    private static void Sequence<T>(
        IEnumerable<T> actual, T[] expected, string name)
    {
        var index = 0;
        foreach (T item in actual)
        {
            if (index >= expected.Length ||
                !object.Equals(item, expected[index]))
            {
                Check(false, name);
            }

            index++;
        }

        Check(index == expected.Length, name);
    }

    #endregion
}
