// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BomberMakerData : CSVBaseData, IGetId // TypeDefIndex: 11295
{

	// Fields
	public float DangerRadius; // 0x10
	public uint Id; // 0x14
	public bool IngoreBombEventNumLimit; // 0x18

	// Methods

	// RVA: 0x451373C Offset: 0x451373C VA: 0x451373C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4513798 Offset: 0x4513798 VA: 0x4513798 Slot: 14
	public uint GetId() { }

	// RVA: 0x45137F0 Offset: 0x45137F0 VA: 0x45137F0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4513848 Offset: 0x4513848 VA: 0x4513848 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x45138A0 Offset: 0x45138A0 VA: 0x45138A0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451395C Offset: 0x451395C VA: 0x451395C
	public void .ctor() { }

	// RVA: 0x45139E4 Offset: 0x45139E4 VA: 0x45139E4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4513A30 Offset: 0x4513A30 VA: 0x4513A30
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4513A38 Offset: 0x4513A38 VA: 0x4513A38
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4513A40 Offset: 0x4513A40 VA: 0x4513A40
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
