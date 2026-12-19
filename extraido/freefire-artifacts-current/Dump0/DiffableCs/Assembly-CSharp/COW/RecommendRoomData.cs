// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RecommendRoomData : CSVBaseData // TypeDefIndex: 11824
{

	// Fields
	public uint ID; // 0x10
	public uint[] NewRoomType; // 0x18
	public uint[] HotRoomType; // 0x20
	public uint[] NewGameMode; // 0x28
	public uint[] HotGameMode; // 0x30
	public uint[] NewPreset; // 0x38
	public uint[] HotPreset; // 0x40
	public uint[] NewSettingID; // 0x48
	public uint[] HotSettingID; // 0x50
	public uint[] PrivilegeSettingID; // 0x58

	// Methods

	// RVA: 0x4F33698 Offset: 0x4F33698 VA: 0x4F33698 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F336F4 Offset: 0x4F336F4 VA: 0x4F336F4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F33A3C Offset: 0x4F33A3C VA: 0x4F33A3C
	public void .ctor() { }

	// RVA: 0x4F33AC4 Offset: 0x4F33AC4 VA: 0x4F33AC4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F33B10 Offset: 0x4F33B10 VA: 0x4F33B10
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
