// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountPrefers : IMessage // TypeDefIndex: 6626
{

	// Fields
	[ProtoMember(3)]
	public bool hide_my_lobby; // 0x10
	[ProtoMember(4, IsPacked = true)]
	public uint[] pregame_show_choices; // 0x18
	[ProtoMember(5, IsPacked = true)]
	public uint[] br_pregame_show_choices; // 0x20
	[ProtoMember(6)]
	public bool hide_personal_info; // 0x28
	[ProtoMember(7)]
	public bool disable_friend_spectate; // 0x29
	[ProtoMember(8)]
	public bool hide_occupation; // 0x2A
	[ProtoMember(9, IsPacked = true)]
	public uint[] cs_peak_pregame_show_choices; // 0x30

	// Methods

	// RVA: 0x398B5E0 Offset: 0x398B5E0 VA: 0x398B5E0
	public void .ctor() { }

	// RVA: 0x398B5E8 Offset: 0x398B5E8 VA: 0x398B5E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
