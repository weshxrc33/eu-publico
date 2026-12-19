// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LTransform : LComponent // TypeDefIndex: 38609
{

	// Fields
	private Transform m_CachedTransform; // 0x20
	private bool parentDirty; // 0x28
	private Transform parentTransform; // 0x30
	private bool childDirty; // 0x38
	private List<Transform> childTransform; // 0x40
	private List<bool> worldPoss; // 0x48
	private bool localpositionDirty; // 0x50
	private Vector3 localposition; // 0x54
	private bool positionDirty; // 0x60
	private Vector3 position; // 0x64
	private bool forwardDirty; // 0x70
	private Vector3 forward; // 0x74
	private bool rightDirty; // 0x80
	private Vector3 right; // 0x84
	private bool upDirty; // 0x90
	private Vector3 up; // 0x94
	private bool localrotationDirty; // 0xA0
	private Quaternion localrotation; // 0xA4
	private bool rotationDirty; // 0xB4
	private Quaternion rotation; // 0xB8
	private bool localScaleDirty; // 0xC8
	public Vector3 localScale; // 0xCC

	// Properties
	public Transform CachedTransform { get; }
	public Transform parent { get; set; }
	public List<Transform> ChildTransform { get; }
	public Vector3 localPosition { get; set; }
	public Vector3 Position { get; set; }
	public Vector3 Forward { get; set; }
	public Vector3 Right { get; set; }
	public Vector3 Up { get; set; }
	public Quaternion localRotation { get; set; }
	public Quaternion Rotation { get; set; }
	public Vector3 lossyScale { get; set; }

	// Methods

	// RVA: 0x70E4B88 Offset: 0x70E4B88 VA: 0x70E4B88 Slot: 6
	public override void OnRelease() { }

	// RVA: 0x70E4D08 Offset: 0x70E4D08 VA: 0x70E4D08
	public Transform get_CachedTransform() { }

	// RVA: 0x70E4D10 Offset: 0x70E4D10 VA: 0x70E4D10
	public Transform get_parent() { }

	// RVA: 0x70E4D18 Offset: 0x70E4D18 VA: 0x70E4D18
	public void set_parent(Transform value) { }

	// RVA: 0x70E4DE4 Offset: 0x70E4DE4 VA: 0x70E4DE4
	public List<Transform> get_ChildTransform() { }

	// RVA: 0x70E4DEC Offset: 0x70E4DEC VA: 0x70E4DEC
	public Vector3 get_localPosition() { }

	// RVA: 0x70E4DF8 Offset: 0x70E4DF8 VA: 0x70E4DF8
	public void set_localPosition(Vector3 value) { }

	// RVA: 0x70E4EF4 Offset: 0x70E4EF4 VA: 0x70E4EF4
	public Vector3 get_Position() { }

	// RVA: 0x70E5030 Offset: 0x70E5030 VA: 0x70E5030
	public void set_Position(Vector3 value) { }

	// RVA: 0x70E512C Offset: 0x70E512C VA: 0x70E512C
	public Vector3 get_Forward() { }

	// RVA: 0x70E5138 Offset: 0x70E5138 VA: 0x70E5138
	public void set_Forward(Vector3 value) { }

	// RVA: 0x70E5234 Offset: 0x70E5234 VA: 0x70E5234
	public Vector3 get_Right() { }

	// RVA: 0x70E5240 Offset: 0x70E5240 VA: 0x70E5240
	public void set_Right(Vector3 value) { }

	// RVA: 0x70E533C Offset: 0x70E533C VA: 0x70E533C
	public Vector3 get_Up() { }

	// RVA: 0x70E5348 Offset: 0x70E5348 VA: 0x70E5348
	public void set_Up(Vector3 value) { }

	// RVA: 0x70E5444 Offset: 0x70E5444 VA: 0x70E5444
	public Quaternion get_localRotation() { }

	// RVA: 0x70E5450 Offset: 0x70E5450 VA: 0x70E5450
	public void set_localRotation(Quaternion value) { }

	// RVA: 0x70E5550 Offset: 0x70E5550 VA: 0x70E5550
	public Quaternion get_Rotation() { }

	// RVA: 0x70E555C Offset: 0x70E555C VA: 0x70E555C
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x70E565C Offset: 0x70E565C VA: 0x70E565C
	public Vector3 get_lossyScale() { }

	// RVA: 0x70E5784 Offset: 0x70E5784 VA: 0x70E5784
	public void set_lossyScale(Vector3 value) { }

	// RVA: 0x70E58F4 Offset: 0x70E58F4 VA: 0x70E58F4
	public void Init(Transform transform) { }

	// RVA: 0x70E5C00 Offset: 0x70E5C00 VA: 0x70E5C00
	public void ReapplyToCachedTransform() { }

	// RVA: 0x70E5D2C Offset: 0x70E5D2C VA: 0x70E5D2C
	public void SetChildTransform(Transform trans, bool worldPos) { }

	// RVA: 0x70E5FB0 Offset: 0x70E5FB0 VA: 0x70E5FB0
	public void OnRecyle() { }

	// RVA: 0x70E609C Offset: 0x70E609C VA: 0x70E609C
	public void .ctor() { }
}
