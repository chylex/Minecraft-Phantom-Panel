namespace Phantom.Web.Components.Tables;

sealed class TableClickableRowContext(string? url) {
	private bool consumed;
	
	public string? GetUrlIfFirstCell() {
		if (consumed) {
			return null;
		}
		
		consumed = true;
		return url;
	}
}
