namespace Domain.Models.Car;

public enum CarBodyType
{
    // Закрытые кузова
    Sedan = 0,          // Седан
    Hatchback = 1,      // Хэтчбек
    Liftback = 2,       // Лифтбек
    StationWagon = 3,   // Универсал
    Coupe = 4,          // Купе
    Fastback = 5,       // Фастбэк
    Suv = 6,            // Кроссовер и внедорожник (SUV)
    Minivan = 7,        // Минивэн
    Limousine = 8,      // Лимузин

    // Открытые кузова
    Convertible = 9,    // Кабриолет
    Roadster = 10,       // Родстер (спайдер)
    Targa = 11,          // Тарга
    Phaeton = 12,        // Фаэтон

    // Грузопассажирские кузова
    Pickup = 13,         // Пикап
    Van = 14             // Фургон
}
