// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RankingPointsDeltaDaily // TypeDefIndex: 1636
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public long reset_ts; // 0x18
	[ProtoMember(3)]
	public int delta_ranking_points; // 0x20
	[ProtoMember(4)]
	public long update_timestamp; // 0x28

	// Methods

	// RVA: 0x22010CC Offset: 0x22010CC VA: 0x22010CC
	public void .ctor() { }
}
