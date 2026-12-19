// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public class StreamWriter : TextWriter // TypeDefIndex: 41143
{

	// Fields
	internal const int DefaultBufferSize = 1024;
	private const int DefaultFileStreamBufferSize = 4096;
	private const int MinBufferSize = 128;
	private const int DontCopyOnWriteLineThreshold = 512;
	public static readonly StreamWriter Null; // 0x0
	private Stream _stream; // 0x30
	private Encoding _encoding; // 0x38
	private Encoder _encoder; // 0x40
	private byte[] _byteBuffer; // 0x48
	private char[] _charBuffer; // 0x50
	private int _charPos; // 0x58
	private int _charLen; // 0x5C
	private bool _autoFlush; // 0x60
	private bool _haveWrittenPreamble; // 0x61
	private bool _closable; // 0x62
	private Task _asyncWriteTask; // 0x68

	// Properties
	private static Encoding UTF8NoBOM { get; }
	public virtual bool AutoFlush { set; }
	internal bool LeaveOpen { get; }

	// Methods

	// RVA: 0x8A9D100 Offset: 0x8A9D100 VA: 0x8A9D100
	private void CheckAsyncTaskInProgress() { }

	// RVA: 0x8A9D1B4 Offset: 0x8A9D1B4 VA: 0x8A9D1B4
	private static void ThrowAsyncIOInProgress() { }

	// RVA: 0x8A9D208 Offset: 0x8A9D208 VA: 0x8A9D208
	private static Encoding get_UTF8NoBOM() { }

	// RVA: 0x8A9D278 Offset: 0x8A9D278 VA: 0x8A9D278
	internal void .ctor() { }

	// RVA: 0x8A9D438 Offset: 0x8A9D438 VA: 0x8A9D438
	public void .ctor(Stream stream) { }

	// RVA: 0x8A9D77C Offset: 0x8A9D77C VA: 0x8A9D77C
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x8A9D51C Offset: 0x8A9D51C VA: 0x8A9D51C
	public void .ctor(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen) { }

	// RVA: 0x8A9D934 Offset: 0x8A9D934 VA: 0x8A9D934
	public void .ctor(string path) { }

	// RVA: 0x8A9DCC0 Offset: 0x8A9DCC0 VA: 0x8A9DCC0
	public void .ctor(string path, bool append) { }

	// RVA: 0x8A9DDB0 Offset: 0x8A9DDB0 VA: 0x8A9DDB0
	public void .ctor(string path, bool append, Encoding encoding) { }

	// RVA: 0x8A9DA18 Offset: 0x8A9DA18 VA: 0x8A9DA18
	public void .ctor(string path, bool append, Encoding encoding, int bufferSize) { }

	// RVA: 0x8A9D788 Offset: 0x8A9D788 VA: 0x8A9D788
	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen) { }

	// RVA: 0x8A9DE5C Offset: 0x8A9DE5C VA: 0x8A9DE5C Slot: 8
	public override void Close() { }

	// RVA: 0x8A9DEF4 Offset: 0x8A9DEF4 VA: 0x8A9DEF4 Slot: 9
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8A9E2B4 Offset: 0x8A9E2B4 VA: 0x8A9E2B4 Slot: 10
	public override void Flush() { }

	// RVA: 0x8A9DF94 Offset: 0x8A9DF94 VA: 0x8A9DF94
	private void Flush(bool flushStream, bool flushEncoder) { }

	// RVA: 0x8A9E2E0 Offset: 0x8A9E2E0 VA: 0x8A9E2E0 Slot: 20
	public virtual void set_AutoFlush(bool value) { }

	// RVA: 0x8A9E324 Offset: 0x8A9E324 VA: 0x8A9E324
	internal bool get_LeaveOpen() { }

	// RVA: 0x8A9E334 Offset: 0x8A9E334 VA: 0x8A9E334 Slot: 12
	public override void Write(char value) { }

	// RVA: 0x8A9E3C8 Offset: 0x8A9E3C8 VA: 0x8A9E3C8 Slot: 13
	public override void Write(char[] buffer) { }

	// RVA: 0x8A9E79C Offset: 0x8A9E79C VA: 0x8A9E79C Slot: 14
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8A9E9E0 Offset: 0x8A9E9E0 VA: 0x8A9E9E0
	private void WriteSpan(ReadOnlySpan<char> buffer, bool appendNewLine) { }

	// RVA: 0x8A9ED3C Offset: 0x8A9ED3C VA: 0x8A9ED3C Slot: 15
	public override void Write(string value) { }

	// RVA: 0x8A9EDB4 Offset: 0x8A9EDB4 VA: 0x8A9EDB4 Slot: 17
	public override void WriteLine(string value) { }

	// RVA: 0x8A9EE30 Offset: 0x8A9EE30 VA: 0x8A9EE30
	private static void .cctor() { }
}
