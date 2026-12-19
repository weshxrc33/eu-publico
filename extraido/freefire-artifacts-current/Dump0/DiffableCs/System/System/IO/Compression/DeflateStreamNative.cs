// Dll : System.dll
// Namespace: System.IO.Compression
internal class DeflateStreamNative // TypeDefIndex: 43323
{

	// Fields
	private DeflateStreamNative.UnmanagedReadOrWrite feeder; // 0x10
	private Stream base_stream; // 0x18
	private DeflateStreamNative.SafeDeflateStreamHandle z_stream; // 0x20
	private GCHandle data; // 0x28
	private bool disposed; // 0x30
	private byte[] io_buffer; // 0x38
	private Exception last_error; // 0x40

	// Methods

	// RVA: 0x8CBCB30 Offset: 0x8CBCB30 VA: 0x8CBCB30
	private void .ctor() { }

	// RVA: 0x8CBA910 Offset: 0x8CBA910 VA: 0x8CBA910
	public static DeflateStreamNative Create(Stream compressedStream, CompressionMode mode, bool gzip) { }

	// RVA: 0x8CBCC80 Offset: 0x8CBCC80 VA: 0x8CBCC80 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8CBAD48 Offset: 0x8CBAD48 VA: 0x8CBAD48
	public void Dispose(bool disposing) { }

	// RVA: 0x8CBB5E0 Offset: 0x8CBB5E0 VA: 0x8CBB5E0
	public void Flush() { }

	// RVA: 0x8CBAEC8 Offset: 0x8CBAEC8 VA: 0x8CBAEC8
	public int ReadZStream(IntPtr buffer, int length) { }

	// RVA: 0x8CBB210 Offset: 0x8CBB210 VA: 0x8CBB210
	public void WriteZStream(IntPtr buffer, int length) { }

	[MonoPInvokeCallback]
	// RVA: 0x8CBC8B0 Offset: 0x8CBC8B0 VA: 0x8CBC8B0
	private static int UnmanagedRead(IntPtr buffer, int length, IntPtr data) { }

	// RVA: 0x8CBCF80 Offset: 0x8CBCF80 VA: 0x8CBCF80
	private int UnmanagedRead(IntPtr buffer, int length) { }

	[MonoPInvokeCallback]
	// RVA: 0x8CBCA64 Offset: 0x8CBCA64 VA: 0x8CBCA64
	private static int UnmanagedWrite(IntPtr buffer, int length, IntPtr data) { }

	// RVA: 0x8CBD180 Offset: 0x8CBD180 VA: 0x8CBD180
	private int UnmanagedWrite(IntPtr buffer, int length) { }

	// RVA: 0x8CBCD88 Offset: 0x8CBCD88 VA: 0x8CBCD88
	private void CheckResult(int result, string where) { }

	// RVA: 0x8CBCBDC Offset: 0x8CBCBDC VA: 0x8CBCBDC
	private static extern DeflateStreamNative.SafeDeflateStreamHandle CreateZStream(CompressionMode compress, bool gzip, DeflateStreamNative.UnmanagedReadOrWrite feeder, IntPtr data) { }

	// RVA: 0x8CBD39C Offset: 0x8CBD39C VA: 0x8CBD39C
	private static extern int CloseZStream(IntPtr stream) { }

	// RVA: 0x8CBCD14 Offset: 0x8CBCD14 VA: 0x8CBCD14
	private static extern int Flush(DeflateStreamNative.SafeDeflateStreamHandle stream) { }

	// RVA: 0x8CBCE68 Offset: 0x8CBCE68 VA: 0x8CBCE68
	private static extern int ReadZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length) { }

	// RVA: 0x8CBCEF4 Offset: 0x8CBCEF4 VA: 0x8CBCEF4
	private static extern int WriteZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length) { }
}

// Dll : System.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class UnmanagedReadOrWrite : MulticastDelegate // TypeDefIndex: 43321
{

	// Methods

	// RVA: 0x8CBCB38 Offset: 0x8CBCB38 VA: 0x8CBCB38
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8CBD450 Offset: 0x8CBD450 VA: 0x8CBD450 Slot: 13
	public virtual int Invoke(IntPtr buffer, int length, IntPtr data);
}

// Dll : System.dll
// Namespace: 
private sealed class SafeDeflateStreamHandle : SafeHandle // TypeDefIndex: 43322
{

	// Properties
	public override bool IsInvalid { get; }

	// Methods

	// RVA: 0x8CBD464 Offset: 0x8CBD464 VA: 0x8CBD464 Slot: 5
	public override bool get_IsInvalid() { }

	// RVA: 0x8CBD38C Offset: 0x8CBD38C VA: 0x8CBD38C
	private void .ctor() { }

	// RVA: 0x8CBD474 Offset: 0x8CBD474 VA: 0x8CBD474 Slot: 7
	protected override bool ReleaseHandle() { }
}
