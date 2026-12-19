// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudKillNotificationItem : MonoBehaviour // TypeDefIndex: 24455
{

	// Fields
	public GameObject InfoContainer; // 0x20
	public UILabel text; // 0x28
	public GameObject m_RedEnvelopeGo; // 0x30
	public UISprite m_NotifyIcon; // 0x38
	public UILabel m_RedEnvelopeLabel; // 0x40
	public GameObject m_RedEnvelopeBGTradition; // 0x48
	public GameObject m_RedEnvelopeBGCompact; // 0x50
	public UISprite m_BonusIcon; // 0x58
	public UIRelocateToLabelSprite m_EPKiller; // 0x60
	public UIRelocateToLabelSprite m_EPBeKiller; // 0x68
	public UIRelocateToLabelSprite m_BPKiller; // 0x70
	public UIRelocateToLabelSprite m_BPBeKiller; // 0x78
	public UIRelocateToLabelSprite m_BadgeKiller; // 0x80
	public UIRelocateToLabelSprite m_BadgeBeKiller; // 0x88
	public UILabel m_LeftText; // 0x90
	public UILabel m_RightText; // 0x98
	public UISprite m_WeaponIcon; // 0xA0
	public UISprite m_KillIcon; // 0xA8
	public UISprite m_KnockdownIcon; // 0xB0
	public UITable m_TwoTextTable; // 0xB8
	public UILabel m_BattleInfoText; // 0xC0
	public GameObject m_TwoTextGroup; // 0xC8
	public GameObject m_EpEffectGroup; // 0xD0
	public GameObject m_BadgeEffectGroup; // 0xD8
	private Timer m_ShowupTimer; // 0xE0
	private const string BP_ICON_SPRITE = "Minimap_BooyahPass_Kill";
	private string m_KillVerbColor; // 0xE8
	private MutableString m_TextBuilder; // 0xF0
	private bool m_isTwoText; // 0xF8
	private bool m_KillHasBp; // 0xF9
	private bool m_BeKillHasBp; // 0xFA

	// Properties
	public bool PlainVerbColor { set; }

	// Methods

	// RVA: 0x43C1244 Offset: 0x43C1244 VA: 0x43C1244
	public void set_PlainVerbColor(bool value) { }

	// RVA: 0x43C1308 Offset: 0x43C1308 VA: 0x43C1308
	public void SetActive(bool v) { }

	// RVA: 0x43C13B0 Offset: 0x43C13B0 VA: 0x43C13B0
	public bool IsActive(float gameTime) { }

	// RVA: 0x43C1454 Offset: 0x43C1454 VA: 0x43C1454
	public void MoveTo(UIHudKillNotificationItem item) { }

	// RVA: 0x43C1C28 Offset: 0x43C1C28 VA: 0x43C1C28
	private void EPEffectMoveTo(UIHudKillNotificationItem item) { }

	// RVA: 0x43C1DBC Offset: 0x43C1DBC VA: 0x43C1DBC
	private void BadgeEffectMoveTo(UIHudKillNotificationItem item) { }

	// RVA: 0x43C26BC Offset: 0x43C26BC VA: 0x43C26BC
	private void Awake() { }

	// RVA: 0x43C2C14 Offset: 0x43C2C14 VA: 0x43C2C14
	public void RefreshLayoutForLeftAligned(object[] param) { }

	// RVA: 0x43C2FC0 Offset: 0x43C2FC0 VA: 0x43C2FC0
	private void RefreshBattleInfoTextPosition() { }

	// RVA: 0x43C32A8 Offset: 0x43C32A8 VA: 0x43C32A8 Slot: 4
	public virtual void SetKillInfo(float gameTime, PendingNotification notification) { }

	// RVA: 0x43C362C Offset: 0x43C362C VA: 0x43C362C
	protected void SetTextInfo(PendingNotification notification) { }

	// RVA: 0x43C4F80 Offset: 0x43C4F80 VA: 0x43C4F80
	private void ShowSingleText(bool show, PendingNotification notification) { }

	// RVA: 0x43C5138 Offset: 0x43C5138 VA: 0x43C5138
	private void SetFFWSIcon(UILabel textContent, PendingNotification notification) { }

	// RVA: 0x43C4E5C Offset: 0x43C4E5C VA: 0x43C4E5C
	private ResourceID GetWeaponIconResourceId(uint notificationWeaponID) { }

	// RVA: 0x43C5074 Offset: 0x43C5074 VA: 0x43C5074
	private void SetWeaponIcon(ResourceID weaponIconResourceId) { }

	// RVA: 0x43C1F50 Offset: 0x43C1F50 VA: 0x43C1F50
	private void SetEpEffectTarget(bool isTwoText) { }

	// RVA: 0x43C23E8 Offset: 0x43C23E8 VA: 0x43C23E8
	private void SetBadgeEffect(bool isTwoText) { }

	// RVA: 0x43C52F4 Offset: 0x43C52F4 VA: 0x43C52F4
	public void .ctor() { }
}
