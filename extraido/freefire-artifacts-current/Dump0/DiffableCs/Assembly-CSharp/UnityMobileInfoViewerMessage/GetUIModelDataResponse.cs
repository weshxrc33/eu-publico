// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class GetUIModelDataResponse // TypeDefIndex: 6446
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string err; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string uiModelName; // 0x18
	[ProtoMember(3)]
	public List<UIModelFieldInfo> fields; // 0x20

	// Methods

	// RVA: 0x3983D10 Offset: 0x3983D10 VA: 0x3983D10
	public void .ctor() { }
}
