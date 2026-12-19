// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BlacklistRes : IMessage // TypeDefIndex: 6900
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string device_id; // 0x18
	[ProtoMember(3)]
	public uint ban_reason; // 0x20
	[ProtoMember(4)]
	public uint ban_time; // 0x24
	[ProtoMember(5)]
	[DefaultValue("")]
	public string ban_reason_detail; // 0x28
	[ProtoMember(6)]
	public bool is_in_blacklist; // 0x30
	[ProtoMember(7)]
	public uint ban_expire_duration; // 0x34
	[ProtoMember(8)]
	[DefaultValue("")]
	public string ban_type; // 0x38

	// Methods

	// RVA: 0x3A89448 Offset: 0x3A89448 VA: 0x3A89448
	public void .ctor() { }

	// RVA: 0x3A894CC Offset: 0x3A894CC VA: 0x3A894CC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
