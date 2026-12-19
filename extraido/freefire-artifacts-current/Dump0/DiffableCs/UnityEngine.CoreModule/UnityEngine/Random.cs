// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Random/Random.bindings.h")]
public static class Random // TypeDefIndex: 42400
{

	// Properties
	public static float value { get; }
	public static Vector3 insideUnitSphere { get; }
	public static Vector2 insideUnitCircle { get; }
	public static Vector3 onUnitSphere { get; }

	// Methods

	[StaticAccessor("GetScriptingRand()")]
	[NativeMethod(IntermediateScriptingStructName = )]
	// RVA: 0x8D96E3C Offset: 0x8D96E3C VA: 0x8D96E3C
	public static void InitState(int seed) { }

	[FreeFunction]
	// RVA: 0x8D96E8C Offset: 0x8D96E8C VA: 0x8D96E8C
	public static float Range(float minInclusive, float maxInclusive) { }

	// RVA: 0x8D96EE8 Offset: 0x8D96EE8 VA: 0x8D96EE8
	public static int Range(int minInclusive, int maxExclusive) { }

	[FreeFunction]
	// RVA: 0x8D96F4C Offset: 0x8D96F4C VA: 0x8D96F4C
	private static int RandomRangeInt(int minInclusive, int maxExclusive) { }

	[FreeFunction]
	// RVA: 0x8D96FB0 Offset: 0x8D96FB0 VA: 0x8D96FB0
	public static float get_value() { }

	[FreeFunction]
	// RVA: 0x8D96FF0 Offset: 0x8D96FF0 VA: 0x8D96FF0
	public static Vector3 get_insideUnitSphere() { }

	[FreeFunction]
	// RVA: 0x8D97098 Offset: 0x8D97098 VA: 0x8D97098
	private static void GetRandomUnitCircle(out Vector2 output) { }

	// RVA: 0x8D970E8 Offset: 0x8D970E8 VA: 0x8D970E8
	public static Vector2 get_insideUnitCircle() { }

	[FreeFunction]
	// RVA: 0x8D97138 Offset: 0x8D97138 VA: 0x8D97138
	public static Vector3 get_onUnitSphere() { }

	// RVA: 0x8D971E0 Offset: 0x8D971E0 VA: 0x8D971E0
	public static Color ColorHSV() { }

	// RVA: 0x8D97204 Offset: 0x8D97204 VA: 0x8D97204
	public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax, float alphaMin, float alphaMax) { }

	// RVA: 0x8D97048 Offset: 0x8D97048 VA: 0x8D97048
	private static void get_insideUnitSphere_Injected(out Vector3 ret) { }

	// RVA: 0x8D97190 Offset: 0x8D97190 VA: 0x8D97190
	private static void get_onUnitSphere_Injected(out Vector3 ret) { }
}
