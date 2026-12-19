// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
internal class RuntimeConstructorInfo : ConstructorInfo, ISerializable // TypeDefIndex: 41087
{

	// Fields
	internal IntPtr mhandle; // 0x10
	private string name; // 0x18
	private Type reftype; // 0x20

	// Properties
	public override Module Module { get; }
	internal BindingFlags BindingFlags { get; }
	private RuntimeType ReflectedTypeInternal { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override MethodAttributes Attributes { get; }
	public override CallingConventions CallingConvention { get; }
	public override bool ContainsGenericParameters { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override bool IsSecurityTransparent { get; }
	public override bool IsSecurityCritical { get; }
	public override bool IsSecuritySafeCritical { get; }
	public override int MetadataToken { get; }

	// Methods

	// RVA: 0x8A87524 Offset: 0x8A87524 VA: 0x8A87524 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A875BC Offset: 0x8A875BC VA: 0x8A875BC
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x8A87654 Offset: 0x8A87654 VA: 0x8A87654
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x8A8765C Offset: 0x8A8765C VA: 0x8A8765C
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x8A876F0 Offset: 0x8A876F0 VA: 0x8A876F0 Slot: 77
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A87868 Offset: 0x8A87868 VA: 0x8A87868
	internal string SerializationToString() { }

	// RVA: 0x8A878A0 Offset: 0x8A878A0 VA: 0x8A878A0
	internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A879DC Offset: 0x8A879DC VA: 0x8A879DC Slot: 33
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x8A879E8 Offset: 0x8A879E8 VA: 0x8A879E8 Slot: 30
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x8A879F8 Offset: 0x8A879F8 VA: 0x8A879F8 Slot: 60
	internal override ParameterInfo[] GetParametersInternal() { }

	// RVA: 0x8A87A08 Offset: 0x8A87A08 VA: 0x8A87A08 Slot: 61
	internal override int GetParametersCount() { }

	// RVA: 0x8A87A30 Offset: 0x8A87A30 VA: 0x8A87A30
	internal object InternalInvoke(object obj, object[] parameters, out Exception exc) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A87A34 Offset: 0x8A87A34 VA: 0x8A87A34 Slot: 55
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A87B5C Offset: 0x8A87B5C VA: 0x8A87B5C
	private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A87D84 Offset: 0x8A87D84 VA: 0x8A87D84
	public object InternalInvoke(object obj, object[] parameters, bool wrapExceptions) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8A87EEC Offset: 0x8A87EEC VA: 0x8A87EEC Slot: 76
	public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A87F04 Offset: 0x8A87F04 VA: 0x8A87F04 Slot: 56
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x8A87F0C Offset: 0x8A87F0C VA: 0x8A87F0C Slot: 31
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x8A87F18 Offset: 0x8A87F18 VA: 0x8A87F18 Slot: 35
	public override CallingConventions get_CallingConvention() { }

	// RVA: 0x8A87F24 Offset: 0x8A87F24 VA: 0x8A87F24 Slot: 53
	public override bool get_ContainsGenericParameters() { }

	// RVA: 0x8A87F84 Offset: 0x8A87F84 VA: 0x8A87F84 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A87F8C Offset: 0x8A87F8C VA: 0x8A87F8C Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A87F98 Offset: 0x8A87F98 VA: 0x8A87F98 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A87FB0 Offset: 0x8A87FB0 VA: 0x8A87FB0 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8802C Offset: 0x8A8802C VA: 0x8A8802C Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A88098 Offset: 0x8A88098 VA: 0x8A88098 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A88114 Offset: 0x8A88114 VA: 0x8A88114 Slot: 34
	public override MethodBody GetMethodBody() { }

	// RVA: 0x8A88120 Offset: 0x8A88120 VA: 0x8A88120 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A88198 Offset: 0x8A88198 VA: 0x8A88198 Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A881A0 Offset: 0x8A881A0 VA: 0x8A881A0
	private static int get_core_clr_security_level() { }

	// RVA: 0x8A881A8 Offset: 0x8A881A8 VA: 0x8A881A8 Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	// RVA: 0x8A88208 Offset: 0x8A88208 VA: 0x8A88208 Slot: 59
	public override bool get_IsSecurityTransparent() { }

	// RVA: 0x8A88210 Offset: 0x8A88210 VA: 0x8A88210 Slot: 57
	public override bool get_IsSecurityCritical() { }

	// RVA: 0x8A88218 Offset: 0x8A88218 VA: 0x8A88218 Slot: 58
	public override bool get_IsSecuritySafeCritical() { }

	// RVA: 0x8A88220 Offset: 0x8A88220 VA: 0x8A88220 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A88224 Offset: 0x8A88224 VA: 0x8A88224
	internal static int get_metadata_token(RuntimeConstructorInfo method) { }

	// RVA: 0x8A88228 Offset: 0x8A88228 VA: 0x8A88228
	public void .ctor() { }
}
