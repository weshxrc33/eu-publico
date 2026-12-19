// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BooyahBountyInfo : CSVBaseData, IGetId // TypeDefIndex: 11297
{

	// Fields
	public uint BountyType; // 0x10
	public string DescKey; // 0x18

	// Methods

	// RVA: 0x4513DD4 Offset: 0x4513DD4 VA: 0x4513DD4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4513E30 Offset: 0x4513E30 VA: 0x4513E30 Slot: 14
	public uint GetId() { }

	// RVA: 0x4513E88 Offset: 0x4513E88 VA: 0x4513E88 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4513EE0 Offset: 0x4513EE0 VA: 0x4513EE0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4513F38 Offset: 0x4513F38 VA: 0x4513F38 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4513FE0 Offset: 0x4513FE0 VA: 0x4513FE0
	public void .ctor() { }

	// RVA: 0x4514068 Offset: 0x4514068 VA: 0x4514068
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45140B4 Offset: 0x45140B4 VA: 0x45140B4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x45140BC Offset: 0x45140BC VA: 0x45140BC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x45140C4 Offset: 0x45140C4 VA: 0x45140C4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
