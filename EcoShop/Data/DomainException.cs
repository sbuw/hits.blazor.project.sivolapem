namespace EcoShop.Data;

public sealed class DomainException(string message) : Exception(message);
