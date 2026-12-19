// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public struct EntityInfo // TypeDefIndex: 38786
{

	// Fields
	public uint MainType; // 0x0
	public uint SubType; // 0x4
	public uint SubSubType; // 0x8
	public uint UniqueID; // 0xC
	private string formatStr; // 0x10

	// Methods

	// RVA: 0x714DA14 Offset: 0x714DA14 VA: 0x714DA14
	public static bool op_Equality(EntityInfo a, EntityInfo b) { }

	// RVA: 0x714DA60 Offset: 0x714DA60 VA: 0x714DA60
	public static bool op_Inequality(EntityInfo a, EntityInfo b) { }

	// RVA: 0x714DAAC Offset: 0x714DAAC VA: 0x714DAAC Slot: 3
	public override string ToString() { }

	// RVA: 0x714DBA8 Offset: 0x714DBA8 VA: 0x714DBA8
	public void ClearInfo() { }

	// RVA: 0x714DBB8 Offset: 0x714DBB8 VA: 0x714DBB8
	public bool IsNone() { }

	// RVA: 0x714DBF8 Offset: 0x714DBF8 VA: 0x714DBF8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x714DD90 Offset: 0x714DD90 VA: 0x714DD90 Slot: 2
	public override int GetHashCode() { }
}
