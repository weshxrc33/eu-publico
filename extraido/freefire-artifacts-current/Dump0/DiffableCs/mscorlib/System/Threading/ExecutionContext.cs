// Dll : mscorlib.dll
// Namespace: System.Threading
[Serializable]
public sealed class ExecutionContext : IDisposable, ISerializable // TypeDefIndex: 40296
{

	// Fields
	private SynchronizationContext _syncContext; // 0x10
	private SynchronizationContext _syncContextNoFlow; // 0x18
	private LogicalCallContext _logicalCallContext; // 0x20
	private IllogicalCallContext _illogicalCallContext; // 0x28
	private ExecutionContext.Flags _flags; // 0x30
	private Dictionary<IAsyncLocal, object> _localValues; // 0x38
	private List<IAsyncLocal> _localChangeNotifications; // 0x40
	private static readonly ExecutionContext s_dummyDefaultEC; // 0x0
	internal static readonly ExecutionContext Default; // 0x8

	// Properties
	internal bool isNewCapture { get; set; }
	internal bool isFlowSuppressed { get; set; }
	internal bool IsPreAllocatedDefault { get; }
	internal LogicalCallContext LogicalCallContext { get; set; }
	internal IllogicalCallContext IllogicalCallContext { get; set; }
	internal SynchronizationContext SynchronizationContext { get; set; }
	internal SynchronizationContext SynchronizationContextNoFlow { get; set; }

	// Methods

	// RVA: 0x8BF07A8 Offset: 0x8BF07A8 VA: 0x8BF07A8
	internal bool get_isNewCapture() { }

	// RVA: 0x8BF07BC Offset: 0x8BF07BC VA: 0x8BF07BC
	internal void set_isNewCapture(bool value) { }

	// RVA: 0x8BF07D0 Offset: 0x8BF07D0 VA: 0x8BF07D0
	internal bool get_isFlowSuppressed() { }

	// RVA: 0x8BF07DC Offset: 0x8BF07DC VA: 0x8BF07DC
	internal void set_isFlowSuppressed(bool value) { }

	// RVA: 0x8BF07FC Offset: 0x8BF07FC VA: 0x8BF07FC
	internal bool get_IsPreAllocatedDefault() { }

	[ReliabilityContract]
	// RVA: 0x8BF0808 Offset: 0x8BF0808 VA: 0x8BF0808
	internal void .ctor() { }

	[ReliabilityContract]
	// RVA: 0x8BF0810 Offset: 0x8BF0810 VA: 0x8BF0810
	internal void .ctor(bool isPreAllocatedDefault) { }

	// RVA: 0x8BF0844 Offset: 0x8BF0844 VA: 0x8BF0844
	internal static void SetLocalValue(IAsyncLocal local, object newValue, bool needChangeNotifications) { }

	[HandleProcessCorruptedStateExceptions]
	// RVA: 0x8BF02B8 Offset: 0x8BF02B8 VA: 0x8BF02B8
	internal static void OnAsyncLocalContextChanged(ExecutionContext previous, ExecutionContext current) { }

	// RVA: 0x8BF0D54 Offset: 0x8BF0D54 VA: 0x8BF0D54
	internal LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x8BF0DDC Offset: 0x8BF0DDC VA: 0x8BF0DDC
	internal void set_LogicalCallContext(LogicalCallContext value) { }

	// RVA: 0x8BF0DE4 Offset: 0x8BF0DE4 VA: 0x8BF0DE4
	internal IllogicalCallContext get_IllogicalCallContext() { }

	// RVA: 0x8BF0E6C Offset: 0x8BF0E6C VA: 0x8BF0E6C
	internal void set_IllogicalCallContext(IllogicalCallContext value) { }

	[ReliabilityContract]
	// RVA: 0x8BF0E74 Offset: 0x8BF0E74 VA: 0x8BF0E74
	internal SynchronizationContext get_SynchronizationContext() { }

	[ReliabilityContract]
	// RVA: 0x8BF0E7C Offset: 0x8BF0E7C VA: 0x8BF0E7C
	internal void set_SynchronizationContext(SynchronizationContext value) { }

	[ReliabilityContract]
	// RVA: 0x8BF0E84 Offset: 0x8BF0E84 VA: 0x8BF0E84
	internal SynchronizationContext get_SynchronizationContextNoFlow() { }

	[ReliabilityContract]
	// RVA: 0x8BF0E8C Offset: 0x8BF0E8C VA: 0x8BF0E8C
	internal void set_SynchronizationContextNoFlow(SynchronizationContext value) { }

	// RVA: 0x8BF0E94 Offset: 0x8BF0E94 VA: 0x8BF0E94 Slot: 4
	public void Dispose() { }

	// RVA: 0x8BEBF4C Offset: 0x8BEBF4C VA: 0x8BEBF4C
	public static void Run(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[FriendAccessAllowed]
	// RVA: 0x8BF0E98 Offset: 0x8BF0E98 VA: 0x8BF0E98
	internal static void Run(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	// RVA: 0x8BF121C Offset: 0x8BF121C VA: 0x8BF121C
	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[HandleProcessCorruptedStateExceptions]
	// RVA: 0x8BF0F18 Offset: 0x8BF0F18 VA: 0x8BF0F18
	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	// RVA: 0x8BF16A8 Offset: 0x8BF16A8 VA: 0x8BF16A8
	internal static void EstablishCopyOnWriteScope(ref ExecutionContextSwitcher ecsw) { }

	// RVA: 0x8BF13E8 Offset: 0x8BF13E8 VA: 0x8BF13E8
	private static void EstablishCopyOnWriteScope(Thread currentThread, bool knownNullWindowsIdentity, ref ExecutionContextSwitcher ecsw) { }

	[HandleProcessCorruptedStateExceptions]
	// RVA: 0x8BF1460 Offset: 0x8BF1460 VA: 0x8BF1460
	internal static ExecutionContextSwitcher SetExecutionContext(ExecutionContext executionContext, bool preserveSyncCtx) { }

	// RVA: 0x8BF1860 Offset: 0x8BF1860 VA: 0x8BF1860
	internal ExecutionContext CreateMutableCopy() { }

	// RVA: 0x8BF1A54 Offset: 0x8BF1A54 VA: 0x8BF1A54
	public static bool IsFlowSuppressed() { }

	// RVA: 0x8BE6B7C Offset: 0x8BE6B7C VA: 0x8BE6B7C
	public static ExecutionContext Capture() { }

	[FriendAccessAllowed]
	// RVA: 0x8BF1E14 Offset: 0x8BF1E14 VA: 0x8BF1E14
	internal static ExecutionContext FastCapture() { }

	// RVA: 0x8BF1AF8 Offset: 0x8BF1AF8 VA: 0x8BF1AF8
	internal static ExecutionContext Capture(ref StackCrawlMark stackMark, ExecutionContext.CaptureOptions options) { }

	// RVA: 0x8BF1F1C Offset: 0x8BF1F1C VA: 0x8BF1F1C Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BF202C Offset: 0x8BF202C VA: 0x8BF202C
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BF1334 Offset: 0x8BF1334 VA: 0x8BF1334
	internal bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	// RVA: 0x8BF2144 Offset: 0x8BF2144 VA: 0x8BF2144
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum Flags // TypeDefIndex: 40293
{

	// Fields
	public int value__; // 0x0
	public const ExecutionContext.Flags None = 0;
	public const ExecutionContext.Flags IsNewCapture = 1;
	public const ExecutionContext.Flags IsFlowSuppressed = 2;
	public const ExecutionContext.Flags IsPreAllocatedDefault = 4;
}

// Dll : mscorlib.dll
// Namespace: 
internal struct Reader // TypeDefIndex: 40294
{

	// Fields
	private ExecutionContext m_ec; // 0x0

	// Properties
	public bool IsNull { get; }
	public bool IsFlowSuppressed { get; }
	public SynchronizationContext SynchronizationContext { get; }
	public SynchronizationContext SynchronizationContextNoFlow { get; }
	public LogicalCallContext.Reader LogicalCallContext { get; }

	// Methods

	// RVA: 0x8BF2214 Offset: 0x8BF2214 VA: 0x8BF2214
	public void .ctor(ExecutionContext ec) { }

	// RVA: 0x8BF2224 Offset: 0x8BF2224 VA: 0x8BF2224
	public ExecutionContext DangerousGetRawExecutionContext() { }

	// RVA: 0x8BF1298 Offset: 0x8BF1298 VA: 0x8BF1298
	public bool get_IsNull() { }

	// RVA: 0x8BF12A8 Offset: 0x8BF12A8 VA: 0x8BF12A8
	public bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	// RVA: 0x8BF22D0 Offset: 0x8BF22D0 VA: 0x8BF22D0
	public bool get_IsFlowSuppressed() { }

	// RVA: 0x8BF17FC Offset: 0x8BF17FC VA: 0x8BF17FC
	public SynchronizationContext get_SynchronizationContext() { }

	// RVA: 0x8BF1814 Offset: 0x8BF1814 VA: 0x8BF1814
	public SynchronizationContext get_SynchronizationContextNoFlow() { }

	// RVA: 0x8BF1E84 Offset: 0x8BF1E84 VA: 0x8BF1E84
	public LogicalCallContext.Reader get_LogicalCallContext() { }

	// RVA: 0x8BF13B8 Offset: 0x8BF13B8 VA: 0x8BF13B8
	public bool HasSameLocalValues(ExecutionContext other) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
internal enum CaptureOptions // TypeDefIndex: 40295
{

	// Fields
	public int value__; // 0x0
	public const ExecutionContext.CaptureOptions None = 0;
	public const ExecutionContext.CaptureOptions IgnoreSyncCtx = 1;
	public const ExecutionContext.CaptureOptions OptimizeDefaultCase = 2;
}
