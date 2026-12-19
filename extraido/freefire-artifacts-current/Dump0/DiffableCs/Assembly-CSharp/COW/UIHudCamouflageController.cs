// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudCamouflageController : UIHudButtonBaseController // TypeDefIndex: 21205
{

	// Fields
	private UIHudCamouflageView m_View; // 0xB8
	private bool m_GetOn; // 0xC0
	private float m_CdTime; // 0xC4
	private float m_LeftTime; // 0xC8
	private Color m_NormalColor; // 0xCC
	private Color m_SelectedColor; // 0xDC
	public const uint VISIBILITY_STATE_CARRY = 134217728;
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 268435456;
	private bool m_HideOnOffForced; // 0xEC
	private readonly ResourceID m_CanUseHintVfxRes; // 0xF0
	private VisualInstanceHolder m_CanUseHintVfxHolder; // 0xF8

	// Methods

	// RVA: 0x345D6AC Offset: 0x345D6AC VA: 0x345D6AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x345D758 Offset: 0x345D758 VA: 0x345D758 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x345D7E0 Offset: 0x345D7E0 VA: 0x345D7E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x345DEBC Offset: 0x345DEBC VA: 0x345DEBC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x345E2D0 Offset: 0x345E2D0 VA: 0x345E2D0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x345E3B4 Offset: 0x345E3B4 VA: 0x345E3B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x345E7F4 Offset: 0x345E7F4 VA: 0x345E7F4 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x345E850 Offset: 0x345E850 VA: 0x345E850
	private void OnEquipChange(GEvent data) { }

	// RVA: 0x345E938 Offset: 0x345E938 VA: 0x345E938
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x345E9A0 Offset: 0x345E9A0 VA: 0x345E9A0
	private void OnPlayerStateChange(GEvent data) { }

	// RVA: 0x345EA08 Offset: 0x345EA08 VA: 0x345EA08
	private void OnPlayerSnowSlideChange() { }

	// RVA: 0x345EA68 Offset: 0x345EA68 VA: 0x345EA68
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x345EC24 Offset: 0x345EC24 VA: 0x345EC24
	private void OnCarryStateChanged() { }

	// RVA: 0x345ED74 Offset: 0x345ED74 VA: 0x345ED74
	private void OnFlightRoamInfoChanged() { }

	// RVA: 0x345EEAC Offset: 0x345EEAC VA: 0x345EEAC
	private void UpdateFlightRoamIcon(bool IsLocalPlayerStateChange, bool IsEnterFlight) { }

	// RVA: 0x345DF1C Offset: 0x345DF1C VA: 0x345DF1C
	private void UpdateShowHide() { }

	// RVA: 0x345F054 Offset: 0x345F054 VA: 0x345F054
	private void UpdateOnOff(Player localPlayer) { }

	// RVA: 0x345F3FC Offset: 0x345F3FC VA: 0x345F3FC
	private void SetGetOn(bool getOn, bool foceHideOnOff) { }

	// RVA: 0x345F1C4 Offset: 0x345F1C4 VA: 0x345F1C4
	private void UpdateCdBar(Player localPlayer, MLCCIBBAOAN type) { }

	// RVA: 0x345DE18 Offset: 0x345DE18 VA: 0x345DE18
	private void HideCdBar() { }

	// RVA: 0x345F608 Offset: 0x345F608 VA: 0x345F608
	private void Update() { }

	// RVA: 0x345F550 Offset: 0x345F550 VA: 0x345F550
	private void ShowCdBar(float cd, float remain) { }

	// RVA: 0x345FA8C Offset: 0x345FA8C VA: 0x345FA8C
	private void OnShow(bool show) { }

	// RVA: 0x345F924 Offset: 0x345F924 VA: 0x345F924
	private void CheckShowSnowSlideEquipmentUseHint() { }

	// RVA: 0x345FC24 Offset: 0x345FC24 VA: 0x345FC24
	private void ShowCanUseHintVfx(bool show) { }

	// RVA: 0x345FDA4 Offset: 0x345FDA4 VA: 0x345FDA4
	public void .ctor() { }

	// RVA: 0x345FE8C Offset: 0x345FE8C VA: 0x345FE8C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x345FE94 Offset: 0x345FE94 VA: 0x345FE94
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x345FE9C Offset: 0x345FE9C VA: 0x345FE9C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x345FF14 Offset: 0x345FF14 VA: 0x345FF14
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x345FF18 Offset: 0x345FF18 VA: 0x345FF18
	public void <>iFixBaseProxy_OnBtnClick() { }
}
