// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAnniversary10Collection : UIBaseModel // TypeDefIndex: 25294
{

	// Fields
	public const int MaxDisplayEventCount = 10;
	public const string MainTitleLocKey = "T_56_WYH_TENTHEVENT_MAINTITLE";
	private static readonly string[] s_MonthLocKeys; // 0x0
	private readonly List<TenthActivitySysConfigDesc> m_EntryEvents; // 0x20
	private readonly List<TenthActivitySysConfigDesc> m_Events; // 0x28
	private readonly Dictionary<uint, ActivityTagDesc> m_Tags; // 0x30

	// Methods

	// RVA: 0x4624DF8 Offset: 0x4624DF8 VA: 0x4624DF8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4624E58 Offset: 0x4624E58 VA: 0x4624E58 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4624F70 Offset: 0x4624F70 VA: 0x4624F70
	public void ProcessActivityDescs(CSGetActivityDescRes res) { }

	// RVA: 0x46251E8 Offset: 0x46251E8 VA: 0x46251E8
	public ActivityGroupDesc GetGroup() { }

	// RVA: 0x4625428 Offset: 0x4625428 VA: 0x4625428
	public bool IsOpen() { }

	// RVA: 0x462548C Offset: 0x462548C VA: 0x462548C
	public string GetTitleCDN() { }

	// RVA: 0x462553C Offset: 0x462553C VA: 0x462553C
	public string GetBackgroundCDN() { }

	// RVA: 0x46255EC Offset: 0x46255EC VA: 0x46255EC
	public string GetDurationText(ActivityGroupDesc group) { }

	// RVA: 0x462575C Offset: 0x462575C VA: 0x462575C
	public ActivityTagDesc GetTagDesc(uint tagId) { }

	// RVA: 0x4625820 Offset: 0x4625820 VA: 0x4625820
	public void CollectDisplayEvents(List<TenthActivitySysConfigDesc> dest) { }

	// RVA: 0x4625A78 Offset: 0x4625A78 VA: 0x4625A78
	public void CollectMonthMarkers(List<TenthActivitySysConfigDesc> displayEvents, List<Anniversary10CollectionMonthMarker> dest) { }

	// RVA: 0x4625D04 Offset: 0x4625D04 VA: 0x4625D04
	private static uint GetOpenMonth(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4625E10 Offset: 0x4625E10 VA: 0x4625E10
	public Anniversary10CollectionEventTimeStatus GetTimeStatus(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4625F0C Offset: 0x4625F0C VA: 0x4625F0C
	public bool IsNewTagVisible(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4626010 Offset: 0x4626010 VA: 0x4626010
	public string GetTitle(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x46261D0 Offset: 0x46261D0 VA: 0x46261D0
	public string GetDescription(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x46262C4 Offset: 0x46262C4 VA: 0x46262C4
	public string GetMediaPath(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x462634C Offset: 0x462634C VA: 0x462634C
	public uint GetMediaGoPos(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x46263D4 Offset: 0x46263D4 VA: 0x46263D4
	public int GetDisplayState(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4626454 Offset: 0x4626454 VA: 0x4626454
	public string GetTimeText(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4626104 Offset: 0x4626104 VA: 0x4626104
	public static string Localize(string key) { }

	// RVA: 0x46265B4 Offset: 0x46265B4 VA: 0x46265B4
	public void GoToActivity(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x46266B4 Offset: 0x46266B4 VA: 0x46266B4
	public bool IsActivityFirstUnlock(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4626BF8 Offset: 0x4626BF8 VA: 0x4626BF8
	public void MarkActivityUnlockViewed(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x4626D10 Offset: 0x4626D10 VA: 0x4626D10
	public bool HasUnreadEntry() { }

	// RVA: 0x4626FA8 Offset: 0x4626FA8 VA: 0x4626FA8
	public bool HasPlayedEntranceVideo(ResourceID videoRes) { }

	// RVA: 0x46273B0 Offset: 0x46273B0 VA: 0x46273B0
	public Action CaptureEntranceVideoStarted(ResourceID videoRes) { }

	// RVA: 0x4627084 Offset: 0x4627084 VA: 0x4627084
	private string GetEntranceVideoKey(ResourceID videoRes) { }

	// RVA: 0x46274D8 Offset: 0x46274D8 VA: 0x46274D8
	public void MarkEntryRead() { }

	// RVA: 0x4626AEC Offset: 0x4626AEC VA: 0x4626AEC
	private static string GetEventUnreadKey(string entryKey, TenthActivitySysConfigDesc desc) { }

	// RVA: 0x462776C Offset: 0x462776C VA: 0x462776C
	private static int CompareDisplayEvents(TenthActivitySysConfigDesc first, TenthActivitySysConfigDesc second) { }

	// RVA: 0x4625378 Offset: 0x4625378 VA: 0x4625378
	private ActivityFestivalDesc GetFestivalDesc() { }

	// RVA: 0x4626824 Offset: 0x4626824 VA: 0x4626824
	private string GetEntryUnreadKey() { }

	// RVA: 0x46277FC Offset: 0x46277FC VA: 0x46277FC
	public void .ctor() { }

	// RVA: 0x4627900 Offset: 0x4627900 VA: 0x4627900
	private static void .cctor() { }

	// RVA: 0x4627BE8 Offset: 0x4627BE8 VA: 0x4627BE8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 25292
{

	// Fields
	public string key; // 0x10

	// Methods

	// RVA: 0x4657DD4 Offset: 0x4657DD4 VA: 0x4657DD4
	public void .ctor() { }

	// RVA: 0x4657DDC Offset: 0x4657DDC VA: 0x4657DDC
	internal void <CaptureEntranceVideoStarted>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 25293
{

	// Fields
	public ActivityFestivalDesc festivalDesc; // 0x10

	// Methods

	// RVA: 0x4657E4C Offset: 0x4657E4C VA: 0x4657E4C
	public void .ctor() { }

	// RVA: 0x4657E54 Offset: 0x4657E54 VA: 0x4657E54
	internal bool <GetGroup>b__0(ActivityGroupDesc item) { }
}
