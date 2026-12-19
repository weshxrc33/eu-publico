// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSRankingSeasonInfoData : CSVBaseData // TypeDefIndex: 11403
{

	// Fields
	public int Index; // 0x10
	public string SeasonName; // 0x18
	public DateTime StartTime; // 0x20
	public DateTime EndTime; // 0x28
	public string SeasonRewardBgUrl; // 0x30
	public uint EndCountdown; // 0x38
	public bool ShowSeasonTheme; // 0x3C
	public string SeasonThemeName; // 0x40

	// Methods

	// RVA: 0x475ABF0 Offset: 0x475ABF0 VA: 0x475ABF0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475AC4C Offset: 0x475AC4C VA: 0x475AC4C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475AF08 Offset: 0x475AF08 VA: 0x475AF08
	public void .ctor() { }

	// RVA: 0x475AF90 Offset: 0x475AF90 VA: 0x475AF90
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475AFDC Offset: 0x475AFDC VA: 0x475AFDC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
