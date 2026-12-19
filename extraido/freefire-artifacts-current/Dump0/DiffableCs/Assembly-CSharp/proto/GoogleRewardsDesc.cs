// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GoogleRewardsDesc : IMessage // TypeDefIndex: 10474
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public uint is_paid; // 0x20
	[ProtoMember(4)]
	public uint is_ep_unlock; // 0x24
	[ProtoMember(5)]
	public uint action_type; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string task_desc; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string reward_desc; // 0x38

	// Methods

	// RVA: 0x3EC70C4 Offset: 0x3EC70C4 VA: 0x3EC70C4
	public void .ctor() { }

	// RVA: 0x3EC7148 Offset: 0x3EC7148 VA: 0x3EC7148 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
