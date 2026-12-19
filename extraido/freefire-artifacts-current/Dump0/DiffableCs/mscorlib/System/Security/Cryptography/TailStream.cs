// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
internal sealed class TailStream : Stream // TypeDefIndex: 40507
{

	// Fields
	private byte[] _Buffer; // 0x28
	private int _BufferSize; // 0x30
	private int _BufferIndex; // 0x34
	private bool _BufferFull; // 0x38

	// Properties
	public byte[] Buffer { get; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x89D9B68 Offset: 0x89D9B68 VA: 0x89D9B68
	public void .ctor(int bufferSize) { }

	// RVA: 0x89DA044 Offset: 0x89DA044 VA: 0x89DA044
	public void Clear() { }

	// RVA: 0x89DA078 Offset: 0x89DA078 VA: 0x89DA078 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89D9E68 Offset: 0x89D9E68 VA: 0x89D9E68
	public byte[] get_Buffer() { }

	// RVA: 0x89DA188 Offset: 0x89DA188 VA: 0x89DA188 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x89DA190 Offset: 0x89DA190 VA: 0x89DA190 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x89DA198 Offset: 0x89DA198 VA: 0x89DA198 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x89DA1A8 Offset: 0x89DA1A8 VA: 0x89DA1A8 Slot: 11
	public override long get_Length() { }

	// RVA: 0x89DA204 Offset: 0x89DA204 VA: 0x89DA204 Slot: 12
	public override long get_Position() { }

	// RVA: 0x89DA260 Offset: 0x89DA260 VA: 0x89DA260 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x89DA2BC Offset: 0x89DA2BC VA: 0x89DA2BC Slot: 16
	public override void Flush() { }

	// RVA: 0x89DA2C0 Offset: 0x89DA2C0 VA: 0x89DA2C0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x89DA31C Offset: 0x89DA31C VA: 0x89DA31C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x89DA378 Offset: 0x89DA378 VA: 0x89DA378 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x89DA3D4 Offset: 0x89DA3D4 VA: 0x89DA3D4 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }
}
