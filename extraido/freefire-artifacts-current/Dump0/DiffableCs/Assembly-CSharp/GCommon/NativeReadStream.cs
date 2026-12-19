// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NativeReadStream : Stream // TypeDefIndex: 38884
{

	// Fields
	private readonly byte* _dataPtr; // 0x28
	private readonly long _length; // 0x30
	private long _position; // 0x38

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x7187620 Offset: 0x7187620 VA: 0x7187620
	public void .ctor(NativeArray<byte> nativeArray) { }

	// RVA: 0x7188328 Offset: 0x7188328 VA: 0x7188328 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x7188330 Offset: 0x7188330 VA: 0x7188330 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x7188338 Offset: 0x7188338 VA: 0x7188338 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x7188340 Offset: 0x7188340 VA: 0x7188340 Slot: 11
	public override long get_Length() { }

	// RVA: 0x7188348 Offset: 0x7188348 VA: 0x7188348 Slot: 12
	public override long get_Position() { }

	// RVA: 0x7188350 Offset: 0x7188350 VA: 0x7188350 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x71883D0 Offset: 0x71883D0 VA: 0x71883D0
	public byte* GetBufferPtr() { }

	// RVA: 0x71883D8 Offset: 0x71883D8 VA: 0x71883D8
	internal bool TryPeekStartupBuffer(int size, out byte* pointer) { }

	// RVA: 0x7188410 Offset: 0x7188410 VA: 0x7188410
	internal bool TryReadStartupBuffer(int size, out byte* pointer) { }

	// RVA: 0x7188454 Offset: 0x7188454 VA: 0x7188454 Slot: 30
	public override int ReadByte() { }

	// RVA: 0x718847C Offset: 0x718847C VA: 0x718847C Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x718866C Offset: 0x718866C VA: 0x718866C Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x7188768 Offset: 0x7188768 VA: 0x7188768 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x71887A8 Offset: 0x71887A8 VA: 0x71887A8 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x71887E8 Offset: 0x71887E8 VA: 0x71887E8 Slot: 16
	public override void Flush() { }
}
