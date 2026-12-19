// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetPlayerListCSRankingStatsReq // TypeDefIndex: 7666
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(3)]
	public uint season_id; // 0x18
	[ProtoMember(4)]
	public uint game_mode; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string lock_region; // 0x20
	[ProtoMember(6)]
	public List<string> lock_regions; // 0x28

	// Methods

	// RVA: 0x3A98850 Offset: 0x3A98850 VA: 0x3A98850
	public void .ctor() { }
}
