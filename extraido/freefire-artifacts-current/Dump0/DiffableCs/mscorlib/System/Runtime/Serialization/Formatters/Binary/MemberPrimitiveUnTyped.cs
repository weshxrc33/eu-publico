// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class MemberPrimitiveUnTyped // TypeDefIndex: 40797
{

	// Fields
	internal InternalPrimitiveTypeE typeInformation; // 0x10
	internal object value; // 0x18

	// Methods

	// RVA: 0x8A3FA68 Offset: 0x8A3FA68 VA: 0x8A3FA68
	internal void .ctor() { }

	// RVA: 0x8A3FA70 Offset: 0x8A3FA70 VA: 0x8A3FA70
	internal void Set(InternalPrimitiveTypeE typeInformation, object value) { }

	// RVA: 0x8A3FA80 Offset: 0x8A3FA80 VA: 0x8A3FA80
	internal void Set(InternalPrimitiveTypeE typeInformation) { }

	// RVA: 0x8A3FA88 Offset: 0x8A3FA88 VA: 0x8A3FA88 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x8A3FAAC Offset: 0x8A3FAAC VA: 0x8A3FAAC Slot: 5
	public void Read(__BinaryParser input) { }

	// RVA: 0x8A3FAF0 Offset: 0x8A3FAF0 VA: 0x8A3FAF0
	public void Dump() { }
}
