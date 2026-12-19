// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
internal class RuntimeMethodInfo : MethodInfo, ISerializable // TypeDefIndex: 41086
{

	// Fields
	internal IntPtr mhandle; // 0x10
	private string name; // 0x18
	private Type reftype; // 0x20

	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }
	public override ParameterInfo ReturnParameter { get; }
	public override Type ReturnType { get; }
	public override ICustomAttributeProvider ReturnTypeCustomAttributes { get; }
	public override int MetadataToken { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override MethodAttributes Attributes { get; }
	public override CallingConventions CallingConvention { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override bool IsGenericMethodDefinition { get; }
	public override bool IsGenericMethod { get; }
	public override bool ContainsGenericParameters { get; }
	public override bool IsSecurityTransparent { get; }
	public override bool IsSecurityCritical { get; }
	public override bool IsSecuritySafeCritical { get; }

	// Methods

	// RVA: 0x8A8546C Offset: 0x8A8546C VA: 0x8A8546C
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x8A85474 Offset: 0x8A85474 VA: 0x8A85474 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A85514 Offset: 0x8A85514 VA: 0x8A85514
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x8A855A8 Offset: 0x8A855A8 VA: 0x8A855A8 Slot: 64
	internal override string FormatNameAndSig(bool serialization) { }

	// RVA: 0x8A85740 Offset: 0x8A85740 VA: 0x8A85740 Slot: 78
	public override Delegate CreateDelegate(Type delegateType) { }

	// RVA: 0x8A85754 Offset: 0x8A85754 VA: 0x8A85754 Slot: 79
	public override Delegate CreateDelegate(Type delegateType, object target) { }

	// RVA: 0x8A8576C Offset: 0x8A8576C VA: 0x8A8576C Slot: 3
	public override string ToString() { }

	// RVA: 0x8A85478 Offset: 0x8A85478 VA: 0x8A85478
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x8A85818 Offset: 0x8A85818 VA: 0x8A85818 Slot: 81
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A7B030 Offset: 0x8A7B030 VA: 0x8A7B030
	internal string SerializationToString() { }

	// RVA: 0x8A859E4 Offset: 0x8A859E4 VA: 0x8A859E4
	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle) { }

	// RVA: 0x8A859F4 Offset: 0x8A859F4 VA: 0x8A859F4
	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType) { }

	// RVA: 0x8A859FC Offset: 0x8A859FC VA: 0x8A859FC
	internal static MethodBody GetMethodBodyInternal(IntPtr handle) { }

	// RVA: 0x8A85A00 Offset: 0x8A85A00 VA: 0x8A85A00
	internal static MethodBody GetMethodBody(IntPtr handle) { }

	// RVA: 0x8A6BB70 Offset: 0x8A6BB70 VA: 0x8A6BB70
	internal static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle) { }

	// RVA: 0x8A859F0 Offset: 0x8A859F0 VA: 0x8A859F0
	private static MethodBase GetMethodFromHandleInternalType_native(IntPtr method_handle, IntPtr type_handle, bool genericCheck) { }

	// RVA: 0x8A85A04 Offset: 0x8A85A04 VA: 0x8A85A04
	internal void .ctor() { }

	// RVA: 0x8A85A0C Offset: 0x8A85A0C VA: 0x8A85A0C
	internal void .ctor(RuntimeMethodHandle mhandle) { }

	// RVA: 0x8A85A38 Offset: 0x8A85A38 VA: 0x8A85A38
	internal static string get_name(MethodBase method) { }

	// RVA: 0x8A85A3C Offset: 0x8A85A3C VA: 0x8A85A3C
	internal static RuntimeMethodInfo get_base_method(RuntimeMethodInfo method, bool definition) { }

	// RVA: 0x8A85A40 Offset: 0x8A85A40 VA: 0x8A85A40
	internal static int get_metadata_token(RuntimeMethodInfo method) { }

	// RVA: 0x8A85A44 Offset: 0x8A85A44 VA: 0x8A85A44 Slot: 76
	public override MethodInfo GetBaseDefinition() { }

	// RVA: 0x8A85A4C Offset: 0x8A85A4C VA: 0x8A85A4C
	internal MethodInfo GetBaseMethod() { }

	// RVA: 0x8A85A54 Offset: 0x8A85A54 VA: 0x8A85A54 Slot: 72
	public override ParameterInfo get_ReturnParameter() { }

	// RVA: 0x8A85AB4 Offset: 0x8A85AB4 VA: 0x8A85AB4 Slot: 73
	public override Type get_ReturnType() { }

	// RVA: 0x8A85AE4 Offset: 0x8A85AE4 VA: 0x8A85AE4 Slot: 77
	public override ICustomAttributeProvider get_ReturnTypeCustomAttributes() { }

	// RVA: 0x8A85B44 Offset: 0x8A85B44 VA: 0x8A85B44 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A85B48 Offset: 0x8A85B48 VA: 0x8A85B48 Slot: 33
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x8A85B78 Offset: 0x8A85B78 VA: 0x8A85B78 Slot: 30
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x8A85C0C Offset: 0x8A85C0C VA: 0x8A85C0C Slot: 60
	internal override ParameterInfo[] GetParametersInternal() { }

	// RVA: 0x8A85C18 Offset: 0x8A85C18 VA: 0x8A85C18 Slot: 61
	internal override int GetParametersCount() { }

	// RVA: 0x8A85C40 Offset: 0x8A85C40 VA: 0x8A85C40
	internal object InternalInvoke(object obj, object[] parameters, out Exception exc) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A85C44 Offset: 0x8A85C44 VA: 0x8A85C44 Slot: 55
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A85F84 Offset: 0x8A85F84 VA: 0x8A85F84
	internal static void ConvertValues(Binder binder, object[] args, ParameterInfo[] pinfo, CultureInfo culture, BindingFlags invokeAttr) { }

	// RVA: 0x8A86288 Offset: 0x8A86288 VA: 0x8A86288 Slot: 56
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x8A86290 Offset: 0x8A86290 VA: 0x8A86290 Slot: 31
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x8A86298 Offset: 0x8A86298 VA: 0x8A86298 Slot: 35
	public override CallingConventions get_CallingConvention() { }

	// RVA: 0x8A862C8 Offset: 0x8A862C8 VA: 0x8A862C8 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A862D0 Offset: 0x8A862D0 VA: 0x8A862D0 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A86300 Offset: 0x8A86300 VA: 0x8A86300 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A86314 Offset: 0x8A86314 VA: 0x8A86314 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A86390 Offset: 0x8A86390 VA: 0x8A86390 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A863FC Offset: 0x8A863FC VA: 0x8A863FC Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A86478 Offset: 0x8A86478 VA: 0x8A86478
	internal void GetPInvoke(out PInvokeAttributes flags, out string entryPoint, out string dllName) { }

	// RVA: 0x8A8647C Offset: 0x8A8647C VA: 0x8A8647C
	internal object[] GetPseudoCustomAttributes() { }

	// RVA: 0x8A86614 Offset: 0x8A86614 VA: 0x8A86614
	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	// RVA: 0x8A867FC Offset: 0x8A867FC VA: 0x8A867FC
	private CustomAttributeData GetDllImportAttributeData() { }

	// RVA: 0x8A86F2C Offset: 0x8A86F2C VA: 0x8A86F2C Slot: 75
	public override MethodInfo MakeGenericMethod(Type[] methodInstantiation) { }

	// RVA: 0x8A872B4 Offset: 0x8A872B4 VA: 0x8A872B4
	private MethodInfo MakeGenericMethod_impl(Type[] types) { }

	// RVA: 0x8A872B8 Offset: 0x8A872B8 VA: 0x8A872B8 Slot: 52
	public override Type[] GetGenericArguments() { }

	// RVA: 0x8A872BC Offset: 0x8A872BC VA: 0x8A872BC
	private MethodInfo GetGenericMethodDefinition_impl() { }

	// RVA: 0x8A872C0 Offset: 0x8A872C0 VA: 0x8A872C0 Slot: 74
	public override MethodInfo GetGenericMethodDefinition() { }

	// RVA: 0x8A87314 Offset: 0x8A87314 VA: 0x8A87314 Slot: 51
	public override bool get_IsGenericMethodDefinition() { }

	// RVA: 0x8A87318 Offset: 0x8A87318 VA: 0x8A87318 Slot: 50
	public override bool get_IsGenericMethod() { }

	// RVA: 0x8A8731C Offset: 0x8A8731C VA: 0x8A8731C Slot: 53
	public override bool get_ContainsGenericParameters() { }

	// RVA: 0x8A87434 Offset: 0x8A87434 VA: 0x8A87434 Slot: 34
	public override MethodBody GetMethodBody() { }

	// RVA: 0x8A8743C Offset: 0x8A8743C VA: 0x8A8743C Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A874A4 Offset: 0x8A874A4 VA: 0x8A874A4
	private static int get_core_clr_security_level() { }

	// RVA: 0x8A874AC Offset: 0x8A874AC VA: 0x8A874AC Slot: 59
	public override bool get_IsSecurityTransparent() { }

	// RVA: 0x8A874B4 Offset: 0x8A874B4 VA: 0x8A874B4 Slot: 57
	public override bool get_IsSecurityCritical() { }

	// RVA: 0x8A874BC Offset: 0x8A874BC VA: 0x8A874BC Slot: 58
	public override bool get_IsSecuritySafeCritical() { }

	// RVA: 0x8A874C4 Offset: 0x8A874C4 VA: 0x8A874C4 Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }
}
