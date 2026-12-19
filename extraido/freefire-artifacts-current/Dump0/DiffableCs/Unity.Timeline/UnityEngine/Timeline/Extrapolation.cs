// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[Extension]
internal static class Extrapolation // TypeDefIndex: 43681
{

	// Fields
	internal static readonly double kMinExtrapolationTime; // 0x0

	// Methods

	[Extension]
	// RVA: 0x8D01FEC Offset: 0x8D01FEC VA: 0x8D01FEC
	internal static void CalculateExtrapolationTimes(TrackAsset asset) { }

	// RVA: 0x8D023EC Offset: 0x8D023EC VA: 0x8D023EC
	private static TimelineClip[] SortClipsByStartTime(TimelineClip[] clips) { }

	// RVA: 0x8D02550 Offset: 0x8D02550 VA: 0x8D02550
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43680
{

	// Fields
	public static readonly Extrapolation.<>c <>9; // 0x0
	public static Comparison<TimelineClip> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x8D025DC Offset: 0x8D025DC VA: 0x8D025DC
	private static void .cctor() { }

	// RVA: 0x8D02640 Offset: 0x8D02640 VA: 0x8D02640
	public void .ctor() { }

	// RVA: 0x8D02648 Offset: 0x8D02648 VA: 0x8D02648
	internal int <SortClipsByStartTime>b__2_0(TimelineClip clip1, TimelineClip clip2) { }
}
