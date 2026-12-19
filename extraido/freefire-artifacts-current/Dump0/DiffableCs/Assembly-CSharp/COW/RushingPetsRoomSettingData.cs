// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RushingPetsRoomSettingData : CSVBaseData // TypeDefIndex: 11852
{

	// Fields
	public int TypeID; // 0x10
	public string LocKey; // 0x18
	public uint DefaultValue; // 0x20
	public uint MinValue; // 0x24
	public uint MaxValue; // 0x28
	public uint StepValue; // 0x2C
	public uint[] OptionValues; // 0x30
	public int Enable; // 0x38
	public bool IsEnable; // 0x3C

	// Methods

	// RVA: 0x500AFE4 Offset: 0x500AFE4 VA: 0x500AFE4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x500B040 Offset: 0x500B040 VA: 0x500B040 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x500B2C4 Offset: 0x500B2C4 VA: 0x500B2C4
	public void .ctor() { }

	// RVA: 0x500B34C Offset: 0x500B34C VA: 0x500B34C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x500B398 Offset: 0x500B398 VA: 0x500B398
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
