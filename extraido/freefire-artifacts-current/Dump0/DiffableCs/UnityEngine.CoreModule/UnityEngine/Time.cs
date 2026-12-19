// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Input/TimeManager.h")]
[StaticAccessor("GetTimeManager()")]
public class Time // TypeDefIndex: 42481
{

	// Properties
	[NativeProperty("CurTime")]
	public static float time { get; }
	public static float deltaTime { get; }
	public static float fixedTime { get; }
	public static float unscaledTime { get; }
	public static float unscaledDeltaTime { get; }
	public static float fixedDeltaTime { get; set; }
	public static float maximumDeltaTime { get; set; }
	public static float timeScale { get; set; }
	public static int frameCount { get; }
	[NativeProperty("Realtime")]
	public static float realtimeSinceStartup { get; }
	[NativeProperty("Realtime")]
	public static double realtimeSinceStartupAsDouble { get; }

	// Methods

	// RVA: 0x8DA6C5C Offset: 0x8DA6C5C VA: 0x8DA6C5C
	public static float get_time() { }

	// RVA: 0x8DA6C9C Offset: 0x8DA6C9C VA: 0x8DA6C9C
	public static float get_deltaTime() { }

	// RVA: 0x8DA6CDC Offset: 0x8DA6CDC VA: 0x8DA6CDC
	public static float get_fixedTime() { }

	// RVA: 0x8DA6D1C Offset: 0x8DA6D1C VA: 0x8DA6D1C
	public static float get_unscaledTime() { }

	// RVA: 0x8DA6D5C Offset: 0x8DA6D5C VA: 0x8DA6D5C
	public static float get_unscaledDeltaTime() { }

	// RVA: 0x8DA6D9C Offset: 0x8DA6D9C VA: 0x8DA6D9C
	public static float get_fixedDeltaTime() { }

	// RVA: 0x8DA6DDC Offset: 0x8DA6DDC VA: 0x8DA6DDC
	public static void set_fixedDeltaTime(float value) { }

	// RVA: 0x8DA6E30 Offset: 0x8DA6E30 VA: 0x8DA6E30
	public static float get_maximumDeltaTime() { }

	// RVA: 0x8DA6E70 Offset: 0x8DA6E70 VA: 0x8DA6E70
	public static void set_maximumDeltaTime(float value) { }

	// RVA: 0x8DA6EC4 Offset: 0x8DA6EC4 VA: 0x8DA6EC4
	public static float get_timeScale() { }

	// RVA: 0x8DA6F04 Offset: 0x8DA6F04 VA: 0x8DA6F04
	public static void set_timeScale(float value) { }

	// RVA: 0x8DA6F58 Offset: 0x8DA6F58 VA: 0x8DA6F58
	public static int get_frameCount() { }

	// RVA: 0x8DA5150 Offset: 0x8DA5150 VA: 0x8DA5150
	public static float get_realtimeSinceStartup() { }

	// RVA: 0x8DA6F98 Offset: 0x8DA6F98 VA: 0x8DA6F98
	public static double get_realtimeSinceStartupAsDouble() { }
}
