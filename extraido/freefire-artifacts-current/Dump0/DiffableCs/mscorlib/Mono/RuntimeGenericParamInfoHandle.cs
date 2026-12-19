// Dll : mscorlib.dll
// Namespace: Mono
internal struct RuntimeGenericParamInfoHandle // TypeDefIndex: 39836
{

	// Fields
	private RuntimeStructs.GenericParamInfo* value; // 0x0

	// Properties
	internal Type[] Constraints { get; }
	internal GenericParameterAttributes Attributes { get; }

	// Methods

	// RVA: 0x897C688 Offset: 0x897C688 VA: 0x897C688
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0x897C6E0 Offset: 0x897C6E0 VA: 0x897C6E0
	internal Type[] get_Constraints() { }

	// RVA: 0x897C8B0 Offset: 0x897C8B0 VA: 0x897C8B0
	internal GenericParameterAttributes get_Attributes() { }

	// RVA: 0x897C6E4 Offset: 0x897C6E4 VA: 0x897C6E4
	private Type[] GetConstraints() { }

	// RVA: 0x897C8E8 Offset: 0x897C8E8 VA: 0x897C8E8
	private int GetConstraintsCount() { }
}
