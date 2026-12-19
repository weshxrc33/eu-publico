// Dll : mscorlib.dll
// Namespace: System.Threading
public sealed class Thread : CriticalFinalizerObject // TypeDefIndex: 40305
{

	// Fields
	private static LocalDataStoreMgr s_LocalDataStoreMgr; // 0x0
	[ThreadStatic]
	private static LocalDataStoreHolder s_LocalDataStore; // 0x0
	[ThreadStatic]
	internal static CultureInfo m_CurrentCulture; // 0x8
	[ThreadStatic]
	internal static CultureInfo m_CurrentUICulture; // 0x10
	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentCulture; // 0x8
	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentUICulture; // 0x10
	private InternalThread internal_thread; // 0x10
	private object m_ThreadStartArg; // 0x18
	private object pending_exception; // 0x20
	[ThreadStatic]
	private static Thread current_thread; // 0x18
	private MulticastDelegate m_Delegate; // 0x28
	private ExecutionContext m_ExecutionContext; // 0x30
	private bool m_ExecutionContextBelongsToOuterScope; // 0x38
	private IPrincipal principal; // 0x40
	private int principal_version; // 0x48

	// Properties
	internal bool ExecutionContextBelongsToCurrentScope { get; set; }
	public ThreadPriority Priority { set; }
	public CultureInfo CurrentUICulture { get; }
	public CultureInfo CurrentCulture { get; set; }
	private static LocalDataStoreMgr LocalDataStoreManager { get; }
	private InternalThread Internal { get; }
	public static Context CurrentContext { get; }
	public static Thread CurrentThread { get; }
	public bool IsThreadPoolThread { get; }
	internal bool IsThreadPoolThreadInternal { get; }
	public bool IsAlive { get; }
	public bool IsBackground { set; }
	public string Name { set; }
	public ThreadState ThreadState { get; }
	public int ManagedThreadId { get; }

	// Methods

	// RVA: 0x8BF39CC Offset: 0x8BF39CC VA: 0x8BF39CC
	private static void AsyncLocalSetCurrentCulture(AsyncLocalValueChangedArgs<CultureInfo> args) { }

	// RVA: 0x8BF3A44 Offset: 0x8BF3A44 VA: 0x8BF3A44
	public void .ctor(ThreadStart start) { }

	// RVA: 0x8BF3D04 Offset: 0x8BF3D04 VA: 0x8BF3D04
	public void .ctor(ParameterizedThreadStart start) { }

	// RVA: 0x8BF3D84 Offset: 0x8BF3D84 VA: 0x8BF3D84
	public void .ctor(ParameterizedThreadStart start, int maxStackSize) { }

	// RVA: 0x8BF3E78 Offset: 0x8BF3E78 VA: 0x8BF3E78
	public void Start() { }

	// RVA: 0x8BF3F68 Offset: 0x8BF3F68 VA: 0x8BF3F68
	public void Start(object parameter) { }

	// RVA: 0x8BF3E98 Offset: 0x8BF3E98 VA: 0x8BF3E98
	private void Start(ref StackCrawlMark stackMark) { }

	[ReliabilityContract]
	// RVA: 0x8BF0258 Offset: 0x8BF0258 VA: 0x8BF0258
	internal ExecutionContext.Reader GetExecutionContextReader() { }

	// RVA: 0x8BF17E0 Offset: 0x8BF17E0 VA: 0x8BF17E0
	internal bool get_ExecutionContextBelongsToCurrentScope() { }

	// RVA: 0x8BF17F0 Offset: 0x8BF17F0 VA: 0x8BF17F0
	internal void set_ExecutionContextBelongsToCurrentScope(bool value) { }

	[ReliabilityContract]
	// RVA: 0x8BF0C7C Offset: 0x8BF0C7C VA: 0x8BF0C7C
	internal ExecutionContext GetMutableExecutionContext() { }

	[ReliabilityContract]
	// RVA: 0x8BF182C Offset: 0x8BF182C VA: 0x8BF182C
	internal void SetExecutionContext(ExecutionContext value, bool belongsToCurrentScope) { }

	[ReliabilityContract]
	// RVA: 0x8BF0284 Offset: 0x8BF0284 VA: 0x8BF0284
	internal void SetExecutionContext(ExecutionContext.Reader value, bool belongsToCurrentScope) { }

	// RVA: 0x8BF40C0 Offset: 0x8BF40C0 VA: 0x8BF40C0
	public void set_Priority(ThreadPriority value) { }

	// RVA: 0x8BF40C4 Offset: 0x8BF40C4 VA: 0x8BF40C4
	private void SetPriorityNative(int priority) { }

	// RVA: 0x8BF40C8 Offset: 0x8BF40C8 VA: 0x8BF40C8
	private bool JoinInternal(int millisecondsTimeout) { }

	// RVA: 0x8BF40CC Offset: 0x8BF40CC VA: 0x8BF40CC
	public void Join() { }

	// RVA: 0x8BF40D4 Offset: 0x8BF40D4 VA: 0x8BF40D4
	public bool Join(int millisecondsTimeout) { }

	// RVA: 0x8BF4150 Offset: 0x8BF4150 VA: 0x8BF4150
	private static void SleepInternal(int millisecondsTimeout) { }

	// RVA: 0x8BEF628 Offset: 0x8BEF628 VA: 0x8BEF628
	public static void Sleep(int millisecondsTimeout) { }

	// RVA: 0x8BF4154 Offset: 0x8BF4154 VA: 0x8BF4154
	private static bool YieldInternal() { }

	// RVA: 0x8BEF6A4 Offset: 0x8BEF6A4 VA: 0x8BEF6A4
	public static bool Yield() { }

	// RVA: 0x8BF3AC4 Offset: 0x8BF3AC4 VA: 0x8BF3AC4
	private void SetStartHelper(Delegate start, int maxStackSize) { }

	// RVA: 0x8BF4280 Offset: 0x8BF4280 VA: 0x8BF4280
	public static LocalDataStoreSlot AllocateDataSlot() { }

	// RVA: 0x8BF43D8 Offset: 0x8BF43D8 VA: 0x8BF43D8
	public static object GetData(LocalDataStoreSlot slot) { }

	// RVA: 0x8BF44E4 Offset: 0x8BF44E4 VA: 0x8BF44E4
	public static void SetData(LocalDataStoreSlot slot, object data) { }

	// RVA: 0x8BF4604 Offset: 0x8BF4604 VA: 0x8BF4604
	public CultureInfo get_CurrentUICulture() { }

	// RVA: 0x8BF463C Offset: 0x8BF463C VA: 0x8BF463C
	internal CultureInfo GetCurrentUICultureNoAppX() { }

	// RVA: 0x8BF4710 Offset: 0x8BF4710 VA: 0x8BF4710
	public CultureInfo get_CurrentCulture() { }

	// RVA: 0x8BF481C Offset: 0x8BF481C VA: 0x8BF481C
	public void set_CurrentCulture(CultureInfo value) { }

	// RVA: 0x8BF4748 Offset: 0x8BF4748 VA: 0x8BF4748
	private CultureInfo GetCurrentCultureNoAppX() { }

	// RVA: 0x8BF4A20 Offset: 0x8BF4A20 VA: 0x8BF4A20
	private static void nativeInitCultureAccessors() { }

	// RVA: 0x8BF4AD8 Offset: 0x8BF4AD8 VA: 0x8BF4AD8
	public static void MemoryBarrier() { }

	// RVA: 0x8BF4324 Offset: 0x8BF4324 VA: 0x8BF4324
	private static LocalDataStoreMgr get_LocalDataStoreManager() { }

	// RVA: 0x8BF4ADC Offset: 0x8BF4ADC VA: 0x8BF4ADC
	private void ConstructInternalThread() { }

	// RVA: 0x8BF4AE0 Offset: 0x8BF4AE0 VA: 0x8BF4AE0
	private InternalThread get_Internal() { }

	// RVA: 0x8BF4B1C Offset: 0x8BF4B1C VA: 0x8BF4B1C
	public static Context get_CurrentContext() { }

	// RVA: 0x8BF4B24 Offset: 0x8BF4B24 VA: 0x8BF4B24
	private static void GetCurrentThread_icall(ref Thread thread) { }

	// RVA: 0x8BF4B28 Offset: 0x8BF4B28 VA: 0x8BF4B28
	private static Thread GetCurrentThread() { }

	[ReliabilityContract]
	// RVA: 0x8BEF6B8 Offset: 0x8BEF6B8 VA: 0x8BEF6B8
	public static Thread get_CurrentThread() { }

	// RVA: 0x8BF4B50 Offset: 0x8BF4B50 VA: 0x8BF4B50
	public static int GetDomainID() { }

	// RVA: 0x8BF4B54 Offset: 0x8BF4B54 VA: 0x8BF4B54
	private bool Thread_internal(MulticastDelegate start) { }

	[ReliabilityContract]
	// RVA: 0x8BF4B58 Offset: 0x8BF4B58 VA: 0x8BF4B58 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8BF4B60 Offset: 0x8BF4B60 VA: 0x8BF4B60
	public bool get_IsThreadPoolThread() { }

	// RVA: 0x8BF4B98 Offset: 0x8BF4B98 VA: 0x8BF4B98
	internal bool get_IsThreadPoolThreadInternal() { }

	// RVA: 0x8BF4BD0 Offset: 0x8BF4BD0 VA: 0x8BF4BD0
	public bool get_IsAlive() { }

	// RVA: 0x8BF4C14 Offset: 0x8BF4C14 VA: 0x8BF4C14
	public void set_IsBackground(bool value) { }

	// RVA: 0x8BF4D18 Offset: 0x8BF4D18 VA: 0x8BF4D18
	private static void SetName_icall(InternalThread thread, char* name, int nameLength) { }

	// RVA: 0x8BF4D1C Offset: 0x8BF4D1C VA: 0x8BF4D1C
	private static void SetName_internal(InternalThread thread, string name) { }

	// RVA: 0x8BF4D60 Offset: 0x8BF4D60 VA: 0x8BF4D60
	public void set_Name(string value) { }

	// RVA: 0x8BF4DC4 Offset: 0x8BF4DC4 VA: 0x8BF4DC4
	public ThreadState get_ThreadState() { }

	// RVA: 0x8BF4E00 Offset: 0x8BF4E00 VA: 0x8BF4E00
	private static void Abort_internal(InternalThread thread, object stateInfo) { }

	// RVA: 0x8BF4E04 Offset: 0x8BF4E04 VA: 0x8BF4E04
	public void Abort() { }

	// RVA: 0x8BF4E48 Offset: 0x8BF4E48 VA: 0x8BF4E48
	private static void SpinWait_nop() { }

	[ReliabilityContract]
	// RVA: 0x8BEF5F4 Offset: 0x8BEF5F4 VA: 0x8BEF5F4
	public static void SpinWait(int iterations) { }

	// RVA: 0x8BF4044 Offset: 0x8BF4044 VA: 0x8BF4044
	private void StartInternal(object principal, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BF4D10 Offset: 0x8BF4D10 VA: 0x8BF4D10
	private static void SetState(InternalThread thread, ThreadState set) { }

	// RVA: 0x8BF4D14 Offset: 0x8BF4D14 VA: 0x8BF4D14
	private static void ClrState(InternalThread thread, ThreadState clr) { }

	// RVA: 0x8BF4C10 Offset: 0x8BF4C10 VA: 0x8BF4C10
	private static ThreadState GetState(InternalThread thread) { }

	// RVA: 0x8BF4E4C Offset: 0x8BF4E4C VA: 0x8BF4E4C
	public static int VolatileRead(ref int address) { }

	// RVA: 0x8BF4E50 Offset: 0x8BF4E50 VA: 0x8BF4E50
	private static int SystemMaxStackStize() { }

	// RVA: 0x8BF4158 Offset: 0x8BF4158 VA: 0x8BF4158
	private static int GetProcessDefaultStackSize(int maxStackSize) { }

	// RVA: 0x8BF4228 Offset: 0x8BF4228 VA: 0x8BF4228
	private void SetStart(MulticastDelegate start, int maxStackSize) { }

	[ReliabilityContract]
	// RVA: 0x8BEF740 Offset: 0x8BEF740 VA: 0x8BEF740
	public int get_ManagedThreadId() { }

	[ReliabilityContract]
	// RVA: 0x8BEEAB8 Offset: 0x8BEEAB8 VA: 0x8BEEAB8
	public static void BeginCriticalRegion() { }

	[ReliabilityContract]
	// RVA: 0x8BEF158 Offset: 0x8BEF158 VA: 0x8BEF158
	public static void EndCriticalRegion() { }

	[ComVisible(false)]
	// RVA: 0x8BF4E54 Offset: 0x8BF4E54 VA: 0x8BF4E54 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BF4C94 Offset: 0x8BF4C94 VA: 0x8BF4C94
	private ThreadState ValidateThreadState() { }
}
