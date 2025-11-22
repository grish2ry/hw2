using System.Data.Common;
using System.Dynamic;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

public enum SubscriptionStatus { Trial, Pro, Student }

public enum Region { EU, US }
class Subscriber
{
    private String Id;

    private Region Region;

    private SubscriptionStatus Status;

    private int TenureMonth;

    private int Devices;

    private double BasePrice;

    public Subscriber(String id, Region region, SubscriptionStatus status, int tenureMonth, int devices, double basePrice) {
        Id = id;
        Region = region;
        Status = status;
        TenureMonth = tenureMonth;
        Devices = devices;
        BasePrice = basePrice;
    }   

    public string id {
        get => Id;
        set {
            Id = !string.IsNullOrWhiteSpace(value)? value : throw new ArgumentException("id required");

        }
    }
    public Region region {
        get => Region;
        set {
            Region = Enum.IsDefined(typeof(Region), value)? value: throw new ArgumentException("region required");
        }
    }
    
    public SubscriptionStatus status {
        get => Status;
        set
        {
            Status = Enum.IsDefined(typeof(SubscriptionStatus), value)? value: throw new ArgumentException("status required");
        }
    }

    public int tenureMonth {
        get => TenureMonth;
        set {
            TenureMonth = value > 0? value : throw new ArgumentException("tenure month must be greater than 0");
        }
    }

    public int devices {
        get => Devices;
        set {
           Devices = value > 0? value : throw new ArgumentException("devices must be greater than 0");
        }
    }

    public Double basePrice {
        get => BasePrice;
        set{
            BasePrice = value > 0? value : throw new ArgumentException("base price must be greater than 0");
        }

    }
}

class BillingService
{
    public Double CalcTotal(Subscriber s)
    {
        var (check, exMsg) = Validate(s);
        if(!check) throw new ArgumentException(exMsg);

        double price = s.basePrice;
        
        double PriceAfterStatus(double price) =>
        s.status switch
        {
            SubscriptionStatus.Trial => 0,
            SubscriptionStatus.Student => price * 0.5,
            SubscriptionStatus.Pro when s.tenureMonth >= 24 => price * 0.84,
            SubscriptionStatus.Pro when s.tenureMonth >= 12 => price * 0.9,
            _ => price
        };

        double DeviceTax (double price) =>
            s.devices > 3? price + 4.99 : price;

        double PriceWithTax(double price)
        => s.region switch
        {
            Region.EU => price * 1.21,
            Region.US => price * 1.07,
            _ => price
        };

        price = PriceWithTax(DeviceTax(PriceAfterStatus(price)));

        return price;
    }

    public (bool ok, String msg) Validate(Subscriber s)
    {
        if(s is null) return (false, "no pep");
        if(!Enum.IsDefined(typeof(SubscriptionStatus), s.status)) return (false, "status required");
        if(!Enum.IsDefined(typeof(Region), s.region)) return (false, "region required");
        if(string.IsNullOrEmpty(s.id)) return (false, "id required");
        if(s.tenureMonth < 0) return (false, "tenure month must be greater than 0");
        if(s.devices <= 0) return (false, "devices must be greater than 0");
        if(s.basePrice < 0) return (false, "base price must be greater than 0");
        return (true, "");
    }
}