using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var config = sp.GetRequiredService<IConfiguration>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { Roles.Owner, Roles.Manager, Roles.Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var accounts = config.GetSection("SeedAccounts");
        await EnsureUserAsync(userManager, accounts["OwnerEmail"], accounts["OwnerPassword"], "صاحب المتجر", "0600000001", Roles.Owner);
        await EnsureUserAsync(userManager, accounts["ManagerEmail"], accounts["ManagerPassword"], "مدير القاهرة", "0600000002", Roles.Manager, managedGovernorate: "القاهرة");
        await EnsureUserAsync(userManager, accounts["CustomerEmail"], accounts["CustomerPassword"], "عميل تجريبي", "0600000003", Roles.Customer);

        if (!await db.Categories.AnyAsync())
        {
            var butter = new Category { Name = "عروض على الزبدة", Slug = "butter-offer", SortOrder = 1 };
            var ghee = new Category { Name = "عروض على السمن", Slug = "ghee-offer", SortOrder = 2 };
            var other = new Category { Name = "منتجاتنا", Slug = "products", SortOrder = 3 };
            var special = new Category { Name = "عروض حصرية", Slug = "special", SortOrder = 4 };
            db.Categories.AddRange(butter, ghee, other, special);

            var offerEnd = DateTime.UtcNow.AddDays(3);
            db.Products.AddRange(
                P("زبدة بلدية طبيعية 1 كغ", 120, null, "/img/butter.svg", other, "زبدة طبيعية 100% من حليب طازج."),
                P("سمن بلدي 1 كغ", 150, null, "/img/ghee.svg", other, "سمن بلدي أصيل بطعم البيت."),
                P("جبن موزاريلا 1 كغ", 110, null, "/img/cheese.svg", other, "موزاريلا طبيعية مثالية للبيتزا."),
                P("جبن موزاريلا 500 غ", 60, null, "/img/cheese.svg", other, "موزاريلا طبيعية - عبوة نصف كيلو."),
                P("عسل نحل طبيعي 1 كغ", 180, null, "/img/honey.svg", other, "عسل نحل طبيعي 100%."),
                P("جبن مثلثات - 10 علب", 90, 100, "/img/cheese.svg", other, "جبن مثلثات طبيعي 100%.", inStock: false),

                P("عرض التجربة: 2 كغ زبدة", 230, 240, "/img/butter.svg", butter, "عرض مثالي لتجربة منتجاتنا.", offerEnd),
                P("عرض التوفير: 5 كغ زبدة", 560, 600, "/img/butter.svg", butter, "وفّر أكثر مع عبوة 5 كغ.", offerEnd),
                P("كرتونة 10 كغ زبدة", 1080, 1200, "/img/butter.svg", butter, "كرتونة كاملة للعائلات والمحلات."),
                P("عرض المزيج: 1 كغ زبدة + 1 كغ سمن", 260, null, "/img/butter.svg", butter, "تشكيلة من الزبدة والسمن."),

                P("عرض التجربة: 2 كغ سمن", 290, 300, "/img/ghee.svg", ghee, "عرض مثالي لتجربة السمن البلدي.", offerEnd),
                P("عرض التوفير: 5 كغ سمن", 700, 750, "/img/ghee.svg", ghee, "عبوة توفير 5 كغ."),
                P("كرتونة 10 كغ سمن", 1350, 1500, "/img/ghee.svg", ghee, "كرتونة كاملة 10 كغ."),

                P("عرض حصري: 5 كغ زبدة + هدية", 540, 600, "/img/butter.svg", special, "عرض لفترة محدودة.", DateTime.UtcNow.AddHours(20)),
                P("عرض حصري: كرتونة 10 كغ سمن", 1300, 1500, "/img/ghee.svg", special, "عرض لفترة محدودة.", DateTime.UtcNow.AddHours(20)),
                P("عرض حصري: عسل + موزاريلا", 220, 240, "/img/honey.svg", special, "تشكيلة مميزة.")
            );

            db.Reviews.AddRange(
                new Review { AuthorName = "سلمى", Content = "جودة ممتازة وطعم طبيعي حقيقي 👌" },
                new Review { AuthorName = "يوسف", Content = "التوصيل سريع والمنتج كما في الصور." },
                new Review { AuthorName = "خديجة", Content = "أفضل زبدة جربتها، أنصح بها 💯" },
                new Review { AuthorName = "أمين", Content = "خدمة عملاء محترمة وتجاوب سريع." },
                new Review { AuthorName = "نادية", Content = "السمن البلدي رائع، سأطلب مرة أخرى 🌿" }
            );
            await db.SaveChangesAsync();
        }
    }

    private static Product P(string name, decimal price, decimal? oldPrice, string image, Category cat, string desc,
        DateTime? offerEnds = null, bool inStock = true) => new()
    {
        Name = name, Price = price, OldPrice = oldPrice, ImageUrl = image, Category = cat,
        Description = desc, OfferEndsAt = offerEnds, InStock = inStock
    };

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> userManager, string? email, string? password,
        string fullName, string phone, string role, string? managedGovernorate = null)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email, Email = email, EmailConfirmed = true,
                FullName = fullName, PhoneNumber = phone,
            };
            // Only on first creation; the owner changes the assignment later.
            if (managedGovernorate is not null)
                user.ManagedGovernorates.Add(new ManagerGovernorate { Governorate = managedGovernorate });
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }
}
