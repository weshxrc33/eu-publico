// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarAttributesInfoData : CSVBaseData // TypeDefIndex: 11249
{

	// Fields
	public uint Id; // 0x10
	public uint AttributeId; // 0x14
	public uint difficulty; // 0x18
	public string Desc; // 0x20
	public string DescParams; // 0x28
	public string[] Params; // 0x30
	public uint level; // 0x38
	public uint maxLevel; // 0x3C
	public string name; // 0x40
	public ResourceID icon; // 0x48
	public ResourceID iconQuality; // 0x4C
	public uint attributeShowType; // 0x50
	public List<int> recommendWeaponType; // 0x58
	public uint attributeType; // 0x60
	public List<AttributeEffectInfo> EffectInfos; // 0x68

	// Methods

	// RVA: 0x43E726C Offset: 0x43E726C VA: 0x43E726C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E72C8 Offset: 0x43E72C8 VA: 0x43E72C8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E7AB4 Offset: 0x43E7AB4 VA: 0x43E7AB4
	public void .ctor() { }

	// RVA: 0x43E7BC0 Offset: 0x43E7BC0 VA: 0x43E7BC0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E7C0C Offset: 0x43E7C0C VA: 0x43E7C0C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
