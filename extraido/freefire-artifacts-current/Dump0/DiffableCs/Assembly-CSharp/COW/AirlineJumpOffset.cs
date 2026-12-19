// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AirlineJumpOffset : CSVBaseData, IGetId // TypeDefIndex: 11230
{

	// Fields
	public int ID; // 0x10
	public int LowerBound; // 0x14
	public int JumpSuggestDistanceOffset; // 0x18

	// Methods

	// RVA: 0x43E1DCC Offset: 0x43E1DCC VA: 0x43E1DCC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E1E28 Offset: 0x43E1E28 VA: 0x43E1E28 Slot: 14
	public uint GetId() { }

	// RVA: 0x43E1E80 Offset: 0x43E1E80 VA: 0x43E1E80 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E1ED8 Offset: 0x43E1ED8 VA: 0x43E1ED8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E1F30 Offset: 0x43E1F30 VA: 0x43E1F30 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E1FF0 Offset: 0x43E1FF0 VA: 0x43E1FF0
	public void .ctor() { }

	// RVA: 0x43E2078 Offset: 0x43E2078 VA: 0x43E2078
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E20C4 Offset: 0x43E20C4 VA: 0x43E20C4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E20CC Offset: 0x43E20CC VA: 0x43E20CC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E20D4 Offset: 0x43E20D4 VA: 0x43E20D4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
