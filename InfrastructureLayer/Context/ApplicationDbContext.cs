using DomainLayer.Models.Account;
using DomainLayer.Models.Profiles;
using DomainLayer.Models.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Context;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ProfileVisit> Visits => Set<ProfileVisit>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(user => user.PhoneNumber).IsUnique();
        model.Entity<User>().Property(user => user.SecurityStamp).IsConcurrencyToken();
        model.Entity<Role>().HasIndex(role => role.Name).IsUnique();
        model.Entity<UserRole>().HasIndex(item => new { item.UserId, item.RoleId }).IsUnique();
        model.Entity<Profile>().HasIndex(profile => profile.Slug).IsUnique();
        model.Entity<Profile>().Property(profile => profile.IsVerified).IsConcurrencyToken();
        model.Entity<ProfileMedia>().ToTable("ProfileMedia").HasKey(item => new { item.ProfileId, item.Kind, item.Position });
        model.Entity<ProfileMedia>().Property(item => item.FileName).IsConcurrencyToken();
        model.Entity<Tag>().HasIndex(tag => tag.Code).IsUnique();
        model.Entity<Tag>().Property(tag => tag.RowVersion).ValueGeneratedNever().IsConcurrencyToken();
        model.Entity<Order>().Property(order => order.RowVersion).ValueGeneratedNever().IsConcurrencyToken();
        model.Entity<Order>().HasIndex(order => order.TrackingCode).IsUnique();
        model.Entity<Order>().ComplexProperty(order => order.Detail, detail =>
        {
            detail.Property(item => item.PlanTitle).HasColumnName("PlanTitle");
            detail.Property(item => item.DurationDays).HasColumnName("DurationDays");
            detail.Property(item => item.Amount).HasColumnName("Amount");
        });
        model.Entity<Order>().HasIndex(order => order.Authority).IsUnique();
        model.Entity<Subscription>().HasIndex(item => item.OrderId).IsUnique();
        model.Entity<Subscription>().HasIndex(item => new { item.UserId, item.EndDate });
        model.Entity<ProfileVisit>().HasIndex(item => new { item.ProfileId, item.CreatedDate });
        model.Entity<User>().HasQueryFilter(user => !user.IsDelete);
        model.Entity<UserRole>().HasQueryFilter(item => !item.IsDelete && !item.User.IsDelete);
        model.Entity<Profile>().HasQueryFilter(profile => !profile.IsDelete && !profile.User.IsDelete);
        model.Entity<ContactLink>().HasQueryFilter(link => !link.IsDelete && !link.Profile.IsDelete && !link.Profile.User.IsDelete);
        model.Entity<Workplace>().HasQueryFilter(place => !place.IsDelete && !place.Profile.IsDelete && !place.Profile.User.IsDelete);
        model.Entity<ProfileVisit>().HasQueryFilter(visit => !visit.IsDelete && !visit.Profile.IsDelete && !visit.Profile.User.IsDelete);
        model.Entity<Tag>().HasQueryFilter(tag => !tag.IsDelete);
        model.Entity<Plan>().HasQueryFilter(plan => !plan.IsDelete);
        model.Entity<Order>().HasQueryFilter(order => !order.IsDelete && !order.User.IsDelete && !order.Plan.IsDelete);
        model.Entity<Subscription>().HasQueryFilter(item => !item.IsDelete && !item.User.IsDelete);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries().Where(entry => entry.State is EntityState.Modified or EntityState.Added))
        {
            if (entry.Entity is Tag tag) tag.RowVersion = Guid.NewGuid().ToByteArray();
            if (entry.Entity is Order order) order.RowVersion = Guid.NewGuid().ToByteArray();
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
