// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewbieWeaponRecommendData : CSVBaseData // TypeDefIndex: 11704
{

	// Fields
	public uint ShowType; // 0x10
	public uint NewbieType; // 0x14
	public uint WeaponType; // 0x18
	public string Title; // 0x20
	public string Intro; // 0x28
	public ResourceID Icon; // 0x30
	public uint SortID; // 0x34
	public uint[] WeaponId; // 0x38

	// Methods

	// RVA: 0x4DDD8FC Offset: 0x4DDD8FC VA: 0x4DDD8FC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDD96C Offset: 0x4DDD96C VA: 0x4DDD96C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x4DDDA4C Offset: 0x4DDDA4C VA: 0x4DDDA4C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x4DDDAA8 Offset: 0x4DDDAA8 VA: 0x4DDDAA8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDDC78 Offset: 0x4DDDC78 VA: 0x4DDDC78
	public void .ctor() { }

	// RVA: 0x4DDDD00 Offset: 0x4DDDD00 VA: 0x4DDDD00
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDDD08 Offset: 0x4DDDD08 VA: 0x4DDDD08
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x4DDDD10 Offset: 0x4DDDD10 VA: 0x4DDDD10
	public int <>iFixBaseProxy_GetHashCode() { }

	// RVA: 0x4DDDD18 Offset: 0x4DDDD18 VA: 0x4DDDD18
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
