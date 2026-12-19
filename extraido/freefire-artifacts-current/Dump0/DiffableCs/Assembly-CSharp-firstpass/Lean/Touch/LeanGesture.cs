// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Lean.Touch
public static class LeanGesture // TypeDefIndex: 42099
{

	// Methods

	// RVA: 0x1475AE4 Offset: 0x1475AE4 VA: 0x1475AE4
	public static Vector2 GetScreenCenter() { }

	// RVA: 0x1475B58 Offset: 0x1475B58 VA: 0x1475B58
	public static Vector2 GetScreenCenter(List<LeanFinger> fingers) { }

	// RVA: 0x1475B80 Offset: 0x1475B80 VA: 0x1475B80
	public static bool TryGetScreenCenter(List<LeanFinger> fingers, ref Vector2 center) { }

	// RVA: 0x1475CA0 Offset: 0x1475CA0 VA: 0x1475CA0
	public static Vector2 GetLastScreenCenter() { }

	// RVA: 0x1475D14 Offset: 0x1475D14 VA: 0x1475D14
	public static Vector2 GetLastScreenCenter(List<LeanFinger> fingers) { }

	// RVA: 0x1475D3C Offset: 0x1475D3C VA: 0x1475D3C
	public static bool TryGetLastScreenCenter(List<LeanFinger> fingers, ref Vector2 center) { }

	// RVA: 0x1475E5C Offset: 0x1475E5C VA: 0x1475E5C
	public static Vector2 GetScreenDelta() { }

	// RVA: 0x1475ED0 Offset: 0x1475ED0 VA: 0x1475ED0
	public static Vector2 GetScreenDelta(List<LeanFinger> fingers) { }

	// RVA: 0x1475EF8 Offset: 0x1475EF8 VA: 0x1475EF8
	public static bool TryGetScreenDelta(List<LeanFinger> fingers, ref Vector2 delta) { }

	// RVA: 0x1476020 Offset: 0x1476020 VA: 0x1476020
	public static Vector2 GetScaledDelta() { }

	// RVA: 0x1476100 Offset: 0x1476100 VA: 0x1476100
	public static Vector2 GetScaledDelta(List<LeanFinger> fingers) { }

	// RVA: 0x1476194 Offset: 0x1476194 VA: 0x1476194
	public static bool TryGetScaledDelta(List<LeanFinger> fingers, ref Vector2 delta) { }

	// RVA: 0x1476248 Offset: 0x1476248 VA: 0x1476248
	public static Vector3 GetWorldDelta(float distance, Camera camera) { }

	// RVA: 0x14762E4 Offset: 0x14762E4 VA: 0x14762E4
	public static Vector3 GetWorldDelta(List<LeanFinger> fingers, float distance, Camera camera) { }

	// RVA: 0x1476318 Offset: 0x1476318 VA: 0x1476318
	public static bool TryGetWorldDelta(List<LeanFinger> fingers, float distance, ref Vector3 delta, Camera camera) { }

	// RVA: 0x14764B8 Offset: 0x14764B8 VA: 0x14764B8
	public static float GetScreenDistance() { }

	// RVA: 0x147654C Offset: 0x147654C VA: 0x147654C
	public static float GetScreenDistance(List<LeanFinger> fingers) { }

	// RVA: 0x14766E4 Offset: 0x14766E4 VA: 0x14766E4
	public static float GetScreenDistance(List<LeanFinger> fingers, Vector2 center) { }

	// RVA: 0x147659C Offset: 0x147659C VA: 0x147659C
	public static bool TryGetScreenDistance(List<LeanFinger> fingers, Vector2 center, ref float distance) { }

	// RVA: 0x147670C Offset: 0x147670C VA: 0x147670C
	public static float GetScaledDistance() { }

	// RVA: 0x1476804 Offset: 0x1476804 VA: 0x1476804
	public static float GetScaledDistance(List<LeanFinger> fingers) { }

	// RVA: 0x14768A0 Offset: 0x14768A0 VA: 0x14768A0
	public static float GetScaledDistance(List<LeanFinger> fingers, Vector2 center) { }

	// RVA: 0x147693C Offset: 0x147693C VA: 0x147693C
	public static bool TryGetScaledDistance(List<LeanFinger> fingers, Vector2 center, ref float distance) { }

	// RVA: 0x1476A00 Offset: 0x1476A00 VA: 0x1476A00
	public static float GetLastScreenDistance() { }

	// RVA: 0x1476A94 Offset: 0x1476A94 VA: 0x1476A94
	public static float GetLastScreenDistance(List<LeanFinger> fingers) { }

	// RVA: 0x1476C2C Offset: 0x1476C2C VA: 0x1476C2C
	public static float GetLastScreenDistance(List<LeanFinger> fingers, Vector2 center) { }

	// RVA: 0x1476AE4 Offset: 0x1476AE4 VA: 0x1476AE4
	public static bool TryGetLastScreenDistance(List<LeanFinger> fingers, Vector2 center, ref float distance) { }

	// RVA: 0x1476C54 Offset: 0x1476C54 VA: 0x1476C54
	public static float GetLastScaledDistance() { }

	// RVA: 0x1476D4C Offset: 0x1476D4C VA: 0x1476D4C
	public static float GetLastScaledDistance(List<LeanFinger> fingers) { }

	// RVA: 0x1476DE8 Offset: 0x1476DE8 VA: 0x1476DE8
	public static float GetLastScaledDistance(List<LeanFinger> fingers, Vector2 center) { }

	// RVA: 0x1476E84 Offset: 0x1476E84 VA: 0x1476E84
	public static bool TryGetLastScaledDistance(List<LeanFinger> fingers, Vector2 center, ref float distance) { }

	// RVA: 0x1476F48 Offset: 0x1476F48 VA: 0x1476F48
	public static float GetPinchScale(float wheelSensitivity = 0) { }

	// RVA: 0x1476FB4 Offset: 0x1476FB4 VA: 0x1476FB4
	public static float GetPinchScale(List<LeanFinger> fingers, float wheelSensitivity = 0) { }

	// RVA: 0x1477090 Offset: 0x1477090 VA: 0x1477090
	public static bool TryGetPinchScale(List<LeanFinger> fingers, Vector2 center, Vector2 lastCenter, ref float scale, float wheelSensitivity = 0) { }

	// RVA: 0x1477164 Offset: 0x1477164 VA: 0x1477164
	public static float GetPinchRatio(float wheelSensitivity = 0) { }

	// RVA: 0x14771D0 Offset: 0x14771D0 VA: 0x14771D0
	public static float GetPinchRatio(List<LeanFinger> fingers, float wheelSensitivity = 0) { }

	// RVA: 0x14772AC Offset: 0x14772AC VA: 0x14772AC
	public static bool TryGetPinchRatio(List<LeanFinger> fingers, Vector2 center, Vector2 lastCenter, ref float ratio, float wheelSensitivity = 0) { }

	// RVA: 0x1477380 Offset: 0x1477380 VA: 0x1477380
	public static float GetTwistDegrees() { }

	// RVA: 0x1477440 Offset: 0x1477440 VA: 0x1477440
	public static float GetTwistDegrees(List<LeanFinger> fingers) { }

	// RVA: 0x1477528 Offset: 0x1477528 VA: 0x1477528
	public static float GetTwistDegrees(List<LeanFinger> fingers, Vector2 center, Vector2 lastCenter) { }

	// RVA: 0x1477588 Offset: 0x1477588 VA: 0x1477588
	public static bool TryGetTwistDegrees(List<LeanFinger> fingers, Vector2 center, Vector2 lastCenter, ref float degrees) { }

	// RVA: 0x1477750 Offset: 0x1477750 VA: 0x1477750
	public static float GetTwistRadians() { }

	// RVA: 0x14774BC Offset: 0x14774BC VA: 0x14774BC
	public static float GetTwistRadians(List<LeanFinger> fingers) { }

	// RVA: 0x1477560 Offset: 0x1477560 VA: 0x1477560
	public static float GetTwistRadians(List<LeanFinger> fingers, Vector2 center, Vector2 lastCenter) { }

	// RVA: 0x14775C4 Offset: 0x14775C4 VA: 0x14775C4
	public static bool TryGetTwistRadians(List<LeanFinger> fingers, Vector2 center, Vector2 lastCenter, ref float radians) { }
}
