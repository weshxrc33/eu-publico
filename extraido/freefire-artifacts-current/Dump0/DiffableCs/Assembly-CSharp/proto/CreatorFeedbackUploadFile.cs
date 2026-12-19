// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreatorFeedbackUploadFile // TypeDefIndex: 8884
{

	// Fields
	[ProtoMember(1)]
	public ECreatorFeedback.UploadFileType file_type; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string file_ext; // 0x18
	[ProtoMember(3)]
	public ulong file_size; // 0x20

	// Methods

	// RVA: 0x3CA3BB0 Offset: 0x3CA3BB0 VA: 0x3CA3BB0
	public void .ctor() { }
}
