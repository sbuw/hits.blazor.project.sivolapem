using Microsoft.AspNetCore.Identity;

namespace EcoShop.Data;

/// учетка покупателя с данными для доставки
public class ApplicationUser : IdentityUser
{
    public string FullName { get; private set; } = "";
    public string Phone { get; private set; } = "";
    public string Address { get; private set; } = "";

    /// сохраняет контакты для след заказов
    public void SetDeliveryProfile(string fullName, string phone, string address)
    {
        DeliveryRules.Validate(fullName, phone, address);
        FullName = fullName.Trim();
        Phone = phone.Trim();
        Address = address.Trim();
    }
}

