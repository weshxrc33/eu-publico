// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankingSeasonInfoData : CSVBaseData, IGetId // TypeDefIndex: 11817
{

	// Fields
	public bool IsOpen; // 0x10
	public bool ShowSeasonTheme; // 0x11
	public string SeasonInfoPreview; // 0x18
	public string SeasonThemeName; // 0x20
	public int Index; // 0x28
	public string openTime; // 0x30
	public string endTime; // 0x38
	public string SeasonName; // 0x40
	public uint EndCountdown; // 0x48

	// Properties
	public DateTime StartTime { get; }
	public DateTime EndTime { get; }

	// Methods

	// RVA: 0x4F31264 Offset: 0x4F31264 VA: 0x4F31264
	public DateTime get_StartTime() { }

	// RVA: 0x4F31310 Offset: 0x4F31310 VA: 0x4F31310
	public DateTime get_EndTime() { }

	// RVA: 0x4F313BC Offset: 0x4F313BC VA: 0x4F313BC
	public void .ctor() { }

	// RVA: 0x4F3145C Offset: 0x4F3145C VA: 0x4F3145C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F31640 Offset: 0x4F31640 VA: 0x4F31640 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F3169C Offset: 0x4F3169C VA: 0x4F3169C Slot: 14
	public uint GetId() { }

	// RVA: 0x4F316F4 Offset: 0x4F316F4 VA: 0x4F316F4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F3174C Offset: 0x4F3174C VA: 0x4F3174C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F317A4 Offset: 0x4F317A4 VA: 0x4F317A4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F318C8 Offset: 0x4F318C8 VA: 0x4F318C8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F318D0 Offset: 0x4F318D0 VA: 0x4F318D0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F3191C Offset: 0x4F3191C VA: 0x4F3191C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F31924 Offset: 0x4F31924 VA: 0x4F31924
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F3192C Offset: 0x4F3192C VA: 0x4F3192C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
