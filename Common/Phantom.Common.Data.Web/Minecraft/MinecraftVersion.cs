using MessagePack;

namespace Phantom.Common.Data.Web.Minecraft;

[MessagePackObject]
public sealed record MinecraftVersion(
	[property: Key(0)] string Id,
	[property: Key(1)] MinecraftVersionType Type,
	[property: Key(2)] string MetadataUrl
);
