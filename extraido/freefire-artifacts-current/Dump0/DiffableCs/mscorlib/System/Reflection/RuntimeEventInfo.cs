// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
internal sealed class RuntimeEventInfo : EventInfo, ISerializable // TypeDefIndex: 41082
{

	// Fields
	private IntPtr klass; // 0x18
	private IntPtr handle; // 0x20

	// Properties
	public override Module Module { get; }
	internal BindingFlags BindingFlags { get; }
	private RuntimeType ReflectedTypeInternal { get; }
	public override EventAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override Type ReflectedType { get; }
	public override string Name { get; }
	public override int MetadataToken { get; }

	// Methods

	// RVA: 0x8A83220 Offset: 0x8A83220 VA: 0x8A83220
	private static void get_event_info(RuntimeEventInfo ev, out MonoEventInfo info) { }

	// RVA: 0x8A83224 Offset: 0x8A83224 VA: 0x8A83224
	internal static MonoEventInfo GetEventInfo(RuntimeEventInfo ev) { }

	// RVA: 0x8A8326C Offset: 0x8A8326C VA: 0x8A8326C Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A8330C Offset: 0x8A8330C VA: 0x8A8330C
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x8A8352C Offset: 0x8A8352C VA: 0x8A8352C
	internal RuntimeType GetDeclaringTypeInternal() { }

	// RVA: 0x8A835C0 Offset: 0x8A835C0 VA: 0x8A835C0
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x8A83270 Offset: 0x8A83270 VA: 0x8A83270
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x8A83654 Offset: 0x8A83654 VA: 0x8A83654 Slot: 46
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A83310 Offset: 0x8A83310 VA: 0x8A83310
	internal BindingFlags GetBindingFlags() { }

	// RVA: 0x8A83780 Offset: 0x8A83780 VA: 0x8A83780 Slot: 30
	public override EventAttributes get_Attributes() { }

	// RVA: 0x8A837B0 Offset: 0x8A837B0 VA: 0x8A837B0 Slot: 39
	public override MethodInfo GetAddMethod(bool nonPublic) { }

	// RVA: 0x8A83824 Offset: 0x8A83824 VA: 0x8A83824 Slot: 41
	public override MethodInfo GetRaiseMethod(bool nonPublic) { }

	// RVA: 0x8A83898 Offset: 0x8A83898 VA: 0x8A83898 Slot: 40
	public override MethodInfo GetRemoveMethod(bool nonPublic) { }

	// RVA: 0x8A8390C Offset: 0x8A8390C VA: 0x8A8390C Slot: 32
	public override MethodInfo[] GetOtherMethods(bool nonPublic) { }

	// RVA: 0x8A83B20 Offset: 0x8A83B20 VA: 0x8A83B20 Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A83B50 Offset: 0x8A83B50 VA: 0x8A83B50 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A83B80 Offset: 0x8A83B80 VA: 0x8A83B80 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A83BB0 Offset: 0x8A83BB0 VA: 0x8A83BB0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A83C74 Offset: 0x8A83C74 VA: 0x8A83C74 Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A83CF0 Offset: 0x8A83CF0 VA: 0x8A83CF0 Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A83D5C Offset: 0x8A83D5C VA: 0x8A83D5C Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A83DD8 Offset: 0x8A83DD8 VA: 0x8A83DD8 Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A83E40 Offset: 0x8A83E40 VA: 0x8A83E40 Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A83E48 Offset: 0x8A83E48 VA: 0x8A83E48 Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	// RVA: 0x8A83E44 Offset: 0x8A83E44 VA: 0x8A83E44
	internal static int get_metadata_token(RuntimeEventInfo monoEvent) { }

	// RVA: 0x8A83EA8 Offset: 0x8A83EA8 VA: 0x8A83EA8
	public void .ctor() { }
}
