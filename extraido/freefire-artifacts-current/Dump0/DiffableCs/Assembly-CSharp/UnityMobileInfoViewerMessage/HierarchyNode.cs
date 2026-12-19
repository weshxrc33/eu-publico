// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class HierarchyNode // TypeDefIndex: 6401
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string name; // 0x10
	[ProtoMember(2)]
	public List<HierarchyNode> children; // 0x18
	[ProtoMember(3)]
	public UnityGameObject gameObject; // 0x20

	// Methods

	// RVA: 0x3982838 Offset: 0x3982838 VA: 0x3982838
	public void .ctor() { }
}
