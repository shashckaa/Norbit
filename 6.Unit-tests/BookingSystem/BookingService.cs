using System;

namespace NorbitPractice.BookingSystem;

#region Модели

/// <summary>
/// Статус бронирования.
/// </summary>
public enum BookingStatus
{
    /// <summary>Оплата подтверждена.</summary>
    Confirmed,

    /// <summary>В оплате отказано.</summary>
    PaymentFailed
}

/// <summary>
/// Запрос на бронирование мест.
/// </summary>
/// <param name="EventId">Идентификатор мероприятия.</param>
/// <param name="CustomerEmail">Почта клиента.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="PricePerSeat">Цена одного места.</param>
public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);

/// <summary>
/// Результат бронирования.
/// </summary>
/// <param name="Id">Идентификатор бронирования.</param>
/// <param name="EventId">Идентификатор мероприятия.</param>
/// <param name="CustomerEmail">Почта клиента.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="TotalAmount">Общая стоимость.</param>
/// <param name="CreatedAt">Время создания.</param>
/// <param name="Status">Статус бронирования.</param>
public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);

#endregion

#region Интерфейсы зависимостей

/// <summary>
/// Предоставляет доступ к мероприятиям и местам.
/// </summary>
public interface IEventRepository
{
    /// <summary>Проверяет существование мероприятия.</summary>
    bool Exists(int eventId);

    /// <summary>Возвращает число свободных мест.</summary>
    int GetAvailableSeats(int eventId);

    /// <summary>Резервирует места.</summary>
    void ReserveSeats(int eventId, int seatsCount);

    /// <summary>Освобождает зарезервированные места.</summary>
    void ReleaseSeats(int eventId, int seatsCount);
}

/// <summary>
/// Предоставляет возможность сохранить бронирование.
/// </summary>
public interface IBookingRepository
{
    /// <summary>Сохраняет бронирование.</summary>
    void Save(Booking booking);
}

/// <summary>
/// Выполняет оплату.
/// </summary>
public interface IPaymentService
{
    /// <summary>Списывает указанную сумму с клиента.</summary>
    bool Charge(string customerEmail, decimal amount);
}

/// <summary>
/// Предоставляет время независимо от системных часов.
/// </summary>
public interface IClock
{
    /// <summary>Текущее время UTC.</summary>
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// Генерирует идентификаторы бронирований.
/// </summary>
public interface IBookingIdGenerator
{
    /// <summary>Создаёт идентификатор бронирования.</summary>
    Guid Create();
}

#endregion

/// <summary>
/// Выполняет бронирование мест и обработку оплаты.
/// </summary>
public sealed class BookingService
{
    /// <summary>Репозиторий мероприятий.</summary>
    private readonly IEventRepository _eventRepository;

    /// <summary>Репозиторий бронирований.</summary>
    private readonly IBookingRepository _bookingRepository;

    /// <summary>Платёжный сервис.</summary>
    private readonly IPaymentService _paymentService;

    /// <summary>Источник времени.</summary>
    private readonly IClock _clock;

    /// <summary>Генератор идентификаторов.</summary>
    private readonly IBookingIdGenerator _idGenerator;

    /// <summary>
    /// Максимальное число мест в бронировании.
    /// </summary>
    private const int MaxSeatsCount = 10;

    /// <summary>
    /// Инициализирует сервис с переданными зависимостями.
    /// </summary>
    /// <param name="eventRepository">Мероприятия.</param>
    /// <param name="bookingRepository">Бронирования.</param>
    /// <param name="paymentService">Оплата.</param>
    /// <param name="clock">Источник времени.</param>
    /// <param name="idGenerator">Генератор ID.</param>
    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        ArgumentNullException.ThrowIfNull(eventRepository);
        ArgumentNullException.ThrowIfNull(bookingRepository);
        ArgumentNullException.ThrowIfNull(paymentService);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(idGenerator);

        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>
    /// Создаёт бронирование и выполняет оплату.
    /// </summary>
    /// <param name="request">Запрос на бронирование.</param>
    /// <returns>Результат бронирования.</returns>
    public Booking CreateBooking(BookingRequest request)
    {
        ValidateRequest(request);
        ValidateAvailability(request);

        decimal totalAmount =
            request.SeatsCount * request.PricePerSeat;
        Guid id = _idGenerator.Create();
        DateTimeOffset createdAt = _clock.UtcNow;

        _eventRepository.ReserveSeats(
            request.EventId, request.SeatsCount);

        BookingStatus status = ChargePayment(
            request, totalAmount);

        var booking = new Booking(
            id,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            status);

        _bookingRepository.Save(booking);

        return booking;
    }

    /// <summary>
    /// Выполняет оплату и компенсирует неудачную попытку.
    /// </summary>
    /// <param name="request">Запрос на бронирование.</param>
    /// <param name="totalAmount">Сумма оплаты.</param>
    /// <returns>Статус бронирования.</returns>
    private BookingStatus ChargePayment(
        BookingRequest request, decimal totalAmount)
    {
        bool paymentSucceeded;

        try
        {
            paymentSucceeded = _paymentService.Charge(
                request.CustomerEmail, totalAmount);
        }
        catch
        {
            ReleaseReservedSeats(request);
            throw;
        }

        if (!paymentSucceeded)
        {
            ReleaseReservedSeats(request);
        }

        return paymentSucceeded
            ? BookingStatus.Confirmed
            : BookingStatus.PaymentFailed;
    }

    /// <summary>
    /// Освобождает места при неудачной оплате.
    /// </summary>
    /// <param name="request">Исходный запрос.</param>
    private void ReleaseReservedSeats(BookingRequest request)
    {
        _eventRepository.ReleaseSeats(
            request.EventId, request.SeatsCount);
    }

    #region Валидация

    /// <summary>
    /// Проверяет существование мероприятия и остаток мест.
    /// </summary>
    /// <param name="request">Проверяемый запрос.</param>
    private void ValidateAvailability(BookingRequest request)
    {
        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException(
                "Мероприятие не существует.");
        }

        int availableSeats = _eventRepository
            .GetAvailableSeats(request.EventId);

        if (availableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException(
                "Недостаточно свободных мест.");
        }
    }

    /// <summary>
    /// Проверяет корректность запроса до внешних вызовов.
    /// </summary>
    /// <param name="request">Проверяемый запрос.</param>
    private static void ValidateRequest(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        CheckIsPositive(
            request.EventId, nameof(request.EventId),
            "Идентификатор должен быть положительным.");

        if (string.IsNullOrWhiteSpace(request.CustomerEmail) ||
            !request.CustomerEmail.Contains('@'))
        {
            throw new ArgumentException(
                "Некорректная электронная почта.",
                nameof(request.CustomerEmail));
        }

        if (request.SeatsCount < 1 ||
            request.SeatsCount > MaxSeatsCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.SeatsCount),
                "Число мест должно быть от 1 до 10.");
        }

        CheckIsPositive(
            request.PricePerSeat, nameof(request.PricePerSeat),
            "Цена места должна быть положительной.");
    }

    /// <summary>Проверяет положительность значения.</summary>
    /// <param name="value">Проверяемое значение.</param>
    /// <param name="parameterName">Имя параметра.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    private static void CheckIsPositive(
        decimal value, string parameterName, string message)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName, message);
        }
    }

    #endregion
}
