// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class InGameNotificationManager : IUIModelDataChangeObserver // TypeDefIndex: 17176
{

	// Fields
	protected UIModelMatch m_Model; // 0x10
	private Dictionary<int, int> Type2Priority; // 0x18
	private bool m_TryKillAdditionalShow; // 0x20
	private LRUCacheResource m_vfxCache; // 0x28
	private const int VFX_CACHE_CAPACITY = 100;
	private Dictionary<int, ResourceID[]> m_EffectDic; // 0x30

	// Methods

	// RVA: 0x2114FBC Offset: 0x2114FBC VA: 0x2114FBC
	public void Init() { }

	// RVA: 0x21154B4 Offset: 0x21154B4 VA: 0x21154B4
	public void Destroy() { }

	// RVA: 0x21157E4 Offset: 0x21157E4 VA: 0x21157E4
	private int GetPriorityByType(NotificationType ntype) { }

	// RVA: 0x21158E8 Offset: 0x21158E8 VA: 0x21158E8
	public void DebugLog(object message) { }

	// RVA: 0x21159A8 Offset: 0x21159A8 VA: 0x21159A8 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2115A38 Offset: 0x2115A38 VA: 0x2115A38 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x211723C Offset: 0x211723C VA: 0x211723C
	private void AddToQueue(NotificationData data, int Priority, bool weak = false) { }

	// RVA: 0x2115FE4 Offset: 0x2115FE4 VA: 0x2115FE4
	private void OnKill(MatchModelKillData pData) { }

	// RVA: 0x21178C8 Offset: 0x21178C8 VA: 0x21178C8
	private void AddStackedKillToQueue(MatchModelKillData pData, Player localP, Player killer) { }

	// RVA: 0x2117820 Offset: 0x2117820 VA: 0x2117820
	private bool NeedShowActivityKillNotification(MatchModelKillData pData, Player beKiller, Player killer, Player localP) { }

	// RVA: 0x2117AA8 Offset: 0x2117AA8 VA: 0x2117AA8
	private bool UseBuffECAKillNotification(MatchModelKillData pData, Player beKiller, Player killer, Player localP) { }

	// RVA: 0x2117604 Offset: 0x2117604 VA: 0x2117604
	private int GetPriority(Player localP, Player killer, NotificationType ntype) { }

	// RVA: 0x2116720 Offset: 0x2116720 VA: 0x2116720
	private void AdditionalShowKill(MatchModelKillData pData) { }

	// RVA: 0x2116C08 Offset: 0x2116C08 VA: 0x2116C08
	private void OnTargetPlayerKill(MatchModelKillData pData) { }

	// RVA: 0x2117088 Offset: 0x2117088 VA: 0x2117088
	private void OnKnockOtherDown(MatchModelKillData pData) { }

	// RVA: 0x2117180 Offset: 0x2117180 VA: 0x2117180
	public void ShowUIHudCounterAttack() { }

	// RVA: 0x2117E14 Offset: 0x2117E14 VA: 0x2117E14
	private void TargetPlayerMetropolisKillIcon(int weaponID, uint scannerMarkAddCoin = 0) { }

	// RVA: 0x211807C Offset: 0x211807C VA: 0x211807C
	private void TargetPlayerAssistKnockdownIcon() { }

	// RVA: 0x2117F00 Offset: 0x2117F00 VA: 0x2117F00
	private void TargetPlayerKilledIcon(bool isHeadShot, HMGPJFPFGNN victimPlayerID, HMGPJFPFGNN killerID, int killStack = -1, uint scannerMarkAddCoin = 0, NotificationKillType type = 0, int weaponDataID = 0) { }

	// RVA: 0x2118138 Offset: 0x2118138 VA: 0x2118138
	private void OnEscortBossRuinInfo(UiHudEscortBossRuinInfoContext ctx) { }

	// RVA: 0x2118330 Offset: 0x2118330 VA: 0x2118330
	private void OnPveHeadShot() { }

	// RVA: 0x2118458 Offset: 0x2118458 VA: 0x2118458
	private void OnOniBossDead() { }

	// RVA: 0x2118580 Offset: 0x2118580 VA: 0x2118580
	private void OnAssistKonckDown() { }

	// RVA: 0x211863C Offset: 0x211863C VA: 0x211863C
	public void ShowUIHudKillNotificationByType(EUIHudKillNotification type, HMGPJFPFGNN killerID, HMGPJFPFGNN beKilledID, bool isAceTeam, bool isCounterAttack = false, uint skinID = 0) { }

	// RVA: 0x211897C Offset: 0x211897C VA: 0x211897C
	public void ShowFeedback(LCGNBGPGHCG msg) { }

	// RVA: 0x2118E20 Offset: 0x2118E20 VA: 0x2118E20
	private ResourceID GetFeedbackSetpEffect(byte step, int category) { }

	// RVA: 0x2119108 Offset: 0x2119108 VA: 0x2119108
	public static ResourceID GetFeedBackIconBg(int category) { }

	// RVA: 0x2119290 Offset: 0x2119290 VA: 0x2119290
	public static ResourceID GetFeedBackLabelBg(int category) { }

	// RVA: 0x2119418 Offset: 0x2119418 VA: 0x2119418
	private void OnShowNotify(NotificationData ctx) { }

	// RVA: 0x2119494 Offset: 0x2119494 VA: 0x2119494
	public static bool ShowPrivilegeNotificationIcon(EPrivilegeKillIconType inIconType, uint inSkinID) { }

	// RVA: 0x2119560 Offset: 0x2119560 VA: 0x2119560
	public static bool GetPrivilegeKillIconRes(EPrivilegeKillIconType inIconType, uint inSkinID, out ResourceID outResID) { }

	// RVA: 0x2119810 Offset: 0x2119810 VA: 0x2119810
	public static bool GetPrivilegeLabelRes(uint inSkinID, out ResourceID outResID) { }

	// RVA: 0x2119A24 Offset: 0x2119A24 VA: 0x2119A24
	public void .ctor() { }
}
