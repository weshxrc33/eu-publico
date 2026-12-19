// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EPChallengesUpdateNtf // TypeDefIndex: 1724
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint ep_id; // 0x18
	[ProtoMember(3)]
	public List<EPChallengesUpdateInfo> update_info; // 0x20
	[ProtoMember(4)]
	public EPChallengeIDsCompletedInfo completed_info; // 0x28
	[ProtoMember(5)]
	public List<RankingTaskUpdateInfo> br_update_info; // 0x30
	[ProtoMember(6)]
	public List<RankingTaskUpdateInfo> cs_update_info; // 0x38

	// Methods

	// RVA: 0x2201EEC Offset: 0x2201EEC VA: 0x2201EEC
	public void .ctor() { }
}
