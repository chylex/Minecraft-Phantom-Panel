using MessagePack;
using Phantom.Utils.Cryptography;

namespace Phantom.Common.Data.Agent;

[MessagePackObject(AllowPrivate = true)]
public sealed partial class FileDownloadInfo {
	[Key(0)]
	public string Url { get; }
	
	[Key(1)]
	private readonly string? hash;
	
	[IgnoreMember]
	public Sha1String? Hash => hash == null ? null : Sha1String.FromString(hash);
	
	public FileDownloadInfo(string url, Sha1String? hash = null) : this(url, hash?.ToString()) {}
	
	[SerializationConstructor]
	private FileDownloadInfo(string url, string? hash) {
		this.Url = url;
		this.hash = hash;
	}
}
