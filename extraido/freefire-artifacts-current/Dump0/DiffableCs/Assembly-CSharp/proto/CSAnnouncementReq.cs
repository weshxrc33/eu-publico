// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAnnouncementReq // TypeDefIndex: 8175
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(2)]
	public EAnnouncement.Os os; // 0x18
	[ProtoMember(3)]
	public EAnnouncement.AndroidChannel android_channel; // 0x1C
	[ProtoMember(4)]
	public bool is_veteran; // 0x20

	// Methods

	// RVA: 0x3BA8898 Offset: 0x3BA8898 VA: 0x3BA8898
	public void .ctor() { }
}
