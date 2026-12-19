// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponMultiLineData : CSVBaseData, IGetId // TypeDefIndex: 12036
{

	// Fields
	public int MultiLineLayoutType; // 0x10
	public float MultiLineSpacing; // 0x14
	public uint WeaponID; // 0x18

	// Methods

	// RVA: 0x519D5A4 Offset: 0x519D5A4 VA: 0x519D5A4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519D600 Offset: 0x519D600 VA: 0x519D600 Slot: 14
	public uint GetId() { }

	// RVA: 0x519D658 Offset: 0x519D658 VA: 0x519D658 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519D6B0 Offset: 0x519D6B0 VA: 0x519D6B0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519D708 Offset: 0x519D708 VA: 0x519D708 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519D7C8 Offset: 0x519D7C8 VA: 0x519D7C8
	public void .ctor() { }

	// RVA: 0x519D850 Offset: 0x519D850 VA: 0x519D850
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519D89C Offset: 0x519D89C VA: 0x519D89C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519D8A4 Offset: 0x519D8A4 VA: 0x519D8A4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519D8AC Offset: 0x519D8AC VA: 0x519D8AC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
