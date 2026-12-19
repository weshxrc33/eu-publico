// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowEmoteReq // TypeDefIndex: 1829
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint emote_id; // 0x18
	[ProtoMember(5)]
	public List<TeammateEmoteInfo> teammate_emote_infos; // 0x20
	[ProtoMember(6)]
	public EmoteRankInfo emote_rank_info; // 0x28

	// Methods

	// RVA: 0x220851C Offset: 0x220851C VA: 0x220851C
	public void .ctor() { }
}
