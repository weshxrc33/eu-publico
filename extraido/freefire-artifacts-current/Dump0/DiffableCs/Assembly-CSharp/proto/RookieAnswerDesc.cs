// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RookieAnswerDesc // TypeDefIndex: 10934
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string title; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string correct_choice; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string other_choice1; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string other_choice2; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string other_choice3; // 0x38
	[ProtoMember(7)]
	public uint reward_id; // 0x40
	[ProtoMember(8)]
	public uint reward_count; // 0x44
	[ProtoMember(9)]
	public EInventory.AwardType reward_type; // 0x48

	// Methods

	// RVA: 0x40AC3A4 Offset: 0x40AC3A4 VA: 0x40AC3A4
	public void .ctor() { }
}
