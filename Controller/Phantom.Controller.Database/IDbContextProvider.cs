namespace Phantom.Controller.Database;

public interface IDbContextProvider {
	ApplicationDbContext Get();
}
