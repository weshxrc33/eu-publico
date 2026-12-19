// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerGalleryInfoSettingReq // TypeDefIndex: 7539
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public bool is_extra; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string access_token; // 0x20

	// Methods

	// RVA: 0x3A9450C Offset: 0x3A9450C VA: 0x3A9450C
	public void .ctor() { }
}
