// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
[ComVisible(true)]
public class Context // TypeDefIndex: 40627
{

	// Fields
	private int domain_id; // 0x10
	private int context_id; // 0x14
	private UIntPtr static_data; // 0x18
	private UIntPtr data; // 0x20
	[ContextStatic]
	private static object[] local_slots; // 0x0
	private static IMessageSink default_server_context_sink; // 0x8
	private IMessageSink server_context_sink_chain; // 0x28
	private IMessageSink client_context_sink_chain; // 0x30
	private List<IContextProperty> context_properties; // 0x38
	private static int global_count; // 0x10
	private LocalDataStoreHolder _localDataStore; // 0x40
	private static LocalDataStoreMgr _localDataStoreMgr; // 0x18
	private static DynamicPropertyCollection global_dynamic_properties; // 0x20
	private DynamicPropertyCollection context_dynamic_properties; // 0x48
	private ContextCallbackObject callback_object; // 0x50

	// Properties
	public static Context DefaultContext { get; }
	public virtual int ContextID { get; }
	public virtual IContextProperty[] ContextProperties { get; }
	internal bool IsDefaultContext { get; }
	internal bool NeedsContextSink { get; }
	internal static bool HasGlobalDynamicSinks { get; }
	internal bool HasDynamicSinks { get; }
	internal bool HasExitSinks { get; }
	private LocalDataStore MyLocalStore { get; }

	// Methods

	// RVA: 0x8A1188C Offset: 0x8A1188C VA: 0x8A1188C
	private static void RegisterContext(Context ctx) { }

	// RVA: 0x8A11890 Offset: 0x8A11890 VA: 0x8A11890
	private static void ReleaseContext(Context ctx) { }

	// RVA: 0x8A11894 Offset: 0x8A11894 VA: 0x8A11894
	public void .ctor() { }

	// RVA: 0x8A11924 Offset: 0x8A11924 VA: 0x8A11924 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8A11A08 Offset: 0x8A11A08 VA: 0x8A11A08
	public static Context get_DefaultContext() { }

	// RVA: 0x8A11A10 Offset: 0x8A11A10 VA: 0x8A11A10 Slot: 4
	public virtual int get_ContextID() { }

	// RVA: 0x8A11A18 Offset: 0x8A11A18 VA: 0x8A11A18 Slot: 5
	public virtual IContextProperty[] get_ContextProperties() { }

	// RVA: 0x8A11A90 Offset: 0x8A11A90 VA: 0x8A11A90
	internal bool get_IsDefaultContext() { }

	// RVA: 0x8A11AA0 Offset: 0x8A11AA0 VA: 0x8A11AA0
	internal bool get_NeedsContextSink() { }

	// RVA: 0x8A11C14 Offset: 0x8A11C14 VA: 0x8A11C14
	public static bool RegisterDynamicProperty(IDynamicProperty prop, ContextBoundObject obj, Context ctx) { }

	// RVA: 0x8A12324 Offset: 0x8A12324 VA: 0x8A12324
	public static bool UnregisterDynamicProperty(string name, ContextBoundObject obj, Context ctx) { }

	// RVA: 0x8A11CB4 Offset: 0x8A11CB4 VA: 0x8A11CB4
	private static DynamicPropertyCollection GetDynamicPropertyCollection(ContextBoundObject obj, Context ctx) { }

	// RVA: 0x8A125E0 Offset: 0x8A125E0 VA: 0x8A125E0
	internal static void NotifyGlobalDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	// RVA: 0x8A12DCC Offset: 0x8A12DCC VA: 0x8A12DCC
	internal static bool get_HasGlobalDynamicSinks() { }

	// RVA: 0x8A12EA0 Offset: 0x8A12EA0 VA: 0x8A12EA0
	internal void NotifyDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	// RVA: 0x8A12F40 Offset: 0x8A12F40 VA: 0x8A12F40
	internal bool get_HasDynamicSinks() { }

	// RVA: 0x8A0E210 Offset: 0x8A0E210 VA: 0x8A0E210
	internal bool get_HasExitSinks() { }

	// RVA: 0x8A12FA0 Offset: 0x8A12FA0 VA: 0x8A12FA0 Slot: 6
	public virtual IContextProperty GetProperty(string name) { }

	// RVA: 0x8A131C4 Offset: 0x8A131C4 VA: 0x8A131C4 Slot: 7
	public virtual void SetProperty(IContextProperty prop) { }

	// RVA: 0x8A133AC Offset: 0x8A133AC VA: 0x8A133AC Slot: 8
	public virtual void Freeze() { }

	// RVA: 0x8A13574 Offset: 0x8A13574 VA: 0x8A13574 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A135D8 Offset: 0x8A135D8 VA: 0x8A135D8
	internal IMessageSink GetServerContextSinkChain() { }

	// RVA: 0x8A0E2F8 Offset: 0x8A0E2F8 VA: 0x8A0E2F8
	internal IMessageSink GetClientContextSinkChain() { }

	// RVA: 0x8A13838 Offset: 0x8A13838 VA: 0x8A13838
	internal IMessageSink CreateServerObjectSinkChain(MarshalByRefObject obj, bool forceInternalExecute) { }

	// RVA: 0x8A13B38 Offset: 0x8A13B38 VA: 0x8A13B38
	internal IMessageSink CreateEnvoySink(MarshalByRefObject serverObject) { }

	// RVA: 0x8A13D70 Offset: 0x8A13D70 VA: 0x8A13D70
	internal static Context SwitchToContext(Context newContext) { }

	// RVA: 0x8A13D78 Offset: 0x8A13D78 VA: 0x8A13D78
	internal static Context CreateNewContext(IConstructionCallMessage msg) { }

	// RVA: 0x8A146C4 Offset: 0x8A146C4 VA: 0x8A146C4
	public void DoCallBack(CrossContextDelegate deleg) { }

	// RVA: 0x8A14868 Offset: 0x8A14868 VA: 0x8A14868
	private LocalDataStore get_MyLocalStore() { }

	// RVA: 0x8A14A04 Offset: 0x8A14A04 VA: 0x8A14A04
	public static LocalDataStoreSlot AllocateDataSlot() { }

	// RVA: 0x8A14A84 Offset: 0x8A14A84 VA: 0x8A14A84
	public static LocalDataStoreSlot AllocateNamedDataSlot(string name) { }

	// RVA: 0x8A14B14 Offset: 0x8A14B14 VA: 0x8A14B14
	public static void FreeNamedDataSlot(string name) { }

	// RVA: 0x8A14BA4 Offset: 0x8A14BA4 VA: 0x8A14BA4
	public static LocalDataStoreSlot GetNamedDataSlot(string name) { }

	// RVA: 0x8A14C34 Offset: 0x8A14C34 VA: 0x8A14C34
	public static object GetData(LocalDataStoreSlot slot) { }

	// RVA: 0x8A14C70 Offset: 0x8A14C70 VA: 0x8A14C70
	public static void SetData(LocalDataStoreSlot slot, object data) { }

	// RVA: 0x8A14CB4 Offset: 0x8A14CB4 VA: 0x8A14CB4
	private static void .cctor() { }
}
