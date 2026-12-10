using System.Net;
using System.Text.RegularExpressions;

namespace Phantom.Web.Services.Instances;

static partial class InstanceLogHtmlFilters {
	/// <summary>
	/// Matches IPv4 addresses.
	/// </summary>
	[GeneratedRegex(@"\b((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\b", RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture)]
	private static partial Regex Ipv4();
	
	/// <summary>
	/// Matches full IPv6 addresses in square brackets. Does not match compressed IPv6 addresses since Java's <c>toString()</c> currently expands them.
	/// </summary>
	[GeneratedRegex(@"\[([0-9a-fA-F]{1,4}:){7}([0-9a-fA-F]{1,4})\]", RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture)]
	private static partial Regex Ipv6();
	
	/// <summary>
	/// Matches the beginning of the log line to find the log level.
	/// </summary>
	[GeneratedRegex(@"^\[?[^[]+\[(?:[^\/\]]*?\/)?(.*?)\]", RegexOptions.NonBacktracking)]
	private static partial Regex LogLevel();
	
	/// <summary>
	/// Matches when the beginning of the log line contains an Exception or Error.
	/// </summary>
	[GeneratedRegex(@"^[a-z][a-z0-9_\.]+\..*?(Exception|Error)", RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase)]
	private static partial Regex StartsWithThrowableName();
	
	public static InstanceLogLine Process(string line) {
		InstanceLogLevel logLevel = GetLogLevelClass(line);
		
		line = WebUtility.HtmlEncode(line);
		line = Ipv4().Replace(line, "<span class='monospace censored'>x.x.x.x</span>");
		line = Ipv6().Replace(line, "<span class='monospace censored'>x::x</span>");
		
		return new InstanceLogLine(logLevel, line);
	}
	
	private static InstanceLogLevel GetLogLevelClass(string line) {
		var logLevelMatch = LogLevel().Match(line);
		if (logLevelMatch.Success) {
			return logLevelMatch.Groups[1].Value switch {
				"ERROR" or "SEVERE"  => InstanceLogLevel.Error,
				"WARN"  or "WARNING" => InstanceLogLevel.Warning,
				_                    => InstanceLogLevel.Info,
			};
		}
		
		if (line.StartsWith("WARNING:")) {
			return InstanceLogLevel.Warning;
		}
		
		if (line.StartsWith("Exception in thread ") || line.StartsWith("\tat ") || StartsWithThrowableName().IsMatch(line)) {
			return InstanceLogLevel.Error;
		}
		
		return InstanceLogLevel.Info;
	}
}
