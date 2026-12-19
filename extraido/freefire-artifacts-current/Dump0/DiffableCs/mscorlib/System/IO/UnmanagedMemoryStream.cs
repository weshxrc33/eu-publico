// Dll : mscorlib.dll
// Namespace: System.IO
public class UnmanagedMemoryStream : Stream // TypeDefIndex: 41150
{

	// Fields
	private SafeBuffer _buffer; // 0x28
	private byte* _mem; // 0x30
	private long _length; // 0x38
	private long _capacity; // 0x40
	private long _position; // 0x48
	private long _offset; // 0x50
	private FileAccess _access; // 0x58
	internal bool _isOpen; // 0x5C
	private Task<int> _lastReadTask; // 0x60

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	[CLSCompliant(false)]
	public byte* PositionPointer { get; }

	// Methods

	// RVA: 0x8A9A2EC Offset: 0x8A9A2EC VA: 0x8A9A2EC
	protected void .ctor() { }

	[CLSCompliant(false)]
	// RVA: 0x8AA0888 Offset: 0x8AA0888 VA: 0x8AA0888
	public void .ctor(byte* pointer, long length) { }

	[CLSCompliant(false)]
	// RVA: 0x8AA0914 Offset: 0x8AA0914 VA: 0x8AA0914
	public void .ctor(byte* pointer, long length, long capacity, FileAccess access) { }

	[CLSCompliant(false)]
	// RVA: 0x8A9A35C Offset: 0x8A9A35C VA: 0x8A9A35C
	protected void Initialize(byte* pointer, long length, long capacity, FileAccess access) { }

	// RVA: 0x8AA09B0 Offset: 0x8AA09B0 VA: 0x8AA09B0 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8AA09D0 Offset: 0x8AA09D0 VA: 0x8AA09D0 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8AA09D8 Offset: 0x8AA09D8 VA: 0x8AA09D8 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8A9AC9C Offset: 0x8A9AC9C VA: 0x8A9AC9C Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8AA09F8 Offset: 0x8AA09F8 VA: 0x8AA09F8
	private void EnsureNotClosed() { }

	// RVA: 0x8AA0A30 Offset: 0x8AA0A30 VA: 0x8AA0A30
	private void EnsureReadable() { }

	// RVA: 0x8AA0A88 Offset: 0x8AA0A88 VA: 0x8AA0A88
	private void EnsureWriteable() { }

	// RVA: 0x8AA0AE0 Offset: 0x8AA0AE0 VA: 0x8AA0AE0 Slot: 16
	public override void Flush() { }

	// RVA: 0x8AA0B18 Offset: 0x8AA0B18 VA: 0x8AA0B18 Slot: 17
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x8AA0D14 Offset: 0x8AA0D14 VA: 0x8AA0D14 Slot: 11
	public override long get_Length() { }

	// RVA: 0x8AA0D54 Offset: 0x8AA0D54 VA: 0x8AA0D54 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8AA0DB4 Offset: 0x8AA0DB4 VA: 0x8AA0DB4 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x8AA0E7C Offset: 0x8AA0E7C VA: 0x8AA0E7C
	public byte* get_PositionPointer() { }

	// RVA: 0x8AA0F78 Offset: 0x8AA0F78 VA: 0x8AA0F78 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x8AA112C Offset: 0x8AA112C VA: 0x8AA112C Slot: 29
	public override int Read(Span<byte> buffer) { }

	// RVA: 0x8A9A57C Offset: 0x8A9A57C VA: 0x8A9A57C
	internal int ReadCore(Span<byte> buffer) { }

	// RVA: 0x8AA1268 Offset: 0x8AA1268 VA: 0x8AA1268 Slot: 20
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8AA1600 Offset: 0x8AA1600 VA: 0x8AA1600 Slot: 21
	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8AA1998 Offset: 0x8AA1998 VA: 0x8AA1998 Slot: 30
	public override int ReadByte() { }

	// RVA: 0x8AA1B64 Offset: 0x8AA1B64 VA: 0x8AA1B64 Slot: 26
	public override long Seek(long offset, SeekOrigin loc) { }

	// RVA: 0x8AA1C8C Offset: 0x8AA1C8C VA: 0x8AA1C8C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x8AA1E80 Offset: 0x8AA1E80 VA: 0x8AA1E80 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x8AA2060 Offset: 0x8AA2060 VA: 0x8AA2060 Slot: 32
	public override void Write(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8A9A824 Offset: 0x8A9A824 VA: 0x8A9A824
	internal void WriteCore(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8AA2144 Offset: 0x8AA2144 VA: 0x8AA2144 Slot: 24
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8AA24A0 Offset: 0x8AA24A0 VA: 0x8AA24A0 Slot: 25
	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8AA27AC Offset: 0x8AA27AC VA: 0x8AA27AC Slot: 33
	public override void WriteByte(byte value) { }
}
