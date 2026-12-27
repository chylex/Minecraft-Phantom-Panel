using MemoryPack;

namespace Phantom.Common.Data.Web.Users;

[MemoryPackable(GenerateType.VersionTolerant)]
public readonly partial record struct NewUserInformation(
	[property: MemoryPackOrder(0)] string Name
);
