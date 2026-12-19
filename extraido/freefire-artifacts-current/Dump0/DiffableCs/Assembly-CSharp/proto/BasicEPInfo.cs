// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BasicEPInfo : IMessage // TypeDefIndex: 6654
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public bool owned_pass; // 0x14
	[ProtoMember(3)]
	public uint ep_badge; // 0x18
	[ProtoMember(4)]
	public uint badge_cnt; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string bp_icon; // 0x20
	[ProtoMember(6)]
	public uint max_level; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string event_name; // 0x30

	// Methods

	// RVA: 0x3A83A40 Offset: 0x3A83A40 VA: 0x3A83A40
	public void .ctor() { }

	// RVA: 0x3A83AB4 Offset: 0x3A83AB4 VA: 0x3A83AB4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
