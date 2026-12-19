// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLobbySocialAreaDanceBannerController : UIBaseController // TypeDefIndex: 17444
{

	// Fields
	private UIHudLobbySocialAreaDanceBannerView m_View; // 0xB0
	private uint m_DelayCallID; // 0xB8
	private uint m_IconTicket; // 0xBC
	private float m_LastShowTime; // 0xC0
	private ELobbySocialAreaBannerType m_CurrentType; // 0xC4
	private const float BANNER_DURATION = 3;
	private const string DanceIconSprite = "FF_UI_Ninth_SocialLobby_Hud_DanceGold_01";
	private const string CarryIconSprite = "FF_UI_Ninth_SocialLobby_Hud_LiftGold_03";
	private const string DanceLocKey = "T_54_ZCS_SOCIALLOBBY_DANCE_DANCENOW";
	private const string CarryNoticeLocKey = "T_54_ZCS_SOCIALLOBBY_SRB_NOTICECARRY";
	private const string RideNoticeLocKey = "T_54_ZCS_SOCIALLOBBY_SRB_NOTICERIDE";

	// Properties
	public ELobbySocialAreaBannerType CurrentType { get; }
	public bool IsShowing { get; }

	// Methods

	// RVA: 0x225CFBC Offset: 0x225CFBC VA: 0x225CFBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x225D070 Offset: 0x225D070 VA: 0x225D070 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x225D20C Offset: 0x225D20C VA: 0x225D20C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x225D3E8 Offset: 0x225D3E8 VA: 0x225D3E8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x225D45C Offset: 0x225D45C VA: 0x225D45C
	public ELobbySocialAreaBannerType get_CurrentType() { }

	// RVA: 0x225D4BC Offset: 0x225D4BC VA: 0x225D4BC
	public bool get_IsShowing() { }

	// RVA: 0x225D524 Offset: 0x225D524 VA: 0x225D524
	public void ShowDanceBanner(bool ignoreCd = false) { }

	// RVA: 0x225D834 Offset: 0x225D834 VA: 0x225D834
	public void ShowCarryNotice(bool isCarrier) { }

	// RVA: 0x225D678 Offset: 0x225D678 VA: 0x225D678
	private void ShowBannerInternal(ELobbySocialAreaBannerType type, string locKey, string iconSprite) { }

	// RVA: 0x225D910 Offset: 0x225D910 VA: 0x225D910
	private void SetIconAsync(string spriteName) { }

	// RVA: 0x225D33C Offset: 0x225D33C VA: 0x225D33C
	private void CancelIconLoad() { }

	// RVA: 0x225DB08 Offset: 0x225DB08 VA: 0x225DB08
	private void AutoHide() { }

	// RVA: 0x225D280 Offset: 0x225D280 VA: 0x225D280
	private void CancelDelayCall() { }

	// RVA: 0x225DC00 Offset: 0x225DC00 VA: 0x225DC00
	public void .ctor() { }

	// RVA: 0x225DCA0 Offset: 0x225DCA0 VA: 0x225DCA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225DCA8 Offset: 0x225DCA8 VA: 0x225DCA8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x225DCB0 Offset: 0x225DCB0 VA: 0x225DCB0
	public void <>iFixBaseProxy_OnDestroy() { }
}
