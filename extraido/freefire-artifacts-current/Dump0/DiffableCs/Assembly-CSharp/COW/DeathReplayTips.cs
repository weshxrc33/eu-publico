// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DeathReplayTips : CSVBaseData, IGetId // TypeDefIndex: 11428
{

	// Fields
	public string Key; // 0x10
	public string[] Voice; // 0x18
	public uint ID; // 0x20
	public uint SkillID; // 0x24
	public uint WeaponID; // 0x28

	// Methods

	// RVA: 0x487C530 Offset: 0x487C530 VA: 0x487C530 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x487C58C Offset: 0x487C58C VA: 0x487C58C Slot: 14
	public uint GetId() { }

	// RVA: 0x487C5E4 Offset: 0x487C5E4 VA: 0x487C5E4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x487C63C Offset: 0x487C63C VA: 0x487C63C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x487C694 Offset: 0x487C694 VA: 0x487C694 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x487C79C Offset: 0x487C79C VA: 0x487C79C
	public void .ctor() { }

	// RVA: 0x487C824 Offset: 0x487C824 VA: 0x487C824
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x487C870 Offset: 0x487C870 VA: 0x487C870
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x487C878 Offset: 0x487C878 VA: 0x487C878
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x487C880 Offset: 0x487C880 VA: 0x487C880
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
