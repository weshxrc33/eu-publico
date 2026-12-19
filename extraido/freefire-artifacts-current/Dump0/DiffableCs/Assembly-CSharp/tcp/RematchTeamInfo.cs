// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RematchTeamInfo // TypeDefIndex: 2086
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public List<RematchPlayer> players; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20
	[ProtoMember(4)]
	public uint text_type; // 0x28
	[ProtoMember(5)]
	public ulong mvp_user_id; // 0x30
	[ProtoMember(6)]
	public uint total_kills; // 0x38
	[ProtoMember(7)]
	public uint total_revives; // 0x3C
	[ProtoMember(8)]
	public float avg_rating; // 0x40

	// Methods

	// RVA: 0x220BFB4 Offset: 0x220BFB4 VA: 0x220BFB4
	public void .ctor() { }
}
