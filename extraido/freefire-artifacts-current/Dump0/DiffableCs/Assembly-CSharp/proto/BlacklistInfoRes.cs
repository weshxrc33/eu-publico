// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BlacklistInfoRes : IMessage // TypeDefIndex: 8304
{

	// Fields
	[ProtoMember(1)]
	public EAccount.BanReason ban_reason; // 0x10
	[ProtoMember(2)]
	public uint expire_duration; // 0x14
	[ProtoMember(3)]
	public uint ban_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string ban_type; // 0x20

	// Methods

	// RVA: 0x3BB33EC Offset: 0x3BB33EC VA: 0x3BB33EC
	public void .ctor() { }

	// RVA: 0x3BB3450 Offset: 0x3BB3450 VA: 0x3BB3450 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
