// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewbieWeaponRecommendDetailData : CSVBaseData, IGetId // TypeDefIndex: 11705
{

	// Fields
	public uint WeaponId; // 0x10
	public string WeaponIntro; // 0x18
	public uint SortId; // 0x20
	public string CdnUrl; // 0x28
	public string CdnUrlBig; // 0x30

	// Methods

	// RVA: 0x4DDDD20 Offset: 0x4DDDD20 VA: 0x4DDDD20 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x4DDDE00 Offset: 0x4DDDE00 VA: 0x4DDDE00 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x4DDDE5C Offset: 0x4DDDE5C VA: 0x4DDDE5C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDDEB8 Offset: 0x4DDDEB8 VA: 0x4DDDEB8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDDF10 Offset: 0x4DDDF10 VA: 0x4DDDF10 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDDF68 Offset: 0x4DDDF68 VA: 0x4DDDF68 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDDFC0 Offset: 0x4DDDFC0 VA: 0x4DDDFC0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDE0E0 Offset: 0x4DDE0E0 VA: 0x4DDE0E0
	public void .ctor() { }

	// RVA: 0x4DDE168 Offset: 0x4DDE168 VA: 0x4DDE168
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x4DDE170 Offset: 0x4DDE170 VA: 0x4DDE170
	public int <>iFixBaseProxy_GetHashCode() { }

	// RVA: 0x4DDE178 Offset: 0x4DDE178 VA: 0x4DDE178
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDE1C4 Offset: 0x4DDE1C4 VA: 0x4DDE1C4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDE1CC Offset: 0x4DDE1CC VA: 0x4DDE1CC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDE1D4 Offset: 0x4DDE1D4 VA: 0x4DDE1D4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
