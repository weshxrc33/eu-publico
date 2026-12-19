// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
[Extension]
public static class UnityVectorExtensions // TypeDefIndex: 1519
{

	// Fields
	public const float Epsilon = 0.0001;

	// Methods

	[Extension]
	// RVA: 0x20F9488 Offset: 0x20F9488 VA: 0x20F9488
	public static float ClosestPointOnSegment(Vector3 p, Vector3 s0, Vector3 s1) { }

	[Extension]
	// RVA: 0x2101304 Offset: 0x2101304 VA: 0x2101304
	public static float ClosestPointOnSegment(Vector2 p, Vector2 s0, Vector2 s1) { }

	[Extension]
	// RVA: 0x20EEDBC Offset: 0x20EEDBC VA: 0x20EEDBC
	public static Vector3 ProjectOntoPlane(Vector3 vector, Vector3 planeNormal) { }

	[Extension]
	// RVA: 0x2101368 Offset: 0x2101368 VA: 0x2101368
	public static Vector3 Abs(Vector3 v) { }

	[Extension]
	// RVA: 0x20EEA18 Offset: 0x20EEA18 VA: 0x20EEA18
	public static bool AlmostZero(Vector3 v) { }

	// RVA: 0x2101378 Offset: 0x2101378 VA: 0x2101378
	public static float Angle(Vector3 v1, Vector3 v2) { }

	// RVA: 0x21015EC Offset: 0x21015EC VA: 0x21015EC
	public static float SignedAngle(Vector3 v1, Vector3 v2, Vector3 up) { }
}
