// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Extension]
public static class MathUnity // TypeDefIndex: 38839
{

	// Fields
	public const float EPSILON = 0.00001;
	public const float RAD0 = 0;
	public const float RADHALF = 0.008726646;
	public const float RAD1 = 0.017453292;
	public const float RAD5 = 0.08726646;
	public const float RAD10 = 0.17453292;
	public const float RAD15 = 0.2617994;
	public const float RAD22HALF = 0.3926991;
	public const float RAD30 = 0.5235988;
	public const float RAD45 = 0.7853982;
	public const float RAD60 = 1.0471976;
	public const float RAD90 = 1.5707964;
	public const float RAD120 = 2.0943952;
	public const float RAD135 = 2.3561945;
	public const float RAD180 = 3.1415927;
	public static readonly float FarDistance; // 0x0
	public static Matrix4x4 matrixCaculation; // 0x4
	public static Vector3 Vector3_0; // 0x44
	public static Vector3 Vector3_X; // 0x50
	public static Vector3 Vector3_Y; // 0x5C
	public static Vector3 Vector3_Z; // 0x68
	public static Vector3 Vector3_NX; // 0x74
	public static Vector3 Vector3_NY; // 0x80
	public static Vector3 Vector3_NZ; // 0x8C

	// Methods

	[Extension]
	// RVA: 0x716E37C Offset: 0x716E37C VA: 0x716E37C
	public static bool IsValid(Vector3 v) { }

	[Extension]
	// RVA: 0x716E3BC Offset: 0x716E3BC VA: 0x716E3BC
	public static bool IsValid(Quaternion q) { }

	[Extension]
	// RVA: 0x716E40C Offset: 0x716E40C VA: 0x716E40C
	public static Vector3 TrimNaN(Vector3 self) { }

	[Extension]
	// RVA: 0x716E454 Offset: 0x716E454 VA: 0x716E454
	public static Quaternion TrimNaN(Quaternion self) { }

	// RVA: 0x716E494 Offset: 0x716E494 VA: 0x716E494
	public static Vector3 Vector3ZeroY(Vector3 v) { }

	// RVA: 0x716E49C Offset: 0x716E49C VA: 0x716E49C
	public static Vector3 VectorWithY(Vector3 v, float y) { }

	// RVA: 0x716E4A4 Offset: 0x716E4A4 VA: 0x716E4A4
	public static Vector3 GetDirection2D(Vector3 to, Vector3 from) { }

	// RVA: 0x716E59C Offset: 0x716E59C VA: 0x716E59C
	public static Vector3 GetDirection(Vector3 to, Vector3 from) { }

	// RVA: 0x716E6B0 Offset: 0x716E6B0 VA: 0x716E6B0
	public static float GetDistance2D(Vector3 to, Vector3 from) { }

	// RVA: 0x716E738 Offset: 0x716E738 VA: 0x716E738
	public static float GetDistance2DSqr(Vector3 to, Vector3 from) { }

	// RVA: 0x716E750 Offset: 0x716E750 VA: 0x716E750
	public static float GetDistance(Vector3 to, Vector3 from) { }

	// RVA: 0x716E7F4 Offset: 0x716E7F4 VA: 0x716E7F4
	public static float AngleBetween2DWithSign(Vector3 from, Vector3 to) { }

	// RVA: 0x716E918 Offset: 0x716E918 VA: 0x716E918
	public static bool IsZero(float v, float e = 0.00001) { }

	// RVA: 0x716E928 Offset: 0x716E928 VA: 0x716E928
	public static bool IsZero(Vector3 v, float e = 0.00001) { }

	// RVA: 0x716E954 Offset: 0x716E954 VA: 0x716E954
	public static bool IsEqual(float v1, float v2, float e = 0.00001) { }

	// RVA: 0x716E964 Offset: 0x716E964 VA: 0x716E964
	public static Vector3 GetReflectedVector(Vector3 v, Vector3 n) { }

	// RVA: 0x716EA90 Offset: 0x716EA90 VA: 0x716EA90
	public static float GetFraction(float v) { }

	// RVA: 0x716EAB4 Offset: 0x716EAB4 VA: 0x716EAB4
	public static Vector3 RotateVectorAroundY(Vector3 v, float angle) { }

	// RVA: 0x716E200 Offset: 0x716E200 VA: 0x716E200
	public static Vector3 AngleToVector2D(float angle) { }

	// RVA: 0x716EB40 Offset: 0x716EB40 VA: 0x716EB40
	public static float Vector2DToAngle(Vector3 v) { }

	// RVA: 0x716EBF4 Offset: 0x716EBF4 VA: 0x716EBF4
	public static float NormalizeAngleZeroToTowPI(float angle) { }

	// RVA: 0x716EC50 Offset: 0x716EC50 VA: 0x716EC50
	public static float NormalizeAngleNegPIToPI(float angle) { }

	// RVA: 0x716ECC4 Offset: 0x716ECC4 VA: 0x716ECC4
	public static Vector3 TransformDirection(Vector3 f, Vector3 d) { }

	// RVA: 0x716EFD4 Offset: 0x716EFD4 VA: 0x716EFD4
	public static Vector3 TransformPoint(Vector3 f, Vector3 basep, Vector3 p) { }

	// RVA: 0x716F2E8 Offset: 0x716F2E8 VA: 0x716F2E8
	public static float GetSign(float v) { }

	// RVA: 0x716F2FC Offset: 0x716F2FC VA: 0x716F2FC
	public static bool CheckVector3Equals(Vector3 vec1, Vector3 vec2) { }

	// RVA: 0x716F440 Offset: 0x716F440 VA: 0x716F440
	public static bool CheckVector3Equals(Vector3 vec1, Vector3 vec2, float e) { }

	[Extension]
	// RVA: 0x716F540 Offset: 0x716F540 VA: 0x716F540
	public static bool Approximately(Vector3 self, Vector3 other, float e = 0.00001) { }

	[Extension]
	// RVA: 0x716F650 Offset: 0x716F650 VA: 0x716F650
	public static bool ApproximatelyXY(Vector3 self, Vector3 other, float e = 0.00001) { }

	[Extension]
	// RVA: 0x716F728 Offset: 0x716F728 VA: 0x716F728
	public static bool IsInRange(Vector3 self, Vector3 min, Vector3 max) { }

	// RVA: 0x716F75C Offset: 0x716F75C VA: 0x716F75C
	public static bool CheckQuaternionEquals(Quaternion q1, Quaternion q2, float e = 0.00001) { }

	// RVA: 0x716F8A0 Offset: 0x716F8A0 VA: 0x716F8A0
	public static Vector3 Get2BezeirPoint(Vector3 P0, Vector3 P1, Vector3 P2, float t) { }

	// RVA: 0x716F900 Offset: 0x716F900 VA: 0x716F900
	public static Quaternion LookRotation(Vector3 forward) { }

	// RVA: 0x716FAA8 Offset: 0x716FAA8 VA: 0x716FAA8
	public static Quaternion LookRotation(Vector3 forward, Vector3 up) { }

	// RVA: 0x716FC98 Offset: 0x716FC98 VA: 0x716FC98
	public static float RoundTo(float raw, uint precision) { }

	// RVA: 0x716FD68 Offset: 0x716FD68 VA: 0x716FD68
	public static Vector3 RoundVector3F2(Vector3 raw) { }

	// RVA: 0x716FDE4 Offset: 0x716FDE4 VA: 0x716FDE4
	public static Vector3 RoundVector3(Vector3 raw, uint precision) { }

	[Extension]
	// RVA: 0x7170054 Offset: 0x7170054 VA: 0x7170054
	public static Quaternion ToQuaternion(Vector4 v) { }

	[Extension]
	// RVA: 0x7170058 Offset: 0x7170058 VA: 0x7170058
	public static Vector4 ToVector4(Quaternion q) { }

	[Extension]
	// RVA: 0x717005C Offset: 0x717005C VA: 0x717005C
	public static float HorizontalSqrMagnitude(Vector3 self) { }

	[Extension]
	// RVA: 0x717006C Offset: 0x717006C VA: 0x717006C
	public static bool HorizontalEqual(Vector3 self, Vector3 other, float e = 0.00001) { }

	[Extension]
	// RVA: 0x7170144 Offset: 0x7170144 VA: 0x7170144
	public static bool WorldPosIsInCamera(Vector3 self, Camera camera) { }

	[Extension]
	// RVA: 0x717024C Offset: 0x717024C VA: 0x717024C
	public static Nullable<Vector2> WorldPosToUIPos(Vector3 self, Camera worldCamera, Camera uiCamera) { }

	[Extension]
	// RVA: 0x716F640 Offset: 0x716F640 VA: 0x716F640
	public static bool Approximately(float self, float targetValue, float e = 0.00001) { }

	[Extension]
	// RVA: 0x7170490 Offset: 0x7170490 VA: 0x7170490
	public static float SafeDivision(float self, float value, Nullable<float> returnValueWhenNotSafe) { }

	[Extension]
	// RVA: 0x7170530 Offset: 0x7170530 VA: 0x7170530
	public static Vector3 SetYZero(Vector3 self) { }

	[Extension]
	// RVA: 0x7170538 Offset: 0x7170538 VA: 0x7170538
	public static Vector3 AddY(Vector3 self, float y) { }

	[Extension]
	// RVA: 0x7170540 Offset: 0x7170540 VA: 0x7170540
	public static Vector3 AddZ(Vector3 self, float z, bool roundAsAngle = false) { }

	[Extension]
	// RVA: 0x71705B8 Offset: 0x71705B8 VA: 0x71705B8
	public static Vector3 SetXZ(Vector3 self, float x, float z) { }

	[Extension]
	// RVA: 0x71705C4 Offset: 0x71705C4 VA: 0x71705C4
	public static Vector3 SetZ(Vector3 self, float z) { }

	// RVA: 0x71705CC Offset: 0x71705CC VA: 0x71705CC
	private static void .cctor() { }
}
