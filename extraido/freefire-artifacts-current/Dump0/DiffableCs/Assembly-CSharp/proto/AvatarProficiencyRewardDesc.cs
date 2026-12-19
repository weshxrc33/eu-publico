// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarProficiencyRewardDesc : IMessage // TypeDefIndex: 10364
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint reward_level; // 0x14
	[ProtoMember(3)]
	public AwardDesc reward; // 0x18
	[ProtoMember(4)]
	public bool is_new; // 0x20

	// Methods

	// RVA: 0x3EBD298 Offset: 0x3EBD298 VA: 0x3EBD298
	public void .ctor() { }

	// RVA: 0x3EBD2A0 Offset: 0x3EBD2A0 VA: 0x3EBD2A0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
