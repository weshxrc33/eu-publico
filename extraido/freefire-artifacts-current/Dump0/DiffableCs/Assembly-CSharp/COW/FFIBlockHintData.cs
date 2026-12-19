// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFIBlockHintData : CSVBaseData, IGetId // TypeDefIndex: 11460
{

	// Fields
	public string CustomerLink; // 0x10
	public string StoreLinkWeb; // 0x18
	public string StoreLink3rd; // 0x20
	public string StoreLinkAndroid; // 0x28
	public string StoreLinkIOS; // 0x30
	public uint Type; // 0x38

	// Methods

	// RVA: 0x4886148 Offset: 0x4886148 VA: 0x4886148 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x48861A4 Offset: 0x48861A4 VA: 0x48861A4 Slot: 14
	public uint GetId() { }

	// RVA: 0x48861FC Offset: 0x48861FC VA: 0x48861FC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4886254 Offset: 0x4886254 VA: 0x4886254 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x48862AC Offset: 0x48862AC VA: 0x48862AC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4886404 Offset: 0x4886404 VA: 0x4886404
	public void .ctor() { }

	// RVA: 0x488648C Offset: 0x488648C VA: 0x488648C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x48864D8 Offset: 0x48864D8 VA: 0x48864D8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x48864E0 Offset: 0x48864E0 VA: 0x48864E0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x48864E8 Offset: 0x48864E8 VA: 0x48864E8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
