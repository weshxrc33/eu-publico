// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReviveBubbleController : UIBaseController // TypeDefIndex: 21925
{

	// Fields
	public const uint VISIBILITY_STATE_LocalPlayerPendingRevive = 268435456;
	public const uint VISIBILITY_STATE_KillCamntry = 268435456;
	private UIHudReviveBubbleView m_View; // 0xB0
	private VisualInstanceHolder m_UIFXInactiveProgress; // 0xB8

	// Methods

	// RVA: 0x3865E48 Offset: 0x3865E48 VA: 0x3865E48
	public static ResourceID GetResourceID() { }

	// RVA: 0x3865EFC Offset: 0x3865EFC VA: 0x3865EFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38663C8 Offset: 0x38663C8 VA: 0x38663C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3866450 Offset: 0x3866450 VA: 0x3866450 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3866A10 Offset: 0x3866A10 VA: 0x3866A10
	private void ClaimReviveCardBubble() { }

	// RVA: 0x3866B70 Offset: 0x3866B70 VA: 0x3866B70
	private void Update() { }

	// RVA: 0x3866550 Offset: 0x3866550 VA: 0x3866550
	private void RefreshBubbleState() { }

	// RVA: 0x3866BD0 Offset: 0x3866BD0 VA: 0x3866BD0
	private void OnBtnClaimClick() { }

	// RVA: 0x3866C74 Offset: 0x3866C74 VA: 0x3866C74
	private void OnKillCamEntryVisibilityChange(bool show) { }

	// RVA: 0x3866CE8 Offset: 0x3866CE8 VA: 0x3866CE8
	private void OnQuitRevive(uint playerId) { }

	// RVA: 0x3866E10 Offset: 0x3866E10 VA: 0x3866E10
	public void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3866FDC Offset: 0x3866FDC VA: 0x3866FDC
	public void .ctor() { }

	// RVA: 0x3867064 Offset: 0x3867064 VA: 0x3867064
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x386706C Offset: 0x386706C VA: 0x386706C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3867074 Offset: 0x3867074 VA: 0x3867074
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
