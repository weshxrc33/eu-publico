// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression.Streams
public class InflaterInputStream : Stream // TypeDefIndex: 1234
{

	// Fields
	private bool m_EnableReadOptimize; // 0x28
	protected Inflater inf; // 0x30
	protected InflaterInputBuffer inputBuffer; // 0x38
	private Stream baseInputStream; // 0x40
	protected long csize; // 0x48
	private bool isClosed; // 0x50
	private bool isStreamOwner; // 0x51

	// Properties
	public bool IsStreamOwner { get; set; }
	public virtual int Available { get; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1CDD4CC Offset: 0x1CDD4CC VA: 0x1CDD4CC
	public void .ctor(Stream baseInputStream) { }

	// RVA: 0x1CDD650 Offset: 0x1CDD650 VA: 0x1CDD650
	public void .ctor(Stream baseInputStream, Inflater inf) { }

	// RVA: 0x1CDD540 Offset: 0x1CDD540 VA: 0x1CDD540
	public void .ctor(Stream baseInputStream, Inflater inflater, int bufferSize) { }

	// RVA: 0x1CDD658 Offset: 0x1CDD658 VA: 0x1CDD658
	public void Reset(Stream baseInputStream, int bufferSize) { }

	// RVA: 0x1CDD868 Offset: 0x1CDD868 VA: 0x1CDD868
	public bool get_IsStreamOwner() { }

	// RVA: 0x1CDD870 Offset: 0x1CDD870 VA: 0x1CDD870
	public void set_IsStreamOwner(bool value) { }

	// RVA: 0x1CDD878 Offset: 0x1CDD878 VA: 0x1CDD878
	public long Skip(long count) { }

	// RVA: 0x1CDD9FC Offset: 0x1CDD9FC VA: 0x1CDD9FC
	protected void StopDecrypting() { }

	// RVA: 0x1CDDA18 Offset: 0x1CDDA18 VA: 0x1CDDA18 Slot: 34
	public virtual int get_Available() { }

	// RVA: 0x1CDDA60 Offset: 0x1CDDA60 VA: 0x1CDDA60
	protected void Fill() { }

	// RVA: 0x1CDDB38 Offset: 0x1CDDB38 VA: 0x1CDDB38 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1CDDB70 Offset: 0x1CDDB70 VA: 0x1CDDB70 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1CDDB78 Offset: 0x1CDDB78 VA: 0x1CDDB78 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x1CDDB80 Offset: 0x1CDDB80 VA: 0x1CDDB80 Slot: 11
	public override long get_Length() { }

	// RVA: 0x1CDDB9C Offset: 0x1CDDB9C VA: 0x1CDDB9C Slot: 12
	public override long get_Position() { }

	// RVA: 0x1CDDBD4 Offset: 0x1CDDBD4 VA: 0x1CDDBD4 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x1CDDC28 Offset: 0x1CDDC28 VA: 0x1CDDC28 Slot: 16
	public override void Flush() { }

	// RVA: 0x1CDDC64 Offset: 0x1CDDC64 VA: 0x1CDDC64 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1CDDCB8 Offset: 0x1CDDCB8 VA: 0x1CDDCB8 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1CDDD0C Offset: 0x1CDDD0C VA: 0x1CDDD0C Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CDDD60 Offset: 0x1CDDD60 VA: 0x1CDDD60 Slot: 33
	public override void WriteByte(byte value) { }

	// RVA: 0x1CDDDB4 Offset: 0x1CDDDB4 VA: 0x1CDDDB4 Slot: 22
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1CDDE08 Offset: 0x1CDDE08 VA: 0x1CDDE08 Slot: 14
	public override void Close() { }

	// RVA: 0x1CDDE6C Offset: 0x1CDDE6C VA: 0x1CDDE6C Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CDDFD4 Offset: 0x1CDDFD4 VA: 0x1CDDFD4
	public void SetReadOptimize(bool optimize) { }

	// RVA: 0x1CDDFDC Offset: 0x1CDDFDC VA: 0x1CDDFDC Slot: 35
	public virtual int OptimizeRead(byte[] buffer, int offset, int count) { }
}
