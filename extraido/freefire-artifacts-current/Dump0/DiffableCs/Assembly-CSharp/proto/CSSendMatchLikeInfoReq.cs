// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSendMatchLikeInfoReq // TypeDefIndex: 7519
{

	// Fields
	[ProtoMember(2)]
	public ulong match_id; // 0x10
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint match_mode; // 0x1C
	[ProtoMember(5)]
	public List<LikeReceiverInfo> like_receiver_list; // 0x20
	[ProtoMember(6)]
	public uint season_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string workshop_code; // 0x30

	// Methods

	// RVA: 0x3A93F20 Offset: 0x3A93F20 VA: 0x3A93F20
	public void .ctor() { }
}
