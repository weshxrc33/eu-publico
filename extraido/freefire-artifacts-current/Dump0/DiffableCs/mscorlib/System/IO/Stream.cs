// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public abstract class Stream : MarshalByRefObject, IDisposable // TypeDefIndex: 41173
{

	// Fields
	public static readonly Stream Null; // 0x0
	private const int DefaultCopyBufferSize = 81920;
	private Stream.ReadWriteTask _activeReadWriteTask; // 0x18
	private SemaphoreSlim _asyncActiveSemaphore; // 0x20

	// Properties
	public abstract bool CanRead { get; }
	public abstract bool CanSeek { get; }
	public virtual bool CanTimeout { get; }
	public abstract bool CanWrite { get; }
	public abstract long Length { get; }
	public abstract long Position { get; set; }

	// Methods

	// RVA: 0x8AACF24 Offset: 0x8AACF24 VA: 0x8AACF24
	internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized() { }

	//  Slot: 7
	public abstract bool get_CanRead();

	//  Slot: 8
	public abstract bool get_CanSeek();

	// RVA: 0x8AAD04C Offset: 0x8AAD04C VA: 0x8AAD04C Slot: 9
	public virtual bool get_CanTimeout() { }

	//  Slot: 10
	public abstract bool get_CanWrite();

	//  Slot: 11
	public abstract long get_Length();

	//  Slot: 12
	public abstract long get_Position();

	//  Slot: 13
	public abstract void set_Position(long value);

	// RVA: 0x8AAD054 Offset: 0x8AAD054 VA: 0x8AAD054 Slot: 14
	public virtual void Close() { }

	// RVA: 0x8AAD0F0 Offset: 0x8AAD0F0 VA: 0x8AAD0F0 Slot: 6
	public void Dispose() { }

	// RVA: 0x8AAD124 Offset: 0x8AAD124 VA: 0x8AAD124 Slot: 15
	protected virtual void Dispose(bool disposing) { }

	//  Slot: 16
	public abstract void Flush();

	// RVA: 0x8AAD128 Offset: 0x8AAD128 VA: 0x8AAD128 Slot: 17
	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x8AAD374 Offset: 0x8AAD374 VA: 0x8AAD374 Slot: 18
	public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x8AAD398 Offset: 0x8AAD398 VA: 0x8AAD398
	internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously, bool apm) { }

	// RVA: 0x8AADA38 Offset: 0x8AADA38 VA: 0x8AADA38 Slot: 19
	public virtual int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8AADCA4 Offset: 0x8AADCA4 VA: 0x8AADCA4 Slot: 20
	public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8AADFD0 Offset: 0x8AADFD0 VA: 0x8AADFD0 Slot: 21
	public virtual ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8AADDC0 Offset: 0x8AADDC0 VA: 0x8AADDC0
	private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count) { }

	// RVA: 0x8AAE384 Offset: 0x8AAE384 VA: 0x8AAE384 Slot: 22
	public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x8AAE3A8 Offset: 0x8AAE3A8 VA: 0x8AAE3A8
	internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously, bool apm) { }

	// RVA: 0x8AAD760 Offset: 0x8AAD760 VA: 0x8AAD760
	private void RunReadWriteTaskWhenReady(Task asyncWaiter, Stream.ReadWriteTask readWriteTask) { }

	// RVA: 0x8AAD934 Offset: 0x8AAD934 VA: 0x8AAD934
	private void RunReadWriteTask(Stream.ReadWriteTask readWriteTask) { }

	// RVA: 0x8AAE5E0 Offset: 0x8AAE5E0 VA: 0x8AAE5E0
	private void FinishTrackingAsyncOperation() { }

	// RVA: 0x8AAE61C Offset: 0x8AAE61C VA: 0x8AAE61C Slot: 23
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x8AAE828 Offset: 0x8AAE828 VA: 0x8AAE828 Slot: 24
	public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8AAEB40 Offset: 0x8AAEB40 VA: 0x8AAEB40 Slot: 25
	public virtual ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	[AsyncStateMachine]
	// RVA: 0x8AAEDD8 Offset: 0x8AAEDD8 VA: 0x8AAEDD8
	private Task FinishWriteAsync(Task writeTask, byte[] localBuffer) { }

	// RVA: 0x8AAE930 Offset: 0x8AAE930 VA: 0x8AAE930
	private Task BeginEndWriteAsync(byte[] buffer, int offset, int count) { }

	//  Slot: 26
	public abstract long Seek(long offset, SeekOrigin origin);

	//  Slot: 27
	public abstract void SetLength(long value);

	//  Slot: 28
	public abstract int Read(byte[] buffer, int offset, int count);

	// RVA: 0x8AAEED8 Offset: 0x8AAEED8 VA: 0x8AAEED8 Slot: 29
	public virtual int Read(Span<byte> buffer) { }

	// RVA: 0x8AAF16C Offset: 0x8AAF16C VA: 0x8AAF16C Slot: 30
	public virtual int ReadByte() { }

	//  Slot: 31
	public abstract void Write(byte[] buffer, int offset, int count);

	// RVA: 0x8AAF220 Offset: 0x8AAF220 VA: 0x8AAF220 Slot: 32
	public virtual void Write(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8AAF434 Offset: 0x8AAF434 VA: 0x8AAF434 Slot: 33
	public virtual void WriteByte(byte value) { }

	// RVA: 0x8AAF4D0 Offset: 0x8AAF4D0 VA: 0x8AAF4D0
	internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x8AAF700 Offset: 0x8AAF700 VA: 0x8AAF700
	internal static int BlockingEndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8AAF7F8 Offset: 0x8AAF7F8 VA: 0x8AAF7F8
	internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x8AAF9BC Offset: 0x8AAF9BC VA: 0x8AAF9BC
	internal static void BlockingEndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x8AAE37C Offset: 0x8AAE37C VA: 0x8AAE37C
	private bool HasOverriddenBeginEndRead() { }

	// RVA: 0x8AAEED0 Offset: 0x8AAEED0 VA: 0x8AAEED0
	private bool HasOverriddenBeginEndWrite() { }

	// RVA: 0x8AAFAB4 Offset: 0x8AAFAB4 VA: 0x8AAFAB4
	protected void .ctor() { }

	// RVA: 0x8AAFABC Offset: 0x8AAFABC VA: 0x8AAFABC
	private static void .cctor() { }

	[AsyncStateMachine]
	// RVA: 0x8AAE254 Offset: 0x8AAE254 VA: 0x8AAE254
	internal static ValueTask<int> <ReadAsync>g__FinishReadAsync|44_0(Task<int> readTask, byte[] localBuffer, Memory<byte> localDestination) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct ReadWriteParameters // TypeDefIndex: 41165
{

	// Fields
	internal byte[] Buffer; // 0x0
	internal int Offset; // 0x8
	internal int Count; // 0xC
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class ReadWriteTask : Task<int>, ITaskCompletionAction // TypeDefIndex: 41166
{

	// Fields
	internal readonly bool _isRead; // 0x54
	internal readonly bool _apm; // 0x55
	internal Stream _stream; // 0x58
	internal byte[] _buffer; // 0x60
	internal readonly int _offset; // 0x68
	internal readonly int _count; // 0x6C
	private AsyncCallback _callback; // 0x70
	private ExecutionContext _context; // 0x78
	private static ContextCallback s_invokeAsyncCallback; // 0x0

	// Properties
	private bool System.Threading.Tasks.ITaskCompletionAction.InvokeMayRunArbitraryCode { get; }

	// Methods

	// RVA: 0x8AAFCE0 Offset: 0x8AAFCE0 VA: 0x8AAFCE0
	internal void ClearBeginState() { }

	// RVA: 0x8AAD5D0 Offset: 0x8AAD5D0 VA: 0x8AAD5D0
	public void .ctor(bool isRead, bool apm, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback) { }

	// RVA: 0x8AAFD14 Offset: 0x8AAFD14 VA: 0x8AAFD14
	private static void InvokeAsyncCallback(object completedTask) { }

	// RVA: 0x8AAFDA0 Offset: 0x8AAFDA0 VA: 0x8AAFDA0 Slot: 14
	private void System.Threading.Tasks.ITaskCompletionAction.Invoke(Task completingTask) { }

	// RVA: 0x8AAFEFC Offset: 0x8AAFEFC VA: 0x8AAFEFC Slot: 15
	private bool System.Threading.Tasks.ITaskCompletionAction.get_InvokeMayRunArbitraryCode() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class NullStream : Stream // TypeDefIndex: 41167
{

	// Fields
	private static readonly Task<int> s_zeroTask; // 0x0

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x8AAFB70 Offset: 0x8AAFB70 VA: 0x8AAFB70
	internal void .ctor() { }

	// RVA: 0x8AAFF04 Offset: 0x8AAFF04 VA: 0x8AAFF04 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8AAFF0C Offset: 0x8AAFF0C VA: 0x8AAFF0C Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8AAFF14 Offset: 0x8AAFF14 VA: 0x8AAFF14 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8AAFF1C Offset: 0x8AAFF1C VA: 0x8AAFF1C Slot: 11
	public override long get_Length() { }

	// RVA: 0x8AAFF24 Offset: 0x8AAFF24 VA: 0x8AAFF24 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8AAFF2C Offset: 0x8AAFF2C VA: 0x8AAFF2C Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x8AAFF30 Offset: 0x8AAFF30 VA: 0x8AAFF30 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8AAFF34 Offset: 0x8AAFF34 VA: 0x8AAFF34 Slot: 16
	public override void Flush() { }

	// RVA: 0x8AAFF38 Offset: 0x8AAFF38 VA: 0x8AAFF38 Slot: 17
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x8AB0088 Offset: 0x8AB0088 VA: 0x8AB0088 Slot: 18
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x8AB0120 Offset: 0x8AB0120 VA: 0x8AB0120 Slot: 19
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8AB01D4 Offset: 0x8AB01D4 VA: 0x8AB01D4 Slot: 22
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x8AB026C Offset: 0x8AB026C VA: 0x8AB026C Slot: 23
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x8AB0320 Offset: 0x8AB0320 VA: 0x8AB0320 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x8AB0328 Offset: 0x8AB0328 VA: 0x8AB0328 Slot: 29
	public override int Read(Span<byte> buffer) { }

	// RVA: 0x8AB0330 Offset: 0x8AB0330 VA: 0x8AB0330 Slot: 20
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8AB03AC Offset: 0x8AB03AC VA: 0x8AB03AC Slot: 21
	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8AB040C Offset: 0x8AB040C VA: 0x8AB040C Slot: 30
	public override int ReadByte() { }

	// RVA: 0x8AB0414 Offset: 0x8AB0414 VA: 0x8AB0414 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x8AB0418 Offset: 0x8AB0418 VA: 0x8AB0418 Slot: 32
	public override void Write(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8AB041C Offset: 0x8AB041C VA: 0x8AB041C Slot: 24
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8AB056C Offset: 0x8AB056C VA: 0x8AB056C Slot: 25
	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8AB0694 Offset: 0x8AB0694 VA: 0x8AB0694 Slot: 33
	public override void WriteByte(byte value) { }

	// RVA: 0x8AB0698 Offset: 0x8AB0698 VA: 0x8AB0698 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x8AB06A0 Offset: 0x8AB06A0 VA: 0x8AB06A0 Slot: 27
	public override void SetLength(long length) { }

	// RVA: 0x8AB06A4 Offset: 0x8AB06A4 VA: 0x8AB06A4
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class SynchronousAsyncResult : IAsyncResult // TypeDefIndex: 41169
{

	// Fields
	private readonly object _stateObject; // 0x10
	private readonly bool _isWrite; // 0x18
	private ManualResetEvent _waitHandle; // 0x20
	private ExceptionDispatchInfo _exceptionInfo; // 0x28
	private bool _endXxxCalled; // 0x30
	private int _bytesRead; // 0x34

	// Properties
	public WaitHandle AsyncWaitHandle { get; }
	public object AsyncState { get; }
	public bool CompletedSynchronously { get; }

	// Methods

	// RVA: 0x8AAF654 Offset: 0x8AAF654 VA: 0x8AAF654
	internal void .ctor(int bytesRead, object asyncStateObject) { }

	// RVA: 0x8AAF97C Offset: 0x8AAF97C VA: 0x8AAF97C
	internal void .ctor(object asyncStateObject) { }

	// RVA: 0x8AAF698 Offset: 0x8AAF698 VA: 0x8AAF698
	internal void .ctor(Exception ex, object asyncStateObject, bool isWrite) { }

	// RVA: 0x8AB0740 Offset: 0x8AB0740 VA: 0x8AB0740 Slot: 4
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x8AB0868 Offset: 0x8AB0868 VA: 0x8AB0868 Slot: 5
	public object get_AsyncState() { }

	// RVA: 0x8AB0870 Offset: 0x8AB0870 VA: 0x8AB0870 Slot: 6
	public bool get_CompletedSynchronously() { }

	// RVA: 0x8AB0878 Offset: 0x8AB0878 VA: 0x8AB0878
	internal void ThrowIfError() { }

	// RVA: 0x8AAF704 Offset: 0x8AAF704 VA: 0x8AAF704
	internal static int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8AAF9C0 Offset: 0x8AAF9C0 VA: 0x8AAF9C0
	internal static void EndWrite(IAsyncResult asyncResult) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 41168
{

	// Fields
	public static readonly Stream.SynchronousAsyncResult.<>c <>9; // 0x0
	public static Func<ManualResetEvent> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x8AB088C Offset: 0x8AB088C VA: 0x8AB088C
	private static void .cctor() { }

	// RVA: 0x8AB08F0 Offset: 0x8AB08F0 VA: 0x8AB08F0
	public void .ctor() { }

	// RVA: 0x8AB08F8 Offset: 0x8AB08F8 VA: 0x8AB08F8
	internal ManualResetEvent <get_AsyncWaitHandle>b__12_0() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 41170
{

	// Fields
	public static readonly Stream.<>c <>9; // 0x0
	public static Func<SemaphoreSlim> <>9__4_0; // 0x8
	public static Action<object> <>9__37_0; // 0x10
	public static Func<object, int> <>9__40_0; // 0x18
	public static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__45_0; // 0x20
	public static Func<Stream, IAsyncResult, int> <>9__45_1; // 0x28
	public static Func<object, int> <>9__48_0; // 0x30
	public static Action<Task, object> <>9__49_0; // 0x38
	public static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__58_0; // 0x40
	public static Func<Stream, IAsyncResult, VoidTaskResult> <>9__58_1; // 0x48

	// Methods

	// RVA: 0x8AB0954 Offset: 0x8AB0954 VA: 0x8AB0954
	private static void .cctor() { }

	// RVA: 0x8AB09B8 Offset: 0x8AB09B8 VA: 0x8AB09B8
	public void .ctor() { }

	// RVA: 0x8AB09C0 Offset: 0x8AB09C0 VA: 0x8AB09C0
	internal SemaphoreSlim <EnsureAsyncActiveSemaphoreInitialized>b__4_0() { }

	// RVA: 0x8AB0A20 Offset: 0x8AB0A20 VA: 0x8AB0A20
	internal void <FlushAsync>b__37_0(object state) { }

	// RVA: 0x8AB0AB4 Offset: 0x8AB0AB4 VA: 0x8AB0AB4
	internal int <BeginReadInternal>b__40_0(object <p0>) { }

	// RVA: 0x8AB0CFC Offset: 0x8AB0CFC VA: 0x8AB0CFC
	internal IAsyncResult <BeginEndReadAsync>b__45_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) { }

	// RVA: 0x8AB0D70 Offset: 0x8AB0D70 VA: 0x8AB0D70
	internal int <BeginEndReadAsync>b__45_1(Stream stream, IAsyncResult asyncResult) { }

	// RVA: 0x8AB0DB4 Offset: 0x8AB0DB4 VA: 0x8AB0DB4
	internal int <BeginWriteInternal>b__48_0(object <p0>) { }

	// RVA: 0x8AB0F58 Offset: 0x8AB0F58 VA: 0x8AB0F58
	internal void <RunReadWriteTaskWhenReady>b__49_0(Task t, object state) { }

	// RVA: 0x8AB0FC8 Offset: 0x8AB0FC8 VA: 0x8AB0FC8
	internal IAsyncResult <BeginEndWriteAsync>b__58_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) { }

	// RVA: 0x8AB103C Offset: 0x8AB103C VA: 0x8AB103C
	internal VoidTaskResult <BeginEndWriteAsync>b__58_1(Stream stream, IAsyncResult asyncResult) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <FinishWriteAsync>d__57 : IAsyncStateMachine // TypeDefIndex: 41171
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public Task writeTask; // 0x20
	public byte[] localBuffer; // 0x28
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1; // 0x30

	// Methods

	// RVA: 0x8AB1088 Offset: 0x8AB1088 VA: 0x8AB1088 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8AB1480 Offset: 0x8AB1480 VA: 0x8AB1480 Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <<ReadAsync>g__FinishReadAsync|44_0>d : IAsyncStateMachine // TypeDefIndex: 41172
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncValueTaskMethodBuilder<int> <>t__builder; // 0x8
	public Task<int> readTask; // 0x28
	public byte[] localBuffer; // 0x30
	public Memory<byte> localDestination; // 0x38
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int> <>u__1; // 0x48

	// Methods

	// RVA: 0x8AB1558 Offset: 0x8AB1558 VA: 0x8AB1558 Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8AB1A4C Offset: 0x8AB1A4C VA: 0x8AB1A4C Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}
