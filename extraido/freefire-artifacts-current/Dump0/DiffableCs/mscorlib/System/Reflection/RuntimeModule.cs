// Dll : mscorlib.dll
// Namespace: System.Reflection
[ClassInterface]
[ComDefaultInterface()]
[ComVisible(true)]
[Serializable]
internal class RuntimeModule : Module // TypeDefIndex: 41088
{

	// Fields
	internal IntPtr _impl; // 0x10
	internal Assembly assembly; // 0x18
	internal string fqname; // 0x20
	internal string name; // 0x28
	internal string scopename; // 0x30
	internal bool is_resource; // 0x38
	internal int token; // 0x3C

	// Properties
	public override Assembly Assembly { get; }
	public override string Name { get; }
	public override string ScopeName { get; }
	public override int MDStreamVersion { get; }
	public override Guid ModuleVersionId { get; }
	public override string FullyQualifiedName { get; }
	public override int MetadataToken { get; }
	internal IntPtr MonoModule { get; }

	// Methods

	// RVA: 0x8A88460 Offset: 0x8A88460 VA: 0x8A88460 Slot: 12
	public override Assembly get_Assembly() { }

	// RVA: 0x8A88468 Offset: 0x8A88468 VA: 0x8A88468 Slot: 14
	public override string get_Name() { }

	// RVA: 0x8A88470 Offset: 0x8A88470 VA: 0x8A88470 Slot: 17
	public override string get_ScopeName() { }

	// RVA: 0x8A88478 Offset: 0x8A88478 VA: 0x8A88478 Slot: 15
	public override int get_MDStreamVersion() { }

	// RVA: 0x8A884E4 Offset: 0x8A884E4 VA: 0x8A884E4 Slot: 16
	public override Guid get_ModuleVersionId() { }

	// RVA: 0x8A88518 Offset: 0x8A88518 VA: 0x8A88518 Slot: 13
	public override string get_FullyQualifiedName() { }

	// RVA: 0x8A88520 Offset: 0x8A88520 VA: 0x8A88520 Slot: 20
	public override bool IsResource() { }

	// RVA: 0x8A88528 Offset: 0x8A88528 VA: 0x8A88528 Slot: 34
	public override Type[] FindTypes(TypeFilter filter, object filterCriteria) { }

	// RVA: 0x8A88710 Offset: 0x8A88710 VA: 0x8A88710 Slot: 24
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8877C Offset: 0x8A8877C VA: 0x8A8877C Slot: 25
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A887F8 Offset: 0x8A887F8 VA: 0x8A887F8 Slot: 28
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x8A8893C Offset: 0x8A8893C VA: 0x8A8893C Slot: 29
	public override FieldInfo[] GetFields(BindingFlags bindingFlags) { }

	// RVA: 0x8A88A40 Offset: 0x8A88A40 VA: 0x8A88A40 Slot: 35
	public override int get_MetadataToken() { }

	// RVA: 0x8A88A48 Offset: 0x8A88A48 VA: 0x8A88A48 Slot: 26
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8A88B90 Offset: 0x8A88B90 VA: 0x8A88B90 Slot: 27
	public override MethodInfo[] GetMethods(BindingFlags bindingFlags) { }

	// RVA: 0x8A88C94 Offset: 0x8A88C94 VA: 0x8A88C94 Slot: 18
	internal override ModuleHandle GetModuleHandleImpl() { }

	// RVA: 0x8A88C9C Offset: 0x8A88C9C VA: 0x8A88C9C Slot: 19
	public override void GetPEKind(out PortableExecutableKinds peKind, out ImageFileMachine machine) { }

	// RVA: 0x8A88CA8 Offset: 0x8A88CA8 VA: 0x8A88CA8 Slot: 33
	public override Type GetType(string className, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x8A88DD8 Offset: 0x8A88DD8 VA: 0x8A88DD8 Slot: 21
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A88E54 Offset: 0x8A88E54 VA: 0x8A88E54 Slot: 36
	public override FieldInfo ResolveField(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A88E68 Offset: 0x8A88E68 VA: 0x8A88E68
	internal static FieldInfo ResolveField(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A8928C Offset: 0x8A8928C VA: 0x8A8928C Slot: 37
	public override MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A892A0 Offset: 0x8A892A0 VA: 0x8A892A0
	internal static MemberInfo ResolveMember(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A89384 Offset: 0x8A89384 VA: 0x8A89384 Slot: 38
	public override MethodBase ResolveMethod(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A89398 Offset: 0x8A89398 VA: 0x8A89398
	internal static MethodBase ResolveMethod(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A89484 Offset: 0x8A89484 VA: 0x8A89484 Slot: 40
	public override string ResolveString(int metadataToken) { }

	// RVA: 0x8A89490 Offset: 0x8A89490 VA: 0x8A89490
	internal static string ResolveString(Module module, IntPtr monoModule, int metadataToken) { }

	// RVA: 0x8A89534 Offset: 0x8A89534 VA: 0x8A89534 Slot: 41
	public override Type ResolveType(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A89548 Offset: 0x8A89548 VA: 0x8A89548
	internal static Type ResolveType(Module module, IntPtr monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	// RVA: 0x8A89670 Offset: 0x8A89670 VA: 0x8A89670 Slot: 39
	public override byte[] ResolveSignature(int metadataToken) { }

	// RVA: 0x8A8967C Offset: 0x8A8967C VA: 0x8A8967C
	internal static byte[] ResolveSignature(Module module, IntPtr monoModule, int metadataToken) { }

	// RVA: 0x8A89720 Offset: 0x8A89720 VA: 0x8A89720 Slot: 42
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A898A4 Offset: 0x8A898A4 VA: 0x8A898A4 Slot: 30
	public override Type[] GetTypes() { }

	// RVA: 0x8A898B0 Offset: 0x8A898B0 VA: 0x8A898B0 Slot: 23
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A89828 Offset: 0x8A89828 VA: 0x8A89828
	internal RuntimeAssembly GetRuntimeAssembly() { }

	// RVA: 0x8A898B8 Offset: 0x8A898B8 VA: 0x8A898B8
	internal IntPtr get_MonoModule() { }

	// RVA: 0x8A898C0 Offset: 0x8A898C0 VA: 0x8A898C0 Slot: 43
	internal override Guid GetModuleVersionId() { }

	// RVA: 0x8A89128 Offset: 0x8A89128 VA: 0x8A89128
	internal static Exception resolve_token_exception(string name, int metadataToken, ResolveTokenError error, string tokenType) { }

	// RVA: 0x8A88F50 Offset: 0x8A88F50 VA: 0x8A88F50
	internal static IntPtr[] ptrs_from_types(Type[] types) { }

	// RVA: 0x8A88A44 Offset: 0x8A88A44 VA: 0x8A88A44
	internal static int get_MetadataToken(Module module) { }

	// RVA: 0x8A884E0 Offset: 0x8A884E0 VA: 0x8A884E0
	internal static int GetMDStreamVersion(IntPtr module) { }

	// RVA: 0x8A898AC Offset: 0x8A898AC VA: 0x8A898AC
	internal static Type[] InternalGetTypes(IntPtr module) { }

	// RVA: 0x8A8994C Offset: 0x8A8994C VA: 0x8A8994C
	internal static IntPtr GetHINSTANCE(IntPtr module) { }

	// RVA: 0x8A89948 Offset: 0x8A89948 VA: 0x8A89948
	private static void GetGuidInternal(IntPtr module, byte[] guid) { }

	// RVA: 0x8A88938 Offset: 0x8A88938 VA: 0x8A88938
	internal static Type GetGlobalType(IntPtr module) { }

	// RVA: 0x8A8966C Offset: 0x8A8966C VA: 0x8A8966C
	internal static IntPtr ResolveTypeToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error) { }

	// RVA: 0x8A89480 Offset: 0x8A89480 VA: 0x8A89480
	internal static IntPtr ResolveMethodToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error) { }

	// RVA: 0x8A89124 Offset: 0x8A89124 VA: 0x8A89124
	internal static IntPtr ResolveFieldToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error) { }

	// RVA: 0x8A89530 Offset: 0x8A89530 VA: 0x8A89530
	internal static string ResolveStringToken(IntPtr module, int token, out ResolveTokenError error) { }

	// RVA: 0x8A89380 Offset: 0x8A89380 VA: 0x8A89380
	internal static MemberInfo ResolveMemberToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error) { }

	// RVA: 0x8A8971C Offset: 0x8A8971C VA: 0x8A8971C
	internal static byte[] ResolveSignature(IntPtr module, int metadataToken, out ResolveTokenError error) { }

	// RVA: 0x8A88CA4 Offset: 0x8A88CA4 VA: 0x8A88CA4
	internal static void GetPEKind(IntPtr module, out PortableExecutableKinds peKind, out ImageFileMachine machine) { }

	// RVA: 0x8A89950 Offset: 0x8A89950 VA: 0x8A89950
	public void .ctor() { }
}
