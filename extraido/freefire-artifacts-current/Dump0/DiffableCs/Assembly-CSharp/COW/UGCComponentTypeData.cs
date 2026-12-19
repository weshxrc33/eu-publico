// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCComponentTypeData : CSVBaseData, IGetId // TypeDefIndex: 11974
{

	// Fields
	public string NameKey; // 0x10
	public int ID; // 0x18

	// Methods

	// RVA: 0x50DB634 Offset: 0x50DB634 VA: 0x50DB634 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DB690 Offset: 0x50DB690 VA: 0x50DB690 Slot: 14
	public uint GetId() { }

	// RVA: 0x50DB6E8 Offset: 0x50DB6E8 VA: 0x50DB6E8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50DB740 Offset: 0x50DB740 VA: 0x50DB740 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50DB798 Offset: 0x50DB798 VA: 0x50DB798 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DB840 Offset: 0x50DB840 VA: 0x50DB840
	public void .ctor() { }

	// RVA: 0x50DB8C8 Offset: 0x50DB8C8 VA: 0x50DB8C8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DB914 Offset: 0x50DB914 VA: 0x50DB914
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50DB91C Offset: 0x50DB91C VA: 0x50DB91C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50DB924 Offset: 0x50DB924 VA: 0x50DB924
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
