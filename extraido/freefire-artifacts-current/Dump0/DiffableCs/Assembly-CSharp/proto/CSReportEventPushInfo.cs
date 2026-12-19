// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReportEventPushInfo // TypeDefIndex: 9353
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string token; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3)]
	public bool group_invite_push_switch; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string device_id; // 0x28

	// Methods

	// RVA: 0x3CB2E00 Offset: 0x3CB2E00 VA: 0x3CB2E00
	public void .ctor() { }
}
