// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class Module : ICustomAttributeProvider, ISerializable, _Module // TypeDefIndex: 41016
{

	// Fields
	public static readonly TypeFilter FilterTypeName; // 0x0
	public static readonly TypeFilter FilterTypeNameIgnoreCase; // 0x8
	private const BindingFlags DefaultLookup = 28;

	// Properties
	public virtual Assembly Assembly { get; }
	public virtual string FullyQualifiedName { get; }
	public virtual string Name { get; }
	public virtual int MDStreamVersion { get; }
	public virtual Guid ModuleVersionId { get; }
	public virtual string ScopeName { get; }
	public ModuleHandle ModuleHandle { get; }
	public virtual IEnumerable<CustomAttributeData> CustomAttributes { get; }
	public virtual int MetadataToken { get; }
	internal Guid MvId { get; }

	// Methods

	// RVA: 0x8A6C284 Offset: 0x8A6C284 VA: 0x8A6C284
	protected void .ctor() { }

	// RVA: 0x8A6C28C Offset: 0x8A6C28C VA: 0x8A6C28C Slot: 12
	public virtual Assembly get_Assembly() { }

	// RVA: 0x8A6C2BC Offset: 0x8A6C2BC VA: 0x8A6C2BC Slot: 13
	public virtual string get_FullyQualifiedName() { }

	// RVA: 0x8A6C2EC Offset: 0x8A6C2EC VA: 0x8A6C2EC Slot: 14
	public virtual string get_Name() { }

	// RVA: 0x8A6C31C Offset: 0x8A6C31C VA: 0x8A6C31C Slot: 15
	public virtual int get_MDStreamVersion() { }

	// RVA: 0x8A6C34C Offset: 0x8A6C34C VA: 0x8A6C34C Slot: 16
	public virtual Guid get_ModuleVersionId() { }

	// RVA: 0x8A6C37C Offset: 0x8A6C37C VA: 0x8A6C37C Slot: 17
	public virtual string get_ScopeName() { }

	// RVA: 0x8A6C3AC Offset: 0x8A6C3AC VA: 0x8A6C3AC
	public ModuleHandle get_ModuleHandle() { }

	// RVA: 0x8A6C3E0 Offset: 0x8A6C3E0 VA: 0x8A6C3E0 Slot: 18
	internal virtual ModuleHandle GetModuleHandleImpl() { }

	// RVA: 0x8A6C45C Offset: 0x8A6C45C VA: 0x8A6C45C Slot: 19
	public virtual void GetPEKind(out PortableExecutableKinds peKind, out ImageFileMachine machine) { }

	// RVA: 0x8A6C48C Offset: 0x8A6C48C VA: 0x8A6C48C Slot: 20
	public virtual bool IsResource() { }

	// RVA: 0x8A6C4BC Offset: 0x8A6C4BC VA: 0x8A6C4BC Slot: 21
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A6C4EC Offset: 0x8A6C4EC VA: 0x8A6C4EC Slot: 22
	public virtual IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	// RVA: 0x8A6C520 Offset: 0x8A6C520 VA: 0x8A6C520 Slot: 23
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A6C550 Offset: 0x8A6C550 VA: 0x8A6C550 Slot: 24
	public virtual object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A6C580 Offset: 0x8A6C580 VA: 0x8A6C580 Slot: 25
	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A6C5B0 Offset: 0x8A6C5B0 VA: 0x8A6C5B0
	public MethodInfo GetMethod(string name) { }

	// RVA: 0x8A6C650 Offset: 0x8A6C650 VA: 0x8A6C650
	public MethodInfo GetMethod(string name, Type[] types) { }

	// RVA: 0x8A6C668 Offset: 0x8A6C668 VA: 0x8A6C668
	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A6C7DC Offset: 0x8A6C7DC VA: 0x8A6C7DC Slot: 26
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A6C80C Offset: 0x8A6C80C VA: 0x8A6C80C
	public MethodInfo[] GetMethods() { }

	// RVA: 0x8A6C844 Offset: 0x8A6C844 VA: 0x8A6C844 Slot: 27
	public virtual MethodInfo[] GetMethods(BindingFlags bindingFlags) { }

	// RVA: 0x8A6C874 Offset: 0x8A6C874 VA: 0x8A6C874
	public FieldInfo GetField(string name) { }

	// RVA: 0x8A6C8B4 Offset: 0x8A6C8B4 VA: 0x8A6C8B4 Slot: 28
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A6C8E4 Offset: 0x8A6C8E4 VA: 0x8A6C8E4
	public FieldInfo[] GetFields() { }

	// RVA: 0x8A6C91C Offset: 0x8A6C91C VA: 0x8A6C91C Slot: 29
	public virtual FieldInfo[] GetFields(BindingFlags bindingFlags) { }

	// RVA: 0x8A6C94C Offset: 0x8A6C94C VA: 0x8A6C94C Slot: 30
	public virtual Type[] GetTypes() { }

	// RVA: 0x8A6C97C Offset: 0x8A6C97C VA: 0x8A6C97C Slot: 31
	public virtual Type GetType(string className) { }

	// RVA: 0x8A6C9C0 Offset: 0x8A6C9C0 VA: 0x8A6C9C0 Slot: 32
	public virtual Type GetType(string className, bool ignoreCase) { }

	// RVA: 0x8A6CA10 Offset: 0x8A6CA10 VA: 0x8A6CA10 Slot: 33
	public virtual Type GetType(string className, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8A6CA40 Offset: 0x8A6CA40 VA: 0x8A6CA40 Slot: 34
	public virtual Type[] FindTypes(TypeFilter filter, object filterCriteria) { }

	// RVA: 0x8A6CCD8 Offset: 0x8A6CCD8 VA: 0x8A6CCD8 Slot: 35
	public virtual int get_MetadataToken() { }

	// RVA: 0x8A6CD08 Offset: 0x8A6CD08 VA: 0x8A6CD08
	public FieldInfo ResolveField(int metadataToken) { }

	// RVA: 0x8A6CD4C Offset: 0x8A6CD4C VA: 0x8A6CD4C Slot: 36
	public virtual FieldInfo ResolveField(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A6CD7C Offset: 0x8A6CD7C VA: 0x8A6CD7C
	public MemberInfo ResolveMember(int metadataToken) { }

	// RVA: 0x8A6CDC0 Offset: 0x8A6CDC0 VA: 0x8A6CDC0 Slot: 37
	public virtual MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A6CDF0 Offset: 0x8A6CDF0 VA: 0x8A6CDF0
	public MethodBase ResolveMethod(int metadataToken) { }

	// RVA: 0x8A6CE34 Offset: 0x8A6CE34 VA: 0x8A6CE34 Slot: 38
	public virtual MethodBase ResolveMethod(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A6CE64 Offset: 0x8A6CE64 VA: 0x8A6CE64 Slot: 39
	public virtual byte[] ResolveSignature(int metadataToken) { }

	// RVA: 0x8A6CE94 Offset: 0x8A6CE94 VA: 0x8A6CE94 Slot: 40
	public virtual string ResolveString(int metadataToken) { }

	// RVA: 0x8A6CEC4 Offset: 0x8A6CEC4 VA: 0x8A6CEC4
	public Type ResolveType(int metadataToken) { }

	// RVA: 0x8A6CF08 Offset: 0x8A6CF08 VA: 0x8A6CF08 Slot: 41
	public virtual Type ResolveType(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A6CF38 Offset: 0x8A6CF38 VA: 0x8A6CF38 Slot: 42
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A6CF68 Offset: 0x8A6CF68 VA: 0x8A6CF68 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8A6CF70 Offset: 0x8A6CF70 VA: 0x8A6CF70 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A6CF78 Offset: 0x8A6CF78 VA: 0x8A6CF78
	public static bool op_Equality(Module left, Module right) { }

	// RVA: 0x8A6CFD4 Offset: 0x8A6CFD4 VA: 0x8A6CFD4
	public static bool op_Inequality(Module left, Module right) { }

	// RVA: 0x8A6D090 Offset: 0x8A6D090 VA: 0x8A6D090 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A6D0C4 Offset: 0x8A6D0C4 VA: 0x8A6D0C4
	private static bool FilterTypeNameImpl(Type cls, object filterCriteria) { }

	// RVA: 0x8A6D218 Offset: 0x8A6D218 VA: 0x8A6D218
	private static bool FilterTypeNameIgnoreCaseImpl(Type cls, object filterCriteria) { }

	// RVA: 0x8A6D3B8 Offset: 0x8A6D3B8 VA: 0x8A6D3B8
	internal Guid get_MvId() { }

	// RVA: 0x8A6D3EC Offset: 0x8A6D3EC VA: 0x8A6D3EC
	internal static Guid Mono_GetGuid(Module module) { }

	// RVA: 0x8A6D42C Offset: 0x8A6D42C VA: 0x8A6D42C Slot: 43
	internal virtual Guid GetModuleVersionId() { }

	// RVA: 0x8A6D46C Offset: 0x8A6D46C VA: 0x8A6D46C Slot: 44
	public virtual X509Certificate GetSignerCertificate() { }

	// RVA: 0x8A6D49C Offset: 0x8A6D49C VA: 0x8A6D49C
	private static void .cctor() { }

	// RVA: 0x8A6D690 Offset: 0x8A6D690 VA: 0x8A6D690 Slot: 8
	private void System.Runtime.InteropServices._Module.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A6D6CC Offset: 0x8A6D6CC VA: 0x8A6D6CC Slot: 9
	private void System.Runtime.InteropServices._Module.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6D708 Offset: 0x8A6D708 VA: 0x8A6D708 Slot: 10
	private void System.Runtime.InteropServices._Module.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6D744 Offset: 0x8A6D744 VA: 0x8A6D744 Slot: 11
	private void System.Runtime.InteropServices._Module.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
