// Dll : UnityEngine.Physics2DModule.dll
// Namespace: UnityEngine
[RequireComponent]
[NativeHeader(divideByZeroDelegate = , ioDelegate = , m_LerpBeginAnimColor = , invalidCastDelegate = , <SlideNumber>k__BackingField = , TrainMoveRoot = , Center = , arithmeticDelegate = , circles = , swigCPtr = , SphereRegions = , arithmeticDelegate = , divideByZeroDelegate = , <Name>k__BackingField = , popMaterialCount = , )]
public sealed class Rigidbody2D : Component // TypeDefIndex: 44397
{

	// Properties
	public Vector2 position { set; }
	public float rotation { set; }
	public float gravityScale { set; }
	public RigidbodyType2D bodyType { set; }
	public bool isKinematic { set; }

	// Methods

	// RVA: 0x8E108C0 Offset: 0x8E108C0 VA: 0x8E108C0
	public void set_position(Vector2 value) { }

	// RVA: 0x8E10994 Offset: 0x8E10994 VA: 0x8E10994
	public void set_rotation(float value) { }

	// RVA: 0x8E109F8 Offset: 0x8E109F8 VA: 0x8E109F8
	public void MovePosition(Vector2 position) { }

	// RVA: 0x8E10ACC Offset: 0x8E10ACC VA: 0x8E10ACC
	public void set_gravityScale(float value) { }

	[NativeMethod("SetBodyType_Binding")]
	// RVA: 0x8E10B30 Offset: 0x8E10B30 VA: 0x8E10B30
	public void set_bodyType(RigidbodyType2D value) { }

	// RVA: 0x8E10B94 Offset: 0x8E10B94 VA: 0x8E10B94
	public void set_isKinematic(bool value) { }

	// RVA: 0x8E10C00 Offset: 0x8E10C00 VA: 0x8E10C00
	public void .ctor() { }

	// RVA: 0x8E10930 Offset: 0x8E10930 VA: 0x8E10930
	private void set_position_Injected(ref Vector2 value) { }

	// RVA: 0x8E10A68 Offset: 0x8E10A68 VA: 0x8E10A68
	private void MovePosition_Injected(ref Vector2 position) { }
}
