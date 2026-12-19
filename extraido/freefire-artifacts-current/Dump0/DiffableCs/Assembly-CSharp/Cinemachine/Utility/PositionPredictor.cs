// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
public class PositionPredictor // TypeDefIndex: 1514
{

	// Fields
	private Vector3 m_Position; // 0x10
	private GaussianWindow1D_Vector3 m_Velocity; // 0x20
	private GaussianWindow1D_Vector3 m_Accel; // 0x28
	private float mLastVelAddedTime; // 0x30
	private const float kSmoothingDefault = 10;
	private float mSmoothing; // 0x34

	// Properties
	public float Smoothing { get; set; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x20FF2A0 Offset: 0x20FF2A0 VA: 0x20FF2A0
	public float get_Smoothing() { }

	// RVA: 0x20FF2A8 Offset: 0x20FF2A8 VA: 0x20FF2A8
	public void set_Smoothing(float value) { }

	// RVA: 0x20FF44C Offset: 0x20FF44C VA: 0x20FF44C
	public bool get_IsEmpty() { }

	// RVA: 0x20FF4A0 Offset: 0x20FF4A0 VA: 0x20FF4A0
	public void ApplyTransformDelta(Vector3 positionDelta) { }

	// RVA: 0x20FF4C0 Offset: 0x20FF4C0 VA: 0x20FF4C0
	public void Reset() { }

	// RVA: 0x20FF524 Offset: 0x20FF524 VA: 0x20FF524
	public void AddPosition(Vector3 pos, float deltaTime, float lookaheadTime) { }

	// RVA: 0x20FF884 Offset: 0x20FF884 VA: 0x20FF884
	public Vector3 PredictPositionDelta(float lookaheadTime) { }

	// RVA: 0x20FFA18 Offset: 0x20FFA18 VA: 0x20FFA18
	public void .ctor() { }
}
