// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebAPIBanVoiceByAccountIDReq // TypeDefIndex: 9081
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string noti_region; // 0x18
	[ProtoMember(3)]
	public long expire_at; // 0x20

	// Methods

	// RVA: 0x3CAB844 Offset: 0x3CAB844 VA: 0x3CAB844
	public void .ctor() { }
}
