// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.U2D
[RequiredByNativeCode]
[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
[MovedFrom("UnityEngine.Experimental.U2D")]
[NativeType]
[NativeHeader(PropertyName = , outOfMemoryDelegate = , , , System.Collections.IEnumerator.Current = , externBeginRenderOverlays = , bytes = , , HasExplicitThis = , NotificationOpened = , bytes = , , , , , bytes = )]
[Serializable]
public struct SpriteBone // TypeDefIndex: 42504
{

	// Fields
	[SerializeField]
	[NativeName("name")]
	private string m_Name; // 0x0
	[SerializeField]
	[NativeName("guid")]
	private string m_Guid; // 0x8
	[NativeName("position")]
	[SerializeField]
	private Vector3 m_Position; // 0x10
	[NativeName("rotation")]
	[SerializeField]
	private Quaternion m_Rotation; // 0x1C
	[SerializeField]
	[NativeName("length")]
	private float m_Length; // 0x2C
	[NativeName("parentId")]
	[SerializeField]
	private int m_ParentId; // 0x30
	[NativeName("color")]
	[SerializeField]
	private Color32 m_Color; // 0x34
}
