// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public class StreamReader : TextReader // TypeDefIndex: 41142
{

	// Fields
	public static readonly StreamReader Null; // 0x0
	private const int DefaultBufferSize = 1024;
	private const int DefaultFileStreamBufferSize = 4096;
	private const int MinBufferSize = 128;
	private Stream _stream; // 0x18
	private Encoding _encoding; // 0x20
	private Decoder _decoder; // 0x28
	private byte[] _byteBuffer; // 0x30
	private char[] _charBuffer; // 0x38
	private int _charPos; // 0x40
	private int _charLen; // 0x44
	private int _byteLen; // 0x48
	private int _bytePos; // 0x4C
	private int _maxCharsPerBuffer; // 0x50
	private bool _detectEncoding; // 0x54
	private bool _checkPreamble; // 0x55
	private bool _isBlocked; // 0x56
	private bool _closable; // 0x57
	private Task _asyncReadTask; // 0x58

	// Properties
	public virtual Stream BaseStream { get; }
	internal bool LeaveOpen { get; }
	public bool EndOfStream { get; }

	// Methods

	// RVA: 0x8A9ACAC Offset: 0x8A9ACAC VA: 0x8A9ACAC
	private void CheckAsyncTaskInProgress() { }

	// RVA: 0x8A9AD60 Offset: 0x8A9AD60 VA: 0x8A9AD60
	private static void ThrowAsyncIOInProgress() { }

	// RVA: 0x8A9ADB4 Offset: 0x8A9ADB4 VA: 0x8A9ADB4
	internal void .ctor() { }

	// RVA: 0x8A9AED4 Offset: 0x8A9AED4 VA: 0x8A9AED4
	public void .ctor(Stream stream) { }

	// RVA: 0x8A9AF14 Offset: 0x8A9AF14 VA: 0x8A9AF14
	public void .ctor(Stream stream, bool detectEncodingFromByteOrderMarks) { }

	// RVA: 0x8A9B1C8 Offset: 0x8A9B1C8 VA: 0x8A9B1C8
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x8A9AF60 Offset: 0x8A9AF60 VA: 0x8A9AF60
	public void .ctor(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	// RVA: 0x8A9B35C Offset: 0x8A9B35C VA: 0x8A9B35C
	public void .ctor(string path) { }

	// RVA: 0x8A9B398 Offset: 0x8A9B398 VA: 0x8A9B398
	public void .ctor(string path, bool detectEncodingFromByteOrderMarks) { }

	// RVA: 0x8A9B680 Offset: 0x8A9B680 VA: 0x8A9B680
	public void .ctor(string path, Encoding encoding) { }

	// RVA: 0x8A9B68C Offset: 0x8A9B68C VA: 0x8A9B68C
	public void .ctor(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks) { }

	// RVA: 0x8A9B3E0 Offset: 0x8A9B3E0 VA: 0x8A9B3E0
	public void .ctor(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize) { }

	// RVA: 0x8A9B1D8 Offset: 0x8A9B1D8 VA: 0x8A9B1D8
	private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	// RVA: 0x8A9B694 Offset: 0x8A9B694 VA: 0x8A9B694
	internal void Init(Stream stream) { }

	// RVA: 0x8A9B6C4 Offset: 0x8A9B6C4 VA: 0x8A9B6C4 Slot: 7
	public override void Close() { }

	// RVA: 0x8A9B6F8 Offset: 0x8A9B6F8 VA: 0x8A9B6F8 Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8A9B900 Offset: 0x8A9B900 VA: 0x8A9B900 Slot: 14
	public virtual Stream get_BaseStream() { }

	// RVA: 0x8A9B83C Offset: 0x8A9B83C VA: 0x8A9B83C
	internal bool get_LeaveOpen() { }

	// RVA: 0x8A9B908 Offset: 0x8A9B908 VA: 0x8A9B908
	public bool get_EndOfStream() { }

	// RVA: 0x8A9B9BC Offset: 0x8A9B9BC VA: 0x8A9B9BC Slot: 9
	public override int Peek() { }

	// RVA: 0x8A9BA9C Offset: 0x8A9BA9C VA: 0x8A9BA9C Slot: 10
	public override int Read() { }

	// RVA: 0x8A9BB7C Offset: 0x8A9BB7C VA: 0x8A9BB7C Slot: 11
	public override int Read(char[] buffer, int index, int count) { }

	// RVA: 0x8A9BD28 Offset: 0x8A9BD28 VA: 0x8A9BD28
	private int ReadSpan(Span<char> buffer) { }

	// RVA: 0x8A9C3E8 Offset: 0x8A9C3E8 VA: 0x8A9C3E8 Slot: 12
	public override string ReadToEnd() { }

	// RVA: 0x8A9C514 Offset: 0x8A9C514 VA: 0x8A9C514
	private void CompressBuffer(int n) { }

	// RVA: 0x8A9C55C Offset: 0x8A9C55C VA: 0x8A9C55C
	private void DetectEncoding() { }

	// RVA: 0x8A9C878 Offset: 0x8A9C878 VA: 0x8A9C878
	private bool IsPreamble() { }

	// RVA: 0x8A9C9D8 Offset: 0x8A9C9D8 VA: 0x8A9C9D8 Slot: 15
	internal virtual int ReadBuffer() { }

	// RVA: 0x8A9BFF8 Offset: 0x8A9BFF8 VA: 0x8A9BFF8
	private int ReadBuffer(Span<char> userBuffer, out bool readToUserBuffer) { }

	// RVA: 0x8A9CBCC Offset: 0x8A9CBCC VA: 0x8A9CBCC Slot: 13
	public override string ReadLine() { }

	// RVA: 0x8A9CEAC Offset: 0x8A9CEAC VA: 0x8A9CEAC
	internal bool DataAvailable() { }

	// RVA: 0x8A9CEBC Offset: 0x8A9CEBC VA: 0x8A9CEBC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class NullStreamReader : StreamReader // TypeDefIndex: 41141
{

	// Properties
	public override Stream BaseStream { get; }

	// Methods

	// RVA: 0x8A9CF38 Offset: 0x8A9CF38 VA: 0x8A9CF38
	internal void .ctor() { }

	// RVA: 0x8A9D00C Offset: 0x8A9D00C VA: 0x8A9D00C Slot: 14
	public override Stream get_BaseStream() { }

	// RVA: 0x8A9D088 Offset: 0x8A9D088 VA: 0x8A9D088 Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8A9D08C Offset: 0x8A9D08C VA: 0x8A9D08C Slot: 9
	public override int Peek() { }

	// RVA: 0x8A9D094 Offset: 0x8A9D094 VA: 0x8A9D094 Slot: 10
	public override int Read() { }

	// RVA: 0x8A9D09C Offset: 0x8A9D09C VA: 0x8A9D09C Slot: 11
	public override int Read(char[] buffer, int index, int count) { }

	// RVA: 0x8A9D0A4 Offset: 0x8A9D0A4 VA: 0x8A9D0A4 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x8A9D0AC Offset: 0x8A9D0AC VA: 0x8A9D0AC Slot: 12
	public override string ReadToEnd() { }

	// RVA: 0x8A9D0F8 Offset: 0x8A9D0F8 VA: 0x8A9D0F8 Slot: 15
	internal override int ReadBuffer() { }
}
