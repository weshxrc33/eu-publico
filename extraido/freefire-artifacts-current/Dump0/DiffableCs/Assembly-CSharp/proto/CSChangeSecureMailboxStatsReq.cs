// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChangeSecureMailboxStatsReq // TypeDefIndex: 9355
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string lock_region; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string noti_region; // 0x18
	[ProtoMember(3)]
	public EEventPush.EventPushType push_type; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string device_id; // 0x28

	// Methods

	// RVA: 0x3CB2EE8 Offset: 0x3CB2EE8 VA: 0x3CB2EE8
	public void .ctor() { }
}
