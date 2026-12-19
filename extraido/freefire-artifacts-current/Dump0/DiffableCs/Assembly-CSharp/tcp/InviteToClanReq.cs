// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InviteToClanReq // TypeDefIndex: 1664
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	public ulong clan_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string clan_name; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string inviter_name; // 0x28
	[ProtoMember(5)]
	public uint clan_level; // 0x30
	[ProtoMember(6)]
	public uint clan_badge_id; // 0x34
	[DefaultValue("")]
	[ProtoMember(7)]
	public string custom_badge; // 0x38
	[ProtoMember(8)]
	public bool use_custom_badge; // 0x40
	[ProtoMember(9)]
	public uint frame_id; // 0x44

	// Methods

	// RVA: 0x2201544 Offset: 0x2201544 VA: 0x2201544
	public void .ctor() { }
}
