using MessagePack;

namespace Phantom.Common.Data.Backups;

[MessagePackObject]
public sealed record BackupCreationResult(
	[property: Key(0)] BackupCreationResultKind Kind,
	[property: Key(1)] BackupCreationWarnings Warnings = BackupCreationWarnings.None
) {
	public sealed class Builder {
		public BackupCreationResultKind Kind { get; set; } = BackupCreationResultKind.Success;
		public BackupCreationWarnings Warnings { get; set; }
		
		public BackupCreationResult Build() {
			return new BackupCreationResult(Kind, Warnings);
		}
	}
}
