// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountMatchVeteranData : IMessage // TypeDefIndex: 2296
{

	// Fields
	[ProtoMember(1)]
	public uint player_proficiency_type; // 0x10
	[ProtoMember(2)]
	public uint leave_days_tag; // 0x14
	[ProtoMember(3)]
	public uint leave_level; // 0x18
	[ProtoMember(4)]
	public uint force_bot_total; // 0x1C
	[ProtoMember(5)]
	public uint social_match_left; // 0x20

	// Methods

	// RVA: 0x220ED10 Offset: 0x220ED10 VA: 0x220ED10
	public void .ctor() { }

	// RVA: 0x220ED18 Offset: 0x220ED18 VA: 0x220ED18 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
