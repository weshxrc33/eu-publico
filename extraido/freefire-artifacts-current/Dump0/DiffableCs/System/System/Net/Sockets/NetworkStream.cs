// Dll : System.dll
// Namespace: System.Net.Sockets
public class NetworkStream : Stream // TypeDefIndex: 43397
{

	// Fields
	private readonly Socket _streamSocket; // 0x28
	private readonly bool _ownsSocket; // 0x30
	private bool _readable; // 0x31
	private bool _writeable; // 0x32
	private int _closeTimeout; // 0x34
	private bool _cleanedUp; // 0x38
	private int _currentReadTimeout; // 0x3C
	private int _currentWriteTimeout; // 0x40

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x8CC8678 Offset: 0x8CC8678 VA: 0x8CC8678 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8CC8680 Offset: 0x8CC8680 VA: 0x8CC8680 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8CC8688 Offset: 0x8CC8688 VA: 0x8CC8688 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8CC8690 Offset: 0x8CC8690 VA: 0x8CC8690 Slot: 11
	public override long get_Length() { }

	// RVA: 0x8CC86E4 Offset: 0x8CC86E4 VA: 0x8CC86E4 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8CC8738 Offset: 0x8CC8738 VA: 0x8CC8738 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x8CC878C Offset: 0x8CC878C VA: 0x8CC878C Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x8CC87E0 Offset: 0x8CC87E0 VA: 0x8CC87E0 Slot: 28
	public override int Read(byte[] buffer, int offset, int size) { }

	// RVA: 0x8CC8BD0 Offset: 0x8CC8BD0 VA: 0x8CC8BD0 Slot: 31
	public override void Write(byte[] buffer, int offset, int size) { }

	// RVA: 0x8CC8FC0 Offset: 0x8CC8FC0 VA: 0x8CC8FC0 Slot: 16
	public override void Flush() { }

	// RVA: 0x8CC8FC4 Offset: 0x8CC8FC4 VA: 0x8CC8FC4 Slot: 27
	public override void SetLength(long value) { }
}
