// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CureGearSettingData : CSVBaseData // TypeDefIndex: 11425
{

	// Fields
	public uint EnumID; // 0x10
	public uint ItemID; // 0x14
	public uint ShowInWheel; // 0x18
	public uint WheelPriority; // 0x1C
	public EGameModeCategory GameModeCategory; // 0x20
	public uint[] GameMode; // 0x28
	public uint[] GameModeExclude; // 0x30
	public string WheelIcon; // 0x38
	public uint MoveStatus; // 0x40
	public int QuickUseType; // 0x44

	// Methods

	// RVA: 0x487AFE4 Offset: 0x487AFE4 VA: 0x487AFE4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x487B040 Offset: 0x487B040 VA: 0x487B040 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x487B328 Offset: 0x487B328 VA: 0x487B328
	public static int CureGearComparison(CureGearSettingData t1, CureGearSettingData t2) { }

	// RVA: 0x487B3A4 Offset: 0x487B3A4 VA: 0x487B3A4
	public static List<CureGearSettingData> GetDefaultCureGearList(EGameModeCategory modeCategory, uint gameMode) { }

	// RVA: 0x487B7AC Offset: 0x487B7AC VA: 0x487B7AC
	public static List<CureGearSettingData> GetEnumSortList(uint gameMode) { }

	// RVA: 0x487BF08 Offset: 0x487BF08 VA: 0x487BF08
	public void .ctor() { }

	// RVA: 0x487BF90 Offset: 0x487BF90 VA: 0x487BF90
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x487BFDC Offset: 0x487BFDC VA: 0x487BFDC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
