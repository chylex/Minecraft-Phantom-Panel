using System.Buffers;
using MessagePack;

namespace Phantom.Utils.Rpc.Message;

public static class MessageSerialization {
	private static readonly MessagePackSerializerOptions SerializerOptions = MessagePackSerializerOptions.DotNetOptimizedAot with {
		MaxBufferedMessageSize = 1024 * 1024 * 8,
		MaxDepth = 32,
		RejectTrailingData = true,
	};
	
	public static ReadOnlyMemory<byte> Serialize<T>(T value) {
		var buffer = new ArrayBufferWriter<byte>();
		MessagePackSerializer.Serialize(buffer, value, SerializerOptions);
		return buffer.WrittenMemory;
	}
	
	public static T Deserialize<T>(ReadOnlyMemory<byte> buffer) {
		return MessagePackSerializer.Deserialize<T>(buffer.Span, SerializerOptions);
	}
}
