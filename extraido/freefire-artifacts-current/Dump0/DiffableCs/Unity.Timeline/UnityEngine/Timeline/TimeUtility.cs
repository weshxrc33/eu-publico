// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal static class TimeUtility // TypeDefIndex: 43693
{

	// Fields
	public static readonly double kTimeEpsilon; // 0x0
	public static readonly double kFrameRateEpsilon; // 0x8
	public static readonly double k_MaxTimelineDurationInSeconds; // 0x10
	public static readonly double kFrameRateRounding; // 0x18

	// Methods

	// RVA: 0x8D04790 Offset: 0x8D04790 VA: 0x8D04790
	private static void ValidateFrameRate(double frameRate) { }

	// RVA: 0x8D04864 Offset: 0x8D04864 VA: 0x8D04864
	public static int ToFrames(double time, double frameRate) { }

	// RVA: 0x8D04AA8 Offset: 0x8D04AA8 VA: 0x8D04AA8
	public static double ToExactFrames(double time, double frameRate) { }

	// RVA: 0x8D04B14 Offset: 0x8D04B14 VA: 0x8D04B14
	public static double FromFrames(int frames, double frameRate) { }

	// RVA: 0x8D04B8C Offset: 0x8D04B8C VA: 0x8D04B8C
	public static double FromFrames(double frames, double frameRate) { }

	// RVA: 0x8D04BF8 Offset: 0x8D04BF8 VA: 0x8D04BF8
	public static bool OnFrameBoundary(double time, double frameRate) { }

	// RVA: 0x8D049FC Offset: 0x8D049FC VA: 0x8D049FC
	public static double GetEpsilon(double time, double frameRate) { }

	// RVA: 0x8D04ED0 Offset: 0x8D04ED0 VA: 0x8D04ED0
	public static int PreviousFrame(double time, double frameRate) { }

	// RVA: 0x8D04F70 Offset: 0x8D04F70 VA: 0x8D04F70
	public static int NextFrame(double time, double frameRate) { }

	// RVA: 0x8D04FE0 Offset: 0x8D04FE0 VA: 0x8D04FE0
	public static double PreviousFrameTime(double time, double frameRate) { }

	// RVA: 0x8D05130 Offset: 0x8D05130 VA: 0x8D05130
	public static double NextFrameTime(double time, double frameRate) { }

	// RVA: 0x8D04D1C Offset: 0x8D04D1C VA: 0x8D04D1C
	public static bool OnFrameBoundary(double time, double frameRate, double epsilon) { }

	// RVA: 0x8D05244 Offset: 0x8D05244 VA: 0x8D05244
	public static double RoundToFrame(double time, double frameRate) { }

	// RVA: 0x8D05350 Offset: 0x8D05350 VA: 0x8D05350
	public static string TimeAsFrames(double timeValue, double frameRate, string format = "F2") { }

	// RVA: 0x8D05490 Offset: 0x8D05490 VA: 0x8D05490
	public static string TimeAsTimeCode(double timeValue, double frameRate, string format = "F2") { }

	// RVA: 0x8D05990 Offset: 0x8D05990 VA: 0x8D05990
	public static double ParseTimeCode(string timeCode, double frameRate, double defaultValue) { }

	// RVA: 0x8D05FC4 Offset: 0x8D05FC4 VA: 0x8D05FC4
	public static double ParseTimeSeconds(string timeCode, double frameRate, double defaultValue) { }

	// RVA: 0x8D06390 Offset: 0x8D06390 VA: 0x8D06390
	public static double GetAnimationClipLength(AnimationClip clip) { }

	// RVA: 0x8D05EE8 Offset: 0x8D05EE8 VA: 0x8D05EE8
	private static string RemoveChar(string str, Func<char, bool> charToRemoveFunc) { }

	// RVA: 0x8D06538 Offset: 0x8D06538 VA: 0x8D06538
	public static FrameRate GetClosestFrameRate(double frameRate) { }

	// RVA: 0x8D06630 Offset: 0x8D06630 VA: 0x8D06630
	public static FrameRate ToFrameRate(StandardFrameRates enumValue) { }

	// RVA: 0x8D06800 Offset: 0x8D06800 VA: 0x8D06800
	internal static bool ToStandardFrameRate(FrameRate rate, out StandardFrameRates standard) { }

	// RVA: 0x8D06B78 Offset: 0x8D06B78 VA: 0x8D06B78
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43692
{

	// Fields
	public static readonly TimeUtility.<>c <>9; // 0x0
	public static Func<char, bool> <>9__19_0; // 0x8
	public static Func<char, bool> <>9__19_1; // 0x10
	public static Func<char, bool> <>9__20_0; // 0x18

	// Methods

	// RVA: 0x8D06BD4 Offset: 0x8D06BD4 VA: 0x8D06BD4
	private static void .cctor() { }

	// RVA: 0x8D06C38 Offset: 0x8D06C38 VA: 0x8D06C38
	public void .ctor() { }

	// RVA: 0x8D06C40 Offset: 0x8D06C40 VA: 0x8D06C40
	internal bool <ParseTimeCode>b__19_0(char c) { }

	// RVA: 0x8D06CC8 Offset: 0x8D06CC8 VA: 0x8D06CC8
	internal bool <ParseTimeCode>b__19_1(char c) { }

	// RVA: 0x8D06CDC Offset: 0x8D06CDC VA: 0x8D06CDC
	internal bool <ParseTimeSeconds>b__20_0(char c) { }
}
