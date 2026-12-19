// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class FullScreenAdapter : MonoBehaviour // TypeDefIndex: 49
{

	// Fields
	public Camera cam; // 0x20
	public FullScreenAdapter.AdaptType adaptType; // 0x28
	public float zDis; // 0x2C
	public Vector2 scale; // 0x30
	public Vector2 offset; // 0x38
	public bool isLocked; // 0x40
	private float m_lastFOV; // 0x44
	private float m_lastAspect; // 0x48
	private bool isInit; // 0x4C
	private Vector2 m_orginalScale; // 0x50
	private float m_orginalFOV; // 0x58
	private const float m_orginalAspect = 1.7777778;
	private Mesh m_planeMesh; // 0x60

	// Methods

	// RVA: 0x1541414 Offset: 0x1541414 VA: 0x1541414
	private void Init() { }

	// RVA: 0x15419A0 Offset: 0x15419A0 VA: 0x15419A0
	private void OnEnable() { }

	// RVA: 0x15419A4 Offset: 0x15419A4 VA: 0x15419A4
	private void OnDisable() { }

	// RVA: 0x15419B4 Offset: 0x15419B4 VA: 0x15419B4
	private void OnDestroy() { }

	// RVA: 0x15419C0 Offset: 0x15419C0 VA: 0x15419C0
	private void LateUpdate() { }

	// RVA: 0x1541550 Offset: 0x1541550 VA: 0x1541550
	public void AdaptCamera() { }

	// RVA: 0x1541B08 Offset: 0x1541B08 VA: 0x1541B08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AdaptType // TypeDefIndex: 48
{

	// Fields
	public int value__; // 0x0
	public const FullScreenAdapter.AdaptType Stretch = 0;
	public const FullScreenAdapter.AdaptType Fit = 1;
}
