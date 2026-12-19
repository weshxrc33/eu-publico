// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSkinUpgradeInfoData : CSVBaseData, IGetId // TypeDefIndex: 12049
{

	// Fields
	public WeaponSkinFeature FeatureInThisLevel; // 0x10
	public ResourceID Icon; // 0x14
	public string TitleKey; // 0x18
	public string TitleDesc; // 0x20
	public int EvoGun1; // 0x28
	public int EvoGun2; // 0x2C
	public int EvoMelee; // 0x30
	public int EvoGun2List; // 0x34
	public WeaponSkinFeatureShowStyle Style; // 0x38
	public ResourceID PrivilegeIcon; // 0x3C
	public bool[] IsItemDescShow; // 0x40
	public int DescShowPrivilegeSortId; // 0x48
	public string TipsKey; // 0x50
	public int IsNew; // 0x58
	public bool IsEvoGunNewPrivilege; // 0x5C
	public uint featureShowType; // 0x60

	// Methods

	// RVA: 0x51A2374 Offset: 0x51A2374 VA: 0x51A2374 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A23E8 Offset: 0x51A23E8 VA: 0x51A23E8 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A2440 Offset: 0x51A2440 VA: 0x51A2440 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51A29B8 Offset: 0x51A29B8 VA: 0x51A29B8
	public void .ctor() { }

	// RVA: 0x51A2A64 Offset: 0x51A2A64 VA: 0x51A2A64
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A2AB0 Offset: 0x51A2AB0 VA: 0x51A2AB0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
