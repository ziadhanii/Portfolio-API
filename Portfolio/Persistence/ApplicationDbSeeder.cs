namespace Portfolio.Persistence;

public static class ApplicationDbSeeder
{
    public static async Task SeedAdmin(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger)
    {
        if (await userManager.Users.AnyAsync())
        {
            return;
        }

        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Seed:AdminPassword is not configured and the database has no users yet. " +
                "Set the Seed__AdminPassword environment variable to the password for the initial admin account.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            FirstName = "Ziad",
            LastName = "Hany",
            ShortBio = "Software Developer",
            Bio = "Passionate .NET Developer with experience in web applications.",
            ProfileImageUrl = "https://example.com/profile.jpg",
            JobTitle = "Backend Developer",
            Location = "Tanta, Egypt",
            LinkedInUrl = "https://linkedin.com/in/ziad-hani",
            GitHubUrl = "https://github.com/ziadhanii",
            DateCreated = DateTime.UtcNow,
            UserName = "ziadhany",
            NormalizedUserName = "ZIADHANY",
            Email = "ziadhani64@gmail.com",
            NormalizedEmail = "ZIADHANY64@GMAIL.COM",
            EmailConfirmed = true,
            PhoneNumber = "01554530991",
            PhoneNumberConfirmed = true,
            TwoFactorEnabled = false,
            LockoutEnabled = true,
            AccessFailedCount = 0
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Seeding the initial admin user failed: " +
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        logger.LogInformation("Seeded the initial admin user {UserName}", user.UserName);
    }
}