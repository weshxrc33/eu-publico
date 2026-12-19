// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class EffectMovement : MonoBehaviour // TypeDefIndex: 38721
{

	// Fields
	private Vector3 m_StartPoint; // 0x20
	private Vector3 m_ControlPoint; // 0x2C
	private Vector3 m_EndPoint; // 0x38
	private float m_StartTime; // 0x44
	private float m_DurationTime; // 0x48
	private bool m_NeedAutoDestroy; // 0x4C
	private bool m_EndOfMove; // 0x4D
	private bool m_TowardX; // 0x4E
	private EasingType m_EasingType; // 0x50
	private ReusableObject m_OwnedResuable; // 0x58
	public float DurationTime; // 0x60

	// Methods

	// RVA: 0x7123550 Offset: 0x7123550 VA: 0x7123550
	private void Start() { }

	// RVA: 0x71235B4 Offset: 0x71235B4 VA: 0x71235B4
	public bool IsEndMove() { }

	// RVA: 0x71235BC Offset: 0x71235BC VA: 0x71235BC
	public void Init(Vector3 start_point, Vector3 end_point, Vector3 control_point, float time, bool need_auto_recycle, bool towardX = false, EasingType easingType = 0) { }

	// RVA: 0x71236CC Offset: 0x71236CC VA: 0x71236CC
	private float ApplyEasing(float t) { }

	// RVA: 0x7123794 Offset: 0x7123794 VA: 0x7123794
	private Vector3 GetPosByBezierCurve(float rate) { }

	// RVA: 0x7123808 Offset: 0x7123808 VA: 0x7123808
	private void Update() { }

	// RVA: 0x7123B14 Offset: 0x7123B14 VA: 0x7123B14
	public void .ctor() { }
}
