// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[ClassInterface]
public sealed class AppDomain : MarshalByRefObject, IEvidenceFactory // TypeDefIndex: 40162
{

	// Fields
	private IntPtr _mono_app_domain; // 0x18
	private static string _process_guid; // 0x0
	[ThreadStatic]
	private static Dictionary<string, object> type_resolve_in_progress; // 0x0
	[ThreadStatic]
	private static Dictionary<string, object> assembly_resolve_in_progress; // 0x8
	[ThreadStatic]
	private static Dictionary<string, object> assembly_resolve_in_progress_refonly; // 0x10
	private object _evidence; // 0x20
	private object _granted; // 0x28
	private int _principalPolicy; // 0x30
	[CompilerGenerated]
	private AssemblyLoadEventHandler AssemblyLoad; // 0x38
	[CompilerGenerated]
	private ResolveEventHandler AssemblyResolve; // 0x40
	[CompilerGenerated]
	private EventHandler DomainUnload; // 0x48
	[CompilerGenerated]
	private EventHandler ProcessExit; // 0x50
	[CompilerGenerated]
	private ResolveEventHandler ResourceResolve; // 0x58
	[CompilerGenerated]
	private ResolveEventHandler TypeResolve; // 0x60
	[CompilerGenerated]
	private UnhandledExceptionEventHandler UnhandledException; // 0x68
	[CompilerGenerated]
	private EventHandler<FirstChanceExceptionEventArgs> FirstChanceException; // 0x70
	private object _domain_manager; // 0x78
	[CompilerGenerated]
	private ResolveEventHandler ReflectionOnlyAssemblyResolve; // 0x80
	private object _activation; // 0x88
	private object _applicationIdentity; // 0x90
	private List<string> compatibility_switch; // 0x98

	// Properties
	public static AppDomain CurrentDomain { get; }

	// Methods

	[Intrinsic]
	// RVA: 0x8BC0140 Offset: 0x8BC0140 VA: 0x8BC0140
	internal static bool IsAppXModel() { }

	// RVA: 0x8BC0148 Offset: 0x8BC0148 VA: 0x8BC0148
	internal static void CheckReflectionOnlyLoadSupported() { }

	// RVA: 0x8BC014C Offset: 0x8BC014C VA: 0x8BC014C
	internal static void CheckLoadFromSupported() { }

	// RVA: 0x8BC0150 Offset: 0x8BC0150 VA: 0x8BC0150
	private void .ctor() { }

	// RVA: 0x8BC0158 Offset: 0x8BC0158 VA: 0x8BC0158
	private string getFriendlyName() { }

	// RVA: 0x8BC015C Offset: 0x8BC015C VA: 0x8BC015C
	private static AppDomain getCurDomain() { }

	// RVA: 0x8BC0160 Offset: 0x8BC0160 VA: 0x8BC0160
	public static AppDomain get_CurrentDomain() { }

	// RVA: 0x8BC0164 Offset: 0x8BC0164 VA: 0x8BC0164
	private Assembly[] GetAssemblies(bool refOnly) { }

	// RVA: 0x8BC0168 Offset: 0x8BC0168 VA: 0x8BC0168 Slot: 6
	public Assembly[] GetAssemblies() { }

	// RVA: 0x8BC0170 Offset: 0x8BC0170 VA: 0x8BC0170 Slot: 7
	public object GetData(string name) { }

	// RVA: 0x8BC0174 Offset: 0x8BC0174 VA: 0x8BC0174 Slot: 5
	public override object InitializeLifetimeService() { }

	// RVA: 0x8BC017C Offset: 0x8BC017C VA: 0x8BC017C
	internal Assembly LoadAssembly(string assemblyRef, Evidence securityEvidence, bool refOnly, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BC0180 Offset: 0x8BC0180 VA: 0x8BC0180 Slot: 8
	public Assembly Load(AssemblyName assemblyRef) { }

	// RVA: 0x8BC059C Offset: 0x8BC059C VA: 0x8BC059C
	internal Assembly LoadSatellite(AssemblyName assemblyRef, bool throwOnError, ref StackCrawlMark stackMark) { }

	[Obsolete("Use an overload that does not take an Evidence parameter")]
	// RVA: 0x8BC0188 Offset: 0x8BC0188 VA: 0x8BC0188 Slot: 9
	public Assembly Load(AssemblyName assemblyRef, Evidence assemblySecurity) { }

	// RVA: 0x8BC06A0 Offset: 0x8BC06A0 VA: 0x8BC06A0 Slot: 10
	public Assembly Load(string assemblyString) { }

	[Obsolete("Use an overload that does not take an Evidence parameter")]
	// RVA: 0x8BC07E4 Offset: 0x8BC07E4 VA: 0x8BC07E4 Slot: 11
	public Assembly Load(string assemblyString, Evidence assemblySecurity) { }

	// RVA: 0x8BC06D0 Offset: 0x8BC06D0 VA: 0x8BC06D0
	internal Assembly Load(string assemblyString, Evidence assemblySecurity, bool refonly, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BC0810 Offset: 0x8BC0810 VA: 0x8BC0810 Slot: 12
	public Assembly Load(byte[] rawAssembly) { }

	// RVA: 0x8BC0828 Offset: 0x8BC0828 VA: 0x8BC0828 Slot: 13
	public Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore) { }

	// RVA: 0x8BC0834 Offset: 0x8BC0834 VA: 0x8BC0834
	internal Assembly LoadAssemblyRaw(byte[] rawAssembly, byte[] rawSymbolStore, Evidence securityEvidence, bool refonly) { }

	[Obsolete("Use an overload that does not take an Evidence parameter")]
	// RVA: 0x8BC0820 Offset: 0x8BC0820 VA: 0x8BC0820 Slot: 14
	public Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, Evidence securityEvidence) { }

	// RVA: 0x8BC0838 Offset: 0x8BC0838 VA: 0x8BC0838
	internal Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, Evidence securityEvidence, bool refonly) { }

	// RVA: 0x8BC08D4 Offset: 0x8BC08D4 VA: 0x8BC08D4
	private static AppDomain InternalSetDomainByID(int domain_id) { }

	// RVA: 0x8BC08D8 Offset: 0x8BC08D8 VA: 0x8BC08D8
	private static AppDomain InternalSetDomain(AppDomain context) { }

	// RVA: 0x8BC08DC Offset: 0x8BC08DC VA: 0x8BC08DC
	internal static void InternalPushDomainRefByID(int domain_id) { }

	// RVA: 0x8BC08E0 Offset: 0x8BC08E0 VA: 0x8BC08E0
	internal static void InternalPopDomainRef() { }

	// RVA: 0x8BC08E4 Offset: 0x8BC08E4 VA: 0x8BC08E4
	internal static Context InternalSetContext(Context context) { }

	// RVA: 0x8BC08E8 Offset: 0x8BC08E8 VA: 0x8BC08E8
	internal static Context InternalGetContext() { }

	// RVA: 0x8BC08EC Offset: 0x8BC08EC VA: 0x8BC08EC
	internal static Context InternalGetDefaultContext() { }

	// RVA: 0x8BC08F0 Offset: 0x8BC08F0 VA: 0x8BC08F0
	internal static string InternalGetProcessGuid(string newguid) { }

	// RVA: 0x8BC08F4 Offset: 0x8BC08F4 VA: 0x8BC08F4
	internal static object InvokeInDomainByID(int domain_id, MethodInfo method, object obj, object[] args) { }

	// RVA: 0x8BC0AFC Offset: 0x8BC0AFC VA: 0x8BC0AFC
	internal static string GetProcessGuid() { }

	// RVA: 0x8BC0BAC Offset: 0x8BC0BAC VA: 0x8BC0BAC
	private static bool InternalIsFinalizingForUnload(int domain_id) { }

	// RVA: 0x8BC0BB0 Offset: 0x8BC0BB0 VA: 0x8BC0BB0
	public bool IsFinalizingForUnload() { }

	// RVA: 0x8BC0BC8 Offset: 0x8BC0BC8 VA: 0x8BC0BC8
	private int getDomainID() { }

	// RVA: 0x8BC0BD0 Offset: 0x8BC0BD0 VA: 0x8BC0BD0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8BC0BD4 Offset: 0x8BC0BD4 VA: 0x8BC0BD4
	private void DoAssemblyLoad(Assembly assembly) { }

	// RVA: 0x8BC0C68 Offset: 0x8BC0C68 VA: 0x8BC0C68
	private Assembly DoAssemblyResolve(string name, Assembly requestingAssembly, bool refonly) { }

	// RVA: 0x8BC0FF4 Offset: 0x8BC0FF4 VA: 0x8BC0FF4
	internal Assembly DoTypeResolve(string name) { }

	// RVA: 0x8BC130C Offset: 0x8BC130C VA: 0x8BC130C
	internal Assembly DoResourceResolve(string name, Assembly requesting) { }

	// RVA: 0x8BC144C Offset: 0x8BC144C VA: 0x8BC144C
	private void DoDomainUnload() { }

	// RVA: 0x8BC1470 Offset: 0x8BC1470 VA: 0x8BC1470
	internal byte[] GetMarshalledDomainObjRef() { }

	// RVA: 0x8BC1560 Offset: 0x8BC1560 VA: 0x8BC1560
	internal void ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg, out byte[] arrResponse, out CADMethodReturnMessage cadMrm) { }

	[CompilerGenerated]
	// RVA: 0x8BC16C8 Offset: 0x8BC16C8 VA: 0x8BC16C8 Slot: 15
	public void add_AssemblyResolve(ResolveEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8BC18D4 Offset: 0x8BC18D4 VA: 0x8BC18D4 Slot: 16
	public void remove_AssemblyResolve(ResolveEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8BC1ADC Offset: 0x8BC1ADC VA: 0x8BC1ADC Slot: 17
	public void add_DomainUnload(EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8BC1B7C Offset: 0x8BC1B7C VA: 0x8BC1B7C Slot: 18
	public void remove_DomainUnload(EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8BC1C1C Offset: 0x8BC1C1C VA: 0x8BC1C1C Slot: 19
	public void add_UnhandledException(UnhandledExceptionEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8BC1CBC Offset: 0x8BC1CBC VA: 0x8BC1CBC Slot: 20
	public void remove_UnhandledException(UnhandledExceptionEventHandler value) { }
}
