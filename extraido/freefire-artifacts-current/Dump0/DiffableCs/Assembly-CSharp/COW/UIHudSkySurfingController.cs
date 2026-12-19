// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSkySurfingController : UIHudButtonBaseController // TypeDefIndex: 22045
{

	// Fields
	private UIHudSkySurfingView m_View; // 0xB8
	private bool m_IsHighlight; // 0xC0
	private bool m_HaveFlilght; // 0xC1
	private const string m_SkySurfingIcon = "UI_icon_SkydivingStance";
	private const string m_SkySurfingIconHighLight = "UI_icon_SkydivingStance_choose";
	private const string m_SkyFlightSurfingIcon = "UI_icon_Mounts_Dive";
	private const string m_SkyFlightSurfingIconHighLight = "UI_icon_Mounts_Dive_Choose";
	public const uint VISIBILITY_STATE_FAST_FALLING = 268435456;
	private uint m_IIVWeakEffect; // 0xC4
	private uint m_IIVEffect; // 0xC8
	private uint m_FullScreenVfxId; // 0xCC

	// Methods

	// RVA: 0x38E7DB0 Offset: 0x38E7DB0 VA: 0x38E7DB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x38E7E5C Offset: 0x38E7E5C VA: 0x38E7E5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38E8470 Offset: 0x38E8470 VA: 0x38E8470 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38E8338 Offset: 0x38E8338 VA: 0x38E8338
	private void InitIsNewUI() { }

	// RVA: 0x38E8740 Offset: 0x38E8740 VA: 0x38E8740 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x38E87C8 Offset: 0x38E87C8 VA: 0x38E87C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38E8B50 Offset: 0x38E8B50 VA: 0x38E8B50
	private void Update() { }

	// RVA: 0x38E9308 Offset: 0x38E9308 VA: 0x38E9308
	private void RefreshVisibilityWithFastFalling(bool isEnter) { }

	// RVA: 0x38E925C Offset: 0x38E925C VA: 0x38E925C
	private void SetHightlight(bool highlight, bool haveFlilght) { }

	// RVA: 0x38E88F8 Offset: 0x38E88F8 VA: 0x38E88F8
	private void RefreshIcon() { }

	// RVA: 0x38E9494 Offset: 0x38E9494 VA: 0x38E9494
	private void SetSkySurfingIconView(string spriteName, bool useHighlightColor = false) { }

	// RVA: 0x38E966C Offset: 0x38E966C VA: 0x38E966C
	private void OnStopSkySurfing() { }

	// RVA: 0x38E97DC Offset: 0x38E97DC VA: 0x38E97DC
	private void OnSkydivingBackToOnBoard() { }

	// RVA: 0x38E9850 Offset: 0x38E9850 VA: 0x38E9850
	private void OnStartSkyDiving() { }

	// RVA: 0x38E9B54 Offset: 0x38E9B54 VA: 0x38E9B54
	private void OnShowSurfingTutorial() { }

	// RVA: 0x38E9C40 Offset: 0x38E9C40 VA: 0x38E9C40
	private void OnLocalPlayerTeamParachuteModeChange(int parachuteMode) { }

	// RVA: 0x38E9DC4 Offset: 0x38E9DC4 VA: 0x38E9DC4 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x38E9EBC Offset: 0x38E9EBC VA: 0x38E9EBC
	public void .ctor() { }

	// RVA: 0x38E9EC4 Offset: 0x38E9EC4 VA: 0x38E9EC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38E9ECC Offset: 0x38E9ECC VA: 0x38E9ECC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x38E9ED4 Offset: 0x38E9ED4 VA: 0x38E9ED4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38E9EDC Offset: 0x38E9EDC VA: 0x38E9EDC
	public void <>iFixBaseProxy_OnBtnDown() { }
}
