// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SeasonReplayThresholdData : CSVBaseData // TypeDefIndex: 11874
{

	// Fields
	public string FieldName; // 0x10
	public string Des; // 0x18
	public float[] Thresholds; // 0x20
	public int[] Percentages; // 0x28
	public string[] Tags; // 0x30
	public string[] RoleTags; // 0x38
	public string IconRes; // 0x40
	public string RecTag; // 0x48
	public string RecTagIconRes; // 0x50
	public string RecTeam; // 0x58
	public string RecTeamIconRes; // 0x60
	public string RecTeamIconResTopColor; // 0x68
	public string RecTeamIconResBottomColor; // 0x70
	public string IconResTopColor; // 0x78
	public string IconResBottomColor; // 0x80

	// Methods

	// RVA: 0x50125A0 Offset: 0x50125A0 VA: 0x50125A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50125F8 Offset: 0x50125F8 VA: 0x50125F8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x5012D40 Offset: 0x5012D40 VA: 0x5012D40
	public float GetThresholdByValue(float value, ref int percentage) { }

	// RVA: 0x5012E78 Offset: 0x5012E78 VA: 0x5012E78
	public void .ctor() { }

	// RVA: 0x5012F00 Offset: 0x5012F00 VA: 0x5012F00
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5012F4C Offset: 0x5012F4C VA: 0x5012F4C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
