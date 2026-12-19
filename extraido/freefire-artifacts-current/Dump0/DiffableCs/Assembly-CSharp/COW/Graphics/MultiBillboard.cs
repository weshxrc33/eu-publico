// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[ExecuteInEditMode]
public class MultiBillboard : MonoBehaviour // TypeDefIndex: 32599
{

	// Fields
	[SerializeField]
	private bool m_BindSelf; // 0x20
	[SerializeField]
	private bool m_Facing; // 0x21
	[SerializeField]
	private bool m_IsMainCamera; // 0x22
	private Transform m_TargetMainCameraTransform; // 0x28
	[SerializeField]
	private bool m_MvpFirst; // 0x30
	[SerializeField]
	private Transform m_TargetTransform; // 0x38
	[SerializeField]
	public List<MultiBillboard.BindedTransform> m_BindedTransforms; // 0x40

	// Properties
	public bool BindSelf { get; }
	public bool Facing { get; }
	public bool IsMainCamera { get; }
	public bool MvpFirst { get; }
	private Transform TargetTransform { get; }

	// Methods

	// RVA: 0x5672AB0 Offset: 0x5672AB0 VA: 0x5672AB0
	public bool get_BindSelf() { }

	// RVA: 0x5672B10 Offset: 0x5672B10 VA: 0x5672B10
	public bool get_Facing() { }

	// RVA: 0x5672B70 Offset: 0x5672B70 VA: 0x5672B70
	public bool get_IsMainCamera() { }

	// RVA: 0x5672BD0 Offset: 0x5672BD0 VA: 0x5672BD0
	public void SetIsMainCamera(bool value) { }

	// RVA: 0x5672C58 Offset: 0x5672C58 VA: 0x5672C58
	public bool get_MvpFirst() { }

	// RVA: 0x5672CB8 Offset: 0x5672CB8 VA: 0x5672CB8
	private Transform get_TargetTransform() { }

	// RVA: 0x567312C Offset: 0x567312C VA: 0x567312C
	private int FindSelf() { }

	// RVA: 0x567325C Offset: 0x567325C VA: 0x567325C
	private void CheckBindSelf() { }

	// RVA: 0x5673528 Offset: 0x5673528 VA: 0x5673528
	private void Start() { }

	// RVA: 0x5673588 Offset: 0x5673588 VA: 0x5673588
	private void OnValidate() { }

	// RVA: 0x56735E8 Offset: 0x56735E8 VA: 0x56735E8
	private void processTrans(MultiBillboard.BindedTransform bindedTrans, Vector3 dirToCam) { }

	// RVA: 0x5673B54 Offset: 0x5673B54 VA: 0x5673B54
	private void LateUpdate() { }

	// RVA: 0x5673F48 Offset: 0x5673F48 VA: 0x5673F48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class BindedTransform // TypeDefIndex: 32598
{

	// Fields
	public Transform m_Trans; // 0x10
	public Vector3 m_RotationAdjust; // 0x18
	public bool m_LockPosition; // 0x24
	public bool m_LockXAxis; // 0x25
	public bool m_LockYAxis; // 0x26
	public bool m_LockZAxis; // 0x27
	public Vector3 m_SavedPos; // 0x28
	public Vector3 m_SavedEuler; // 0x34

	// Methods

	// RVA: 0x56734A0 Offset: 0x56734A0 VA: 0x56734A0
	public void .ctor() { }
}
