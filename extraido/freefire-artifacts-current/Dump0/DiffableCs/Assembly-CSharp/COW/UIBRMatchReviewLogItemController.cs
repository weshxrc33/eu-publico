// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewLogItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16076
{

	// Fields
	private static readonly Dictionary<int, string> TEAM_BADGE_SPRITES; // 0x0
	private const string ANIM_IN = "UIFX_UIBRMatchReviewLogItem_In";
	private const string SELF_PLAYER_NAME_COLOR_TAG = "FFBA00";
	private const int MAX_TEAM_MEMBER_SYMBOL_SLOT = 4;
	private const string LOG_KILL_WITH_POI_LOC_KEY = "T_54_TSY_MATCHREVIEW_LOG_KILL";
	private const string LOG_KILL_OTHERS_LOC_KEY = "T_54_TSY_MATCHREVIEW_LOG_KILL_OTHERS";
	private UIBRMatchReviewLogItemView m_View; // 0xB0
	private EJOOBILOJIF m_CachedEvent; // 0xB8

	// Properties
	private UIBRMatchReviewBattleLogController BattleLogCtrl { get; }

	// Methods

	// RVA: 0x1C0FDDC Offset: 0x1C0FDDC VA: 0x1C0FDDC
	private UIBRMatchReviewBattleLogController get_BattleLogCtrl() { }

	// RVA: 0x1C0FE9C Offset: 0x1C0FE9C VA: 0x1C0FE9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C0FF48 Offset: 0x1C0FF48 VA: 0x1C0FF48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C10574 Offset: 0x1C10574 VA: 0x1C10574 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C105D0 Offset: 0x1C105D0 VA: 0x1C105D0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C107EC Offset: 0x1C107EC VA: 0x1C107EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C10848 Offset: 0x1C10848 VA: 0x1C10848
	private void OnItemClicked() { }

	// RVA: 0x1C10A64 Offset: 0x1C10A64 VA: 0x1C10A64 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1C10F08 Offset: 0x1C10F08 VA: 0x1C10F08
	private void PlayInAnimation() { }

	// RVA: 0x1C10660 Offset: 0x1C10660 VA: 0x1C10660
	private void SampleInAnimationToEnd() { }

	// RVA: 0x1C11174 Offset: 0x1C11174 VA: 0x1C11174 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1C11204 Offset: 0x1C11204 VA: 0x1C11204 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1C112AC Offset: 0x1C112AC VA: 0x1C112AC
	public EJOOBILOJIF GetCachedEvent() { }

	// RVA: 0x1C040BC Offset: 0x1C040BC VA: 0x1C040BC
	public void RefreshMergedKillUpdate(EJOOBILOJIF eventData) { }

	// RVA: 0x1C10D34 Offset: 0x1C10D34 VA: 0x1C10D34
	private void RefreshLogItem(EJOOBILOJIF eventData, bool forceReplayKillMergeFx) { }

	// RVA: 0x1C11304 Offset: 0x1C11304 VA: 0x1C11304
	private static long GetDisplayMs(EJOOBILOJIF eventData) { }

	// RVA: 0x1C0480C Offset: 0x1C0480C VA: 0x1C0480C
	public void RefreshSelectedState() { }

	// RVA: 0x1C101D8 Offset: 0x1C101D8 VA: 0x1C101D8
	private void SetSelected(bool isSelected) { }

	// RVA: 0x1C113CC Offset: 0x1C113CC VA: 0x1C113CC
	private void ApplyActionLabel(EJOOBILOJIF eventData) { }

	// RVA: 0x1C12308 Offset: 0x1C12308 VA: 0x1C12308
	private static string GetActionLocKey(EJOOBILOJIF eventData, bool hasEventPlaceName) { }

	// RVA: 0x1C124C0 Offset: 0x1C124C0 VA: 0x1C124C0
	private static object[] BuildActionLocParams(EJOOBILOJIF eventData, string primaryPlayerName, string revivedPlayerBadges, string eventPlaceName) { }

	// RVA: 0x1C1352C Offset: 0x1C1352C VA: 0x1C1352C
	private static int GetKillCount(EJOOBILOJIF eventData) { }

	// RVA: 0x1C102D4 Offset: 0x1C102D4 VA: 0x1C102D4
	private void RefreshKillMergeCountUI(EJOOBILOJIF eventData, bool forceReplayFx = false) { }

	// RVA: 0x1C135F4 Offset: 0x1C135F4 VA: 0x1C135F4
	private static bool TryGetMergedKillCount(EJOOBILOJIF eventData, out int killCount) { }

	// RVA: 0x1C136EC Offset: 0x1C136EC VA: 0x1C136EC
	private int GetTeamBadgeIndex(uint playerId) { }

	// RVA: 0x1C11918 Offset: 0x1C11918 VA: 0x1C11918
	private string GetPlayerDisplayName(uint playerId) { }

	// RVA: 0x1C13920 Offset: 0x1C13920 VA: 0x1C13920
	private KFEKHDCHDGH GetPlayerInfo(uint playerId) { }

	// RVA: 0x1C11ED4 Offset: 0x1C11ED4 VA: 0x1C11ED4
	private string GetEventPlaceName(EJOOBILOJIF eventData) { }

	// RVA: 0x1C13BF0 Offset: 0x1C13BF0 VA: 0x1C13BF0
	private static string ResolveEventPlaceName(int poiID, uint mapID, uint mapLayerID, CGNABIPCLIJ activityType) { }

	// RVA: 0x1C13D68 Offset: 0x1C13D68 VA: 0x1C13D68
	private static List<IACLGAEILIF> GetPlaceNameDatas(uint mapID) { }

	// RVA: 0x1C13E94 Offset: 0x1C13E94 VA: 0x1C13E94
	private static IACLGAEILIF FindPlaceNameDataByPoiID(List<IACLGAEILIF> placeNameDatas, int poiID) { }

	// RVA: 0x1C13FC4 Offset: 0x1C13FC4 VA: 0x1C13FC4
	private static string GetLocalizedPlaceName(IACLGAEILIF placeData, uint mapID, uint mapLayerID, CGNABIPCLIJ activityType) { }

	// RVA: 0x1C11C50 Offset: 0x1C11C50 VA: 0x1C11C50
	private string GetRevivedPlayerBadgeText(EJOOBILOJIF eventData) { }

	// RVA: 0x1C14160 Offset: 0x1C14160 VA: 0x1C14160
	private List<uint> GetBadgeRevivedPlayerIds(EJOOBILOJIF eventData) { }

	// RVA: 0x1C142D8 Offset: 0x1C142D8 VA: 0x1C142D8
	private List<uint> GetRevivedPlayerIds(EJOOBILOJIF eventData) { }

	// RVA: 0x1C145A4 Offset: 0x1C145A4 VA: 0x1C145A4
	private static bool TryGetRevivedPlayerId(EJOOBILOJIF eventData, out uint revivedPlayerId) { }

	// RVA: 0x1C146E4 Offset: 0x1C146E4 VA: 0x1C146E4
	private static bool IsSingleActorReviveSubType(MFAMMGKOIGG subType) { }

	// RVA: 0x1C12898 Offset: 0x1C12898 VA: 0x1C12898
	private void ApplyTeamBadgeSymbols(UILabel label, EJOOBILOJIF eventData) { }

	// RVA: 0x1C14854 Offset: 0x1C14854 VA: 0x1C14854
	private static void UpsertSymbol(UILabel label, int slotIndex, string sequence, string spriteName) { }

	// RVA: 0x1C117C0 Offset: 0x1C117C0 VA: 0x1C117C0
	private uint GetPrimaryActionPlayerId(EJOOBILOJIF eventData) { }

	// RVA: 0x1C148E0 Offset: 0x1C148E0 VA: 0x1C148E0
	private bool TryGetFirstRevivedPlayerId(EJOOBILOJIF eventData, out uint playerId) { }

	// RVA: 0x1C14524 Offset: 0x1C14524 VA: 0x1C14524
	private static bool IsRevivedPlayerSubjectEvent(EJOOBILOJIF eventData) { }

	// RVA: 0x1C1474C Offset: 0x1C1474C VA: 0x1C1474C
	private static string GetTeamBadgeSpriteName(int teamIndex) { }

	// RVA: 0x1C11620 Offset: 0x1C11620 VA: 0x1C11620
	private static void ApplyEventSprite(UISprite target, EJOOBILOJIF eventData) { }

	// RVA: 0x1C149C8 Offset: 0x1C149C8 VA: 0x1C149C8
	private static string GetEventSpriteName(EJOOBILOJIF eventData) { }

	// RVA: 0x1C14CB0 Offset: 0x1C14CB0 VA: 0x1C14CB0
	private static string GetSpecialEventSpriteName(FNPBLPHICIK subType) { }

	// RVA: 0x1C132CC Offset: 0x1C132CC VA: 0x1C132CC
	private static string GetTopLevelLocKey(MHMEKAFCFGB eventType) { }

	// RVA: 0x1C12D98 Offset: 0x1C12D98 VA: 0x1C12D98
	private static string GetReviveLocKey(MFAMMGKOIGG subType) { }

	// RVA: 0x1C1309C Offset: 0x1C1309C VA: 0x1C1309C
	private static string GetSpecialEventLocKey(FNPBLPHICIK subType) { }

	// RVA: 0x1C14EB0 Offset: 0x1C14EB0 VA: 0x1C14EB0
	public void .ctor() { }

	// RVA: 0x1C14F38 Offset: 0x1C14F38 VA: 0x1C14F38
	private static void .cctor() { }

	// RVA: 0x1C15090 Offset: 0x1C15090 VA: 0x1C15090
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C15098 Offset: 0x1C15098 VA: 0x1C15098
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C150A0 Offset: 0x1C150A0 VA: 0x1C150A0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C150A8 Offset: 0x1C150A8 VA: 0x1C150A8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
