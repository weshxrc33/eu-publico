// Dll : mscorlib.dll
// Namespace: System
internal class TypeIdentifiers // TypeDefIndex: 40219
{

	// Methods

	// RVA: 0x8BD80E4 Offset: 0x8BD80E4 VA: 0x8BD80E4
	internal static TypeIdentifier FromDisplay(string displayName) { }
}

// Dll : mscorlib.dll
// Namespace: 
private class Display : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName> // TypeDefIndex: 40218
{

	// Fields
	private string displayName; // 0x10
	private string internal_name; // 0x18

	// Properties
	public override string DisplayName { get; }
	public string InternalName { get; }

	// Methods

	// RVA: 0x8BD8168 Offset: 0x8BD8168 VA: 0x8BD8168
	internal void .ctor(string displayName) { }

	// RVA: 0x8BD81AC Offset: 0x8BD81AC VA: 0x8BD81AC Slot: 6
	public override string get_DisplayName() { }

	// RVA: 0x8BD81B4 Offset: 0x8BD81B4 VA: 0x8BD81B4 Slot: 7
	public string get_InternalName() { }

	// RVA: 0x8BD8210 Offset: 0x8BD8210 VA: 0x8BD8210
	private string GetInternalName() { }
}
