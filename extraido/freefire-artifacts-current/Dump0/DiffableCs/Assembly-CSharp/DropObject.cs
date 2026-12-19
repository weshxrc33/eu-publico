// Dll : Assembly-CSharp.dll
// Namespace: 
public class DropObject : MonoBehaviour // TypeDefIndex: 198
{

	// Fields
	[HideInInspector]
	public uint Guid; // 0x20
	public GameObject model; // 0x28
	public Transform shadow; // 0x30
	private readonly float startScale; // 0x38
	private readonly float endScale; // 0x3C
	private readonly float totalTime; // 0x40
	private readonly float minSpeed; // 0x44
	public readonly string ShadowName; // 0x48
	private float curTime; // 0x50
	private bool changeShadowScale; // 0x54
	private Vector3 shadowPos; // 0x58
	private ResourceID resID; // 0x64
	private Vector3 position; // 0x68
	private Quaternion rotation; // 0x74
	private Vector3 scale; // 0x84
	protected Vector3 m_LastVelocity; // 0x90
	private bool landed; // 0x9C
	private DropObject.ShadowState m_ShadowState; // 0xA0
	protected uint m_LastValidTickCount; // 0xD8
	private uint TargetTickCount; // 0xDC
	private uint SimTick; // 0xE0
	private GameObject m_AudioSource; // 0xE8
	private bool IsStatic; // 0xF0

	// Properties
	public Vector3 Position { get; set; }
	public Quaternion Rotation { get; set; }

	// Methods

	// RVA: 0x1559F54 Offset: 0x1559F54 VA: 0x1559F54
	public Vector3 get_Position() { }

	// RVA: 0x155A050 Offset: 0x155A050 VA: 0x155A050
	public void set_Position(Vector3 value) { }

	// RVA: 0x155A144 Offset: 0x155A144 VA: 0x155A144
	public Quaternion get_Rotation() { }

	// RVA: 0x155A240 Offset: 0x155A240 VA: 0x155A240
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x155A33C Offset: 0x155A33C VA: 0x155A33C
	public void InitDropObject(uint id, ResourceID _resID, Vector3 _position, Quaternion _rotation, Vector3 _scale, Vector3 _speed) { }

	// RVA: 0x155A368 Offset: 0x155A368 VA: 0x155A368
	private void Clear() { }

	// RVA: 0x155A46C Offset: 0x155A46C VA: 0x155A46C
	public void PlaySound(ResourceID resourceID) { }

	// RVA: 0x155A620 Offset: 0x155A620 VA: 0x155A620
	public void ShowModel(GameObject go) { }

	// RVA: 0x155A924 Offset: 0x155A924 VA: 0x155A924
	private void ShowShadow() { }

	// RVA: 0x155AC58 Offset: 0x155AC58 VA: 0x155AC58
	public void Update() { }

	// RVA: 0x155AF1C Offset: 0x155AF1C VA: 0x155AF1C
	public void SyncPos(uint tickCount, Vector3 _position, Quaternion _rotation, Vector3 _speed) { }

	// RVA: 0x155AFD0 Offset: 0x155AFD0 VA: 0x155AFD0
	public void Destroy() { }

	// RVA: 0x155B060 Offset: 0x155B060 VA: 0x155B060
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ShadowState // TypeDefIndex: 197
{

	// Fields
	public Vector3 TargetPos; // 0x0
	public Quaternion TargetRot; // 0xC
	public Vector3 StartPos; // 0x1C
	public Quaternion StartRot; // 0x28
}
