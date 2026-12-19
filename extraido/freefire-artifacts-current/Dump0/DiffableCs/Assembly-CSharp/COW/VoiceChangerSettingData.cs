// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VoiceChangerSettingData : CSVBaseData, IGetId // TypeDefIndex: 12022
{

	// Fields
	public string Name; // 0x10
	public int Sortid; // 0x18
	public int id; // 0x1C
	public bool IsShow; // 0x20

	// Methods

	// RVA: 0x5199C70 Offset: 0x5199C70 VA: 0x5199C70 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5199CCC Offset: 0x5199CCC VA: 0x5199CCC Slot: 14
	public uint GetId() { }

	// RVA: 0x5199D24 Offset: 0x5199D24 VA: 0x5199D24 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5199D7C Offset: 0x5199D7C VA: 0x5199D7C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5199DD4 Offset: 0x5199DD4 VA: 0x5199DD4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5199EBC Offset: 0x5199EBC VA: 0x5199EBC
	public void .ctor() { }

	// RVA: 0x5199F44 Offset: 0x5199F44 VA: 0x5199F44
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5199F90 Offset: 0x5199F90 VA: 0x5199F90
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5199F98 Offset: 0x5199F98 VA: 0x5199F98
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5199FA0 Offset: 0x5199FA0 VA: 0x5199FA0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
