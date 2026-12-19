// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameVerticleViewRoleData : CSVBaseData // TypeDefIndex: 11588
{

	// Fields
	public int RoleId; // 0x10
	public string RoleName; // 0x18
	public ResourceID ResId; // 0x20
	public string[] Desc; // 0x28
	public uint[] GunIdArray; // 0x30
	public float MagFillTime; // 0x38
	public int SkillThreshold; // 0x3C
	public string Icon; // 0x40
	public ResourceID Sound; // 0x48
	public string MiniIcon; // 0x50

	// Methods

	// RVA: 0x4B42224 Offset: 0x4B42224 VA: 0x4B42224 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B42280 Offset: 0x4B42280 VA: 0x4B42280 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4B426BC Offset: 0x4B426BC VA: 0x4B426BC
	public void .ctor() { }

	// RVA: 0x4B42744 Offset: 0x4B42744 VA: 0x4B42744
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B42790 Offset: 0x4B42790 VA: 0x4B42790
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
