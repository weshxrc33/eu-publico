// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetPlayerListPeriodicRankingStatsReq // TypeDefIndex: 9030
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string lock_region; // 0x20
	[ProtoMember(5)]
	public List<string> lock_regions; // 0x28

	// Methods

	// RVA: 0x3CA9A24 Offset: 0x3CA9A24 VA: 0x3CA9A24
	public void .ctor() { }
}
