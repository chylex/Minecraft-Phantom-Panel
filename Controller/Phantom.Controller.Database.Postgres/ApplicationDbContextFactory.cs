using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Phantom.Controller.Database.Postgres;

public sealed class ApplicationDbContextFactory(string connectionString) : IDbContextProvider {
	private readonly PooledDbContextFactory<ApplicationDbContext> factory = new (CreateOptions(connectionString), poolSize: 32);
	
	public ApplicationDbContext Get() {
		return factory.CreateDbContext();
	}
	
	private static DbContextOptions<ApplicationDbContext> CreateOptions(string connectionString) {
		var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
		builder.UseNpgsql(connectionString, ConfigureOptions);
		
		#if DEBUG
		builder.LogTo(static message => Debug.WriteLine(message), LogLevel.Information);
		#endif
		
		return builder.Options;
	}
	
	private static void ConfigureOptions(NpgsqlDbContextOptionsBuilder options) {
		options.CommandTimeout(10);
		options.MigrationsAssembly(typeof(ApplicationDbContextDesignFactory).Assembly.FullName);
	}
}
