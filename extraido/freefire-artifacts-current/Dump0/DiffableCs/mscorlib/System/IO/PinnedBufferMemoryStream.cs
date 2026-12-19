// Dll : mscorlib.dll
// Namespace: System.IO
internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream // TypeDefIndex: 41139
{

	// Fields
	private byte[] _array; // 0x68
	private GCHandle _pinningHandle; // 0x70

	// Methods

	// RVA: 0x8A9A1BC Offset: 0x8A9A1BC VA: 0x8A9A1BC
	internal void .ctor(byte[] array) { }

	// RVA: 0x8A9A578 Offset: 0x8A9A578 VA: 0x8A9A578 Slot: 29
	public override int Read(Span<byte> buffer) { }

	// RVA: 0x8A9A820 Offset: 0x8A9A820 VA: 0x8A9A820 Slot: 32
	public override void Write(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8A9AB9C Offset: 0x8A9AB9C VA: 0x8A9AB9C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8A9AC4C Offset: 0x8A9AC4C VA: 0x8A9AC4C Slot: 15
	protected override void Dispose(bool disposing) { }
}
