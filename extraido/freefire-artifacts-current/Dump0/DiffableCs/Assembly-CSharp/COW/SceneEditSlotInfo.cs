// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditSlotInfo : IEventContext // TypeDefIndex: 13847
{

	// Fields
	public EWorkshop.SlotType SlotType; // 0x10
	public uint SlotId; // 0x14
	public EWorkshop.SlotState SlotState; // 0x18
	public string Name; // 0x20
	public ulong AuthorId; // 0x28
	public ulong PrefCost; // 0x30
	public long UpdateTime; // 0x38
	public ulong ResCnt; // 0x40
	public string ShareCode; // 0x48
	public string AuthorName; // 0x50
	public ulong LikeCount; // 0x58
	public ulong SubCount; // 0x60
	public uint[] Tags; // 0x68
	public uint GameMode; // 0x70
	public uint GroupMode; // 0x74
	public string WorkShopDesc; // 0x78
	public GOMNMIEHAGH ModeSettings; // 0x80
	public byte[] BitMiniMap; // 0x88
	public byte[] IconMiniMap; // 0x90
	public uint TeamCount; // 0x98
	public uint MapId; // 0x9C
	public List<DACLACEBPKN.MHFOMLGAHNP> UserDefinedStrings; // 0xA0
	public ulong RuntimeDataLength; // 0xA8
	public ulong ProjectDataLength; // 0xB0
	public ulong ClientRuntimeDataLength; // 0xB8
	public byte[] RuntimeDataMD5; // 0xC0
	public byte[] ProjectDataMD5; // 0xC8
	public byte[] ClientRuntimeDataMD5; // 0xD0
	public bool LocalSave; // 0xD8
	public uint ModeTemplateId; // 0xDC
	public LEFBKCKAHIG.PKMGPOLLDOM ErrorSeverity; // 0xE0
	public List<WorkshopCommentTag> CommentTags; // 0xE8
	public EWorkshop.EditorType EditorType; // 0xF0
	public bool SecEdit; // 0xF4
	public bool AllowRecreation; // 0xF5
	public string OriginalWorkshopCode; // 0xF8
	public ulong HeatCount; // 0x100
	public uint PublicVersion; // 0x108
	public string ExportDataUrl; // 0x110
	public Nullable<long> WorkshopResourceUpdateTime; // 0x118
	public byte[] CustomCover; // 0x128
	public string CustomCoverUrl; // 0x130
	public long NotifySubscriberTime; // 0x138
	public float LikeRate; // 0x140
	public uint MinPlayTime; // 0x144
	public uint MaxPlayTime; // 0x148
	public ulong DislikeCount; // 0x150
	public string SubDesc; // 0x158
	public AFCBBKABKKC HalfWayJoinRule; // 0x160
	public uint[] TimeLimitTags; // 0x168
	public WorkshopMatchmakingRule MatchMakingRule; // 0x170
	public uint TotalBlocksCount; // 0x178
	public uint TotalWidgetsCount; // 0x17C
	public uint TotalHudCount; // 0x180
	public uint[] FeatureIDs; // 0x188
	private ulong m_StartEditTime; // 0x190
	private ALGDHFDDLHM m_EditRecordData; // 0x198
	public uint AreaID; // 0x1A0
	public ulong SubscribedTime; // 0x1A8
	public uint HideMinimap; // 0x1B0
	public ulong MapLockStartTime; // 0x1B8
	public ulong MapLockEndTime; // 0x1C0
	public OJPNCONCAAP CompatibleVersion; // 0x1C8
	public uint[] KolAuthorLabelID; // 0x1D0
	public uint[] KolMapLabelID; // 0x1D8
	public uint SoftBanReason; // 0x1E0
	private uint[] OrderlyTags; // 0x1E8
	public bool Enable_Preview; // 0x1F0
	public uint PlotCount; // 0x1F4
	public uint PlotDialogueCount; // 0x1F8
	public uint GameModeSlotID; // 0x1FC
	public EUGCGameModeSlotType GameModeSlotMode; // 0x200
	public string LastPlayAt; // 0x208
	public bool MapScoreCalculated; // 0x210
	public int MapScore; // 0x214
	public WorkshopMapContentInfo WorkshopNameContent; // 0x218
	public WorkshopMapContentInfo WorkshopDescContent; // 0x220
	public uint ClientBlockScriptCount; // 0x228
	public uint GSBlockScriptCount; // 0x22C
	public uint ClientBlockCount; // 0x230
	private int m_EditRecordDataVersion; // 0x234
	public List<string> PlatformLeaderboardNames; // 0x238
	public List<byte[]> DataStorage; // 0x240
	public List<byte[]> LeaderBoard; // 0x248
	public List<OFEKIGNEJHE> ItemLevelObjectInfo; // 0x250
	public List<GKJADIFGDFB> ResourceLevelObjectInfo; // 0x258
	public uint TimelineAssetCount; // 0x260
	public uint UserCustomEventCount; // 0x264
	public uint UserCustomEventBlockCount; // 0x268
	public long UpdateTimeServer; // 0x270
	public bool HasDataStorage; // 0x278
	public bool OfflineResReady; // 0x279
	public long PlayTime; // 0x280
	public string RecommendCoverUrl; // 0x288
	public uint[] EditGenreID; // 0x290
	public uint[] ServerGenreID; // 0x298
	public uint SlotIdServer; // 0x2A0
	public string LongShareCode; // 0x2A8
	public bool Abstract; // 0x2B0
	public bool IsTutorial; // 0x2B1
	public bool IsPreReleaseVersion; // 0x2B2
	public string ReleasedWorkshopCode; // 0x2B8
	public string OfflineCustomCoverUrl; // 0x2C0
	public byte[] CustomCoverMD5; // 0x2C8
	public int AutoDownloadIndex; // 0x2D0
	public uint UGCSocialFlag; // 0x2D4
	public bool EnableAutoStorage; // 0x2D8
	public EWorkshop.MapCoverAuditStatus MapCoverAuditState; // 0x2DC
	public ulong PlayCount; // 0x2E0
	public bool UseHeatValue; // 0x2E8
	public string MapCenterRegion; // 0x2F0
	public bool AllowCrossCenterRegion; // 0x2F8
	public uint CreatorLv; // 0x2FC
	public CreatorPrivilegeSwitches CreatorPrivilegeSwitches; // 0x300
	public List<string> LoadingImageUrls; // 0x308
	public List<string> LoadingTips; // 0x310
	public List<WorkshopExportSetting> BindingExportSettings; // 0x318
	public bool IsProtected; // 0x320
	public LCMLGPOBPBK LogCache; // 0x328
	public const uint UGCCommerceIAPTag = 202;

	// Properties
	public ulong DisplayHeatOrPlayCount { get; }
	public byte[] ServerCustomCover { get; }
	public ALGDHFDDLHM EditRecordData { get; }
	public bool IsUGCVipMap { get; }

	// Methods

	// RVA: 0x6B51754 Offset: 0x6B51754 VA: 0x6B51754
	public ulong get_DisplayHeatOrPlayCount() { }

	// RVA: 0x6B517C4 Offset: 0x6B517C4 VA: 0x6B517C4
	public byte[] get_ServerCustomCover() { }

	// RVA: 0x6B518B8 Offset: 0x6B518B8 VA: 0x6B518B8
	public ALGDHFDDLHM get_EditRecordData() { }

	// RVA: 0x6B51AB0 Offset: 0x6B51AB0 VA: 0x6B51AB0
	public bool get_IsUGCVipMap() { }

	// RVA: 0x6B51C14 Offset: 0x6B51C14 VA: 0x6B51C14 Slot: 3
	public override string ToString() { }

	// RVA: 0x6B51C94 Offset: 0x6B51C94 VA: 0x6B51C94
	public bool IsLocked() { }

	// RVA: 0x6B51CF4 Offset: 0x6B51CF4 VA: 0x6B51CF4
	public bool IsEmpty() { }

	// RVA: 0x6B51D54 Offset: 0x6B51D54 VA: 0x6B51D54
	public bool IsFE() { }

	// RVA: 0x6B51DB4 Offset: 0x6B51DB4 VA: 0x6B51DB4
	public bool IsPreReleaseMap() { }

	[IDTag(1)]
	// RVA: 0x6B51E30 Offset: 0x6B51E30 VA: 0x6B51E30
	public static string GetWorkshopDisplayName(SceneEditSlotInfo info) { }

	[IDTag(0)]
	// RVA: 0x6B51FC4 Offset: 0x6B51FC4 VA: 0x6B51FC4
	public static string GetWorkshopDisplayName(string workshopName, bool isPreReleaseMap) { }

	// RVA: 0x6B52078 Offset: 0x6B52078 VA: 0x6B52078
	public void LocalSlotInfoMergeFromServer(SceneEditSlotInfo serverSlotInfo) { }

	// RVA: 0x6B522A4 Offset: 0x6B522A4 VA: 0x6B522A4
	public void ApplyDisplayInfo(SceneEditSlotInfo displayInfo) { }

	[IDTag(2)]
	// RVA: 0x6B523E8 Offset: 0x6B523E8 VA: 0x6B523E8
	public static SceneEditSlotInfo op_Implicit(ResourceDownloadInfo data) { }

	[IDTag(7)]
	// RVA: 0x6B524B0 Offset: 0x6B524B0 VA: 0x6B524B0
	public static SceneEditSlotInfo op_Implicit(WorkshopAuthorSlotInfo data) { }

	[IDTag(4)]
	// RVA: 0x6B52F14 Offset: 0x6B52F14 VA: 0x6B52F14
	public static SceneEditSlotInfo op_Implicit(WorkshopSubscribeSlotInfo data) { }

	[IDTag(3)]
	// RVA: 0x6B52FE0 Offset: 0x6B52FE0 VA: 0x6B52FE0
	public static SceneEditSlotInfo op_Implicit(WorkshopBasicInfo data) { }

	[IDTag(9)]
	// RVA: 0x6B53084 Offset: 0x6B53084 VA: 0x6B53084
	public static SceneEditSlotInfo op_Implicit(WorkshopPersonalRecommendationInfo data) { }

	[IDTag(10)]
	// RVA: 0x6B5313C Offset: 0x6B5313C VA: 0x6B5313C
	public static SceneEditSlotInfo op_Implicit(WorkshopCraftlandRecommendationInfo data) { }

	[IDTag(8)]
	// RVA: 0x6B53288 Offset: 0x6B53288 VA: 0x6B53288
	public static SceneEditSlotInfo op_Implicit(WorkshopLatestInfo data) { }

	[IDTag(11)]
	// RVA: 0x6B53350 Offset: 0x6B53350 VA: 0x6B53350
	public static SceneEditSlotInfo op_Implicit(WorkshopRecommendSeriesInfo data) { }

	[IDTag(5)]
	// RVA: 0x6B53418 Offset: 0x6B53418 VA: 0x6B53418
	public static SceneEditSlotInfo op_Implicit(WorkshopHotInfo data) { }

	[IDTag(12)]
	// RVA: 0x6B534D0 Offset: 0x6B534D0 VA: 0x6B534D0
	public static SceneEditSlotInfo op_Implicit(WorkshopEditorChoiceInfo data) { }

	[IDTag(0)]
	// RVA: 0x6B53588 Offset: 0x6B53588 VA: 0x6B53588
	public static SceneEditSlotInfo op_Implicit(RoomInfo data) { }

	[IDTag(6)]
	// RVA: 0x6B53B64 Offset: 0x6B53B64 VA: 0x6B53B64
	public static SceneEditSlotInfo op_Implicit(MGOHEECJAHP data) { }

	// RVA: 0x6B53C08 Offset: 0x6B53C08 VA: 0x6B53C08
	public void MergeFromMetaData(MGOHEECJAHP data) { }

	// RVA: 0x6B542C8 Offset: 0x6B542C8 VA: 0x6B542C8
	public void SetEmpty() { }

	// RVA: 0x6B521B8 Offset: 0x6B521B8 VA: 0x6B521B8
	private void PreserveWorkshopResourceVersion(long incomingVersion) { }

	[IDTag(0)]
	// RVA: 0x6B545C8 Offset: 0x6B545C8 VA: 0x6B545C8
	public void CopyBasicInfoFrom(SceneEditSlotInfo info) { }

	// RVA: 0x6B54AC8 Offset: 0x6B54AC8 VA: 0x6B54AC8
	public void CopySlotDataNotInGameCache(SceneEditSlotInfo src) { }

	[IDTag(1)]
	// RVA: 0x6B525D8 Offset: 0x6B525D8 VA: 0x6B525D8
	public void CopyBasicInfoFrom(WorkshopBasicInfo info) { }

	[IDTag(1)]
	// RVA: 0x6B54B60 Offset: 0x6B54B60 VA: 0x6B54B60
	public void SetBindingExportSettings(List<WorkshopExportSetting> settings) { }

	[IDTag(0)]
	// RVA: 0x6B538D8 Offset: 0x6B538D8 VA: 0x6B538D8
	public void SetBindingExportSettings(List<WorkshopExportSetting> settings) { }

	[IDTag(1)]
	// RVA: 0x6B54C58 Offset: 0x6B54C58 VA: 0x6B54C58
	public static MGOHEECJAHP op_Implicit(SceneEditSlotInfo info) { }

	// RVA: 0x6B553E4 Offset: 0x6B553E4 VA: 0x6B553E4
	public void StartEdit() { }

	// RVA: 0x6B55494 Offset: 0x6B55494 VA: 0x6B55494
	public void ExitEdit(bool save) { }

	// RVA: 0x6B556A0 Offset: 0x6B556A0 VA: 0x6B556A0
	public bool SaveAsUGCMetaData() { }

	// RVA: 0x6B55754 Offset: 0x6B55754 VA: 0x6B55754
	public void ReloadProjectEditRecordData() { }

	// RVA: 0x6B54568 Offset: 0x6B54568 VA: 0x6B54568
	public void ReleaseProjectEditRecordData() { }

	// RVA: 0x6B55870 Offset: 0x6B55870 VA: 0x6B55870
	public uint[] GetSortTags() { }

	// RVA: 0x6B55C0C Offset: 0x6B55C0C VA: 0x6B55C0C
	public bool IsOfflineMode() { }

	// RVA: 0x6B55D78 Offset: 0x6B55D78 VA: 0x6B55D78
	public bool IsCommerceIAPMap() { }

	// RVA: 0x6B5590C Offset: 0x6B5590C VA: 0x6B5590C
	private uint[] StableSortTags(uint[] tags) { }

	// RVA: 0x6B55EE4 Offset: 0x6B55EE4 VA: 0x6B55EE4
	public static void SortTags(List<WorkshopModeTagData> list) { }

	// RVA: 0x6B56064 Offset: 0x6B56064 VA: 0x6B56064
	private static void MergeTags(List<WorkshopModeTagData> list, List<WorkshopModeTagData> left, List<WorkshopModeTagData> right) { }

	// RVA: 0x6B51280 Offset: 0x6B51280 VA: 0x6B51280
	public void .ctor() { }

	// RVA: 0x6B563C4 Offset: 0x6B563C4 VA: 0x6B563C4
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13846
{

	// Fields
	public static readonly SceneEditSlotInfo.<>c <>9; // 0x0
	public static Predicate<uint> <>9__126_0; // 0x8
	public static Func<POAHLKIHDBG, WorkshopCommentTag> <>9__148_0; // 0x10
	public static Func<WorkshopCommentTag, POAHLKIHDBG> <>9__156_0; // 0x18
	public static Func<uint, bool> <>9__163_0; // 0x20
	public static Func<uint, bool> <>9__165_0; // 0x28

	// Methods

	// RVA: 0x6B563CC Offset: 0x6B563CC VA: 0x6B563CC
	private static void .cctor() { }

	// RVA: 0x6B56430 Offset: 0x6B56430 VA: 0x6B56430
	public void .ctor() { }

	// RVA: 0x6B56438 Offset: 0x6B56438 VA: 0x6B56438
	internal bool <get_IsUGCVipMap>b__126_0(uint x) { }

	// RVA: 0x6B56444 Offset: 0x6B56444 VA: 0x6B56444
	internal WorkshopCommentTag <MergeFromMetaData>b__148_0(POAHLKIHDBG x) { }

	// RVA: 0x6B564BC Offset: 0x6B564BC VA: 0x6B564BC
	internal POAHLKIHDBG <op_Implicit>b__156_0(WorkshopCommentTag x) { }

	// RVA: 0x6B56534 Offset: 0x6B56534 VA: 0x6B56534
	internal bool <IsOfflineMode>b__163_0(uint tag) { }

	// RVA: 0x6B565A4 Offset: 0x6B565A4 VA: 0x6B565A4
	internal bool <IsCommerceIAPMap>b__165_0(uint tag) { }
}
