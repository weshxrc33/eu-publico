// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFISettingPicCDNExchange : CSVBaseData, IGetId // TypeDefIndex: 11461
{

	// Fields
	public string OldCDN; // 0x10
	public string NewCDN; // 0x18
	public uint ID; // 0x20

	// Methods

	// RVA: 0x48864F0 Offset: 0x48864F0 VA: 0x48864F0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x488654C Offset: 0x488654C VA: 0x488654C Slot: 14
	public uint GetId() { }

	// RVA: 0x48865A4 Offset: 0x48865A4 VA: 0x48865A4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x48865FC Offset: 0x48865FC VA: 0x48865FC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4886654 Offset: 0x4886654 VA: 0x4886654 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4886728 Offset: 0x4886728 VA: 0x4886728
	public void .ctor() { }

	// RVA: 0x48867B0 Offset: 0x48867B0 VA: 0x48867B0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x48867FC Offset: 0x48867FC VA: 0x48867FC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4886804 Offset: 0x4886804 VA: 0x4886804
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x488680C Offset: 0x488680C VA: 0x488680C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
