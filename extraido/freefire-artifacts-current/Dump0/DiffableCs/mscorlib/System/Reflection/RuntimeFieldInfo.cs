// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
internal class RuntimeFieldInfo : RtFieldInfo, ISerializable // TypeDefIndex: 41084
{

	// Fields
	internal IntPtr klass; // 0x10
	internal RuntimeFieldHandle fhandle; // 0x18
	private string name; // 0x20
	private Type type; // 0x28
	private FieldAttributes attrs; // 0x30

	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }
	public override FieldAttributes Attributes { get; }
	public override RuntimeFieldHandle FieldHandle { get; }
	public override Type FieldType { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override int MetadataToken { get; }

	// Methods

	// RVA: 0x8A83EB8 Offset: 0x8A83EB8 VA: 0x8A83EB8
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x8A83EC0 Offset: 0x8A83EC0 VA: 0x8A83EC0 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A83F60 Offset: 0x8A83F60 VA: 0x8A83F60
	internal RuntimeType GetDeclaringTypeInternal() { }

	// RVA: 0x8A83FF4 Offset: 0x8A83FF4 VA: 0x8A83FF4
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x8A83EC4 Offset: 0x8A83EC4 VA: 0x8A83EC4
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x8A84088 Offset: 0x8A84088 VA: 0x8A84088 Slot: 60
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A841D0 Offset: 0x8A841D0 VA: 0x8A841D0 Slot: 57
	internal override object UnsafeGetValue(object obj) { }

	// RVA: 0x8A841D4 Offset: 0x8A841D4 VA: 0x8A841D4 Slot: 59
	internal override void CheckConsistency(object target) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A84384 Offset: 0x8A84384 VA: 0x8A84384 Slot: 58
	internal override void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A843FC Offset: 0x8A843FC VA: 0x8A843FC Slot: 51
	public override void SetValueDirect(TypedReference obj, object value) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A84578 Offset: 0x8A84578 VA: 0x8A84578 Slot: 52
	public override object GetValueDirect(TypedReference obj) { }

	// RVA: 0x8A846E4 Offset: 0x8A846E4 VA: 0x8A846E4 Slot: 30
	public override FieldAttributes get_Attributes() { }

	// RVA: 0x8A846EC Offset: 0x8A846EC VA: 0x8A846EC Slot: 47
	public override RuntimeFieldHandle get_FieldHandle() { }

	// RVA: 0x8A846F4 Offset: 0x8A846F4 VA: 0x8A846F4
	private Type ResolveType() { }

	// RVA: 0x8A846F8 Offset: 0x8A846F8 VA: 0x8A846F8 Slot: 31
	public override Type get_FieldType() { }

	// RVA: 0x8A847C8 Offset: 0x8A847C8 VA: 0x8A847C8
	private Type GetParentType(bool declaring) { }

	// RVA: 0x8A847CC Offset: 0x8A847CC VA: 0x8A847CC Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A847D4 Offset: 0x8A847D4 VA: 0x8A847D4 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A847DC Offset: 0x8A847DC VA: 0x8A847DC Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A847E4 Offset: 0x8A847E4 VA: 0x8A847E4 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A84860 Offset: 0x8A84860 VA: 0x8A84860 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A848CC Offset: 0x8A848CC VA: 0x8A848CC Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A84948 Offset: 0x8A84948 VA: 0x8A84948 Slot: 56
	internal override int GetFieldOffset() { }

	// RVA: 0x8A8494C Offset: 0x8A8494C VA: 0x8A8494C
	private object GetValueInternal(object obj) { }

	// RVA: 0x8A84950 Offset: 0x8A84950 VA: 0x8A84950 Slot: 48
	public override object GetValue(object obj) { }

	// RVA: 0x8A84BC4 Offset: 0x8A84BC4 VA: 0x8A84BC4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A84C3C Offset: 0x8A84C3C VA: 0x8A84C3C
	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

	// RVA: 0x8A84C40 Offset: 0x8A84C40 VA: 0x8A84C40 Slot: 50
	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	// RVA: 0x8A84F4C Offset: 0x8A84F4C VA: 0x8A84F4C
	internal RuntimeFieldInfo Clone(string newName) { }

	// RVA: 0x8A84FFC Offset: 0x8A84FFC VA: 0x8A84FFC Slot: 53
	public override object GetRawConstantValue() { }

	// RVA: 0x8A85000 Offset: 0x8A85000 VA: 0x8A85000 Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A84B14 Offset: 0x8A84B14 VA: 0x8A84B14
	private void CheckGeneric() { }

	// RVA: 0x8A85068 Offset: 0x8A85068 VA: 0x8A85068
	private static int get_core_clr_security_level() { }

	// RVA: 0x8A85070 Offset: 0x8A85070 VA: 0x8A85070 Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	// RVA: 0x8A850D0 Offset: 0x8A850D0 VA: 0x8A850D0 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A850D4 Offset: 0x8A850D4 VA: 0x8A850D4
	internal static int get_metadata_token(RuntimeFieldInfo monoField) { }

	// RVA: 0x8A850D8 Offset: 0x8A850D8 VA: 0x8A850D8
	private Type[] GetTypeModifiers(bool optional) { }

	// RVA: 0x8A850DC Offset: 0x8A850DC VA: 0x8A850DC Slot: 54
	public override Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x8A8522C Offset: 0x8A8522C VA: 0x8A8522C Slot: 55
	public override Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x8A8517C Offset: 0x8A8517C VA: 0x8A8517C
	private Type[] GetCustomModifiers(bool optional) { }

	// RVA: 0x8A84FF4 Offset: 0x8A84FF4 VA: 0x8A84FF4
	public void .ctor() { }
}
