// Dll : mscorlib.dll
// Namespace: System.Reflection
[ClassInterface]
[ComDefaultInterface()]
[Serializable]
public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly, IEvidenceFactory // TypeDefIndex: 41072
{

	// Properties
	public virtual string CodeBase { get; }
	public virtual string EscapedCodeBase { get; }
	public virtual string FullName { get; }
	public virtual MethodInfo EntryPoint { get; }
	public virtual Evidence Evidence { get; }
	internal virtual IntPtr MonoAssembly { get; }
	internal virtual bool FromByteArray { set; }
	public virtual string Location { get; }
	[ComVisible(false)]
	public virtual string ImageRuntimeVersion { get; }
	[ComVisible(false)]
	[MonoTODO("Currently it always returns zero")]
	public virtual long HostContext { get; }
	[ComVisible(false)]
	public virtual bool ReflectionOnly { get; }
	public virtual SecurityRuleSet SecurityRuleSet { get; }
	[MonoTODO]
	public bool IsFullyTrusted { get; }
	public virtual Module ManifestModule { get; }
	public virtual bool GlobalAssemblyCache { get; }
	public virtual bool IsDynamic { get; }
	public virtual IEnumerable<TypeInfo> DefinedTypes { get; }
	public virtual IEnumerable<Type> ExportedTypes { get; }
	public virtual IEnumerable<Module> Modules { get; }
	public virtual IEnumerable<CustomAttributeData> CustomAttributes { get; }
	public virtual PermissionSet PermissionSet { get; }

	// Methods

	// RVA: 0x8A7B108 Offset: 0x8A7B108 VA: 0x8A7B108 Slot: 9
	public virtual void add_ModuleResolve(ModuleResolveEventHandler value) { }

	// RVA: 0x8A7B148 Offset: 0x8A7B148 VA: 0x8A7B148 Slot: 10
	public virtual void remove_ModuleResolve(ModuleResolveEventHandler value) { }

	// RVA: 0x8A7B188 Offset: 0x8A7B188 VA: 0x8A7B188 Slot: 11
	public virtual string get_CodeBase() { }

	// RVA: 0x8A7B1C8 Offset: 0x8A7B1C8 VA: 0x8A7B1C8 Slot: 12
	public virtual string get_EscapedCodeBase() { }

	// RVA: 0x8A7B208 Offset: 0x8A7B208 VA: 0x8A7B208 Slot: 13
	public virtual string get_FullName() { }

	// RVA: 0x8A7B248 Offset: 0x8A7B248 VA: 0x8A7B248 Slot: 14
	public virtual MethodInfo get_EntryPoint() { }

	// RVA: 0x8A7B288 Offset: 0x8A7B288 VA: 0x8A7B288 Slot: 15
	public virtual Evidence get_Evidence() { }

	// RVA: 0x8A7B2C8 Offset: 0x8A7B2C8 VA: 0x8A7B2C8 Slot: 16
	internal virtual Evidence UnprotectedGetEvidence() { }

	// RVA: 0x8A7B308 Offset: 0x8A7B308 VA: 0x8A7B308 Slot: 17
	internal virtual IntPtr get_MonoAssembly() { }

	// RVA: 0x8A7B348 Offset: 0x8A7B348 VA: 0x8A7B348 Slot: 18
	internal virtual void set_FromByteArray(bool value) { }

	// RVA: 0x8A7B388 Offset: 0x8A7B388 VA: 0x8A7B388 Slot: 19
	public virtual string get_Location() { }

	// RVA: 0x8A7B3C8 Offset: 0x8A7B3C8 VA: 0x8A7B3C8 Slot: 20
	public virtual string get_ImageRuntimeVersion() { }

	// RVA: 0x8A7B408 Offset: 0x8A7B408 VA: 0x8A7B408 Slot: 21
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A7B448 Offset: 0x8A7B448 VA: 0x8A7B448 Slot: 22
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A7B488 Offset: 0x8A7B488 VA: 0x8A7B488 Slot: 23
	public virtual object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A7B4C8 Offset: 0x8A7B4C8 VA: 0x8A7B4C8 Slot: 24
	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A7B508 Offset: 0x8A7B508 VA: 0x8A7B508 Slot: 25
	public virtual FileStream[] GetFiles() { }

	// RVA: 0x8A7B540 Offset: 0x8A7B540 VA: 0x8A7B540 Slot: 26
	public virtual FileStream[] GetFiles(bool getResourceModules) { }

	// RVA: 0x8A7B580 Offset: 0x8A7B580 VA: 0x8A7B580 Slot: 27
	public virtual FileStream GetFile(string name) { }

	// RVA: 0x8A7B5C0 Offset: 0x8A7B5C0 VA: 0x8A7B5C0 Slot: 28
	public virtual Stream GetManifestResourceStream(string name) { }

	// RVA: 0x8A7B600 Offset: 0x8A7B600 VA: 0x8A7B600 Slot: 29
	public virtual Stream GetManifestResourceStream(Type type, string name) { }

	// RVA: 0x8A7B640 Offset: 0x8A7B640 VA: 0x8A7B640
	internal Stream GetManifestResourceStream(Type type, string name, bool skipSecurityCheck, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A7B808 Offset: 0x8A7B808 VA: 0x8A7B808
	internal Stream GetManifestResourceStream(string name, ref StackCrawlMark stackMark, bool skipSecurityCheck) { }

	// RVA: 0x8A7B818 Offset: 0x8A7B818 VA: 0x8A7B818
	internal string GetSimpleName() { }

	// RVA: 0x8A7B860 Offset: 0x8A7B860 VA: 0x8A7B860
	internal byte[] GetPublicKey() { }

	// RVA: 0x8A7B8A8 Offset: 0x8A7B8A8 VA: 0x8A7B8A8
	internal Version GetVersion() { }

	// RVA: 0x8A7B8F0 Offset: 0x8A7B8F0 VA: 0x8A7B8F0
	private AssemblyNameFlags GetFlags() { }

	// RVA: 0x8A7B938 Offset: 0x8A7B938 VA: 0x8A7B938 Slot: 30
	internal virtual Type[] GetTypes(bool exportedOnly) { }

	// RVA: 0x8A7B93C Offset: 0x8A7B93C VA: 0x8A7B93C Slot: 31
	public virtual Type[] GetTypes() { }

	// RVA: 0x8A7B974 Offset: 0x8A7B974 VA: 0x8A7B974 Slot: 32
	public virtual Type[] GetExportedTypes() { }

	// RVA: 0x8A7B9B4 Offset: 0x8A7B9B4 VA: 0x8A7B9B4 Slot: 33
	public virtual Type GetType(string name, bool throwOnError) { }

	// RVA: 0x8A7BA04 Offset: 0x8A7BA04 VA: 0x8A7BA04 Slot: 34
	public virtual Type GetType(string name) { }

	// RVA: 0x8A7BA48 Offset: 0x8A7BA48 VA: 0x8A7BA48
	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8A7BA4C Offset: 0x8A7BA4C VA: 0x8A7BA4C
	internal static void InternalGetAssemblyName(string assemblyFile, out MonoAssemblyName aname, out string codebase) { }

	// RVA: 0x8A7BA50 Offset: 0x8A7BA50 VA: 0x8A7BA50 Slot: 35
	public virtual AssemblyName GetName(bool copiedName) { }

	// RVA: 0x8A7BA90 Offset: 0x8A7BA90 VA: 0x8A7BA90 Slot: 36
	public virtual AssemblyName GetName() { }

	// RVA: 0x8A7BAC8 Offset: 0x8A7BAC8 VA: 0x8A7BAC8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A7BAD0 Offset: 0x8A7BAD0 VA: 0x8A7BAD0
	public static string CreateQualifiedName(string assemblyName, string typeName) { }

	// RVA: 0x8A7BB30 Offset: 0x8A7BB30 VA: 0x8A7BB30
	public static Assembly GetAssembly(Type type) { }

	// RVA: 0x8A7BC28 Offset: 0x8A7BC28 VA: 0x8A7BC28
	public static Assembly GetEntryAssembly() { }

	// RVA: 0x8A7BC2C Offset: 0x8A7BC2C VA: 0x8A7BC2C
	internal Assembly GetSatelliteAssembly(CultureInfo culture, Version version, bool throwOnError, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A7BD28 Offset: 0x8A7BD28 VA: 0x8A7BD28
	internal RuntimeAssembly InternalGetSatelliteAssembly(string name, CultureInfo culture, Version version, bool throwOnFileNotFound, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A7C2C0 Offset: 0x8A7C2C0 VA: 0x8A7C2C0
	private static Assembly LoadFrom(string assemblyFile, bool refOnly, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A7C2C4 Offset: 0x8A7C2C4 VA: 0x8A7C2C4
	private static Assembly LoadFile_internal(string assemblyFile, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A7C2C8 Offset: 0x8A7C2C8 VA: 0x8A7C2C8
	public static Assembly LoadFrom(string assemblyFile) { }

	[Obsolete]
	// RVA: 0x8A7C2F4 Offset: 0x8A7C2F4 VA: 0x8A7C2F4
	public static Assembly LoadFrom(string assemblyFile, Evidence securityEvidence) { }

	[Obsolete]
	[MonoTODO("This overload is not currently implemented")]
	// RVA: 0x8A7C320 Offset: 0x8A7C320 VA: 0x8A7C320
	public static Assembly LoadFrom(string assemblyFile, Evidence securityEvidence, byte[] hashValue, AssemblyHashAlgorithm hashAlgorithm) { }

	[MonoTODO]
	// RVA: 0x8A7C360 Offset: 0x8A7C360 VA: 0x8A7C360
	public static Assembly LoadFrom(string assemblyFile, byte[] hashValue, AssemblyHashAlgorithm hashAlgorithm) { }

	// RVA: 0x8A7C3A0 Offset: 0x8A7C3A0 VA: 0x8A7C3A0
	public static Assembly UnsafeLoadFrom(string assemblyFile) { }

	[Obsolete]
	// RVA: 0x8A7C3CC Offset: 0x8A7C3CC VA: 0x8A7C3CC
	public static Assembly LoadFile(string path, Evidence securityEvidence) { }

	// RVA: 0x8A7C538 Offset: 0x8A7C538 VA: 0x8A7C538
	public static Assembly LoadFile(string path) { }

	// RVA: 0x8A7C540 Offset: 0x8A7C540 VA: 0x8A7C540
	public static Assembly Load(string assemblyString) { }

	[Obsolete]
	// RVA: 0x8A7C574 Offset: 0x8A7C574 VA: 0x8A7C574
	public static Assembly Load(string assemblyString, Evidence assemblySecurity) { }

	// RVA: 0x8A7C5B0 Offset: 0x8A7C5B0 VA: 0x8A7C5B0
	public static Assembly Load(AssemblyName assemblyRef) { }

	[Obsolete]
	// RVA: 0x8A7C5E4 Offset: 0x8A7C5E4 VA: 0x8A7C5E4
	public static Assembly Load(AssemblyName assemblyRef, Evidence assemblySecurity) { }

	// RVA: 0x8A7C620 Offset: 0x8A7C620 VA: 0x8A7C620
	public static Assembly Load(byte[] rawAssembly) { }

	// RVA: 0x8A7C654 Offset: 0x8A7C654 VA: 0x8A7C654
	public static Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore) { }

	[Obsolete]
	// RVA: 0x8A7C690 Offset: 0x8A7C690 VA: 0x8A7C690
	public static Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, Evidence securityEvidence) { }

	[MonoLimitation("Argument securityContextSource is ignored")]
	// RVA: 0x8A7C6DC Offset: 0x8A7C6DC VA: 0x8A7C6DC
	public static Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, SecurityContextSource securityContextSource) { }

	// RVA: 0x8A7C718 Offset: 0x8A7C718 VA: 0x8A7C718
	public static Assembly ReflectionOnlyLoad(byte[] rawAssembly) { }

	// RVA: 0x8A7C758 Offset: 0x8A7C758 VA: 0x8A7C758
	public static Assembly ReflectionOnlyLoad(string assemblyString) { }

	// RVA: 0x8A7C7AC Offset: 0x8A7C7AC VA: 0x8A7C7AC
	public static Assembly ReflectionOnlyLoadFrom(string assemblyFile) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	// RVA: 0x8A7C82C Offset: 0x8A7C82C VA: 0x8A7C82C
	public static Assembly LoadWithPartialName(string partialName) { }

	[MonoTODO("Not implemented")]
	// RVA: 0x8A7C8C0 Offset: 0x8A7C8C0 VA: 0x8A7C8C0 Slot: 37
	public Module LoadModule(string moduleName, byte[] rawModule) { }

	[MonoTODO("Not implemented")]
	// RVA: 0x8A7C900 Offset: 0x8A7C900 VA: 0x8A7C900 Slot: 38
	public virtual Module LoadModule(string moduleName, byte[] rawModule, byte[] rawSymbolStore) { }

	// RVA: 0x8A7C940 Offset: 0x8A7C940 VA: 0x8A7C940
	private static Assembly load_with_partial_name(string name, Evidence e) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	// RVA: 0x8A7C878 Offset: 0x8A7C878 VA: 0x8A7C878
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence) { }

	// RVA: 0x8A7C944 Offset: 0x8A7C944 VA: 0x8A7C944
	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior) { }

	// RVA: 0x8A7C9CC Offset: 0x8A7C9CC VA: 0x8A7C9CC Slot: 39
	public object CreateInstance(string typeName) { }

	// RVA: 0x8A7C9D4 Offset: 0x8A7C9D4 VA: 0x8A7C9D4 Slot: 40
	public object CreateInstance(string typeName, bool ignoreCase) { }

	// RVA: 0x8A7CB4C Offset: 0x8A7CB4C VA: 0x8A7CB4C Slot: 41
	public virtual object CreateInstance(string typeName, bool ignoreCase, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes) { }

	// RVA: 0x8A7CCFC Offset: 0x8A7CCFC VA: 0x8A7CCFC Slot: 42
	public Module[] GetLoadedModules() { }

	// RVA: 0x8A7676C Offset: 0x8A7676C VA: 0x8A7676C Slot: 43
	public Module[] GetModules() { }

	// RVA: 0x8A7CD34 Offset: 0x8A7CD34 VA: 0x8A7CD34 Slot: 44
	internal virtual Module[] GetModulesInternal() { }

	// RVA: 0x8A7CD74 Offset: 0x8A7CD74 VA: 0x8A7CD74
	public static Assembly GetExecutingAssembly() { }

	// RVA: 0x8A7CDB8 Offset: 0x8A7CDB8 VA: 0x8A7CDB8
	public static Assembly GetCallingAssembly() { }

	// RVA: 0x8A7CDBC Offset: 0x8A7CDBC VA: 0x8A7CDBC
	internal static IntPtr InternalGetReferencedAssemblies(Assembly module) { }

	// RVA: 0x8A7CDC0 Offset: 0x8A7CDC0 VA: 0x8A7CDC0 Slot: 45
	public virtual string[] GetManifestResourceNames() { }

	// RVA: 0x8A7CE00 Offset: 0x8A7CE00 VA: 0x8A7CE00
	internal static AssemblyName[] GetReferencedAssemblies(Assembly module) { }

	// RVA: 0x8A7D63C Offset: 0x8A7D63C VA: 0x8A7D63C Slot: 46
	public virtual ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	// RVA: 0x8A7D67C Offset: 0x8A7D67C VA: 0x8A7D67C Slot: 47
	public virtual long get_HostContext() { }

	// RVA: 0x8A7D684 Offset: 0x8A7D684 VA: 0x8A7D684 Slot: 48
	internal virtual Module GetManifestModule() { }

	// RVA: 0x8A7D6C4 Offset: 0x8A7D6C4 VA: 0x8A7D6C4 Slot: 49
	public virtual bool get_ReflectionOnly() { }

	// RVA: 0x8A7D704 Offset: 0x8A7D704 VA: 0x8A7D704 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A7D70C Offset: 0x8A7D70C VA: 0x8A7D70C Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8A7D714 Offset: 0x8A7D714 VA: 0x8A7D714 Slot: 50
	public virtual SecurityRuleSet get_SecurityRuleSet() { }

	// RVA: 0x8A7D740 Offset: 0x8A7D740 VA: 0x8A7D740
	private static Exception CreateNIE() { }

	// RVA: 0x8A7D7B8 Offset: 0x8A7D7B8 VA: 0x8A7D7B8 Slot: 51
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A7D7F8 Offset: 0x8A7D7F8 VA: 0x8A7D7F8
	public bool get_IsFullyTrusted() { }

	// RVA: 0x8A7D800 Offset: 0x8A7D800 VA: 0x8A7D800 Slot: 52
	public virtual Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8A7D82C Offset: 0x8A7D82C VA: 0x8A7D82C Slot: 53
	public virtual Module GetModule(string name) { }

	// RVA: 0x8A7D858 Offset: 0x8A7D858 VA: 0x8A7D858 Slot: 54
	public virtual AssemblyName[] GetReferencedAssemblies() { }

	// RVA: 0x8A7D884 Offset: 0x8A7D884 VA: 0x8A7D884 Slot: 55
	public virtual Module[] GetModules(bool getResourceModules) { }

	[MonoTODO("Always returns the same as GetModules")]
	// RVA: 0x8A7D8B0 Offset: 0x8A7D8B0 VA: 0x8A7D8B0 Slot: 56
	public virtual Module[] GetLoadedModules(bool getResourceModules) { }

	// RVA: 0x8A7D8DC Offset: 0x8A7D8DC VA: 0x8A7D8DC Slot: 57
	public virtual Assembly GetSatelliteAssembly(CultureInfo culture) { }

	// RVA: 0x8A7D908 Offset: 0x8A7D908 VA: 0x8A7D908 Slot: 58
	public virtual Assembly GetSatelliteAssembly(CultureInfo culture, Version version) { }

	// RVA: 0x8A7D934 Offset: 0x8A7D934 VA: 0x8A7D934 Slot: 59
	public virtual Module get_ManifestModule() { }

	// RVA: 0x8A7D960 Offset: 0x8A7D960 VA: 0x8A7D960 Slot: 60
	public virtual bool get_GlobalAssemblyCache() { }

	// RVA: 0x8A7D98C Offset: 0x8A7D98C VA: 0x8A7D98C Slot: 61
	public virtual bool get_IsDynamic() { }

	// RVA: 0x8A7D994 Offset: 0x8A7D994 VA: 0x8A7D994
	public static bool op_Equality(Assembly left, Assembly right) { }

	// RVA: 0x8A7C234 Offset: 0x8A7C234 VA: 0x8A7C234
	public static bool op_Inequality(Assembly left, Assembly right) { }

	[IteratorStateMachine]
	// RVA: 0x8A7DA18 Offset: 0x8A7DA18 VA: 0x8A7DA18 Slot: 62
	public virtual IEnumerable<TypeInfo> get_DefinedTypes() { }

	// RVA: 0x8A7DAD8 Offset: 0x8A7DAD8 VA: 0x8A7DAD8 Slot: 63
	public virtual IEnumerable<Type> get_ExportedTypes() { }

	// RVA: 0x8A7DB0C Offset: 0x8A7DB0C VA: 0x8A7DB0C Slot: 64
	public virtual IEnumerable<Module> get_Modules() { }

	// RVA: 0x8A7DB44 Offset: 0x8A7DB44 VA: 0x8A7DB44 Slot: 65
	public virtual IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	// RVA: 0x8A7DB78 Offset: 0x8A7DB78 VA: 0x8A7DB78 Slot: 66
	public virtual Type[] GetForwardedTypes() { }

	// RVA: 0x8A7DBB8 Offset: 0x8A7DBB8 VA: 0x8A7DBB8
	public void .ctor() { }

	// RVA: 0x8A7DBC0 Offset: 0x8A7DBC0 VA: 0x8A7DBC0 Slot: 67
	public virtual PermissionSet get_PermissionSet() { }

	// RVA: 0x8A7DBFC Offset: 0x8A7DBFC VA: 0x8A7DBFC Slot: 8
	private Type System.Runtime.InteropServices._Assembly.GetType() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class ResolveEventHolder // TypeDefIndex: 41070
{

	// Fields
	[CompilerGenerated]
	private ModuleResolveEventHandler ModuleResolve; // 0x10

	// Methods

	[CompilerGenerated]
	// RVA: 0x8A7DC38 Offset: 0x8A7DC38 VA: 0x8A7DC38
	public void add_ModuleResolve(ModuleResolveEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8A7DCDC Offset: 0x8A7DCDC VA: 0x8A7DCDC
	public void remove_ModuleResolve(ModuleResolveEventHandler value) { }

	// RVA: 0x8A7DD80 Offset: 0x8A7DD80 VA: 0x8A7DD80
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_DefinedTypes>d__120 : IEnumerable<TypeInfo>, IEnumerable, IEnumerator<TypeInfo>, IDisposable, IEnumerator // TypeDefIndex: 41071
{

	// Fields
	private int <>1__state; // 0x10
	private TypeInfo <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public Assembly <>4__this; // 0x28
	private Type[] <>7__wrap1; // 0x30
	private int <>7__wrap2; // 0x38

	// Properties
	private TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8A7DAA0 Offset: 0x8A7DAA0 VA: 0x8A7DAA0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8A7DD88 Offset: 0x8A7DD88 VA: 0x8A7DD88 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8A7DD8C Offset: 0x8A7DD8C VA: 0x8A7DD8C Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8A7DE7C Offset: 0x8A7DE7C VA: 0x8A7DE7C Slot: 6
	private TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8A7DE84 Offset: 0x8A7DE84 VA: 0x8A7DE84 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8A7DEC4 Offset: 0x8A7DEC4 VA: 0x8A7DEC4 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8A7DECC Offset: 0x8A7DECC VA: 0x8A7DECC Slot: 4
	private IEnumerator<TypeInfo> System.Collections.Generic.IEnumerable<System.Reflection.TypeInfo>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8A7DF80 Offset: 0x8A7DF80 VA: 0x8A7DF80 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
