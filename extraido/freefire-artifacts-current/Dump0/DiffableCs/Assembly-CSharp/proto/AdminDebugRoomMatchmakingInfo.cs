// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AdminDebugRoomMatchmakingInfo // TypeDefIndex: 9433
{

	// Fields
	[ProtoMember(1)]
	public List<AccountIDSlice> ingame_groups; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string language; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string gp_player_id; // 0x28

	// Methods

	// RVA: 0x3DABCF0 Offset: 0x3DABCF0 VA: 0x3DABCF0
	public void .ctor() { }
}
