// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoginSplashRes : IMessage // TypeDefIndex: 8310
{

	// Fields
	[ProtoMember(1)]
	public CSAnnouncementRes accouncement_res; // 0x10
	[ProtoMember(2)]
	public SplashBannerDescList splash_res; // 0x18
	[ProtoMember(3)]
	public CSGetActivityInfoRes activity_info_res; // 0x20

	// Methods

	// RVA: 0x3BB3E38 Offset: 0x3BB3E38 VA: 0x3BB3E38
	public void .ctor() { }

	// RVA: 0x3BB3E40 Offset: 0x3BB3E40 VA: 0x3BB3E40 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
