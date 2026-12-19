// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IPTagConfigDesc : IMessage // TypeDefIndex: 10436
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string ip_tag_icon; // 0x18
	[ProtoMember(3)]
	public bool is_hide; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string region; // 0x28
	[ProtoMember(6)]
	public uint ip_privilege_id; // 0x30

	// Methods

	// RVA: 0x3EC50F8 Offset: 0x3EC50F8 VA: 0x3EC50F8
	public void .ctor() { }

	// RVA: 0x3EC516C Offset: 0x3EC516C VA: 0x3EC516C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
