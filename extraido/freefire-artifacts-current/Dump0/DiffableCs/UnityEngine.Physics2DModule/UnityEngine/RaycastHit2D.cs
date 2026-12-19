// Dll : UnityEngine.Physics2DModule.dll
// Namespace: UnityEngine
[NativeClass("RaycastHit2D", "struct RaycastHit2D;")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeHeader("Runtime/Interfaces/IPhysics2D.h")]
public struct RaycastHit2D // TypeDefIndex: 44396
{

	// Fields
	[NativeName("centroid")]
	private Vector2 m_Centroid; // 0x0
	[NativeName("point")]
	private Vector2 m_Point; // 0x8
	[NativeName("normal")]
	private Vector2 m_Normal; // 0x10
	[NativeName("distance")]
	private float m_Distance; // 0x18
	[NativeName("fraction")]
	private float m_Fraction; // 0x1C
	[NativeName("collider")]
	private int m_Collider; // 0x20
}
