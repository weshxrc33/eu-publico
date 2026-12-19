// Dll : UnityEngine.VehiclesModule.dll
// Namespace: UnityEngine
[NativeHeader("PhysicsScriptingClasses.h")]
[NativeHeader("Modules/Vehicles/WheelCollider.h")]
public class WheelCollider : Collider // TypeDefIndex: 44534
{

	// Properties
	public Vector3 center { get; }
	public float radius { get; set; }
	public float suspensionDistance { get; }
	public float forceAppPointDistance { get; set; }
	public float wheelDampingRate { set; }
	public WheelFrictionCurve forwardFriction { get; }
	public WheelFrictionCurve sidewaysFriction { get; set; }
	public float motorTorque { get; set; }
	public float brakeTorque { get; set; }
	public float steerAngle { get; set; }
	public bool isGrounded { get; }
	public float rpm { get; }

	// Methods

	// RVA: 0x8E3D7CC Offset: 0x8E3D7CC VA: 0x8E3D7CC
	public Vector3 get_center() { }

	// RVA: 0x8E3D894 Offset: 0x8E3D894 VA: 0x8E3D894
	public float get_radius() { }

	// RVA: 0x8E3D8E4 Offset: 0x8E3D8E4 VA: 0x8E3D8E4
	public void set_radius(float value) { }

	// RVA: 0x8E3D948 Offset: 0x8E3D948 VA: 0x8E3D948
	public float get_suspensionDistance() { }

	// RVA: 0x8E3D998 Offset: 0x8E3D998 VA: 0x8E3D998
	public float get_forceAppPointDistance() { }

	// RVA: 0x8E3D9E8 Offset: 0x8E3D9E8 VA: 0x8E3D9E8
	public void set_forceAppPointDistance(float value) { }

	// RVA: 0x8E3DA4C Offset: 0x8E3DA4C VA: 0x8E3DA4C
	public void set_wheelDampingRate(float value) { }

	// RVA: 0x8E3DAB0 Offset: 0x8E3DAB0 VA: 0x8E3DAB0
	public WheelFrictionCurve get_forwardFriction() { }

	// RVA: 0x8E3DB8C Offset: 0x8E3DB8C VA: 0x8E3DB8C
	public WheelFrictionCurve get_sidewaysFriction() { }

	// RVA: 0x8E3DC68 Offset: 0x8E3DC68 VA: 0x8E3DC68
	public void set_sidewaysFriction(WheelFrictionCurve value) { }

	// RVA: 0x8E3DD30 Offset: 0x8E3DD30 VA: 0x8E3DD30
	public float get_motorTorque() { }

	// RVA: 0x8E3DD80 Offset: 0x8E3DD80 VA: 0x8E3DD80
	public void set_motorTorque(float value) { }

	// RVA: 0x8E3DDE4 Offset: 0x8E3DDE4 VA: 0x8E3DDE4
	public float get_brakeTorque() { }

	// RVA: 0x8E3DE34 Offset: 0x8E3DE34 VA: 0x8E3DE34
	public void set_brakeTorque(float value) { }

	// RVA: 0x8E3DE98 Offset: 0x8E3DE98 VA: 0x8E3DE98
	public float get_steerAngle() { }

	// RVA: 0x8E3DEE8 Offset: 0x8E3DEE8 VA: 0x8E3DEE8
	public void set_steerAngle(float value) { }

	[NativeName("IsGrounded")]
	// RVA: 0x8E3DF4C Offset: 0x8E3DF4C VA: 0x8E3DF4C
	public bool get_isGrounded() { }

	// RVA: 0x8E3DF9C Offset: 0x8E3DF9C VA: 0x8E3DF9C
	public float get_rpm() { }

	// RVA: 0x8E3DFEC Offset: 0x8E3DFEC VA: 0x8E3DFEC
	public void GetWorldPose(out Vector3 pos, out Quaternion quat) { }

	// RVA: 0x8E3E058 Offset: 0x8E3E058 VA: 0x8E3E058
	public bool GetGroundHit(out WheelHit hit) { }

	// RVA: 0x8E3D830 Offset: 0x8E3D830 VA: 0x8E3D830
	private void get_center_Injected(out Vector3 ret) { }

	// RVA: 0x8E3DB28 Offset: 0x8E3DB28 VA: 0x8E3DB28
	private void get_forwardFriction_Injected(out WheelFrictionCurve ret) { }

	// RVA: 0x8E3DC04 Offset: 0x8E3DC04 VA: 0x8E3DC04
	private void get_sidewaysFriction_Injected(out WheelFrictionCurve ret) { }

	// RVA: 0x8E3DCCC Offset: 0x8E3DCCC VA: 0x8E3DCCC
	private void set_sidewaysFriction_Injected(ref WheelFrictionCurve value) { }
}
