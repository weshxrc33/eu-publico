// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTutorialLevelConfig : CSVBaseData, IGetId // TypeDefIndex: 11999
{

	// Fields
	public string[] LoadingDesc; // 0x10
	public string LoadingTitle; // 0x18
	public string LoadingCDN; // 0x20
	public ResourceID Template; // 0x28
	public int ID; // 0x2C
	public int LevelID; // 0x30

	// Methods

	// RVA: 0x50E1E5C Offset: 0x50E1E5C VA: 0x50E1E5C Slot: 14
	public uint GetId() { }

	// RVA: 0x50E1EB4 Offset: 0x50E1EB4 VA: 0x50E1EB4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50E1F0C Offset: 0x50E1F0C VA: 0x50E1F0C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50E1F64 Offset: 0x50E1F64 VA: 0x50E1F64 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50E20F4 Offset: 0x50E20F4 VA: 0x50E20F4
	public void .ctor() { }

	// RVA: 0x50E217C Offset: 0x50E217C VA: 0x50E217C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50E2184 Offset: 0x50E2184 VA: 0x50E2184
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50E218C Offset: 0x50E218C VA: 0x50E218C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
