// Dll : protobuf-net.dll
// Namespace: ProtoBuf
internal sealed class BufferPool // TypeDefIndex: 43463
{

	// Fields
	private static readonly object[] pool; // 0x0

	// Methods

	// RVA: 0x8C1A730 Offset: 0x8C1A730 VA: 0x8C1A730
	internal static byte[] GetBuffer() { }

	// RVA: 0x8C1A854 Offset: 0x8C1A854 VA: 0x8C1A854
	internal static void ResizeAndFlushLeft(ref byte[] buffer, int toFitAtLeastBytes, int copyFromIndex, int copyBytes) { }

	// RVA: 0x8C1A9B8 Offset: 0x8C1A9B8 VA: 0x8C1A9B8
	internal static void ReleaseBufferToPool(ref byte[] buffer) { }

	// RVA: 0x8C1AAC8 Offset: 0x8C1AAC8 VA: 0x8C1AAC8
	private static void .cctor() { }
}
