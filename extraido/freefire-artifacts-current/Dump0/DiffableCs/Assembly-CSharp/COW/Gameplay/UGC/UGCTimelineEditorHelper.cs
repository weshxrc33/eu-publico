// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCTimelineEditorHelper // TypeDefIndex: 33152
{

	// Fields
	private static UGCTimelineEditorContext m_TimelineEditorContext; // 0x0

	// Methods

	// RVA: 0x5899BFC Offset: 0x5899BFC VA: 0x5899BFC
	public static UGCTimelineEditorTrack CreateTrack(GAEAOKPPCHL trackType) { }

	// RVA: 0x5899D94 Offset: 0x5899D94 VA: 0x5899D94
	public static UGCTimelineEditorTrackBaseWarp CreateTrackWarp(GAEAOKPPCHL TrackType) { }

	[IDTag(0)]
	// RVA: 0x5899F30 Offset: 0x5899F30 VA: 0x5899F30
	private static UGCTimelineEditorKeyBase CreateKeyFrame(GAEAOKPPCHL TrackType) { }

	[IDTag(2)]
	// RVA: 0x589A02C Offset: 0x589A02C VA: 0x589A02C
	public static UGCTimelineEditorKeyBase CreateKeyFrame(GAEAOKPPCHL TrackType, KIBACJOLFED frameData) { }

	[IDTag(1)]
	// RVA: 0x589A0C0 Offset: 0x589A0C0 VA: 0x589A0C0
	public static UGCTimelineEditorKeyBase CreateKeyFrame(GAEAOKPPCHL TrackType, float time) { }

	[IDTag(3)]
	// RVA: 0x589A1AC Offset: 0x589A1AC VA: 0x589A1AC
	public static UGCTimelineEditorKeyBase CreateKeyFrame(GAEAOKPPCHL TrackType, MNMHPMOMHIP eKeyframe, KIBACJOLFED rKeyframe) { }

	// RVA: 0x589A284 Offset: 0x589A284 VA: 0x589A284
	public static bool TryCreateTrackData(GAEAOKPPCHL TrackType, string TrackName, int TrackID, out IUGCTimelineEditorTrack track) { }

	// RVA: 0x589A528 Offset: 0x589A528 VA: 0x589A528
	public static IUGCTimelineEditorTrack CreateTrackData(FKJIPCNKEHP trackData, KMNBHOAMJJM editorTrackData) { }

	// RVA: 0x589A5D4 Offset: 0x589A5D4 VA: 0x589A5D4
	public static bool TryGetBindTrackByTypeName(string typeName, out UGCTimelineEditTracksConfig cfg) { }

	// RVA: 0x589A6E0 Offset: 0x589A6E0 VA: 0x589A6E0
	public static UGCTimelineEditTracksConfig GetTrackConfig(GAEAOKPPCHL trackType) { }

	[IDTag(1)]
	// RVA: 0x589A7C0 Offset: 0x589A7C0 VA: 0x589A7C0
	public static void CreateKeyClipData(IUGCTimelineEditorTrackBaseWarp trackWarp, float Time, Action<bool, UGCTimelineEditorKeyBase> createdCall) { }

	// RVA: 0x589AF78 Offset: 0x589AF78 VA: 0x589AF78
	public static void CreateAudioKeyClip(IUGCTimelineEditorTrackBaseWarp trackWarp, float Time, Action<bool, UGCTimelineEditorKeyBase> createdCall) { }

	[IDTag(0)]
	// RVA: 0x589B0C8 Offset: 0x589B0C8 VA: 0x589B0C8
	public static KIBACJOLFED CreateKeyClipData(GAEAOKPPCHL trackType, float Time, float Duration, Dictionary<string, MutableValue> coverMap) { }

	// RVA: 0x589BAF8 Offset: 0x589BAF8 VA: 0x589BAF8
	public static KIBACJOLFED CreateKeyFrameData(float Time, float Duration, UGCVarValueDataV2 Value) { }

	// RVA: 0x589C030 Offset: 0x589C030 VA: 0x589C030
	public static string GetAnimationClipName(int itemType, int itemID, int uiAvatarType) { }

	// RVA: 0x589C2E8 Offset: 0x589C2E8 VA: 0x589C2E8
	public static UIModelUGCResourceSelect.AvatarEditorItemData GetAvatarEditorItemData(int itemType, int itemID, int uiAvatarType) { }

	// RVA: 0x589AC98 Offset: 0x589AC98 VA: 0x589AC98
	public static int GetNPCAvatarType(string entityID) { }

	// RVA: 0x589C4CC Offset: 0x589C4CC VA: 0x589C4CC
	public static void TryEmoteIDToResUID(int avatarType, int itemType, int itemId, ref string resourceName) { }

	// RVA: 0x589C5AC Offset: 0x589C5AC VA: 0x589C5AC
	public static float GetValidTime(float time, float duration) { }

	// RVA: 0x589C6D8 Offset: 0x589C6D8 VA: 0x589C6D8
	public static float GetValidDuration(float time, float duration) { }

	// RVA: 0x589C804 Offset: 0x589C804 VA: 0x589C804
	public static string BuildAnimationClipParams(int avatarType, int itemType, int itemId) { }

	// RVA: 0x589C920 Offset: 0x589C920 VA: 0x589C920
	public static bool TryParseAnimationClipParams(string value, out int itemType, out int avatarType, out int itemId) { }

	// RVA: 0x589CA4C Offset: 0x589CA4C VA: 0x589CA4C
	public static UGCVarValueDataV2 GetOrCreateMapValue(OOAEJJAGBLC mapValue, string key) { }

	// RVA: 0x589CCF0 Offset: 0x589CCF0 VA: 0x589CCF0
	public static UGCVarValueDataV2 GetMapValue(OOAEJJAGBLC mapValue, string key) { }

	// RVA: 0x589CE00 Offset: 0x589CE00 VA: 0x589CE00
	public static string QuaternionToString(Quaternion qua) { }

	// RVA: 0x589D050 Offset: 0x589D050 VA: 0x589D050
	public static string Vector3ToString(Vector3 v3) { }

	// RVA: 0x589D190 Offset: 0x589D190 VA: 0x589D190
	public static string Vector2ToString(Vector2 vec) { }

	// RVA: 0x589D28C Offset: 0x589D28C VA: 0x589D28C
	public static List<UGCVarValueDataV2> CreateAttributeValueList(List<LELBPAGNCNN> paramsData) { }

	// RVA: 0x589DD10 Offset: 0x589DD10 VA: 0x589DD10
	public static UGCVarValueDataV2 CreateAttributeValue(DCJIINBALOC type, MutableValue value) { }

	// RVA: 0x589BBCC Offset: 0x589BBCC VA: 0x589BBCC
	public static bool SetArgumentValue(string type, UGCVarValueDataV2 dataWarp, MutableValue value) { }

	// RVA: 0x589E024 Offset: 0x589E024 VA: 0x589E024
	public static UGCVarValueDataV2 GetArgumentVarData(UGCTimelineEditorKeyClip keyFrameData, string argumentName) { }

	// RVA: 0x589E170 Offset: 0x589E170 VA: 0x589E170
	public static void AddOrUpdatePositionKeyFrame(UGCTimelineEditorEntityTrackWarp track, float time, Vector3 value, bool refreshPreview = true) { }

	// RVA: 0x589E5D8 Offset: 0x589E5D8 VA: 0x589E5D8
	public static void AddOrUpdateRatationKeyFrame(UGCTimelineEditorEntityTrackWarp track, float time, Vector3 value, bool refreshPreview = true) { }

	// RVA: 0x589E930 Offset: 0x589E930 VA: 0x589E930
	public static void AddOrUpdateScaleKeyFrame(UGCTimelineEditorEntityTrackWarp track, float time, Vector3 value, bool refreshPreview = true) { }

	// RVA: 0x589E3D0 Offset: 0x589E3D0 VA: 0x589E3D0
	private static void AddOrUpdateVector3KeyFrame(UGCTimelineEditorEntityTrackWarp track, int PropID, string propertyName, float time, Vector3 value, bool refreshPreview = true) { }

	// RVA: 0x589EB90 Offset: 0x589EB90 VA: 0x589EB90
	public static bool CheckTimeEquals(float a, float b) { }

	// RVA: 0x589EC0C Offset: 0x589EC0C VA: 0x589EC0C
	public static bool CheckTimeGreaterOrEquals(float a, float b) { }

	// RVA: 0x589ECD8 Offset: 0x589ECD8 VA: 0x589ECD8
	public static bool CheckTimeLessOrEquals(float a, float b) { }

	// RVA: 0x589EDA4 Offset: 0x589EDA4 VA: 0x589EDA4
	public static void SortPairedKeyframesByTime(List<KIBACJOLFED> runtimeKeyFrames, List<MNMHPMOMHIP> editorKeyFrames) { }

	// RVA: 0x589F0E4 Offset: 0x589F0E4 VA: 0x589F0E4
	public static void ShowWarningTip(long errorCode) { }

	// RVA: 0x589F4D4 Offset: 0x589F4D4 VA: 0x589F4D4
	public static string GetWarningTipText(UGCTimelineEditorErrorCode code) { }

	// RVA: 0x589F5E8 Offset: 0x589F5E8 VA: 0x589F5E8
	public static void Serialized() { }

	// RVA: 0x589F6DC Offset: 0x589F6DC VA: 0x589F6DC
	public static void ShowTimelineRuleTip(int tipId = 1) { }

	// RVA: 0x589A4A8 Offset: 0x589A4A8 VA: 0x589A4A8
	public static UGCTimelineEditorContext CurrentTimelineEditorContext() { }

	// RVA: 0x589FBC0 Offset: 0x589FBC0 VA: 0x589FBC0
	public static void CreateTimeline(AEDLBHLOOGD asset, CGIAJEFBIAM timelineData) { }

	// RVA: 0x589FCB0 Offset: 0x589FCB0 VA: 0x589FCB0
	public static void DestroyTimeline() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 33146
{

	// Fields
	public Action<bool, UGCTimelineEditorKeyBase> createdCall; // 0x10
	public GAEAOKPPCHL trackType; // 0x18
	public float Time; // 0x1C

	// Methods

	// RVA: 0x589AC90 Offset: 0x589AC90 VA: 0x589AC90
	public void .ctor() { }

	// RVA: 0x589FD60 Offset: 0x589FD60 VA: 0x589FD60
	internal void <CreateKeyClipData>b__0(SceneEditObjectBase sceneObj) { }

	// RVA: 0x58A01C0 Offset: 0x58A01C0 VA: 0x58A01C0
	internal void <CreateKeyClipData>b__1(UIUGCNPCAnimStateClipSelectorController.NEKKDNHFBDN result) { }

	// RVA: 0x58A04A4 Offset: 0x58A04A4 VA: 0x58A04A4
	internal void <CreateKeyClipData>b__3(SceneEditObjectBase sceneObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_1 // TypeDefIndex: 33147
{

	// Fields
	public Dictionary<string, MutableValue> coverMap; // 0x10
	public int itemType; // 0x18
	public int itemID; // 0x1C
	public int uiAvatarType; // 0x20
	public UGCTimelineEditorHelper.<>c__DisplayClass10_0 CS$<>8__locals1; // 0x28

	// Methods

	// RVA: 0x58A049C Offset: 0x58A049C VA: 0x58A049C
	public void .ctor() { }

	// RVA: 0x58A08B0 Offset: 0x58A08B0 VA: 0x58A08B0
	internal void <CreateKeyClipData>b__2(bool succ, UGCResAnimationClip resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 33148
{

	// Fields
	public float Time; // 0x10
	public Action<bool, UGCTimelineEditorKeyBase> createdCall; // 0x18

	// Methods

	// RVA: 0x589B0C0 Offset: 0x589B0C0 VA: 0x589B0C0
	public void .ctor() { }

	// RVA: 0x58A0C10 Offset: 0x58A0C10 VA: 0x58A0C10
	internal void <CreateAudioKeyClip>b__0(string resourceName, int itemID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_1 // TypeDefIndex: 33149
{

	// Fields
	public string resourceName; // 0x10
	public int itemID; // 0x18
	public UGCTimelineEditorHelper.<>c__DisplayClass11_0 CS$<>8__locals1; // 0x20
	public Predicate<GNLMCDANCJO> <>9__2; // 0x28

	// Methods

	// RVA: 0x58A0E0C Offset: 0x58A0E0C VA: 0x58A0E0C
	public void .ctor() { }

	// RVA: 0x58A0E14 Offset: 0x58A0E14 VA: 0x58A0E14
	internal void <CreateAudioKeyClip>b__1(uint tid, bool ret, Object ffRes) { }

	// RVA: 0x58A1364 Offset: 0x58A1364 VA: 0x58A1364
	internal bool <CreateAudioKeyClip>b__2(GNLMCDANCJO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 33150
{

	// Fields
	public int itemID; // 0x10

	// Methods

	// RVA: 0x589C2E0 Offset: 0x589C2E0 VA: 0x589C2E0
	public void .ctor() { }

	// RVA: 0x58A1388 Offset: 0x58A1388 VA: 0x58A1388
	internal bool <GetAnimationClipName>b__0(UIModelUGCResourceSelect.AvatarEditorItemData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 33151
{

	// Fields
	public int itemID; // 0x10

	// Methods

	// RVA: 0x589C4C4 Offset: 0x589C4C4 VA: 0x589C4C4
	public void .ctor() { }

	// RVA: 0x58A13AC Offset: 0x58A13AC VA: 0x58A13AC
	internal bool <GetAvatarEditorItemData>b__0(UIModelUGCResourceSelect.AvatarEditorItemData x) { }
}
