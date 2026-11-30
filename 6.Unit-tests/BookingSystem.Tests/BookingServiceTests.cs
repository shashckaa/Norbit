using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NorbitPractice.BookingSystem;

namespace NorbitPractice.BookingSystem.Tests;

/// <summary>
/// Проверяет поведение сервиса бронирования.
/// </summary>
[TestClass]
public sealed class BookingServiceTests
{
    /// <summary>
    /// Фиксированный идентификатор мероприятия.
    /// </summary>
    private const int EventId = 7;

    /// <summary>Фиксированный адрес клиента.</summary>
    private const string Email = "customer@example.com";

    /// <summary>
    /// Фиксированный идентификатор бронирования.
    /// </summary>
    private static readonly Guid s_bookingId =
        Guid.Parse("12345678-1234-1234-1234-123456789abc");

    /// <summary>Фиксированное время бронирования.</summary>
    private static readonly DateTimeOffset s_createdAt =
        new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

    /// <summary>Журнал вызовов зависимостей.</summary>
    private List<string> _calls = null!;

    /// <summary>Подмена репозитория мероприятий.</summary>
    private FakeEventRepository _eventRepository = null!;

    /// <summary>Подмена репозитория бронирований.</summary>
    private FakeBookingRepository _bookingRepository = null!;

    /// <summary>Подмена платёжного сервиса.</summary>
    private FakePaymentService _paymentService = null!;

    /// <summary>Подмена источника времени.</summary>
    private FakeClock _clock = null!;

    /// <summary>Подмена генератора идентификаторов.</summary>
    private FakeBookingIdGenerator _idGenerator = null!;

    /// <summary>Тестируемый сервис.</summary>
    private BookingService _service = null!;

    /// <summary>
    /// Создаёт независимые зависимости для теста.
    /// </summary>
    [TestInitialize]
    public void Setup()
    {
        _calls = new List<string>();
        _eventRepository = new FakeEventRepository(_calls);
        _bookingRepository = new FakeBookingRepository(_calls);
        _paymentService = new FakePaymentService(_calls);
        _clock = new FakeClock(_calls, s_createdAt);
        _idGenerator = new FakeBookingIdGenerator(
            _calls, s_bookingId);

        _service = new BookingService(
            _eventRepository,
            _bookingRepository,
            _paymentService,
            _clock,
            _idGenerator);
    }

    #region Сценарии бронирования

    /// <summary>
    /// Проверяет результат успешной и неуспешной оплаты.
    /// </summary>
    /// <param name="paymentSucceeded">Результат оплаты.</param>
    /// <param name="expectedStatus">Ожидаемый статус.</param>
    [DataTestMethod]
    [DataRow(true, BookingStatus.Confirmed)]
    [DataRow(false, BookingStatus.PaymentFailed)]
    public void CreateBooking_PaymentResult_ReturnsBooking(
        bool paymentSucceeded, BookingStatus expectedStatus)
    {
        // Arrange.
        _paymentService.Result = paymentSucceeded;
        BookingRequest request = CreateRequest();
        var expected = new Booking(
            s_bookingId, EventId, Email, 2, 1000m,
            s_createdAt, expectedStatus);

        // Act.
        Booking result = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(expected, result);
        AssertPaymentAttempt(!paymentSucceeded, result);
    }

    /// <summary>
    /// Проверяет повторный выброс исходной ошибки оплаты.
    /// </summary>
    [TestMethod]
    public void
        CreateBooking_ChargeThrows_ReleasesWithoutSaving()
    {
        // Arrange.
        var expected = new InvalidOperationException(
            "Ошибка платёжного сервиса.");
        _paymentService.ExceptionToThrow = expected;
        BookingRequest request = CreateRequest();

        // Act.
        InvalidOperationException actual =
            Assert.ThrowsException<InvalidOperationException>(
                () => _service.CreateBooking(request));

        // Assert.
        Assert.AreSame(expected, actual);
        AssertPaymentAttempt(released: true, booking: null);
    }

    /// <summary>
    /// Проверяет отсутствие мероприятия или свободных мест.
    /// </summary>
    /// <param name="eventExists">Наличие события.</param>
    /// <param name="availableSeats">Свободные места.</param>
    [DataTestMethod]
    [DataRow(false, 20)]
    [DataRow(true, 1)]
    public void CreateBooking_Unavailable_ThrowsWithoutBooking(
        bool eventExists, int availableSeats)
    {
        // Arrange.
        _eventRepository.EventExists = eventExists;
        _eventRepository.AvailableSeats = availableSeats;
        BookingRequest request = CreateRequest();

        // Act.
        Assert.ThrowsException<InvalidOperationException>(
            () => _service.CreateBooking(request));

        // Assert.
        string[] expectedCalls = eventExists
            ? ["Exists", "GetAvailableSeats"]
            : ["Exists"];

        AssertNoBookingActions(expectedCalls);
        Assert.AreEqual(
            availableSeats, _eventRepository.AvailableSeats);
    }

    #endregion

    #region Валидация запроса

    /// <summary>Проверяет недопустимое число мест.</summary>
    /// <param name="seatsCount">Количество мест.</param>
    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeats_ThrowsBeforeCalls(
        int seatsCount)
    {
        // Arrange.
        BookingRequest request = CreateRequest() with
        {
            SeatsCount = seatsCount
        };

        // Act, Assert.
        AssertRejected<ArgumentOutOfRangeException>(request);
    }

    /// <summary>Проверяет отсутствие запроса.</summary>
    [TestMethod]
    public void CreateBooking_NullRequest_ThrowsBeforeCalls()
    {
        // Arrange.
        BookingRequest request = null!;

        // Act, Assert.
        AssertRejected<ArgumentNullException>(request);
    }

    /// <summary>Проверяет недопустимый идентификатор.</summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void CreateBooking_InvalidEventId_ThrowsBeforeCalls(
        int eventId)
    {
        // Arrange.
        BookingRequest request = CreateRequest() with
        {
            EventId = eventId
        };

        // Act, Assert.
        AssertRejected<ArgumentOutOfRangeException>(request);
    }

    /// <summary>Проверяет недопустимый адрес почты.</summary>
    /// <param name="email">Проверяемый адрес.</param>
    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("invalid-email")]
    [DataRow(null)]
    public void CreateBooking_InvalidEmail_ThrowsBeforeCalls(
        string? email)
    {
        // Arrange.
        BookingRequest request = CreateRequest() with
        {
            CustomerEmail = email!
        };

        // Act, Assert.
        AssertRejected<ArgumentException>(request);
    }

    /// <summary>Проверяет недопустимую цену.</summary>
    /// <param name="price">Проверяемая цена.</param>
    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void CreateBooking_InvalidPrice_ThrowsBeforeCalls(
        int price)
    {
        // Arrange.
        BookingRequest request = CreateRequest() with
        {
            PricePerSeat = price
        };

        // Act, Assert.
        AssertRejected<ArgumentOutOfRangeException>(request);
    }

    #endregion

    #region Расчёт суммы и допустимые границы

    /// <summary>Проверяет расчёт общей стоимости.</summary>
    /// <param name="seatsCount">Количество мест.</param>
    /// <param name="pricePerSeat">Цена места.</param>
    /// <param name="expectedTotal">Ожидаемая сумма.</param>
    [DataTestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_VariousPrices_ReturnsTotal(
        int seatsCount, int pricePerSeat, int expectedTotal)
    {
        // Arrange.
        var request = new BookingRequest(
            EventId, Email, seatsCount, pricePerSeat);

        // Act.
        Booking result = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(
            (decimal)expectedTotal, result.TotalAmount);
    }

    /// <summary>
    /// Проверяет обе допустимые границы числа мест.
    /// </summary>
    /// <param name="seatsCount">Количество мест.</param>
    [DataTestMethod]
    [DataRow(1)]
    [DataRow(10)]
    public void CreateBooking_BoundarySeats_ReturnsConfirmed(
        int seatsCount)
    {
        // Arrange.
        _eventRepository.AvailableSeats = seatsCount;
        BookingRequest request = CreateRequest() with
        {
            SeatsCount = seatsCount
        };

        // Act.
        Booking result = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(BookingStatus.Confirmed, result.Status);
        Assert.AreEqual(0, _eventRepository.AvailableSeats);
    }

    /// <summary>Проверяет расчёт дробной цены.</summary>
    [TestMethod]
    public void CreateBooking_FractionalPrice_ReturnsExactTotal()
    {
        // Arrange.
        var request = new BookingRequest(
            EventId, Email, 3, 12.34m);

        // Act.
        Booking result = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(37.02m, result.TotalAmount);
    }

    #endregion

    #region Общие методы проверок

    /// <summary>Создаёт стандартный корректный запрос.</summary>
    private static BookingRequest CreateRequest() =>
        new(EventId, Email, 2, 500m);

    /// <summary>
    /// Проверяет отклонение запроса до обращения к сервисам.
    /// </summary>
    /// <typeparam name="TException">Тип ошибки.</typeparam>
    /// <param name="request">Некорректный запрос.</param>
    private void AssertRejected<TException>(
        BookingRequest request)
        where TException : Exception
    {
        // Act.
        Assert.ThrowsException<TException>(
            () => _service.CreateBooking(request));

        // Assert.
        AssertNoBookingActions();
        Assert.AreEqual(20, _eventRepository.AvailableSeats);
    }

    /// <summary>
    /// Проверяет оплату, резервирование и компенсацию.
    /// </summary>
    /// <param name="released">Освобождение мест.</param>
    /// <param name="booking">Сохранённая бронь или null.</param>
    private void AssertPaymentAttempt(
        bool released, Booking? booking)
    {
        AssertCallCounts(1, released ? 1 : 0, 1,
            booking is null ? 0 : 1);
        Assert.AreEqual(
            EventId, _eventRepository.ReservedEventId);
        Assert.AreEqual(2, _eventRepository.ReservedSeats);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.AreEqual(Email, _paymentService.LastEmail);
        Assert.AreEqual(1, _clock.ReadCalls);
        Assert.AreEqual(1, _idGenerator.CreateCalls);
        Assert.AreEqual(released ? 20 : 18,
            _eventRepository.AvailableSeats);

        if (released)
        {
            Assert.AreEqual(EventId,
                _eventRepository.ReleasedEventId);
            Assert.AreEqual(2, _eventRepository.ReleasedSeats);
        }

        if (booking is null)
        {
            Assert.IsNull(_bookingRepository.SavedBooking);
        }
        else
        {
            Assert.AreSame(
                booking, _bookingRepository.SavedBooking);
        }

        var expectedCalls = new List<string>
        {
            "Exists", "GetAvailableSeats", "CreateId",
            "UtcNow", "ReserveSeats", "Charge"
        };

        if (released)
        {
            expectedCalls.Add("ReleaseSeats");
        }

        if (booking is not null)
        {
            expectedCalls.Add("Save");
        }

        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>
    /// Проверяет отсутствие действий бронирования.
    /// </summary>
    /// <param name="expectedCalls">Допустимые вызовы.</param>
    private void AssertNoBookingActions(
        params string[] expectedCalls)
    {
        AssertCallCounts(0, 0, 0, 0);
        Assert.IsNull(_bookingRepository.SavedBooking);
        Assert.AreEqual(0, _clock.ReadCalls);
        Assert.AreEqual(0, _idGenerator.CreateCalls);
        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>Сравнивает счётчики внешних действий.</summary>
    /// <param name="reserve">Вызовы резервирования.</param>
    /// <param name="release">Вызовы освобождения.</param>
    /// <param name="charge">Вызовы оплаты.</param>
    /// <param name="save">Вызовы сохранения.</param>
    private void AssertCallCounts(
        int reserve, int release, int charge, int save)
    {
        Assert.AreEqual(reserve, _eventRepository.ReserveCalls);
        Assert.AreEqual(release, _eventRepository.ReleaseCalls);
        Assert.AreEqual(charge, _paymentService.ChargeCalls);
        Assert.AreEqual(save, _bookingRepository.SaveCalls);
    }

    #endregion
}
