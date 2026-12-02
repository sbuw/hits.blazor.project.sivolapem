namespace EcoShop.Data;

/// ограничения для реквизитов и стоимости доставки
public static class DeliveryRules
{
    public const decimal FreeThreshold = 3000m;
    public const decimal Fee = 300m;
    public const int MaxNameLength = 120;
    public const int MaxPhoneLength = 30;
    public const int MaxAddressLength = 300;
    public const int MaxNoteLength = 500;

    private const int MinPhoneDigits = 7;
    private const int MaxPhoneDigits = 15;

    /// проверяет обязательные поля, их длину и формат телефона
    public static void Validate(string name, string phone, string address)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > MaxNameLength)
            throw new DomainException("Укажите ФИО получателя допустимой длины.");
        if (string.IsNullOrWhiteSpace(address) || address.Length > MaxAddressLength)
            throw new DomainException("Укажите адрес доставки допустимой длины.");
        if (string.IsNullOrWhiteSpace(phone) || phone.Length > MaxPhoneLength || !IsPhoneValid(phone.Trim()))
            throw new DomainException("Укажите корректный номер телефона.");
    }

    /// рассчитывает доставку по стоимости товаров до скидки
    public static decimal CalculateFee(decimal subtotal)
    {
        if (subtotal < 0m)
            throw new DomainException("Стоимость товаров не может быть отрицательной.");

        return subtotal >= FreeThreshold ? 0m : Fee;
    }

    private static bool IsPhoneValid(string phone)
    {
        var digits = 0;
        for (var i = 0; i < phone.Length; i++)
        {
            var character = phone[i];
            if (char.IsAsciiDigit(character))
                digits++;
            else if (character is not (' ' or '(' or ')' or '-') && !(i == 0 && character == '+'))
                return false;
        }

        return digits is >= MinPhoneDigits and <= MaxPhoneDigits;
    }
}
