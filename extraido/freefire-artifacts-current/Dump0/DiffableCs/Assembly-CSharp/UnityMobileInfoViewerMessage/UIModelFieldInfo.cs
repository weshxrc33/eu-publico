// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class UIModelFieldInfo // TypeDefIndex: 6445
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string name; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string value; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string typeName; // 0x20
	[ProtoMember(4)]
	public int fieldType; // 0x28
	[ProtoMember(5)]
	public List<UIModelFieldInfo> children; // 0x30

	// Methods

	// RVA: 0x3983C38 Offset: 0x3983C38 VA: 0x3983C38
	public void .ctor() { }
}
