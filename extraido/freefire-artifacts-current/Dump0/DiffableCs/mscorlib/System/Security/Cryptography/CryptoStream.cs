// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
public class CryptoStream : Stream, IDisposable // TypeDefIndex: 40471
{

	// Fields
	private readonly Stream _stream; // 0x28
	private readonly ICryptoTransform _transform; // 0x30
	private readonly CryptoStreamMode _transformMode; // 0x38
	private byte[] _inputBuffer; // 0x40
	private int _inputBufferIndex; // 0x48
	private int _inputBlockSize; // 0x4C
	private byte[] _outputBuffer; // 0x50
	private int _outputBufferIndex; // 0x58
	private int _outputBlockSize; // 0x5C
	private bool _canRead; // 0x60
	private bool _canWrite; // 0x61
	private bool _finalBlockTransformed; // 0x62
	private SemaphoreSlim _lazyAsyncActiveSemaphore; // 0x68
	private readonly bool _leaveOpen; // 0x70

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public bool HasFlushedFinalBlock { get; }
	private SemaphoreSlim AsyncActiveSemaphore { get; }

	// Methods

	// RVA: 0x89CFD04 Offset: 0x89CFD04 VA: 0x89CFD04
	public void .ctor(Stream stream, ICryptoTransform transform, CryptoStreamMode mode) { }

	// RVA: 0x89CFD0C Offset: 0x89CFD0C VA: 0x89CFD0C
	public void .ctor(Stream stream, ICryptoTransform transform, CryptoStreamMode mode, bool leaveOpen) { }

	// RVA: 0x89D00B0 Offset: 0x89D00B0 VA: 0x89D00B0 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x89D00B8 Offset: 0x89D00B8 VA: 0x89D00B8 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x89D00C0 Offset: 0x89D00C0 VA: 0x89D00C0 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x89D00C8 Offset: 0x89D00C8 VA: 0x89D00C8 Slot: 11
	public override long get_Length() { }

	// RVA: 0x89D011C Offset: 0x89D011C VA: 0x89D011C Slot: 12
	public override long get_Position() { }

	// RVA: 0x89D0170 Offset: 0x89D0170 VA: 0x89D0170 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x89D01C4 Offset: 0x89D01C4 VA: 0x89D01C4
	public bool get_HasFlushedFinalBlock() { }

	// RVA: 0x89D01CC Offset: 0x89D01CC VA: 0x89D01CC
	public void FlushFinalBlock() { }

	// RVA: 0x89D044C Offset: 0x89D044C VA: 0x89D044C Slot: 16
	public override void Flush() { }

	// RVA: 0x89D0450 Offset: 0x89D0450 VA: 0x89D0450 Slot: 17
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x89D0630 Offset: 0x89D0630 VA: 0x89D0630 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x89D0684 Offset: 0x89D0684 VA: 0x89D0684 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x89D06D8 Offset: 0x89D06D8 VA: 0x89D06D8 Slot: 20
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x89D0A04 Offset: 0x89D0A04 VA: 0x89D0A04 Slot: 18
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x89D0AC8 Offset: 0x89D0AC8 VA: 0x89D0AC8 Slot: 19
	public override int EndRead(IAsyncResult asyncResult) { }

	[AsyncStateMachine]
	// RVA: 0x89D08A4 Offset: 0x89D08A4 VA: 0x89D08A4
	private Task<int> ReadAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x89D0B1C Offset: 0x89D0B1C VA: 0x89D0B1C Slot: 30
	public override int ReadByte() { }

	// RVA: 0x89D0B98 Offset: 0x89D0B98 VA: 0x89D0B98 Slot: 33
	public override void WriteByte(byte value) { }

	// RVA: 0x89D0BF0 Offset: 0x89D0BF0 VA: 0x89D0BF0 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x89D072C Offset: 0x89D072C VA: 0x89D072C
	private void CheckReadArguments(byte[] buffer, int offset, int count) { }

	[AsyncStateMachine]
	// RVA: 0x89D0CBC Offset: 0x89D0CBC VA: 0x89D0CBC
	private Task<int> ReadAsyncCore(byte[] buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync) { }

	// RVA: 0x89D0E28 Offset: 0x89D0E28 VA: 0x89D0E28 Slot: 24
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x89D1124 Offset: 0x89D1124 VA: 0x89D1124 Slot: 22
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x89D11E8 Offset: 0x89D11E8 VA: 0x89D11E8 Slot: 23
	public override void EndWrite(IAsyncResult asyncResult) { }

	[AsyncStateMachine]
	// RVA: 0x89D0FF4 Offset: 0x89D0FF4 VA: 0x89D0FF4
	private Task WriteAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x89D11F4 Offset: 0x89D11F4 VA: 0x89D11F4 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x89D0E7C Offset: 0x89D0E7C VA: 0x89D0E7C
	private void CheckWriteArguments(byte[] buffer, int offset, int count) { }

	[AsyncStateMachine]
	// RVA: 0x89D126C Offset: 0x89D126C VA: 0x89D126C
	private Task WriteAsyncCore(byte[] buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync) { }

	// RVA: 0x89D13B0 Offset: 0x89D13B0 VA: 0x89D13B0
	public void Clear() { }

	// RVA: 0x89D13E4 Offset: 0x89D13E4 VA: 0x89D13E4 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89CFF14 Offset: 0x89CFF14 VA: 0x89CFF14
	private void InitializeBuffer() { }

	// RVA: 0x89D15BC Offset: 0x89D15BC VA: 0x89D15BC
	private SemaphoreSlim get_AsyncActiveSemaphore() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <ReadAsyncInternal>d__37 : IAsyncStateMachine // TypeDefIndex: 40466
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<int> <>t__builder; // 0x8
	public CryptoStream <>4__this; // 0x20
	public byte[] buffer; // 0x28
	public int offset; // 0x30
	public int count; // 0x34
	public CancellationToken cancellationToken; // 0x38
	private SemaphoreSlim <semaphore>5__2; // 0x40
	private ForceAsyncAwaiter <>u__1; // 0x48
	private TaskAwaiter<int> <>u__2; // 0x50

	// Methods

	// RVA: 0x89D16E4 Offset: 0x89D16E4 VA: 0x89D16E4 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x89D1C64 Offset: 0x89D1C64 VA: 0x89D1C64 Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <ReadAsyncCore>d__42 : IAsyncStateMachine // TypeDefIndex: 40467
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<int> <>t__builder; // 0x8
	public int count; // 0x20
	public int offset; // 0x24
	public CryptoStream <>4__this; // 0x28
	public byte[] buffer; // 0x30
	public bool useAsync; // 0x38
	public CancellationToken cancellationToken; // 0x40
	private int <bytesToDeliver>5__2; // 0x48
	private int <currentOutputIndex>5__3; // 0x4C
	private int <numWholeBlocksInBytes>5__4; // 0x50
	private byte[] <tempInputBuffer>5__5; // 0x58
	private byte[] <tempOutputBuffer>5__6; // 0x60
	private ValueTaskAwaiter<int> <>u__1; // 0x68

	// Methods

	// RVA: 0x89D1D64 Offset: 0x89D1D64 VA: 0x89D1D64 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x89D3074 Offset: 0x89D3074 VA: 0x89D3074 Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <WriteAsyncInternal>d__46 : IAsyncStateMachine // TypeDefIndex: 40468
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public CryptoStream <>4__this; // 0x20
	public byte[] buffer; // 0x28
	public int offset; // 0x30
	public int count; // 0x34
	public CancellationToken cancellationToken; // 0x38
	private SemaphoreSlim <semaphore>5__2; // 0x40
	private ForceAsyncAwaiter <>u__1; // 0x48
	private TaskAwaiter <>u__2; // 0x50

	// Methods

	// RVA: 0x89D3174 Offset: 0x89D3174 VA: 0x89D3174 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x89D35FC Offset: 0x89D35FC VA: 0x89D35FC Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <WriteAsyncCore>d__49 : IAsyncStateMachine // TypeDefIndex: 40469
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public int count; // 0x20
	public int offset; // 0x24
	public CryptoStream <>4__this; // 0x28
	public byte[] buffer; // 0x30
	public bool useAsync; // 0x38
	public CancellationToken cancellationToken; // 0x40
	private int <bytesToWrite>5__2; // 0x48
	private int <currentInputIndex>5__3; // 0x4C
	private int <numOutputBytes>5__4; // 0x50
	private ValueTaskAwaiter <>u__1; // 0x58
	private int <numWholeBlocksInBytes>5__5; // 0x68
	private byte[] <tempOutputBuffer>5__6; // 0x70

	// Methods

	// RVA: 0x89D36D4 Offset: 0x89D36D4 VA: 0x89D36D4 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x89D488C Offset: 0x89D488C VA: 0x89D488C Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40470
{

	// Fields
	public static readonly CryptoStream.<>c <>9; // 0x0
	public static Func<SemaphoreSlim> <>9__54_0; // 0x8

	// Methods

	// RVA: 0x89D4964 Offset: 0x89D4964 VA: 0x89D4964
	private static void .cctor() { }

	// RVA: 0x89D49C8 Offset: 0x89D49C8 VA: 0x89D49C8
	public void .ctor() { }

	// RVA: 0x89D49D0 Offset: 0x89D49D0 VA: 0x89D49D0
	internal SemaphoreSlim <get_AsyncActiveSemaphore>b__54_0() { }
}
