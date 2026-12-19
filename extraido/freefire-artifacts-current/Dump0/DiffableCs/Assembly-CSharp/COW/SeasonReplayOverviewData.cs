// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SeasonReplayOverviewData : CSVBaseData // TypeDefIndex: 11871
{

	// Fields
	public string RankName; // 0x10
	public float TopRanking; // 0x18
	public uint Rank; // 0x1C
	public uint MatchMode; // 0x20
	public uint SeasonId; // 0x24

	// Methods

	[IDTag(0)]
	// RVA: 0x5011A98 Offset: 0x5011A98 VA: 0x5011A98 Slot: 8
	public override string GetPrimaryKey() { }

	[IDTag(1)]
	// RVA: 0x5011B14 Offset: 0x5011B14 VA: 0x5011B14
	public static string GetPrimaryKey(bool isBR, uint rank) { }

	// RVA: 0x5011BA0 Offset: 0x5011BA0 VA: 0x5011BA0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5011CAC Offset: 0x5011CAC VA: 0x5011CAC
	public void .ctor() { }

	// RVA: 0x5011D34 Offset: 0x5011D34 VA: 0x5011D34
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5011D80 Offset: 0x5011D80 VA: 0x5011D80
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
