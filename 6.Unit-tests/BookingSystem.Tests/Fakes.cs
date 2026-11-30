using System;
using System.Collections.Generic;
using NorbitPractice.BookingSystem;

namespace NorbitPractice.BookingSystem.Tests;

/// <summary>Хранит состояние мест без базы данных.</summary>
internal sealed class FakeEventRepository : IEventRepository
{
    /// <summary>Журнал вызовов.</summary>
    private readonly List<string> _calls;

    /// <summary>Признак существования мероприятия.</summary>
    public bool EventExists { get; set; } = true;

    /// <summary>Число свободных мест.</summary>
    public int AvailableSeats { get; set; } = 20;

    /// <summary>Число вызовов резервирования.</summary>
    public int ReserveCalls { get; private set; }

    /// <summary>Число вызовов освобождения.</summary>
    public int ReleaseCalls { get; private set; }

    /// <summary>Идентификатор при резервировании.</summary>
    public int ReservedEventId { get; private set; }

    /// <summary>Число зарезервированных мест.</summary>
    public int ReservedSeats { get; private set; }

    /// <summary>Идентификатор при освобождении.</summary>
    public int ReleasedEventId { get; private set; }

    /// <summary>Число освобождённых мест.</summary>
    public int ReleasedSeats { get; private set; }

    /// <summary>Создаёт тестовый репозиторий.</summary>
    public FakeEventRepository(List<string> calls)
    {
        _calls = calls;
    }

    /// <inheritdoc/>
    public bool Exists(int eventId)
    {
        _calls.Add(nameof(Exists));
        return EventExists;
    }

    /// <inheritdoc/>
    public int GetAvailableSeats(int eventId)
    {
        _calls.Add(nameof(GetAvailableSeats));
        return AvailableSeats;
    }

    /// <inheritdoc/>
    public void ReserveSeats(int eventId, int seatsCount)
    {
        _calls.Add(nameof(ReserveSeats));
        ReserveCalls++;
        ReservedEventId = eventId;
        ReservedSeats = seatsCount;
        AvailableSeats -= seatsCount;
    }

    /// <inheritdoc/>
    public void ReleaseSeats(int eventId, int seatsCount)
    {
        _calls.Add(nameof(ReleaseSeats));
        ReleaseCalls++;
        ReleasedEventId = eventId;
        ReleasedSeats = seatsCount;
        AvailableSeats += seatsCount;
    }
}

/// <summary>Сохраняет бронирование в памяти.</summary>
internal sealed class FakeBookingRepository : IBookingRepository
{
    /// <summary>Журнал вызовов.</summary>
    private readonly List<string> _calls;

    /// <summary>Количество вызовов сохранения.</summary>
    public int SaveCalls { get; private set; }

    /// <summary>Последнее сохранённое бронирование.</summary>
    public Booking? SavedBooking { get; private set; }

    /// <summary>Создаёт тестовый репозиторий.</summary>
    public FakeBookingRepository(List<string> calls)
    {
        _calls = calls;
    }

    /// <inheritdoc/>
    public void Save(Booking booking)
    {
        _calls.Add(nameof(Save));
        SaveCalls++;
        SavedBooking = booking;
    }
}

/// <summary>Имитирует платёжный шлюз без сети.</summary>
internal sealed class FakePaymentService : IPaymentService
{
    /// <summary>Журнал вызовов.</summary>
    private readonly List<string> _calls;

    /// <summary>Настраиваемый результат оплаты.</summary>
    public bool Result { get; set; } = true;

    /// <summary>Настраиваемое исключение оплаты.</summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>Количество вызовов оплаты.</summary>
    public int ChargeCalls { get; private set; }

    /// <summary>Последняя переданная сумма.</summary>
    public decimal LastAmount { get; private set; }

    /// <summary>Последний адрес клиента.</summary>
    public string? LastEmail { get; private set; }

    /// <summary>Создаёт тестовый платёжный сервис.</summary>
    public FakePaymentService(List<string> calls)
    {
        _calls = calls;
    }

    /// <inheritdoc/>
    public bool Charge(string customerEmail, decimal amount)
    {
        _calls.Add(nameof(Charge));
        ChargeCalls++;
        LastEmail = customerEmail;
        LastAmount = amount;

        if (ExceptionToThrow is Exception exception)
        {
            throw exception;
        }

        return Result;
    }
}

/// <summary>Возвращает фиксированное время.</summary>
internal sealed class FakeClock : IClock
{
    /// <summary>Журнал вызовов.</summary>
    private readonly List<string> _calls;

    /// <summary>Заданное время.</summary>
    private readonly DateTimeOffset _utcNow;

    /// <summary>Количество обращений к часам.</summary>
    public int ReadCalls { get; private set; }

    /// <summary>Создаёт тестовые часы.</summary>
    public FakeClock(List<string> calls, DateTimeOffset utcNow)
    {
        _calls = calls;
        _utcNow = utcNow;
    }

    /// <inheritdoc/>
    public DateTimeOffset UtcNow
    {
        get
        {
            _calls.Add(nameof(UtcNow));
            ReadCalls++;
            return _utcNow;
        }
    }
}

/// <summary>Возвращает фиксированный идентификатор.</summary>
internal sealed class FakeBookingIdGenerator :
    IBookingIdGenerator
{
    /// <summary>Журнал вызовов.</summary>
    private readonly List<string> _calls;

    /// <summary>Заданный идентификатор.</summary>
    private readonly Guid _id;

    /// <summary>Количество запросов идентификатора.</summary>
    public int CreateCalls { get; private set; }

    /// <summary>Создаёт тестовый генератор.</summary>
    public FakeBookingIdGenerator(List<string> calls, Guid id)
    {
        _calls = calls;
        _id = id;
    }

    /// <inheritdoc/>
    public Guid Create()
    {
        _calls.Add("CreateId");
        CreateCalls++;
        return _id;
    }
}
