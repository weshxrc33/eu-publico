// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowEmoteNtf // TypeDefIndex: 1830
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint emote_id; // 0x18
	[ProtoMember(5)]
	public List<TeammateEmoteInfo> teammate_emote_infos; // 0x20
	[ProtoMember(6)]
	public long create_time; // 0x28
	[ProtoMember(7)]
	public EmoteRankInfo emote_rank_info; // 0x30

	// Methods

	// RVA: 0x22085A8 Offset: 0x22085A8 VA: 0x22085A8
	public void .ctor() { }
}
