// Dll : mscorlib.dll
// Namespace: System.IO
[ComVisible(true)]
public class FileStream : Stream // TypeDefIndex: 41181
{

	// Fields
	internal const int DefaultBufferSize = 4096;
	private static byte[] buf_recycle; // 0x0
	private static readonly object buf_recycle_lock; // 0x8
	private byte[] buf; // 0x28
	private string name; // 0x30
	private SafeFileHandle safeHandle; // 0x38
	private bool isExposed; // 0x40
	private long append_startpos; // 0x48
	private FileAccess access; // 0x50
	private bool owner; // 0x54
	private bool async; // 0x55
	private bool canseek; // 0x56
	private bool anonymous; // 0x57
	private bool buf_dirty; // 0x58
	private int buf_size; // 0x5C
	private int buf_length; // 0x60
	private int buf_offset; // 0x64
	private long buf_start; // 0x68

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public virtual SafeFileHandle SafeFileHandle { get; }

	// Methods

	// RVA: 0x8AB6BC4 Offset: 0x8AB6BC4 VA: 0x8AB6BC4
	internal void .ctor(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	// RVA: 0x8AB7124 Offset: 0x8AB7124 VA: 0x8AB7124
	public void .ctor(string path, FileMode mode) { }

	// RVA: 0x8AB79E8 Offset: 0x8AB79E8 VA: 0x8AB79E8
	public void .ctor(string path, FileMode mode, FileAccess access) { }

	// RVA: 0x8AA79B4 Offset: 0x8AA79B4 VA: 0x8AA79B4
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share) { }

	// RVA: 0x8AA72A0 Offset: 0x8AA72A0 VA: 0x8AA72A0
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize) { }

	// RVA: 0x8AAB864 Offset: 0x8AAB864 VA: 0x8AAB864
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options) { }

	// RVA: 0x8AB7A3C Offset: 0x8AB7A3C VA: 0x8AB7A3C
	public void .ctor(SafeFileHandle handle, FileAccess access) { }

	// RVA: 0x8AB7AF4 Offset: 0x8AB7AF4 VA: 0x8AB7AF4
	public void .ctor(SafeFileHandle handle, FileAccess access, int bufferSize, bool isAsync) { }

	// RVA: 0x8AB7A24 Offset: 0x8AB7A24 VA: 0x8AB7A24
	internal void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool isAsync, bool anonymous) { }

	// RVA: 0x8AB7164 Offset: 0x8AB7164 VA: 0x8AB7164
	internal void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool anonymous, FileOptions options) { }

	// RVA: 0x8AB6DA0 Offset: 0x8AB6DA0 VA: 0x8AB6DA0
	private void Init(SafeFileHandle safeHandle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	// RVA: 0x8AB9534 Offset: 0x8AB9534 VA: 0x8AB9534 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8AB9548 Offset: 0x8AB9548 VA: 0x8AB9548 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8AB955C Offset: 0x8AB955C VA: 0x8AB955C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8AB9564 Offset: 0x8AB9564 VA: 0x8AB9564 Slot: 11
	public override long get_Length() { }

	// RVA: 0x8AB9898 Offset: 0x8AB9898 VA: 0x8AB9898 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8AB9A54 Offset: 0x8AB9A54 VA: 0x8AB9A54 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x8AB9B00 Offset: 0x8AB9B00 VA: 0x8AB9B00 Slot: 34
	public virtual SafeFileHandle get_SafeFileHandle() { }

	// RVA: 0x8AB9334 Offset: 0x8AB9334 VA: 0x8AB9334
	private void ExposeHandle() { }

	// RVA: 0x8AB9D3C Offset: 0x8AB9D3C VA: 0x8AB9D3C Slot: 30
	public override int ReadByte() { }

	// RVA: 0x8ABA04C Offset: 0x8ABA04C VA: 0x8ABA04C Slot: 33
	public override void WriteByte(byte value) { }

	// RVA: 0x8ABA1C0 Offset: 0x8ABA1C0 VA: 0x8ABA1C0 Slot: 28
	public override int Read([In] [Out] byte[] array, int offset, int count) { }

	// RVA: 0x8ABA480 Offset: 0x8ABA480 VA: 0x8ABA480
	private int ReadInternal(byte[] dest, int offset, int count) { }

	// RVA: 0x8ABA6E8 Offset: 0x8ABA6E8 VA: 0x8ABA6E8 Slot: 18
	public override IAsyncResult BeginRead(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	// RVA: 0x8ABAC3C Offset: 0x8ABAC3C VA: 0x8ABAC3C Slot: 19
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8ABAE0C Offset: 0x8ABAE0C VA: 0x8ABAE0C Slot: 31
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x8ABB0A4 Offset: 0x8ABB0A4 VA: 0x8ABB0A4
	private void WriteInternal(byte[] src, int offset, int count) { }

	// RVA: 0x8ABB4B8 Offset: 0x8ABB4B8 VA: 0x8ABB4B8 Slot: 22
	public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	// RVA: 0x8ABBB4C Offset: 0x8ABBB4C VA: 0x8ABBB4C Slot: 23
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x8ABBCE8 Offset: 0x8ABBCE8 VA: 0x8ABBCE8 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x8ABBFB8 Offset: 0x8ABBFB8 VA: 0x8ABBFB8 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x8ABC38C Offset: 0x8ABC38C VA: 0x8ABC38C Slot: 16
	public override void Flush() { }

	// RVA: 0x8ABC40C Offset: 0x8ABC40C VA: 0x8ABC40C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8ABC4BC Offset: 0x8ABC4BC VA: 0x8ABC4BC Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8ABC848 Offset: 0x8ABC848 VA: 0x8ABC848 Slot: 17
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x8ABC8D0 Offset: 0x8ABC8D0 VA: 0x8ABC8D0 Slot: 20
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8ABC8D4 Offset: 0x8ABC8D4 VA: 0x8ABC8D4 Slot: 24
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8ABA624 Offset: 0x8ABA624 VA: 0x8ABA624
	private int ReadSegment(byte[] dest, int dest_offset, int count) { }

	// RVA: 0x8ABB43C Offset: 0x8ABB43C VA: 0x8ABB43C
	private int WriteSegment(byte[] src, int src_offset, int count) { }

	// RVA: 0x8AB9BA0 Offset: 0x8AB9BA0 VA: 0x8AB9BA0
	private void FlushBuffer() { }

	// RVA: 0x8AB9728 Offset: 0x8AB9728 VA: 0x8AB9728
	private void FlushBufferIfDirty() { }

	// RVA: 0x8ABA010 Offset: 0x8ABA010 VA: 0x8ABA010
	private void RefillBuffer() { }

	// RVA: 0x8AB9ED0 Offset: 0x8AB9ED0 VA: 0x8AB9ED0
	private int ReadData(SafeHandle safeHandle, byte[] buf, int offset, int count) { }

	// RVA: 0x8AB903C Offset: 0x8AB903C VA: 0x8AB903C
	private void InitBuffer(int size, bool isZeroSize) { }

	// RVA: 0x8AB8700 Offset: 0x8AB8700 VA: 0x8AB8700
	private string GetSecureFileName(string filename) { }

	// RVA: 0x8AB854C Offset: 0x8AB854C VA: 0x8AB854C
	private string GetSecureFileName(string filename, bool full) { }

	// RVA: 0x8ABCA54 Offset: 0x8ABCA54 VA: 0x8ABCA54
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class ReadDelegate : MulticastDelegate // TypeDefIndex: 41179
{

	// Methods

	// RVA: 0x8ABAAAC Offset: 0x8ABAAAC VA: 0x8ABAAAC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8ABCBB4 Offset: 0x8ABCBB4 VA: 0x8ABCBB4 Slot: 13
	public virtual int Invoke(byte[] buffer, int offset, int count);

	// RVA: 0x8ABAB68 Offset: 0x8ABAB68 VA: 0x8ABAB68 Slot: 14
	public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int count, AsyncCallback callback, object object);

	// RVA: 0x8ABADE0 Offset: 0x8ABADE0 VA: 0x8ABADE0 Slot: 15
	public virtual int EndInvoke(IAsyncResult result);
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class WriteDelegate : MulticastDelegate // TypeDefIndex: 41180
{

	// Methods

	// RVA: 0x8ABB9BC Offset: 0x8ABB9BC VA: 0x8ABB9BC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8ABCC90 Offset: 0x8ABCC90 VA: 0x8ABCC90 Slot: 13
	public virtual void Invoke(byte[] buffer, int offset, int count);

	// RVA: 0x8ABBA78 Offset: 0x8ABBA78 VA: 0x8ABBA78 Slot: 14
	public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int count, AsyncCallback callback, object object);

	// RVA: 0x8ABBCDC Offset: 0x8ABBCDC VA: 0x8ABBCDC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
