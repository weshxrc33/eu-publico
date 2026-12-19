// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GrenadeTypeSettingData : CSVBaseData // TypeDefIndex: 11504
{

	// Fields
	public uint ID; // 0x10
	public uint ItemID; // 0x14
	public int ItemIDIndex; // 0x18
	public uint[] ItemIDs; // 0x20
	public int Type; // 0x28
	public string WheelIcon; // 0x30
	public string[] WheelIcons; // 0x38
	public uint Priority; // 0x40
	public uint[] Prioritys; // 0x48
	public int SingleSlotPosBR; // 0x50
	public int DoubleSlotPosBR; // 0x54
	public int SingleSlotPosCS; // 0x58
	public int DoubleSlotPosCS; // 0x5C
	public int[] SingleSlotPosBRs; // 0x60
	public int[] DoubleSlotPosBRs; // 0x68
	public int[] SingleSlotPosCSs; // 0x70
	public int[] DoubleSlotPosCSs; // 0x78
	public uint ShowInWheel1; // 0x80
	public uint ShowInWheel2; // 0x84
	public EGameModeCategory GameModeCategory; // 0x88
	public uint GameMode; // 0x8C

	// Methods

	// RVA: 0x49B93B0 Offset: 0x49B93B0 VA: 0x49B93B0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49B940C Offset: 0x49B940C VA: 0x49B940C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49B97EC Offset: 0x49B97EC VA: 0x49B97EC
	public GrenadeTypeSettingData CloneData(int index) { }

	// RVA: 0x49B9A24 Offset: 0x49B9A24 VA: 0x49B9A24
	public void .ctor() { }

	// RVA: 0x49B9AC4 Offset: 0x49B9AC4 VA: 0x49B9AC4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49B9B10 Offset: 0x49B9B10 VA: 0x49B9B10
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
