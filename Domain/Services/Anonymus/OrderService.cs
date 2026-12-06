using System.Security.Cryptography;
using Core.DTO.Anonymus.Request.Order;
using Core.Enums.Payment;
using Core.Exceptions;
using Core.IServices.Anonymus;
using Core.IServices.Anonymus.Payment;
using Core.Models.EShop;
using Core.Specifications.Core;

namespace Core.Services.Anonymus;

public class OrderService(
    IPaymentCommonService paymentService, 
    IRepository<ProductPrice> productPriceRepository, 
    IRepository<History> historyRepository, 
    IRepository<Address> addressRepository
) : IOrderService
{
    private readonly IPaymentCommonService _paymentService = paymentService;
    private readonly IRepository<ProductPrice> _productPriceRepository = productPriceRepository;
    private readonly IRepository<History> _historyRepository = historyRepository;
    private readonly IRepository<Address> _addressRepository = addressRepository;
    public async Task OrderProducts(
        string email, 
        int? addressId,
        string? city,
        string? street,
        int? houseNumber,
        string? postalCode,
        string? phoneNumber,
        string? phonePrefix,
        int? apartmentNumber, 
        List<OrderAddProduct> products, 
        PaymentMethodsEnum paymentType, 
        int? historyId = null, 
        string? anonymusUserAccessKey = null, 
        int? userId = null
    )
    {
        var productIds = products.Select(p => p.Id);
        var now = DateOnly.FromDateTime(DateTime.UtcNow);
        var productPricesSpec = new UniversalSpecification<ProductPrice>(p => !p.Deleted 
            && productIds.Contains(p.ProductId) 
            && !p.Product.Deleted 
            && p.DateFrom <= now 
            && (p.DateTo ?? DateOnly.MaxValue) >= now
        );

        var productPrices = await _productPriceRepository.ListAsync(productPricesSpec);

        if (productPrices.Count != products.Count) {
            throw new BadRequestException("Invalid products selected");
        }

        var productPriceById = productPrices.ToDictionary(p => p.ProductId, p => p.Value);
        var productsSumValue = products.Sum(p => productPriceById[p.Id] * p.Quantity);

        var address = await GetAddress(addressId, city, street, houseNumber, postalCode, phoneNumber, phonePrefix, apartmentNumber);
        var history = await GetHistory(historyId, anonymusUserAccessKey, address.Id, email, productsSumValue, paymentType, userId);

        await _paymentService.Pay(email, productsSumValue, history.Id, paymentType);
    }

    private async Task<History> GetHistory(
        int? historyId, 
        string? anonymusUserAccessKey, 
        int addressId, 
        string email, 
        double productsSumValue, 
        PaymentMethodsEnum paymentType, 
        int? userId = null
    )
    {
        History history;

        if (historyId == null)
        {
            history = new History((int)paymentType, productsSumValue, addressId, email, GenerateToken(), userId: userId);
            await _historyRepository.AddAsync(history);
            return history;
        }

        var historySpec = new UniversalSpecification<History>(h => h.Id == historyId && (h.AnonymusUserAccessKey == anonymusUserAccessKey || h.UserId == userId));
        return await _historyRepository.FirstOrDefaultAsync(historySpec) ?? throw new BadRequestException("Invalid history provided");
    }

    public async Task<Address> GetAddress(
        int? addressId, 
        string? city,
        string? street, 
        int? houseNumber, 
        string? postalCode, 
        string? phoneNumber, 
        string? phonePrefix, 
        int? apartmentNumber
    )
    {
        if (addressId != null)
        {
            var addressSpec = new UniversalSpecification<Address>(a => a.Id == addressId);
            var address = await _addressRepository.FirstOrDefaultAsync(addressSpec);
            return address ?? throw new BadRequestException("Invalid address provided");
        }

        var addressUnknowSpec = new UniversalSpecification<Address>(a => 
            a.City == city && 
            a.Street == street && 
            a.HouseNumber == houseNumber && 
            a.PostalCode == postalCode && 
            a.ApartmentNumber == apartmentNumber &&
            a.PhoneNumber == phoneNumber &&
            a.PhonePrefix == phonePrefix
        );

        if(city == null || street == null || houseNumber == null || postalCode == null || phoneNumber == null || phonePrefix == null)
        {
            throw new BadRequestException("Address details are incomplete");
        }

        var addressUnknow = await _addressRepository.FirstOrDefaultAsync(addressUnknowSpec);

        if (addressUnknow == null)
        {
            var address = new Address(city, street, (int)houseNumber, postalCode, phoneNumber, phonePrefix, apartmentNumber);
            await _addressRepository.AddAsync(address);
            return address;
        }

        return addressUnknow;
    }

    private static string GenerateToken(int byteLength = 32)
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Base64UrlEncode(bytes);
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
