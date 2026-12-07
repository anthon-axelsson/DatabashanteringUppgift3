using Core.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;

const string connectionString =
    "Host=localhost;Port=5432;Database=Bakery;Username=postgres;Password=postgre";

var connectionFactory = new PostgresConnectionFactory(connectionString);

var supplierRepo = new SupplierRepository(connectionFactory);
var ingredientRepo = new IngredientRepository(connectionFactory);
var productRepo = new ProductRepository(connectionFactory);
var purchaseRepo = new PurchaseRepository(connectionFactory);

var bakeryService = new BakeryService(
    supplierRepo,
    ingredientRepo,
    productRepo,
    purchaseRepo);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Mormor Dagnys Bageri ===");
    Console.WriteLine("1. Lista leverantörer");
    Console.WriteLine("2. Lägg till leverantör");
    Console.WriteLine("3. Lista råvaror och leverantörer");
    Console.WriteLine("4. Visa produkter, recept och leverantörer");
    Console.WriteLine("5. Registrera inköp (uppdaterar lagersaldo)");
    Console.WriteLine("6. Visa råvaror med lågt saldo (< 20 kg)");
    Console.WriteLine("0. Avsluta");
    Console.Write("Välj ett alternativ: ");

    var choice = Console.ReadLine()?.Trim();

    try
    {
        switch (choice)
        {
            case "1":
                await ShowSuppliersAsync(bakeryService);
                break;
            case "2":
                await AddSupplierAsync(bakeryService);
                break;
            case "3":
                await ShowIngredientsAsync(bakeryService);
                break;
            case "4":
                await ShowProductsAndRecipesAsync(bakeryService);
                break;
            case "5":
                await RegisterPurchaseAsync(bakeryService);
                break;
            case "6":
                await ShowLowStockAsync(bakeryService);
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Ogiltigt val, försök igen.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ett fel inträffade: {ex.Message}");
    }
}

static async Task ShowSuppliersAsync(BakeryService service)
{
    var suppliers = await service.GetSuppliersAsync();
    Console.WriteLine("\n--- Leverantörer ---");
    foreach (var s in suppliers)
    {
        Console.WriteLine($"[{s.SupplierId}] {s.Name} | {s.Address} | Kontakt: {s.ContactPerson} | Tel: {s.Phone} | {s.Email}");
    }
}

static async Task AddSupplierAsync(BakeryService service)
{
    Console.Write("Namn: ");
    var name = Console.ReadLine() ?? string.Empty;

    Console.Write("Adress: ");
    var address = Console.ReadLine() ?? string.Empty;

    Console.Write("Kontaktperson: ");
    var contact = Console.ReadLine() ?? string.Empty;

    Console.Write("Telefon: ");
    var phone = Console.ReadLine() ?? string.Empty;

    Console.Write("E-post: ");
    var email = Console.ReadLine() ?? string.Empty;

    var id = await service.AddSupplierAsync(name, address, contact, phone, email);
    Console.WriteLine($"Leverantör tillagd med ID {id}.");
}

static async Task ShowIngredientsAsync(BakeryService service)
{
    var ingredients = await service.GetIngredientsWithSuppliersAsync();
    Console.WriteLine("\n--- Råvaror ---");
    foreach (var i in ingredients)
    {
        Console.WriteLine($"[{i.IngredientId}] {i.Name} | {i.PricePerKg:F2} kr/kg | Saldo: {i.StorageUnits:F2} kg | Leverantör: {i.SupplierName}");
    }
}

static async Task ShowProductsAndRecipesAsync(BakeryService service)
{
    var products = await service.GetProductsWithRecipesAsync();
    Console.WriteLine("\n--- Produkter och recept ---");
    foreach (var p in products)
    {
        Console.WriteLine($"\nProdukt: {p.Name} ({p.Description})");
        if (p.RecipeItems.Count == 0)
        {
            Console.WriteLine("  Inga receptrader registrerade.");
            continue;
        }

        foreach (var item in p.RecipeItems)
        {
            Console.WriteLine($"  - {item.IngredientName}: {item.AmountKg:F3} kg (Leverantör: {item.SupplierName})");
        }
    }
}

static async Task RegisterPurchaseAsync(BakeryService service)
{
    Console.Write("Råvarans ID: ");
    if (!int.TryParse(Console.ReadLine(), out var ingredientId))
    {
        Console.WriteLine("Ogiltigt ID.");
        return;
    }

    Console.Write("Mängd i kg: ");
    if (!double.TryParse(Console.ReadLine(), out var quantityKg) || quantityKg <= 0)
    {
        Console.WriteLine("Ogiltig mängd.");
        return;
    }

    await service.RegisterPurchaseAsync(ingredientId, quantityKg, DateTime.Today);
    Console.WriteLine("Inköp registrerat och lagersaldo uppdaterat!");
}

static async Task ShowLowStockAsync(BakeryService service)
{
    var lowStock = await service.GetLowStockIngredientsAsync(20.0);
    Console.WriteLine("\n--- Råvaror med lågt saldo (< 20 kg) ---");
    if (lowStock.Count == 0)
    {
        Console.WriteLine("Inga råvaror under 20 kg.");
        return;
    }

    foreach (var i in lowStock)
    {
        Console.WriteLine($"{i.Name}: {i.StorageUnits:F2} kg kvar – Beställ från {i.SupplierName}");
    }
}