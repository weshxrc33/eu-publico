// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public class MemoryStream : Stream // TypeDefIndex: 41136
{

	// Fields
	private byte[] _buffer; // 0x28
	private int _origin; // 0x30
	private int _position; // 0x34
	private int _length; // 0x38
	private int _capacity; // 0x3C
	private bool _expandable; // 0x40
	private bool _writable; // 0x41
	private bool _exposable; // 0x42
	private bool _isOpen; // 0x43
	private Task<int> _lastReadTask; // 0x48
	private const int MemStreamMaxLength = 251658498;

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public virtual int Capacity { get; set; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x8A96770 Offset: 0x8A96770 VA: 0x8A96770
	public void .ctor() { }

	// RVA: 0x8A96778 Offset: 0x8A96778 VA: 0x8A96778
	public void .ctor(int capacity) { }

	// RVA: 0x8A968CC Offset: 0x8A968CC VA: 0x8A968CC
	public void .ctor(byte[] buffer) { }

	// RVA: 0x8A968D4 Offset: 0x8A968D4 VA: 0x8A968D4
	public void .ctor(byte[] buffer, bool writable) { }

	// RVA: 0x8A969F0 Offset: 0x8A969F0 VA: 0x8A969F0
	public void .ctor(byte[] buffer, int index, int count) { }

	// RVA: 0x8A96C10 Offset: 0x8A96C10 VA: 0x8A96C10
	public void .ctor(byte[] buffer, int index, int count, bool writable) { }

	// RVA: 0x8A969FC Offset: 0x8A969FC VA: 0x8A969FC
	public void .ctor(byte[] buffer, int index, int count, bool writable, bool publiclyVisible) { }

	// RVA: 0x8A96C18 Offset: 0x8A96C18 VA: 0x8A96C18 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8A96C20 Offset: 0x8A96C20 VA: 0x8A96C20 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8A96C28 Offset: 0x8A96C28 VA: 0x8A96C28 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8A96C30 Offset: 0x8A96C30 VA: 0x8A96C30
	private void EnsureNotClosed() { }

	// RVA: 0x8A96C68 Offset: 0x8A96C68 VA: 0x8A96C68
	private void EnsureWriteable() { }

	// RVA: 0x8A96CC0 Offset: 0x8A96CC0 VA: 0x8A96CC0 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8A96DA4 Offset: 0x8A96DA4 VA: 0x8A96DA4
	private bool EnsureCapacity(int value) { }

	// RVA: 0x8A96E7C Offset: 0x8A96E7C VA: 0x8A96E7C Slot: 16
	public override void Flush() { }

	// RVA: 0x8A96E80 Offset: 0x8A96E80 VA: 0x8A96E80 Slot: 17
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x8A9707C Offset: 0x8A9707C VA: 0x8A9707C Slot: 34
	public virtual byte[] GetBuffer() { }

	// RVA: 0x8A970E0 Offset: 0x8A970E0 VA: 0x8A970E0 Slot: 35
	public virtual bool TryGetBuffer(out ArraySegment<byte> buffer) { }

	// RVA: 0x8A97194 Offset: 0x8A97194 VA: 0x8A97194
	internal byte[] InternalGetBuffer() { }

	// RVA: 0x8A9719C Offset: 0x8A9719C VA: 0x8A9719C
	internal int InternalGetPosition() { }

	// RVA: 0x8A971A4 Offset: 0x8A971A4 VA: 0x8A971A4
	internal int InternalReadInt32() { }

	// RVA: 0x8A97280 Offset: 0x8A97280 VA: 0x8A97280
	internal int InternalEmulateRead(int count) { }

	// RVA: 0x8A972D8 Offset: 0x8A972D8 VA: 0x8A972D8 Slot: 36
	public virtual int get_Capacity() { }

	// RVA: 0x8A9731C Offset: 0x8A9731C VA: 0x8A9731C Slot: 37
	public virtual void set_Capacity(int value) { }

	// RVA: 0x8A974F0 Offset: 0x8A974F0 VA: 0x8A974F0 Slot: 11
	public override long get_Length() { }

	// RVA: 0x8A97538 Offset: 0x8A97538 VA: 0x8A97538 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8A9757C Offset: 0x8A9757C VA: 0x8A9757C Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x8A97660 Offset: 0x8A97660 VA: 0x8A97660 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x8A978D0 Offset: 0x8A978D0 VA: 0x8A978D0 Slot: 29
	public override int Read(Span<byte> buffer) { }

	// RVA: 0x8A97AE4 Offset: 0x8A97AE4 VA: 0x8A97AE4 Slot: 20
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8A97ED0 Offset: 0x8A97ED0 VA: 0x8A97ED0 Slot: 21
	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8A9830C Offset: 0x8A9830C VA: 0x8A9830C Slot: 30
	public override int ReadByte() { }

	// RVA: 0x8A98398 Offset: 0x8A98398 VA: 0x8A98398 Slot: 26
	public override long Seek(long offset, SeekOrigin loc) { }

	// RVA: 0x8A98524 Offset: 0x8A98524 VA: 0x8A98524 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x8A98638 Offset: 0x8A98638 VA: 0x8A98638 Slot: 38
	public virtual byte[] ToArray() { }

	// RVA: 0x8A986EC Offset: 0x8A986EC VA: 0x8A986EC Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x8A98A24 Offset: 0x8A98A24 VA: 0x8A98A24 Slot: 32
	public override void Write(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8A98CA4 Offset: 0x8A98CA4 VA: 0x8A98CA4 Slot: 24
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8A9906C Offset: 0x8A9906C VA: 0x8A9906C Slot: 25
	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8A99418 Offset: 0x8A99418 VA: 0x8A99418 Slot: 33
	public override void WriteByte(byte value) { }
}
