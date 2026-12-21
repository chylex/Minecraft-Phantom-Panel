using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Phantom.Common.Data;
using Phantom.Common.Data.Web.AuditLog;
using Phantom.Common.Data.Web.EventLog;
using Phantom.Common.Data.Web.Minecraft;
using Phantom.Controller.Database.Converters;
using Phantom.Controller.Database.Entities;
using Phantom.Controller.Database.Helpers;
using Phantom.Utils.Rpc;

namespace Phantom.Controller.Database;

[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
public class ApplicationDbContext : DbContext {
	public DbSet<RoleEntity> Roles { get; init; } = null!;
	public DbSet<PermissionEntity> Permissions { get; init; } = null!;
	public DbSet<UserEntity> Users { get; init; } = null!;
	
	public DbSet<AgentEntity> Agents { get; init; } = null!;
	public DbSet<InstanceEntity> Instances { get; init; } = null!;
	public DbSet<AuditLogEntity> AuditLog { get; init; } = null!;
	public DbSet<EventLogEntity> EventLog { get; init; } = null!;
	
	public AgentEntityUpsert AgentUpsert { get; }
	public InstanceEntityUpsert InstanceUpsert { get; }
	
	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {
		AgentUpsert = new AgentEntityUpsert(this);
		InstanceUpsert = new InstanceEntityUpsert(this);
	}
	
	protected override void OnModelCreating(ModelBuilder builder) {
		base.OnModelCreating(builder);
		
		builder.Entity<RoleEntity>(static b => {
			b.HasMany(static e => e.Permissions).WithMany().UsingEntity(
				"RolePermissions",
				static b => b.HasOne(typeof(PermissionEntity)).WithMany().HasForeignKey("PermissionId"),
				static b => b.HasOne(typeof(RoleEntity)).WithMany().HasForeignKey("RoleGuid"),
				static b => b.HasKey("RoleGuid", "PermissionId")
			);
		});
		
		builder.Entity<UserEntity>(static b => {
			b.HasIndex(static e => e.Name).IsUnique();
			
			b.HasMany(static e => e.Roles).WithMany().UsingEntity(
				static b => b.HasOne(typeof(RoleEntity)).WithMany().HasForeignKey("RoleGuid"),
				static b => b.HasOne(typeof(UserEntity)).WithMany().HasForeignKey("UserGuid"),
				static b => b.ToTable("UserRoles", "identity").HasKey("UserGuid", "RoleGuid")
			);
			
			b.HasMany(static e => e.ExplicitPermissions).WithMany().UsingEntity(
				static b => b.HasOne(typeof(PermissionEntity)).WithMany().HasForeignKey("PermissionId"),
				static b => b.HasOne(typeof(UserEntity)).WithMany().HasForeignKey("UserGuid"),
				static b => b.ToTable("UserPermissions", "identity").HasKey("UserGuid", "PermissionId")
			);
			
			b.HasMany(static e => e.ManagedAgents).WithMany().UsingEntity(
				static b => b.HasOne(typeof(AgentEntity)).WithMany().HasForeignKey("AgentGuid"),
				static b => b.HasOne(typeof(UserEntity)).WithMany().HasForeignKey("UserGuid"),
				static b => b.ToTable("UserAgentAccess", "identity").HasKey("UserGuid", "AgentGuid")
			);
		});
		
		builder.Entity<AuditLogEntity>(static b => {
			b.HasOne(static e => e.User).WithMany().HasForeignKey(static e => e.UserGuid).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
		});
	}
	
	protected override void ConfigureConventions(ModelConfigurationBuilder builder) {
		base.ConfigureConventions(builder);
		
		builder.Properties<AuditLogEventType>().HaveConversion<EnumToStringConverter<AuditLogEventType>>();
		builder.Properties<AuditLogSubjectType>().HaveConversion<EnumToStringConverter<AuditLogSubjectType>>();
		builder.Properties<EventLogEventType>().HaveConversion<EnumToStringConverter<EventLogEventType>>();
		builder.Properties<EventLogSubjectType>().HaveConversion<EnumToStringConverter<EventLogSubjectType>>();
		builder.Properties<MinecraftServerKind>().HaveConversion<EnumToStringConverter<MinecraftServerKind>>();
		
		builder.Properties<AuthSecret>().HaveConversion<AuthSecretConverter>();
		builder.Properties<RamAllocationUnits>().HaveConversion<RamAllocationUnitsConverter>();
	}
}
