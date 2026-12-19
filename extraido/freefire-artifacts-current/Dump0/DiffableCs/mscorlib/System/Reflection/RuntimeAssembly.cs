// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComDefaultInterface]
[ClassInterface(_val = , _val = , )]
[Serializable]
internal class RuntimeAssembly : Assembly // TypeDefIndex: 41080
{

	// Fields
	internal IntPtr _mono_assembly; // 0x10
	private object _evidence; // 0x18
	internal Assembly.ResolveEventHolder resolve_event_holder; // 0x20
	private object _minimum; // 0x28
	private object _optional; // 0x30
	private object _refuse; // 0x38
	private object _granted; // 0x40
	private object _denied; // 0x48
	internal bool fromByteArray; // 0x50
	internal string assemblyName; // 0x58

	// Properties
	[ComVisible(false)]
	public override Module ManifestModule { get; }
	public override bool GlobalAssemblyCache { get; }
	public override MethodInfo EntryPoint { get; }
	[ComVisible(false)]
	public override bool ReflectionOnly { get; }
	public override string CodeBase { get; }
	public override string EscapedCodeBase { get; }
	public override string FullName { get; }
	[ComVisible(false)]
	public override string ImageRuntimeVersion { get; }
	internal override IntPtr MonoAssembly { get; }
	internal override bool FromByteArray { set; }
	public override string Location { get; }
	public override Evidence Evidence { get; }

	// Methods

	// RVA: 0x8A81780 Offset: 0x8A81780 VA: 0x8A81780
	protected void .ctor() { }

	// RVA: 0x8A817F8 Offset: 0x8A817F8 VA: 0x8A817F8 Slot: 21
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A81894 Offset: 0x8A81894 VA: 0x8A81894
	internal static RuntimeAssembly GetExecutingAssembly(ref StackCrawlMark stackMark) { }

	// RVA: 0x8A818D4 Offset: 0x8A818D4 VA: 0x8A818D4
	internal static AssemblyName CreateAssemblyName(string assemblyString, bool forIntrospection, out RuntimeAssembly assemblyFromResolveEvent) { }

	// RVA: 0x8A81A2C Offset: 0x8A81A2C VA: 0x8A81A2C
	internal static RuntimeAssembly InternalLoadAssemblyName(AssemblyName assemblyRef, Evidence assemblySecurity, RuntimeAssembly reqAssembly, ref StackCrawlMark stackMark, bool throwOnFileNotFound, bool forIntrospection, bool suppressSecurityChecks) { }

	// RVA: 0x8A81B58 Offset: 0x8A81B58 VA: 0x8A81B58
	internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A81C24 Offset: 0x8A81C24 VA: 0x8A81C24
	internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	// RVA: 0x8A81C6C Offset: 0x8A81C6C VA: 0x8A81C6C Slot: 35
	public override AssemblyName GetName(bool copiedName) { }

	// RVA: 0x8A81C74 Offset: 0x8A81C74 VA: 0x8A81C74 Slot: 52
	public override Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8A81D3C Offset: 0x8A81D3C VA: 0x8A81D3C Slot: 53
	public override Module GetModule(string name) { }

	// RVA: 0x8A81E98 Offset: 0x8A81E98 VA: 0x8A81E98 Slot: 54
	public override AssemblyName[] GetReferencedAssemblies() { }

	// RVA: 0x8A81E9C Offset: 0x8A81E9C VA: 0x8A81E9C Slot: 55
	public override Module[] GetModules(bool getResourceModules) { }

	[MonoTODO("Always returns the same as GetModules")]
	// RVA: 0x8A82090 Offset: 0x8A82090 VA: 0x8A82090 Slot: 56
	public override Module[] GetLoadedModules(bool getResourceModules) { }

	// RVA: 0x8A820CC Offset: 0x8A820CC VA: 0x8A820CC Slot: 57
	public override Assembly GetSatelliteAssembly(CultureInfo culture) { }

	// RVA: 0x8A820FC Offset: 0x8A820FC VA: 0x8A820FC Slot: 58
	public override Assembly GetSatelliteAssembly(CultureInfo culture, Version version) { }

	// RVA: 0x8A82128 Offset: 0x8A82128 VA: 0x8A82128 Slot: 59
	public override Module get_ManifestModule() { }

	// RVA: 0x8A8215C Offset: 0x8A8215C VA: 0x8A8215C Slot: 60
	public override bool get_GlobalAssemblyCache() { }

	// RVA: 0x8A82164 Offset: 0x8A82164 VA: 0x8A82164 Slot: 32
	public override Type[] GetExportedTypes() { }

	// RVA: 0x8A8219C Offset: 0x8A8219C VA: 0x8A8219C
	internal static byte[] GetAotId() { }

	// RVA: 0x8A821FC Offset: 0x8A821FC VA: 0x8A821FC
	private static string get_code_base(Assembly a, bool escaped) { }

	// RVA: 0x8A82200 Offset: 0x8A82200 VA: 0x8A82200
	private string get_location() { }

	// RVA: 0x8A82204 Offset: 0x8A82204 VA: 0x8A82204
	internal static string get_fullname(Assembly a) { }

	// RVA: 0x8A821F8 Offset: 0x8A821F8 VA: 0x8A821F8
	internal static bool GetAotIdInternal(byte[] aotid) { }

	// RVA: 0x8A82208 Offset: 0x8A82208 VA: 0x8A82208
	internal static string InternalImageRuntimeVersion(Assembly a) { }

	// RVA: 0x8A82160 Offset: 0x8A82160 VA: 0x8A82160
	internal bool get_global_assembly_cache() { }

	// RVA: 0x8A8220C Offset: 0x8A8220C VA: 0x8A8220C Slot: 14
	public override MethodInfo get_EntryPoint() { }

	// RVA: 0x8A82210 Offset: 0x8A82210 VA: 0x8A82210 Slot: 49
	public override bool get_ReflectionOnly() { }

	// RVA: 0x8A82214 Offset: 0x8A82214 VA: 0x8A82214
	internal static string GetCodeBase(Assembly a, bool escaped) { }

	// RVA: 0x8A82218 Offset: 0x8A82218 VA: 0x8A82218 Slot: 11
	public override string get_CodeBase() { }

	// RVA: 0x8A82220 Offset: 0x8A82220 VA: 0x8A82220 Slot: 12
	public override string get_EscapedCodeBase() { }

	// RVA: 0x8A82228 Offset: 0x8A82228 VA: 0x8A82228 Slot: 13
	public override string get_FullName() { }

	// RVA: 0x8A8222C Offset: 0x8A8222C VA: 0x8A8222C Slot: 20
	public override string get_ImageRuntimeVersion() { }

	// RVA: 0x8A82230 Offset: 0x8A82230 VA: 0x8A82230 Slot: 17
	internal override IntPtr get_MonoAssembly() { }

	// RVA: 0x8A82238 Offset: 0x8A82238 VA: 0x8A82238 Slot: 18
	internal override void set_FromByteArray(bool value) { }

	// RVA: 0x8A82240 Offset: 0x8A82240 VA: 0x8A82240 Slot: 19
	public override string get_Location() { }

	// RVA: 0x8A822B0 Offset: 0x8A822B0 VA: 0x8A822B0
	private bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info) { }

	// RVA: 0x8A822B4 Offset: 0x8A822B4 VA: 0x8A822B4 Slot: 46
	public override ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	// RVA: 0x8A823F0 Offset: 0x8A823F0 VA: 0x8A823F0 Slot: 45
	public override string[] GetManifestResourceNames() { }

	// RVA: 0x8A823F4 Offset: 0x8A823F4 VA: 0x8A823F4
	internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module) { }

	// RVA: 0x8A823F8 Offset: 0x8A823F8 VA: 0x8A823F8 Slot: 28
	public override Stream GetManifestResourceStream(string name) { }

	// RVA: 0x8A82860 Offset: 0x8A82860 VA: 0x8A82860 Slot: 29
	public override Stream GetManifestResourceStream(Type type, string name) { }

	// RVA: 0x8A82868 Offset: 0x8A82868 VA: 0x8A82868 Slot: 22
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A828E4 Offset: 0x8A828E4 VA: 0x8A828E4 Slot: 23
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A82950 Offset: 0x8A82950 VA: 0x8A82950 Slot: 24
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A829CC Offset: 0x8A829CC VA: 0x8A829CC Slot: 51
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A82A34 Offset: 0x8A82A34 VA: 0x8A82A34 Slot: 9
	public override void add_ModuleResolve(ModuleResolveEventHandler value) { }

	// RVA: 0x8A82AE0 Offset: 0x8A82AE0 VA: 0x8A82AE0 Slot: 10
	public override void remove_ModuleResolve(ModuleResolveEventHandler value) { }

	// RVA: 0x8A82B8C Offset: 0x8A82B8C VA: 0x8A82B8C Slot: 48
	internal override Module GetManifestModule() { }

	// RVA: 0x8A82B90 Offset: 0x8A82B90 VA: 0x8A82B90
	internal Module GetManifestModuleInternal() { }

	// RVA: 0x8A82B94 Offset: 0x8A82B94 VA: 0x8A82B94 Slot: 44
	internal override Module[] GetModulesInternal() { }

	// RVA: 0x8A82B98 Offset: 0x8A82B98 VA: 0x8A82B98
	private object GetFilesInternal(string name, bool getResourceModules) { }

	// RVA: 0x8A82B9C Offset: 0x8A82B9C VA: 0x8A82B9C Slot: 26
	public override FileStream[] GetFiles(bool getResourceModules) { }

	// RVA: 0x8A82EB4 Offset: 0x8A82EB4 VA: 0x8A82EB4 Slot: 27
	public override FileStream GetFile(string name) { }

	// RVA: 0x8A83028 Offset: 0x8A83028 VA: 0x8A83028 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A83030 Offset: 0x8A83030 VA: 0x8A83030 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8A830EC Offset: 0x8A830EC VA: 0x8A830EC Slot: 3
	public override string ToString() { }

	// RVA: 0x8A8315C Offset: 0x8A8315C VA: 0x8A8315C Slot: 15
	public override Evidence get_Evidence() { }

	// RVA: 0x8A83190 Offset: 0x8A83190 VA: 0x8A83190 Slot: 16
	internal override Evidence UnprotectedGetEvidence() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class UnmanagedMemoryStreamForModule : UnmanagedMemoryStream // TypeDefIndex: 41079
{

	// Fields
	private Module module; // 0x68

	// Methods

	// RVA: 0x8A8282C Offset: 0x8A8282C VA: 0x8A8282C
	public void .ctor(byte* pointer, long length, Module module) { }

	// RVA: 0x8A83198 Offset: 0x8A83198 VA: 0x8A83198 Slot: 15
	protected override void Dispose(bool disposing) { }
}
