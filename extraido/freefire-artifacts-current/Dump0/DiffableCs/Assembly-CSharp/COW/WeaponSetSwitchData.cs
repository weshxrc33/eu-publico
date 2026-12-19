// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSetSwitchData : CSVBaseData // TypeDefIndex: 12042
{

	// Fields
	[CompilerGenerated]
	private uint <weaponSetID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <prevWeaponSetID>k__BackingField; // 0x14

	// Properties
	public uint weaponSetID { get; set; }
	public int prevWeaponSetID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x51A10BC Offset: 0x51A10BC VA: 0x51A10BC
	public uint get_weaponSetID() { }

	[CompilerGenerated]
	// RVA: 0x51A10C4 Offset: 0x51A10C4 VA: 0x51A10C4
	private void set_weaponSetID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x51A10CC Offset: 0x51A10CC VA: 0x51A10CC
	public int get_prevWeaponSetID() { }

	[CompilerGenerated]
	// RVA: 0x51A10D4 Offset: 0x51A10D4 VA: 0x51A10D4
	private void set_prevWeaponSetID(int value) { }

	// RVA: 0x51A10DC Offset: 0x51A10DC VA: 0x51A10DC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51A1530 Offset: 0x51A1530 VA: 0x51A1530 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A1214 Offset: 0x51A1214 VA: 0x51A1214
	private int ReadPrevWeaponSetID(string regions, string[] headers, string[] values) { }

	// RVA: 0x51A15A4 Offset: 0x51A15A4 VA: 0x51A15A4
	public void .ctor() { }

	// RVA: 0x51A162C Offset: 0x51A162C VA: 0x51A162C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x51A1634 Offset: 0x51A1634 VA: 0x51A1634
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
