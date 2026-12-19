// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisPreStartConditionData : CSVBaseData, IGetId // TypeDefIndex: 11528
{

	// Fields
	public string Desc; // 0x10
	public string[] Condition; // 0x18
	public string Key; // 0x20
	public ResourceID IconRes; // 0x28
	public uint ID; // 0x2C
	public bool IsBlock; // 0x30

	// Methods

	// RVA: 0x49BF5F8 Offset: 0x49BF5F8 VA: 0x49BF5F8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BF654 Offset: 0x49BF654 VA: 0x49BF654 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BF6AC Offset: 0x49BF6AC VA: 0x49BF6AC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BF704 Offset: 0x49BF704 VA: 0x49BF704 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BF75C Offset: 0x49BF75C VA: 0x49BF75C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BF8EC Offset: 0x49BF8EC VA: 0x49BF8EC
	public void .ctor() { }

	// RVA: 0x49BF974 Offset: 0x49BF974 VA: 0x49BF974
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BF9C0 Offset: 0x49BF9C0 VA: 0x49BF9C0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BF9C8 Offset: 0x49BF9C8 VA: 0x49BF9C8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BF9D0 Offset: 0x49BF9D0 VA: 0x49BF9D0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
