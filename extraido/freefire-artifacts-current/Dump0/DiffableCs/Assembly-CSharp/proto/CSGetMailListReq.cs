// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMailListReq // TypeDefIndex: 7939
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string language; // 0x10
	[ProtoMember(2)]
	public EAnnouncement.Os os; // 0x18
	[ProtoMember(3)]
	public EAnnouncement.AndroidChannel android_channel; // 0x1C
	[ProtoMember(4)]
	public EAnnouncement.PhoneQuality phone_quality; // 0x20

	// Methods

	// RVA: 0x3BA1AC0 Offset: 0x3BA1AC0 VA: 0x3BA1AC0
	public void .ctor() { }
}
