// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SocialLobbyDancingTemplate : CSVBaseData, IGetId // TypeDefIndex: 11896
{

	// Fields
	public string DanceIconCDNUrl; // 0x10
	public int DancePoolSortIndex; // 0x18
	public uint ItemID; // 0x1C

	// Methods

	// RVA: 0x50186E4 Offset: 0x50186E4 VA: 0x50186E4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5018740 Offset: 0x5018740 VA: 0x5018740 Slot: 14
	public uint GetId() { }

	// RVA: 0x5018798 Offset: 0x5018798 VA: 0x5018798 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50187F0 Offset: 0x50187F0 VA: 0x50187F0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5018848 Offset: 0x5018848 VA: 0x5018848 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5018914 Offset: 0x5018914 VA: 0x5018914
	public void .ctor() { }

	// RVA: 0x501899C Offset: 0x501899C VA: 0x501899C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50189E8 Offset: 0x50189E8 VA: 0x50189E8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50189F0 Offset: 0x50189F0 VA: 0x50189F0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50189F8 Offset: 0x50189F8 VA: 0x50189F8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
