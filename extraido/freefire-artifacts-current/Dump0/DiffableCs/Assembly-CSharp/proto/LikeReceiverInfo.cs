// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LikeReceiverInfo // TypeDefIndex: 7520
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string region; // 0x18
	[ProtoMember(3)]
	public MatchLikeSource like_source; // 0x20
	[ProtoMember(4)]
	public bool is_friend; // 0x24

	// Methods

	// RVA: 0x3A93FD8 Offset: 0x3A93FD8 VA: 0x3A93FD8
	public void .ctor() { }
}
