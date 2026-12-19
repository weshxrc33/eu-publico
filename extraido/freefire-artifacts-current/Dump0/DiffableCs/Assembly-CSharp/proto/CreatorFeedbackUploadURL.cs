// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreatorFeedbackUploadURL // TypeDefIndex: 8885
{

	// Fields
	[ProtoMember(1)]
	public ECreatorFeedback.UploadFileType file_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string object_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string upload_url; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string download_url; // 0x28

	// Methods

	// RVA: 0x3CA3C14 Offset: 0x3CA3C14 VA: 0x3CA3C14
	public void .ctor() { }
}
