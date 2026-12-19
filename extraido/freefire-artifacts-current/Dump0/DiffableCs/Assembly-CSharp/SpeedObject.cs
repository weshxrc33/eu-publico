// Dll : Assembly-CSharp.dll
// Namespace: 
public class SpeedObject : MonoBehaviour // TypeDefIndex: 213
{

	// Fields
	[HideInInspector]
	public uint Guid; // 0x20
	public GameObject model; // 0x28
	private ResourceID resID; // 0x30
	private Vector3 position; // 0x34
	private Quaternion rotation; // 0x40
	private Vector3 scale; // 0x50
	protected Vector3 m_LastVelocity; // 0x5C
	private SpeedObject.ShadowState m_ShadowState; // 0x68
	protected uint m_LastValidTickCount; // 0xA0
	private uint TargetTickCount; // 0xA4
	private uint SimTick; // 0xA8
	private GameObject m_AudioSource; // 0xB0

	// Properties
	public Vector3 Position { get; set; }
	public Quaternion Rotation { get; set; }

	// Methods

	// RVA: 0x155BD9C Offset: 0x155BD9C VA: 0x155BD9C
	public Vector3 get_Position() { }

	// RVA: 0x155BE98 Offset: 0x155BE98 VA: 0x155BE98
	public void set_Position(Vector3 value) { }

	// RVA: 0x155BF8C Offset: 0x155BF8C VA: 0x155BF8C
	public Quaternion get_Rotation() { }

	// RVA: 0x155C088 Offset: 0x155C088 VA: 0x155C088
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x155C184 Offset: 0x155C184 VA: 0x155C184
	public void Update() { }

	// RVA: 0x155C240 Offset: 0x155C240 VA: 0x155C240
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ShadowState // TypeDefIndex: 212
{

	// Fields
	public Vector3 TargetPos; // 0x0
	public Quaternion TargetRot; // 0xC
	public Vector3 StartPos; // 0x1C
	public Quaternion StartRot; // 0x28
}
