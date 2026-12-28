namespace Domain.Models.JobService.Validations;

public static class PriceJob
{
    public static Result<decimal> CalculateFinalPrice(decimal price, decimal discountPercent = 0)
    {
        if (price < 0)
            return Result<decimal>.Failure("Цена не может быть меньше нуля.");

        if (discountPercent < 0 || discountPercent > 100)
            return Result<decimal>.Failure("Скидка должна быть в диапазоне от 0 до 100 процентов.");

        var finalPrice = ApplyDiscount(price, discountPercent);
        return Result<decimal>.Success(finalPrice);
    }

    private static decimal ApplyDiscount(decimal price, decimal discountPercent)
    {
        if (discountPercent == 0)
            return Math.Round(price, 2);

        var discounted = price * (100 - discountPercent) / 100;
        return Math.Round(discounted, 2);
    }
}
