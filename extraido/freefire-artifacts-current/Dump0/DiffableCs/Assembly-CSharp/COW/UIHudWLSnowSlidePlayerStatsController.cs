// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWLSnowSlidePlayerStatsController : UIHudButtonBaseController // TypeDefIndex: 14267
{

	// Fields
	public const string BUTTON_MAPPING_NAME = "WLSnowSlidePlayerStats";
	private UIHudWLSnowSlidePlayerStatsView m_View; // 0xB8
	private bool m_GetOn; // 0xC0
	private float m_CdTime; // 0xC4
	private float m_LeftTime; // 0xC8
	private uint m_SnowSlideEnergyFullVfxHolder; // 0xCC
	private readonly ResourceID m_CanUseHintVfxRes; // 0xD0
	private VisualInstanceHolder m_CanUseHintVfxHolder; // 0xD8

	// Methods

	// RVA: 0x77E0AE4 Offset: 0x77E0AE4 VA: 0x77E0AE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x77E0B88 Offset: 0x77E0B88 VA: 0x77E0B88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x77E10D8 Offset: 0x77E10D8 VA: 0x77E10D8 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x77E1158 Offset: 0x77E1158 VA: 0x77E1158
	private void OnEnergyChange(int currentEP, float maxEP) { }

	// RVA: 0x77E1218 Offset: 0x77E1218 VA: 0x77E1218
	private void PlayEnergyFullVfx() { }

	// RVA: 0x77E141C Offset: 0x77E141C VA: 0x77E141C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x77E17B4 Offset: 0x77E17B4 VA: 0x77E17B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x77E1928 Offset: 0x77E1928 VA: 0x77E1928
	private void OnPlayerStateChange(GEvent data) { }

	// RVA: 0x77E1988 Offset: 0x77E1988 VA: 0x77E1988
	private void OnAddLocalPlayer() { }

	// RVA: 0x77E19E0 Offset: 0x77E19E0 VA: 0x77E19E0
	private void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x77E1A40 Offset: 0x77E1A40 VA: 0x77E1A40 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x77E1B88 Offset: 0x77E1B88 VA: 0x77E1B88
	private void OnActionBtnClick() { }

	// RVA: 0x77E1CB4 Offset: 0x77E1CB4 VA: 0x77E1CB4
	private void OnPickUpSnowSlideItem(bool isVisible) { }

	// RVA: 0x77E161C Offset: 0x77E161C VA: 0x77E161C
	private void UpdateShowHide() { }

	// RVA: 0x77E1D44 Offset: 0x77E1D44 VA: 0x77E1D44
	private void UpdateOnOff(Player localPlayer) { }

	// RVA: 0x77E1F84 Offset: 0x77E1F84 VA: 0x77E1F84
	private void SetGetOn(bool getOn) { }

	// RVA: 0x77E1E3C Offset: 0x77E1E3C VA: 0x77E1E3C
	private void UpdateCdBar(Player localPlayer) { }

	// RVA: 0x77E103C Offset: 0x77E103C VA: 0x77E103C
	private void HideCdBar() { }

	// RVA: 0x77E20F8 Offset: 0x77E20F8 VA: 0x77E20F8
	private void Update() { }

	// RVA: 0x77E2048 Offset: 0x77E2048 VA: 0x77E2048
	private void ShowCdBar(float cd, float remain) { }

	// RVA: 0x77E23A4 Offset: 0x77E23A4 VA: 0x77E23A4
	private void OnPlayerSnowSlideChange() { }

	// RVA: 0x77E2244 Offset: 0x77E2244 VA: 0x77E2244
	private void CheckShowSnowSlideEquipmentUseHint() { }

	// RVA: 0x77E23FC Offset: 0x77E23FC VA: 0x77E23FC
	private void ShowCanUseHintVfx(bool show) { }

	// RVA: 0x77E2574 Offset: 0x77E2574 VA: 0x77E2574
	public void .ctor() { }

	// RVA: 0x77E25EC Offset: 0x77E25EC VA: 0x77E25EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x77E25F4 Offset: 0x77E25F4 VA: 0x77E25F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x77E25FC Offset: 0x77E25FC VA: 0x77E25FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x77E2604 Offset: 0x77E2604 VA: 0x77E2604
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
