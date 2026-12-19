// Dll : UnityEngine.VehiclesModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Vehicles/WheelCollider.h")]
public struct WheelHit // TypeDefIndex: 44533
{

	// Fields
	[NativeName("point")]
	private Vector3 m_Point; // 0x0
	[NativeName("normal")]
	private Vector3 m_Normal; // 0xC
	[NativeName("forwardDir")]
	private Vector3 m_ForwardDir; // 0x18
	[NativeName("sidewaysDir")]
	private Vector3 m_SidewaysDir; // 0x24
	[NativeName("force")]
	private float m_Force; // 0x30
	[NativeName("forwardSlip")]
	private float m_ForwardSlip; // 0x34
	[NativeName("sidewaysSlip")]
	private float m_SidewaysSlip; // 0x38
	[NativeName("collider")]
	private Collider m_Collider; // 0x40

	// Properties
	public Vector3 point { get; }
	public Vector3 normal { get; }
	public float force { get; }
	public float forwardSlip { get; }
	public float sidewaysSlip { get; }

	// Methods

	// RVA: 0x8E3D76C Offset: 0x8E3D76C VA: 0x8E3D76C
	public Vector3 get_point() { }

	// RVA: 0x8E3D784 Offset: 0x8E3D784 VA: 0x8E3D784
	public Vector3 get_normal() { }

	// RVA: 0x8E3D79C Offset: 0x8E3D79C VA: 0x8E3D79C
	public float get_force() { }

	// RVA: 0x8E3D7AC Offset: 0x8E3D7AC VA: 0x8E3D7AC
	public float get_forwardSlip() { }

	// RVA: 0x8E3D7BC Offset: 0x8E3D7BC VA: 0x8E3D7BC
	public float get_sidewaysSlip() { }
}
