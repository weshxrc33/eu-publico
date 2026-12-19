// Dll : Assembly-CSharp.dll
// Namespace: 
internal class TransformRotater // TypeDefIndex: 254
{

	// Fields
	public Transform Root; // 0x10
	public Transform RotX; // 0x18
	public Transform RotY; // 0x20
	public Transform RotZ; // 0x28
	public Transform Center; // 0x30
	public TransformRotaterAngleCalculator AngleCalculator; // 0x38
	private Vector3 m_CurrentRotAngles; // 0x40
	private Vector3 m_CurrentLocalDir; // 0x4C
	private Matrix4x4 m_ToLocal; // 0x58

	// Methods

	// RVA: 0x1567350 Offset: 0x1567350 VA: 0x1567350
	public void Init(bool reset) { }

	// RVA: 0x1567828 Offset: 0x1567828 VA: 0x1567828
	private bool NeedUpdate(Transform tr, float current, float val) { }

	// RVA: 0x1567444 Offset: 0x1567444 VA: 0x1567444
	public bool RotateToEular(float x, float y, float z) { }

	// RVA: 0x156794C Offset: 0x156794C VA: 0x156794C
	public bool RotateToDir(Vector3 targetPoint, float maxAngles = 360) { }

	// RVA: 0x1567AD0 Offset: 0x1567AD0 VA: 0x1567AD0
	public void .ctor() { }
}
