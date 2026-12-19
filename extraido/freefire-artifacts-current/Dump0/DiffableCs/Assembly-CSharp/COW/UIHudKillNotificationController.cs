// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudKillNotificationController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21591
{

	// Fields
	private UIHudKillNotificationView m_View; // 0xB0
	private List<UIHudKillNotificationItem> m_Items; // 0xB8
	private List<UIHudKillNotificationItem> m_MiniItems; // 0xC0
	private UIWeaponKillNotificationItemController m_WeaponKillNotification; // 0xC8
	private UIHudWeaponKillNotificationItem m_WeaponKillNotificationItem; // 0xD0
	private UIModelMatch m_MatchModel; // 0xD8
	private Queue<PendingNotification> m_PendingNotificationRegular; // 0xE0
	private Queue<PendingNotification> m_PendingNotificationWeaponWithSkin; // 0xE8
	private Queue<PendingNotification> m_PendingNotificationPool; // 0xF0
	private Timer m_AddNotificationCoolDown; // 0xF8
	private Dictionary<ushort, string> m_LevelToTipsLoc; // 0x100
	private bool m_IsMiniTips; // 0x108
	private int m_TeamColor; // 0x10C
	private UIHudKillNotificationItem templateItem; // 0x110
	private UIHudKillNotificationItem templateMiniItem; // 0x118
	private Vector3 NormalItemGridOriginalPosition; // 0x120
	private Vector3 MiniItemGridOriginalPosition; // 0x12C
	private UIBaseController m_HudCoveredBy; // 0x138
	private bool m_OnlyShowSelfWeaponSkill; // 0x140

	// Methods

	// RVA: 0x369FC14 Offset: 0x369FC14 VA: 0x369FC14
	public static ResourceID GetResourceID() { }

	// RVA: 0x369FCC0 Offset: 0x369FCC0 VA: 0x369FCC0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x369FD20 Offset: 0x369FD20 VA: 0x369FD20
	public static bool DontDestroy() { }

	// RVA: 0x369FD6C Offset: 0x369FD6C VA: 0x369FD6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x369FEE8 Offset: 0x369FEE8 VA: 0x369FEE8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x36A0960 Offset: 0x36A0960 VA: 0x36A0960
	private void PreCreateNotiItems() { }

	// RVA: 0x36A0D58 Offset: 0x36A0D58 VA: 0x36A0D58 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x36A1428 Offset: 0x36A1428 VA: 0x36A1428 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36A1B80 Offset: 0x36A1B80 VA: 0x36A1B80
	public void SetHudCoveredBy(UIBaseController ctrl) { }

	// RVA: 0x36A0A20 Offset: 0x36A0A20 VA: 0x36A0A20
	private void CreateNotiItem(bool isMini) { }

	// RVA: 0x36A1048 Offset: 0x36A1048 VA: 0x36A1048
	private void RefreshKillNotiPosition() { }

	// RVA: 0x36A1B24 Offset: 0x36A1B24 VA: 0x36A1B24
	private void CancelGlyphPreparation() { }

	// RVA: 0x36A1BF0 Offset: 0x36A1BF0 VA: 0x36A1BF0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x36A1C88 Offset: 0x36A1C88 VA: 0x36A1C88
	private bool PrepareKillInfoGlyphs(UIHudKillNotificationItem item, float gameTime) { }

	// RVA: 0x36A1D04 Offset: 0x36A1D04 VA: 0x36A1D04
	private void Update() { }

	// RVA: 0x36A2280 Offset: 0x36A2280 VA: 0x36A2280
	private void UpdateNewStyleWeaponKill(float gameTime) { }

	// RVA: 0x36A23F8 Offset: 0x36A23F8 VA: 0x36A23F8
	private void UpdateOldStyleWeaponKill(float gameTime) { }

	// RVA: 0x36A25A4 Offset: 0x36A25A4 VA: 0x36A25A4
	private void OnHypeLevelChanged(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x36A2880 Offset: 0x36A2880 VA: 0x36A2880 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x36A476C Offset: 0x36A476C VA: 0x36A476C
	private void AddPendingNotificationToQueue(PendingNotification notification) { }

	// RVA: 0x36A2788 Offset: 0x36A2788 VA: 0x36A2788
	private PendingNotification GetPendingNotificationFromPool() { }

	// RVA: 0x36A434C Offset: 0x36A434C VA: 0x36A434C
	private static bool TryGetUGCWeaponDisplayName(Player owner, int weaponDataID, out string displayName) { }

	// RVA: 0x36A46AC Offset: 0x36A46AC VA: 0x36A46AC
	private uint CheckWeaponSkinId(uint skinId) { }

	// RVA: 0x36A48DC Offset: 0x36A48DC VA: 0x36A48DC
	public void DebugEnqueueNotification(EPendingNotificationType type, string killer = "Killer_Debug", string victim = "Victim_Debug", string weaponName = "Rifle", uint weaponId = 0, float visibleTime = 3) { }

	// RVA: 0x36A4ACC Offset: 0x36A4ACC VA: 0x36A4ACC
	public static UIHudKillNotificationController GetOpenedInstance() { }

	// RVA: 0x36A4C14 Offset: 0x36A4C14 VA: 0x36A4C14 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x36A06E4 Offset: 0x36A06E4 VA: 0x36A06E4
	private void UpdateMiniTips(bool isMini) { }

	// RVA: 0x36A4D80 Offset: 0x36A4D80 VA: 0x36A4D80
	private void OnIngameTipsChanged(int value) { }

	// RVA: 0x36A4DF0 Offset: 0x36A4DF0 VA: 0x36A4DF0
	public void .ctor() { }

	// RVA: 0x36A4FA0 Offset: 0x36A4FA0 VA: 0x36A4FA0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x36A4FA8 Offset: 0x36A4FA8 VA: 0x36A4FA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36A4FB0 Offset: 0x36A4FB0 VA: 0x36A4FB0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x36A4FB8 Offset: 0x36A4FB8 VA: 0x36A4FB8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x36A4FC0 Offset: 0x36A4FC0 VA: 0x36A4FC0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36A4FC8 Offset: 0x36A4FC8 VA: 0x36A4FC8
	public void <>iFixBaseProxy_OnUIClose() { }
}
