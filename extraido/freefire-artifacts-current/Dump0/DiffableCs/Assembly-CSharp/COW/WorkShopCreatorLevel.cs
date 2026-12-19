// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopCreatorLevel : CSVBaseData, IGetId // TypeDefIndex: 12088
{

	// Fields
	public string Icon; // 0x10
	public string IconSml; // 0x18
	public int CostNum; // 0x20
	public int DraftNum; // 0x24
	public int PublishNum; // 0x28
	public int NameColor; // 0x2C
	public uint CreatorLevelID; // 0x30
	public uint CraftPointNum; // 0x34

	// Methods

	// RVA: 0x51ABA7C Offset: 0x51ABA7C VA: 0x51ABA7C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51ABAD8 Offset: 0x51ABAD8 VA: 0x51ABAD8 Slot: 14
	public uint GetId() { }

	// RVA: 0x51ABB30 Offset: 0x51ABB30 VA: 0x51ABB30 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51ABB88 Offset: 0x51ABB88 VA: 0x51ABB88 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51ABBE0 Offset: 0x51ABBE0 VA: 0x51ABBE0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51ABD58 Offset: 0x51ABD58 VA: 0x51ABD58
	public void .ctor() { }

	// RVA: 0x51ABDE0 Offset: 0x51ABDE0 VA: 0x51ABDE0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51ABE2C Offset: 0x51ABE2C VA: 0x51ABE2C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51ABE34 Offset: 0x51ABE34 VA: 0x51ABE34
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51ABE3C Offset: 0x51ABE3C VA: 0x51ABE3C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
