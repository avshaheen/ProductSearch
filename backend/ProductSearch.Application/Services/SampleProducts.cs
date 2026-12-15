using ProductSearch.Application.Models.RequestModels;

namespace ProductSearch.Application.Services;

/// <summary>
/// Example products for a made-up store (prices in AED). Added by POST api/products/samples.
/// Try searches that do NOT use the product words, for example:
///   "keep my coffee hot", "gift for someone who runs marathons", "help me sleep",
///   "something for a long flight", "rainy day hike", "fun evening with the kids".
/// </summary>
public static class SampleProducts
{
    public static readonly List<SaveProductVM> All =
    [
        new() { Category = "Electronics", Brand = "Sonora", Name = "Sonora Quiet 700 Wireless Headphones", Price = 899m,
                Description = "Over-ear headphones with active noise cancelling that blocks engine hum and office chatter. 30-hour battery, soft memory-foam cushions and a fold-flat travel case." },
        new() { Category = "Electronics", Brand = "Sonora", Name = "Sonora Buds Mini", Price = 249m,
                Description = "Tiny true-wireless earbuds with a pocket charging case. Sweat resistant, with touch controls and 6 hours of playback per charge." },
        new() { Category = "Electronics", Brand = "Voltix", Name = "Voltix 20,000 mAh Power Bank", Price = 159m,
                Description = "Slim portable charger that refills a phone about four times. Two USB-C ports with fast charging; allowed in cabin luggage." },
        new() { Category = "Electronics", Brand = "Lumio", Name = "Lumio 4K Action Camera", Price = 1199m,
                Description = "Waterproof to 10 metres without a case. Image stabilisation for cycling, diving and skiing videos, plus a helmet mount." },
        new() { Category = "Electronics", Brand = "Pixa", Name = "Pixa E-Reader Paperwhite", Price = 549m,
                Description = "Glare-free 7-inch screen that looks like paper, even in bright sun. Weeks of battery, warm light for reading in bed, holds thousands of books." },
        new() { Category = "Electronics", Brand = "Voltix", Name = "Voltix Smart Plug (2-pack)", Price = 119m,
                Description = "Turn lamps and appliances on or off from your phone or with a voice assistant. Schedules and energy-use reports." },
        new() { Category = "Home & Kitchen", Brand = "Thermo&Co", Name = "Thermo&Co Insulated Travel Mug 470 ml", Price = 89m,
                Description = "Double-wall vacuum steel keeps drinks hot for 8 hours or cold for 24. Leak-proof lid that fits car cup holders." },
        new() { Category = "Home & Kitchen", Brand = "Brewline", Name = "Brewline Pour-Over Coffee Set", Price = 149m,
                Description = "Glass dripper, reusable steel filter and a gooseneck kettle for slow, clean coffee at home." },
        new() { Category = "Home & Kitchen", Brand = "Cozyhaus", Name = "Cozyhaus Weighted Blanket 7 kg", Price = 329m,
                Description = "Evenly weighted glass-bead blanket that feels like a gentle hug. Helps many people relax and fall asleep faster." },
        new() { Category = "Home & Kitchen", Brand = "Airy", Name = "Airy Cool-Mist Humidifier", Price = 199m,
                Description = "Quiet ultrasonic humidifier for dry air-conditioned rooms. Runs all night on one tank and turns off when empty." },
        new() { Category = "Home & Kitchen", Brand = "Chefline", Name = "Chefline Non-Stick Frying Pan 28 cm", Price = 139m,
                Description = "Ceramic coating, so eggs and pancakes slide off with little oil. Works on gas, electric and induction hobs." },
        new() { Category = "Home & Kitchen", Brand = "Airy", Name = "Airy Robot Vacuum S2", Price = 1299m,
                Description = "Maps your home and cleans floors and rugs on a schedule while you are out. Returns to its dock to charge." },
        new() { Category = "Sports & Outdoors", Brand = "Stride", Name = "Stride Run Pro Running Shoes", Price = 459m,
                Description = "Light, cushioned road-running shoes with a breathable mesh upper. Good for long distances and marathon training." },
        new() { Category = "Sports & Outdoors", Brand = "Pulse", Name = "Pulse GPS Sports Watch", Price = 999m,
                Description = "Tracks pace, distance, heart rate and sleep. Built-in GPS for runs and rides, 10-day battery, swim-proof." },
        new() { Category = "Sports & Outdoors", Brand = "Trailmark", Name = "Trailmark 2-Person Tent", Price = 649m,
                Description = "Light dome tent that sets up in five minutes. Waterproof fly sheet and mesh walls for warm desert nights." },
        new() { Category = "Sports & Outdoors", Brand = "Flexa", Name = "Flexa Yoga Mat 6 mm", Price = 119m,
                Description = "Thick, non-slip mat that protects knees on hard floors. Comes with a carry strap." },
        new() { Category = "Sports & Outdoors", Brand = "Hydro", Name = "Hydro Steel Water Bottle 1 L", Price = 79m,
                Description = "Keeps water ice-cold for 24 hours in the summer heat. Wide mouth for ice cubes, no plastic taste." },
        new() { Category = "Clothing", Brand = "Northpeak", Name = "Northpeak Packable Rain Jacket", Price = 279m,
                Description = "Waterproof, windproof jacket that folds into its own pocket. Light enough for travel and hiking." },
        new() { Category = "Clothing", Brand = "Linea", Name = "Linea Linen Shirt", Price = 189m,
                Description = "Breathable linen shirt that stays cool in hot, humid weather. Relaxed fit for work or the beach." },
        new() { Category = "Clothing", Brand = "Stride", Name = "Stride Merino Running Socks (3 pairs)", Price = 69m,
                Description = "Soft wool socks that wick sweat and stop blisters on long runs. Do not smell even after several wears." },
        new() { Category = "Beauty", Brand = "Glowe", Name = "Glowe SPF 50 Sunscreen 100 ml", Price = 95m,
                Description = "Light, non-greasy sunscreen with broad UVA/UVB protection. Water resistant for 80 minutes at the beach or pool." },
        new() { Category = "Beauty", Brand = "Glowe", Name = "Glowe Hydrating Face Serum", Price = 159m,
                Description = "Hyaluronic-acid serum for dry or tight skin. Absorbs fast and sits well under make-up." },
        new() { Category = "Toys & Games", Brand = "Brickly", Name = "Brickly Space Station Building Set", Price = 249m,
                Description = "840-piece construction set with astronauts and a rocket that docks. For ages 8 and up; builds creativity and patience." },
        new() { Category = "Toys & Games", Brand = "Thinkwise", Name = "Thinkwise Family Strategy Board Game", Price = 139m,
                Description = "Easy-to-learn board game for 2 to 6 players, ages 10 and up. Games last about 45 minutes, perfect for family nights." },
    ];
}
