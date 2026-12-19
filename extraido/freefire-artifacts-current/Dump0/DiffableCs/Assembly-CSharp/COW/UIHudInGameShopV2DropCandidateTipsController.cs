// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudInGameShopV2DropCandidateTipsController : UIBaseController // TypeDefIndex: 17186
{

	// Fields
	private const string m_InAnimationName = "UIFX_UIHudInGameShopV2InventoryExchangeTips_Open";
	private const string m_DropAnimationName = "UIFX_UIHudInGameShopV2InventoryExchangeTips_Close";
	private UIHudInGameShopV2DropCandidateTipsView m_View; // 0xB0
	private CPDMBDFPHML m_DisplayedCandidate; // 0xB8

	// Properties
	public CPDMBDFPHML DisplayedCandidate { get; }

	// Methods

	// RVA: 0x212904C Offset: 0x212904C VA: 0x212904C
	public CPDMBDFPHML get_DisplayedCandidate() { }

	// RVA: 0x21290C0 Offset: 0x21290C0 VA: 0x21290C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x212916C Offset: 0x212916C VA: 0x212916C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21292FC Offset: 0x21292FC VA: 0x21292FC
	private void SetupDefaultState() { }

	// RVA: 0x21294D8 Offset: 0x21294D8 VA: 0x21294D8
	private void UpdateTipsContent(CPDMBDFPHML dropCandidate, LGDPEFPFOBK dropInventory) { }

	// RVA: 0x2129A7C Offset: 0x2129A7C VA: 0x2129A7C
	public void SetViewData(CPDMBDFPHML dropCandidate) { }

	// RVA: 0x2129C90 Offset: 0x2129C90 VA: 0x2129C90
	public void InvalidateCandidate() { }

	// RVA: 0x2129D34 Offset: 0x2129D34 VA: 0x2129D34
	public void PlayInAnimation() { }

	// RVA: 0x2129E00 Offset: 0x2129E00 VA: 0x2129E00
	public float PlayDropAnimation() { }

	// RVA: 0x2129F00 Offset: 0x2129F00 VA: 0x2129F00
	public void .ctor() { }

	// RVA: 0x2129F88 Offset: 0x2129F88 VA: 0x2129F88
	public void <>iFixBaseProxy_OnUIInit() { }
}
