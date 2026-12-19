// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopFriendStatesSwitchDesc : IMessage // TypeDefIndex: 10703
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string comment; // 0x18
	[ProtoMember(3)]
	public bool friend_states_switch; // 0x20
	[ProtoMember(4)]
	public bool reserve_button_switch; // 0x21

	// Methods

	// RVA: 0x3FBE0A4 Offset: 0x3FBE0A4 VA: 0x3FBE0A4
	public void .ctor() { }

	// RVA: 0x3FBE108 Offset: 0x3FBE108 VA: 0x3FBE108 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
