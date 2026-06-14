using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

// Minimal models and DTOs
namespace CryptoBackend
{
    public class Transaction
{
    [Key]
    public Guid Id { get; set; }

    string _cryptoCode = string.Empty;
    [Required]
    public string CryptoCode
    {
        get => _cryptoCode;
        set => _cryptoCode = (value ?? string.Empty).ToLowerInvariant();
    }

    // Design-time factory for EF Core tools to create the DbContext without building the full app
    public class CryptoContextFactory : IDesignTimeDbContextFactory<CryptoContext>
    {
        public CryptoContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CryptoContext>();
            optionsBuilder.UseSqlite("Data Source=crypto_portfolio.db");
            return new CryptoContext(optionsBuilder.Options);
        }
    }

    [Required]
    public string Action { get; set; } = "purchase"; // purchase or sale

    [Range(0, double.MaxValue)]
    public decimal CryptoAmount { get; set; }

    public decimal Money { get; set; }

    public DateTime Datetime { get; set; } = DateTime.UtcNow;
}

public class TransactionCreateDto
{
    public string CryptoCode { get; set; } = string.Empty;
    public string Action { get; set; } = "purchase";
    public decimal CryptoAmount { get; set; }
    public DateTime? Datetime { get; set; }
}

public class TransactionUpdateDto
{
    public string? CryptoCode { get; set; }
    public string? Action { get; set; }
    public decimal? CryptoAmount { get; set; }
    public decimal? Money { get; set; }
    public DateTime? Datetime { get; set; }
}

public class StatusItem
{
    public string Crypto { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal CurrentValue { get; set; }
}

// DbContext
    public class CryptoContext : DbContext
    {
        public CryptoContext(DbContextOptions<CryptoContext> options) : base(options) { }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>(b =>
            {
                b.HasKey(t => t.Id);
                b.Property(t => t.CryptoCode).IsRequired();
                b.Property(t => t.Action).IsRequired();
                b.Property(t => t.CryptoAmount).HasColumnType("decimal(18,8)");
                b.Property(t => t.Money).HasColumnType("decimal(18,2)");
            });
        }
    }

    // CriptoYa client helper
    public class CriptoYaQuote
    {
        [JsonPropertyName("ask")]
        public decimal? Ask { get; set; }
        [JsonPropertyName("bid")]
        public decimal? Bid { get; set; }
    }

    public static class CriptoYaClient
    {
        public static async Task<CriptoYaQuote?> GetQuoteAsync(IHttpClientFactory httpFactory, string crypto)
        {
            var client = httpFactory.CreateClient("CriptoYa");
            try
            {
                var resp = await client.GetAsync($"{crypto}/ars");
                if (!resp.IsSuccessStatusCode) return null;
                var stream = await resp.Content.ReadAsStreamAsync();
                var quote = await System.Text.Json.JsonSerializer.DeserializeAsync<CriptoYaQuote>(stream, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return quote;
            }
            catch
            {
                return null;
            }
        }
    }

    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuration
            var connectionString = "Data Source=crypto_portfolio.db";

            // Services
            builder.Services.AddDbContext<CryptoContext>(opt => opt.UseSqlite(connectionString));

            // HttpClient for CriptoYa
            builder.Services.AddHttpClient("CriptoYa", client =>
            {
                client.BaseAddress = new Uri("https://criptoya.com/api/satoshitango/");
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            // CORS - allow Vue frontend (open for development)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            var app = builder.Build();

            // Automatic migrations on startup
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<CryptoContext>();
                    // Apply pending migrations (if migrations exist). Do not call EnsureCreated to respect migrations history.
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    var logger = services.GetService<ILoggerFactory>()?.CreateLogger("Startup");
                    logger?.LogError(ex, "An error occurred while migrating or creating the database.");
                    throw;
                }
            }

            app.UseCors("AllowAll");

            app.UseHttpsRedirection();

            // Endpoints
            app.MapPost("/transactions", async (TransactionCreateDto dto, CryptoContext db, IHttpClientFactory httpFactory) =>
            {
                if (dto.CryptoAmount <= 0) return Results.BadRequest("La cantidad debe ser mayor que 0.");

                var crypto = (dto.CryptoCode ?? string.Empty).ToLowerInvariant();
                var action = (dto.Action ?? string.Empty).ToLowerInvariant();
                if (action != "purchase" && action != "sale") return Results.BadRequest("Action must be 'purchase' or 'sale'.");

                if (action == "purchase")
                {
                    var quote = await CriptoYaClient.GetQuoteAsync(httpFactory, crypto);
                    if (quote == null || quote.Ask == null) return Results.BadRequest("No se pudo obtener precio de CriptoYa.");
                    var total = quote.Ask.Value * dto.CryptoAmount;
                    var tx = new Transaction
                    {
                        Id = Guid.NewGuid(),
                        CryptoCode = crypto,
                        Action = action,
                        CryptoAmount = dto.CryptoAmount,
                        Money = Math.Round(total, 2),
                        Datetime = dto.Datetime ?? DateTime.UtcNow
                    };
                    db.Transactions.Add(tx);
                    await db.SaveChangesAsync();
                    return Results.Created($"/transactions/{tx.Id}", tx);
                }
                else // sale
                {
                    // calculate stock
                    var purchases = await db.Transactions.Where(t => t.CryptoCode == crypto && t.Action == "purchase").SumAsync(t => (decimal?)t.CryptoAmount) ?? 0m;
                    var sales = await db.Transactions.Where(t => t.CryptoCode == crypto && t.Action == "sale").SumAsync(t => (decimal?)t.CryptoAmount) ?? 0m;
                    var stock = purchases - sales;
                    if (stock < dto.CryptoAmount) return Results.BadRequest("Saldo insuficiente");

                    var quote = await CriptoYaClient.GetQuoteAsync(httpFactory, crypto);
                    if (quote == null || quote.Bid == null) return Results.BadRequest("No se pudo obtener precio de CriptoYa.");
                    var total = quote.Bid.Value * dto.CryptoAmount;
                    var tx = new Transaction
                    {
                        Id = Guid.NewGuid(),
                        CryptoCode = crypto,
                        Action = action,
                        CryptoAmount = dto.CryptoAmount,
                        Money = Math.Round(total, 2),
                        Datetime = dto.Datetime ?? DateTime.UtcNow
                    };
                    db.Transactions.Add(tx);
                    await db.SaveChangesAsync();
                    return Results.Created($"/transactions/{tx.Id}", tx);
                }
            });

            app.MapGet("/transactions", async (CryptoContext db) =>
            {
                var list = await db.Transactions.OrderByDescending(t => t.Datetime).ToListAsync();
                return Results.Ok(list);
            });

            app.MapGet("/transactions/{id:guid}", async (Guid id, CryptoContext db) =>
            {
                var tx = await db.Transactions.FindAsync(id);
                return tx is null ? Results.NotFound() : Results.Ok(tx);
            });

            app.MapPatch("/transactions/{id:guid}", async (Guid id, TransactionUpdateDto dto, CryptoContext db) =>
            {
                var tx = await db.Transactions.FindAsync(id);
                if (tx == null) return Results.NotFound();

                // Raw edits allowed, no recalculation or stock validation
                if (dto.CryptoCode != null) tx.CryptoCode = dto.CryptoCode.ToLowerInvariant();
                if (dto.Action != null) tx.Action = dto.Action;
                if (dto.CryptoAmount.HasValue) tx.CryptoAmount = dto.CryptoAmount.Value;
                if (dto.Money.HasValue) tx.Money = dto.Money.Value;
                if (dto.Datetime.HasValue) tx.Datetime = dto.Datetime.Value;

                await db.SaveChangesAsync();
                return Results.Ok(tx);
            });

            app.MapDelete("/transactions/{id:guid}", async (Guid id, CryptoContext db) =>
            {
                var tx = await db.Transactions.FindAsync(id);
                if (tx == null) return Results.NotFound();
                db.Transactions.Remove(tx);
                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            app.MapGet("/transactions/status", async (CryptoContext db, IHttpClientFactory httpFactory) =>
            {
                var grouped = await db.Transactions
                    .GroupBy(t => t.CryptoCode)
                    .Select(g => new { Crypto = g.Key, Amount = g.Sum(t => t.Action == "purchase" ? t.CryptoAmount : -t.CryptoAmount) })
                    .ToListAsync();

                var result = new List<StatusItem>();
                decimal totalPortfolio = 0m;

                foreach (var g in grouped)
                {
                    if (g.Amount <= 0) continue;
                    var quote = await CriptoYaClient.GetQuoteAsync(httpFactory, g.Crypto);
                    var bid = quote?.Bid ?? 0m;
                    var currentValue = Math.Round(bid * g.Amount, 2);
                    result.Add(new StatusItem { Crypto = g.Crypto, Amount = g.Amount, CurrentValue = currentValue });
                    totalPortfolio += currentValue;
                }

                return Results.Ok(new { Items = result, Total = Math.Round(totalPortfolio, 2) });
            });

            await app.RunAsync();
        }
    }
}

