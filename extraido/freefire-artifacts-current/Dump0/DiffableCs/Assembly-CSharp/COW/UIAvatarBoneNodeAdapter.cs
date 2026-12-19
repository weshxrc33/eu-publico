// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarBoneNodeAdapter // TypeDefIndex: 15938
{

	// Fields
	private Dictionary<string, UIAvatarBoneNodeAdapter.TransformNode> m_BoneNodeDic; // 0x10
	private Transform m_boneRoot; // 0x18
	private UIAvatarBoneNodeAdapter.TransformNode m_emptyNode; // 0x20
	private bool m_inited; // 0x28

	// Methods

	// RVA: 0x1B523F8 Offset: 0x1B523F8 VA: 0x1B523F8
	public void Init(Transform root) { }

	// RVA: 0x1B525DC Offset: 0x1B525DC VA: 0x1B525DC
	public void Clear() { }

	// RVA: 0x1B52688 Offset: 0x1B52688 VA: 0x1B52688
	public UIAvatarBoneNodeAdapter.TransformNode GetBoneNode(string nodeName) { }

	// RVA: 0x1B52ACC Offset: 0x1B52ACC VA: 0x1B52ACC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TransformNode : ITransformNode // TypeDefIndex: 15937
{

	// Fields
	[CompilerGenerated]
	private Transform <transform>k__BackingField; // 0x10
	private List<Transform> m_rawChildren; // 0x18

	// Properties
	public Transform transform { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B52B58 Offset: 0x1B52B58 VA: 0x1B52B58 Slot: 4
	public Transform get_transform() { }

	[CompilerGenerated]
	// RVA: 0x1B52B60 Offset: 0x1B52B60 VA: 0x1B52B60
	public void set_transform(Transform value) { }

	// RVA: 0x1B528EC Offset: 0x1B528EC VA: 0x1B528EC
	public void CacheRawChild() { }

	// RVA: 0x1B52B68 Offset: 0x1B52B68 VA: 0x1B52B68
	public void SwapChildren(Transform targetNode) { }

	// RVA: 0x1B52550 Offset: 0x1B52550 VA: 0x1B52550
	public void .ctor() { }
}
