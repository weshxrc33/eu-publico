// Dll : mscorlib.dll
// Namespace: System.Reflection
[ClassInterface]
[ComVisible()]
[ComDefaultInterface(value__ = )]
[Serializable]
internal class RuntimeParameterInfo : ParameterInfo // TypeDefIndex: 41090
{

	// Fields
	internal MarshalAsAttribute marshalAs; // 0x40

	// Properties
	public override object DefaultValue { get; }
	public override object RawDefaultValue { get; }
	public override int MetadataToken { get; }
	public override bool HasDefaultValue { get; }

	// Methods

	// RVA: 0x8A899D8 Offset: 0x8A899D8 VA: 0x8A899D8
	internal void .ctor(string name, Type type, int position, int attrs, object defaultValue, MemberInfo member, MarshalAsAttribute marshalAs) { }

	// RVA: 0x8A89A84 Offset: 0x8A89A84 VA: 0x8A89A84
	internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization) { }

	// RVA: 0x8A89D94 Offset: 0x8A89D94 VA: 0x8A89D94
	internal void .ctor(ParameterInfo pinfo, Type type, MemberInfo member, int position) { }

	// RVA: 0x8A89EA4 Offset: 0x8A89EA4 VA: 0x8A89EA4
	internal void .ctor(ParameterInfo pinfo, MemberInfo member) { }

	// RVA: 0x8A8A0B0 Offset: 0x8A8A0B0 VA: 0x8A8A0B0
	internal void .ctor(Type type, MemberInfo member, MarshalAsAttribute marshalAs) { }

	// RVA: 0x8A8A134 Offset: 0x8A8A134 VA: 0x8A8A134 Slot: 17
	public override object get_DefaultValue() { }

	// RVA: 0x8A8A4B8 Offset: 0x8A8A4B8 VA: 0x8A8A4B8 Slot: 18
	public override object get_RawDefaultValue() { }

	// RVA: 0x8A8A5EC Offset: 0x8A8A5EC VA: 0x8A8A5EC Slot: 27
	public override int get_MetadataToken() { }

	// RVA: 0x8A8A7FC Offset: 0x8A8A7FC VA: 0x8A8A7FC Slot: 23
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8A864 Offset: 0x8A8A864 VA: 0x8A8A864 Slot: 24
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A89F98 Offset: 0x8A89F98 VA: 0x8A89F98
	internal object GetDefaultValueImpl(ParameterInfo pinfo) { }

	// RVA: 0x8A8A8D4 Offset: 0x8A8A8D4 VA: 0x8A8A8D4 Slot: 20
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8A950 Offset: 0x8A8A950 VA: 0x8A8A950 Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A8A7F8 Offset: 0x8A8A7F8 VA: 0x8A8A7F8
	internal int GetMetadataToken() { }

	// RVA: 0x8A8A958 Offset: 0x8A8A958 VA: 0x8A8A958 Slot: 25
	public override Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x8A8AA68 Offset: 0x8A8AA68 VA: 0x8A8AA68
	internal object[] GetPseudoCustomAttributes() { }

	// RVA: 0x8A8AD40 Offset: 0x8A8AD40 VA: 0x8A8AD40
	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	// RVA: 0x8A8B2A4 Offset: 0x8A8B2A4 VA: 0x8A8B2A4 Slot: 26
	public override Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x8A8B2AC Offset: 0x8A8B2AC VA: 0x8A8B2AC Slot: 19
	public override bool get_HasDefaultValue() { }

	// RVA: 0x8A8B3F0 Offset: 0x8A8B3F0 VA: 0x8A8B3F0
	internal static Type[] GetTypeModifiers(Type type, MemberInfo member, int position, bool optional) { }

	// RVA: 0x8A8B3F4 Offset: 0x8A8B3F4 VA: 0x8A8B3F4
	internal static ParameterInfo New(ParameterInfo pinfo, Type type, MemberInfo member, int position) { }

	// RVA: 0x8A8B478 Offset: 0x8A8B478 VA: 0x8A8B478
	internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member) { }

	// RVA: 0x8A8B4E4 Offset: 0x8A8B4E4 VA: 0x8A8B4E4
	internal static ParameterInfo New(Type type, MemberInfo member, MarshalAsAttribute marshalAs) { }

	// RVA: 0x8A8A960 Offset: 0x8A8A960 VA: 0x8A8A960
	private Type[] GetCustomModifiers(bool optional) { }
}
