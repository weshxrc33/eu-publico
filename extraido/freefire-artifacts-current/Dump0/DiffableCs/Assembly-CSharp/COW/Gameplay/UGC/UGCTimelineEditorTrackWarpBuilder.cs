// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCTimelineEditorTrackWarpBuilder // TypeDefIndex: 33135
{

	// Methods

	// RVA: 0x58900F4 Offset: 0x58900F4 VA: 0x58900F4
	public static void CreateEntityTrackWarp(SceneEditObjectBase target) { }

	// RVA: 0x58918A4 Offset: 0x58918A4 VA: 0x58918A4
	public static void CreateAudioTrackWarpFromResourceSelect() { }

	// RVA: 0x5891A00 Offset: 0x5891A00 VA: 0x5891A00
	public static void CreateNoEntityTrackWarp(GAEAOKPPCHL trackType) { }

	// RVA: 0x588D474 Offset: 0x588D474 VA: 0x588D474
	public static bool TryCreatePropertyTrackWarp(string entityID, int propID, string name, float startTime, float endTime, out UGCTimelineEditorTrackBaseWarp warp) { }

	// RVA: 0x58920E8 Offset: 0x58920E8 VA: 0x58920E8
	public static bool TryCreateSubTrackWarp(GAEAOKPPCHL TrackType, string entityID, string name, string trackValue, float startTime, float endTime, out UGCTimelineEditorTrackBaseWarp warp) { }

	// RVA: 0x5886200 Offset: 0x5886200 VA: 0x5886200
	public static UGCTimelineEditorKeyBase DeserializeKeyClip(GAEAOKPPCHL TrackType, MNMHPMOMHIP eKeyframe, KIBACJOLFED rKeyframe) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33133
{

	// Fields
	public static readonly UGCTimelineEditorTrackWarpBuilder.<>c <>9; // 0x0
	public static Action<string, int> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x589249C Offset: 0x589249C VA: 0x589249C
	private static void .cctor() { }

	// RVA: 0x5892500 Offset: 0x5892500 VA: 0x5892500
	public void .ctor() { }

	// RVA: 0x5892508 Offset: 0x5892508 VA: 0x5892508
	internal void <CreateAudioTrackWarpFromResourceSelect>b__1_0(string resourceName, int itemID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1_0 // TypeDefIndex: 33134
{

	// Fields
	public string resourceName; // 0x10
	public int itemID; // 0x18
	public Predicate<GNLMCDANCJO> <>9__2; // 0x20

	// Methods

	// RVA: 0x58926F0 Offset: 0x58926F0 VA: 0x58926F0
	public void .ctor() { }

	// RVA: 0x58926F8 Offset: 0x58926F8 VA: 0x58926F8
	internal void <CreateAudioTrackWarpFromResourceSelect>b__1(uint tid, bool ret, Object ffRes) { }

	// RVA: 0x5892DC4 Offset: 0x5892DC4 VA: 0x5892DC4
	internal bool <CreateAudioTrackWarpFromResourceSelect>b__2(GNLMCDANCJO x) { }
}
