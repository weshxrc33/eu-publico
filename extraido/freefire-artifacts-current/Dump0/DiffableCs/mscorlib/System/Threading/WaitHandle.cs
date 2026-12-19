// Dll : mscorlib.dll
// Namespace: System.Threading
[ComVisible(true)]
public abstract class WaitHandle : MarshalByRefObject, IDisposable // TypeDefIndex: 40322
{

	// Fields
	public const int WaitTimeout = 258;
	private const int MAX_WAITHANDLES = 64;
	private IntPtr waitHandle; // 0x18
	internal SafeWaitHandle safeWaitHandle; // 0x20
	internal bool hasThreadAffinity; // 0x28
	private const int WAIT_OBJECT_0 = 0;
	private const int WAIT_ABANDONED = 128;
	private const int WAIT_FAILED = 255928897;
	private const int ERROR_TOO_MANY_POSTS = 298;
	private const int ERROR_NOT_OWNED_BY_CALLER = 299;
	protected static readonly IntPtr InvalidHandle; // 0x0
	internal const int MaxWaitHandles = 64;

	// Properties
	[Obsolete("Use the SafeWaitHandle property instead.")]
	public virtual IntPtr Handle { set; }
	public SafeWaitHandle SafeWaitHandle { get; }

	// Methods

	// RVA: 0x8BF8B0C Offset: 0x8BF8B0C VA: 0x8BF8B0C
	protected void .ctor() { }

	// RVA: 0x8BF8B98 Offset: 0x8BF8B98 VA: 0x8BF8B98
	private void Init() { }

	// RVA: 0x8BF8C1C Offset: 0x8BF8C1C VA: 0x8BF8C1C Slot: 7
	public virtual void set_Handle(IntPtr value) { }

	[ReliabilityContract]
	// RVA: 0x8BF8D44 Offset: 0x8BF8D44 VA: 0x8BF8D44
	public SafeWaitHandle get_SafeWaitHandle() { }

	// RVA: 0x8BF8E08 Offset: 0x8BF8E08 VA: 0x8BF8E08
	internal void SetHandleInternal(SafeWaitHandle handle) { }

	// RVA: 0x8BF8E4C Offset: 0x8BF8E4C VA: 0x8BF8E4C Slot: 8
	public virtual bool WaitOne(int millisecondsTimeout, bool exitContext) { }

	// RVA: 0x8BF8FC8 Offset: 0x8BF8FC8 VA: 0x8BF8FC8 Slot: 9
	public virtual bool WaitOne() { }

	// RVA: 0x8BF9000 Offset: 0x8BF9000 VA: 0x8BF9000 Slot: 10
	public virtual bool WaitOne(int millisecondsTimeout) { }

	// RVA: 0x8BF8F40 Offset: 0x8BF8F40 VA: 0x8BF8F40
	private bool WaitOne(long timeout, bool exitContext) { }

	// RVA: 0x8BF903C Offset: 0x8BF903C VA: 0x8BF903C
	internal static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	[ReliabilityContract]
	// RVA: 0x8BF93C0 Offset: 0x8BF93C0 VA: 0x8BF93C0
	public static int WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext) { }

	[ReliabilityContract]
	// RVA: 0x8BF9BE0 Offset: 0x8BF9BE0 VA: 0x8BF9BE0
	public static int WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext) { }

	// RVA: 0x8BF9380 Offset: 0x8BF9380 VA: 0x8BF9380
	private static void ThrowAbandonedMutexException() { }

	// RVA: 0x8BF9B8C Offset: 0x8BF9B8C VA: 0x8BF9B8C
	private static void ThrowAbandonedMutexException(int location, WaitHandle handle) { }

	// RVA: 0x8BF9D18 Offset: 0x8BF9D18 VA: 0x8BF9D18 Slot: 11
	public virtual void Close() { }

	// RVA: 0x8BF9DB0 Offset: 0x8BF9DB0 VA: 0x8BF9DB0 Slot: 12
	protected virtual void Dispose(bool explicitDisposing) { }

	// RVA: 0x8BF9DFC Offset: 0x8BF9DFC VA: 0x8BF9DFC Slot: 6
	public void Dispose() { }

	// RVA: 0x8BF9164 Offset: 0x8BF9164 VA: 0x8BF9164
	private static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	// RVA: 0x8BF975C Offset: 0x8BF975C VA: 0x8BF975C
	private static int WaitMultiple(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll) { }

	// RVA: 0x8BF9E94 Offset: 0x8BF9E94 VA: 0x8BF9E94
	internal static int Wait_internal(IntPtr* handles, int numHandles, bool waitAll, int ms) { }

	// RVA: 0x8BF9F24 Offset: 0x8BF9F24 VA: 0x8BF9F24
	private static void .cctor() { }
}
