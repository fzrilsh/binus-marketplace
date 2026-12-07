using BinusMarketplace.Api.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(BinusMarketplaceDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var hasher = new PasswordHasher<User>();

        var steven = new User
        {
            IdUser = "11111111-1111-1111-1111-111111111111",
            Username = "steven_alokie25",
            FirstName = "Steven",
            LastName = "Alokie",
            BirthDate = new DateOnly(2002, 5, 14),
            Gender = "Male",
            PhoneNumber = "081234567890",
            Address = "Jl. Daan mogot Blok G No. 77",
            AvatarUrl = "/uploads/avatars/steven.jpg",
            LastLoginAt = now.AddMinutes(-5),
            FailedLoginAttempts = 0,
            Stsrc = true,
            Datein = now.AddDays(-10),
            Userin = "SYSTEM"
        };
        steven.PasswordHash = hasher.HashPassword(steven, "steven123");

        var john = new User
        {
            IdUser = "22222222-2222-2222-2222-222222222222",
            Username = "john_doe",
            FirstName = "John",
            LastName = "Doe",
            BirthDate = new DateOnly(2000, 3, 21),
            Gender = "Male",
            PhoneNumber = "081298765432",
            Address = "Jl. Kebon Jeruk Raya No. 27, Jakarta Barat",
            AvatarUrl = "/uploads/avatars/john.jpg",
            LastLoginAt = now.AddHours(-2),
            FailedLoginAttempts = 0,
            Stsrc = true,
            Datein = now.AddDays(-9),
            Userin = "SYSTEM"
        };
        john.PasswordHash = hasher.HashPassword(john, "johndoe123");

        var alex = new User
        {
            IdUser = "33333333-3333-3333-3333-333333333333",
            Username = "alex_b",
            FirstName = "Alex",
            LastName = "B",
            BirthDate = new DateOnly(2001, 8, 9),
            Gender = "Male",
            PhoneNumber = "081355551234",
            Address = "Jl. Kemanggisan Ilir No. 12, Jakarta Barat",
            AvatarUrl = "/uploads/avatars/alex.jpg",
            LastLoginAt = now.AddHours(-1),
            FailedLoginAttempts = 0,
            Stsrc = true,
            Datein = now.AddDays(-8),
            Userin = "SYSTEM"
        };
        alex.PasswordHash = hasher.HashPassword(alex, "alex123");

        var jane = new User
        {
            IdUser = "44444444-4444-4444-4444-444444444444",
            Username = "jane_s",
            FirstName = "Jane",
            LastName = "S",
            BirthDate = new DateOnly(2002, 11, 3),
            Gender = "Female",
            PhoneNumber = "081988884321",
            Address = "Jl. Palmerah Barat No. 45, Jakarta Selatan",
            AvatarUrl = "/uploads/avatars/jane.jpg",
            LastLoginAt = now.AddMinutes(-30),
            FailedLoginAttempts = 0,
            Stsrc = true,
            Datein = now.AddDays(-7),
            Userin = "SYSTEM"
        };
        jane.PasswordHash = hasher.HashPassword(jane, "jane123");

        db.Users.AddRange(steven, john, alex, jane);

        var pHirostar = CreateProduct(
            "aaaa0001-0000-0000-0000-000000000001",
            steven.IdUser,
            "Raket Padel Hirostar Alien Pro",
            2500000,
            "Raket padel Hirostar Alien Pro (Tolito Aguirre Signature) dirancang khusus untuk pemain agresif yang ingin mendominasi area net. Profil raket ini menawarkan keseimbangan yang solid, memberikan transisi sempurna bagi pemain yang ingin beralih dari raket hybrid yang lebih ringan ke opsi high-power tanpa mengorbankan stabilitas pukulan.\n\nSpesifikasi & Kondisi Barang:\n- Tipe Permainan: Power & Attack (Cocok untuk volley agresif dan smash keras).\n- Fitur Khusus: Dilengkapi teknologi Anti-Vibration Core untuk meredam getaran maksimal saat benturan berintensitas tinggi.\n- Kondisi: Bekas pakai (pre-loved), material face dan frame masih sangat solid dan terawat sesuai tampilan pada foto asli.\n- Kelengkapan: Dilengkapi grip hitam bawaan yang masih tebal dan nyaman.\n- Harga: IDR 2.500.000. Silakan manfaatkan kolom komentar di bawah untuk berdiskusi atau melakukan penawaran harga.",
            now.AddMinutes(-10),
            new[] { "/uploads/products/padel-hirostar-1.jpg", "/uploads/products/padel-hirostar-2.jpg" });

        var pMetalbone = CreateProduct(
            "aaaa0002-0000-0000-0000-000000000002",
            steven.IdUser,
            "Raket Padel Metalbone CTRL 3.4 2025",
            3500000,
            "Raket Padel Adidas Metalbone CTRL 3.4 keluaran 2025 dengan Weight & Balance System. Kondisi mulus 95%, lengkap dengan tas bawaan dan overgrip baru.",
            now.AddMinutes(-20),
            new[] { "/uploads/products/padel-metalbone-1.jpg", "/uploads/products/padel-metalbone-2.jpg" });

        var pCrocs = CreateProduct(
            "bbbb0001-0000-0000-0000-000000000001",
            john.IdUser,
            "Crocs Classic Clog",
            300000,
            "Set sail with this stunning One Piece 'Thousand Sunny' edition of the Crocs Classic Clog, a must-have piece for true fans and collectors. This pair is in absolutely pristine condition and has never been worn. It was purchased strictly as a collector's item and kept purely for display purposes on a shelf.",
            now.AddMinutes(-5),
            new[] { "/uploads/products/crocs-sunny-1.jpg", "/uploads/products/crocs-sunny-2.jpg" });

        var pIphone = CreateProduct(
            "bbbb0002-0000-0000-0000-000000000002",
            john.IdUser,
            "iPhone 15 1TB",
            18000000,
            "iPhone 15 kapasitas 1TB warna biru pastel, resmi iBox Indonesia. Battery health 97%, fullset box dan kabel original USB-C.",
            now.AddMinutes(-6),
            new[] { "/uploads/products/iphone-15-1.jpg", "/uploads/products/iphone-15-2.jpg" });

        var pYamaha = CreateProduct(
            "bbbb0003-0000-0000-0000-000000000003",
            alex.IdUser,
            "Yamaha R6 2012",
            100000000,
            "Yamaha YZF-R6 tahun 2012 warna biru putih. Pajak hidup, knalpot racing slip-on, ban Pirelli Diablo Rosso masih tebal, siap pakai.",
            now.AddMinutes(-7),
            new[] { "/uploads/products/yamaha-r6-1.jpg", "/uploads/products/yamaha-r6-2.jpg" });

        var pLotto = CreateProduct(
            "bbbb0004-0000-0000-0000-000000000004",
            jane.IdUser,
            "Sepatu tennis Lotto",
            1500000,
            "Sepatu tennis Lotto Mirage size 42 EUR warna putih navy merah. Baru dipakai 2 kali di lapangan hardcourt, sol masih utuh.",
            now.AddMinutes(-8),
            new[] { "/uploads/products/lotto-tennis-1.jpg", "/uploads/products/lotto-tennis-2.jpg" });

        var extraMarketplace = new[]
        {
            CreateProduct("bbbb0005-0000-0000-0000-000000000005", john.IdUser, "Keychron K2 Mechanical Keyboard", 1150000, "Keyboard mekanikal wireless 75% brown switch, hot-swappable, RGB backlight, lengkap dengan box.", now.AddMinutes(-30), new[] { "/uploads/products/keyboard-mech-1.jpg" }),
            CreateProduct("bbbb0006-0000-0000-0000-000000000006", alex.IdUser, "MacBook Air M2 256GB Midnight", 14500000, "MacBook Air M2 13 inch 8GB/256GB warna Midnight. Cycle count rendah, fisik mulus tanpa dent.", now.AddMinutes(-40), new[] { "/uploads/products/macbook-air-1.jpg" }),
            CreateProduct("bbbb0007-0000-0000-0000-000000000007", jane.IdUser, "Sony WH-1000XM5 Noise Cancelling", 4200000, "Headphone wireless ANC terbaik dari Sony, warna hitam, earpad masih empuk, lengkap hardcase.", now.AddMinutes(-50), new[] { "/uploads/products/sony-wh1000-1.jpg" }),
            CreateProduct("bbbb0008-0000-0000-0000-000000000008", john.IdUser, "Nike Dunk Low Retro Panda US 9", 1650000, "Nike Dunk Low Panda original size US 9 / 42.5 EUR. Pemakaian wajar, insole bersih.", now.AddMinutes(-60), new[] { "/uploads/products/nike-dunk-1.jpg" }),
            CreateProduct("bbbb0009-0000-0000-0000-000000000009", alex.IdUser, "iPad Air M1 64GB WiFi Space Gray", 7800000, "iPad Air generasi 5 chip M1, layar mulus sudah terpasang tempered glass paperlike.", now.AddMinutes(-70), new[] { "/uploads/products/ipad-air-1.jpg" }),
            CreateProduct("bbbb0010-0000-0000-0000-000000000010", jane.IdUser, "Logitech MX Master 3S Wireless", 1350000, "Mouse produktivitas ergonomis dengan scroll wheel MagSpeed dan klik senyap.", now.AddMinutes(-80), new[] { "/uploads/products/logitech-mx-1.jpg" }),
            CreateProduct("bbbb0011-0000-0000-0000-000000000011", john.IdUser, "Kindle Paperwhite 11th Gen 16GB", 2100000, "E-reader Kindle Paperwhite layar 6.8 inch dengan warm light dan tahan air IPX8.", now.AddMinutes(-90), new[] { "/uploads/products/kindle-pw-1.jpg" }),
            CreateProduct("bbbb0012-0000-0000-0000-000000000012", jane.IdUser, "Stanley Quencher Tumbler 40oz", 650000, "Tumbler stainless steel original warna Rose Quartz kapasitas 1.18L, baru belum dipakai.", now.AddMinutes(-100), new[] { "/uploads/products/stanley-cup-1.jpg" }),
            CreateProduct("bbbb0013-0000-0000-0000-000000000013", alex.IdUser, "Fujifilm X-T30 Body Only Silver", 9500000, "Kamera mirrorless Fujifilm X-T30 sensor 26MP, shutter count rendah, bonus 2 baterai.", now.AddMinutes(-110), new[] { "/uploads/products/camera-fuji-1.jpg" }),
            CreateProduct("bbbb0014-0000-0000-0000-000000000014", john.IdUser, "Herschel Little America Backpack", 950000, "Tas ransel laptop 15 inch warna Navy Tan, bahan kuat dan kompartemen padded.", now.AddMinutes(-120), new[] { "/uploads/products/backpack-herschel-1.jpg" })
        };

        db.Products.AddRange(pHirostar, pMetalbone, pCrocs, pIphone, pYamaha, pLotto);
        db.Products.AddRange(extraMarketplace);

        var c1 = new Comment
        {
            IdComment = "cccc0001-0000-0000-0000-000000000001",
            IdProduct = pCrocs.IdProduct,
            IdUser = steven.IdUser,
            Message = "Is this still available?",
            Stsrc = true,
            Datein = now.AddMinutes(-45),
            Userin = steven.IdUser
        };

        var c2 = new Comment
        {
            IdComment = "cccc0002-0000-0000-0000-000000000002",
            IdProduct = pCrocs.IdProduct,
            IdUser = john.IdUser,
            Message = "Yes, it is! Let me know if you want to COD at campus.",
            Stsrc = true,
            Datein = now.AddMinutes(-30),
            Userin = john.IdUser
        };

        var c3 = new Comment
        {
            IdComment = "cccc0003-0000-0000-0000-000000000003",
            IdProduct = pHirostar.IdProduct,
            IdUser = alex.IdUser,
            Message = "Can the price be negotiated to 2000k? I want to buy the racket.",
            Stsrc = true,
            Datein = now.AddMinutes(-2),
            Userin = alex.IdUser
        };

        var c4 = new Comment
        {
            IdComment = "cccc0004-0000-0000-0000-000000000004",
            IdProduct = pHirostar.IdProduct,
            IdUser = jane.IdUser,
            Message = "Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!",
            Stsrc = true,
            Datein = now.AddHours(-1),
            Userin = jane.IdUser
        };

        db.Comments.AddRange(c1, c2, c3, c4);

        var n1 = new Notification
        {
            IdNotification = "dddd0001-0000-0000-0000-000000000001",
            IdRecipient = steven.IdUser,
            IdSender = alex.IdUser,
            IdProduct = pHirostar.IdProduct,
            IdComment = c3.IdComment,
            MessagePreview = c3.Message,
            IsRead = false,
            Stsrc = true,
            Datein = now.AddMinutes(-2),
            Userin = alex.IdUser
        };

        var n2 = new Notification
        {
            IdNotification = "dddd0002-0000-0000-0000-000000000002",
            IdRecipient = steven.IdUser,
            IdSender = jane.IdUser,
            IdProduct = pHirostar.IdProduct,
            IdComment = c4.IdComment,
            MessagePreview = c4.Message,
            IsRead = false,
            Stsrc = true,
            Datein = now.AddHours(-1),
            Userin = jane.IdUser
        };

        db.Notifications.AddRange(n1, n2);

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Product CreateProduct(
        string id,
        string sellerId,
        string name,
        decimal price,
        string description,
        DateTime createdAt,
        string[] imageUrls)
    {
        var product = new Product
        {
            IdProduct = id,
            IdSeller = sellerId,
            Name = name,
            Price = price,
            Description = description,
            IsSold = false,
            SoldAt = null,
            Stsrc = true,
            Datein = createdAt,
            Userin = sellerId
        };

        var order = 0;
        foreach (var url in imageUrls)
        {
            product.Images.Add(new ProductImage
            {
                IdProductImage = Guid.NewGuid().ToString(),
                IdProduct = id,
                ImageUrl = url,
                SortOrder = order++,
                Stsrc = true,
                Datein = createdAt,
                Userin = sellerId
            });
        }

        return product;
    }
}
