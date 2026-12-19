// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbusePanelController : UIBaseController // TypeDefIndex: 15795
{

	// Fields
	private UIHudAdminAbusePanelView m_View; // 0xB0
	private readonly Dictionary<uint, UIHudAdminAbuseSubPanelBase> m_TabCache; // 0xB8
	private UIHudAdminAbuseSubPanelBase m_CurTabPanel; // 0xC0
	private UIHudAdminAbusePanelController.EAdminAbuseTab m_CurTab; // 0xC8
	private UIClickMask m_ClickMask; // 0xD0
	private UIBaseController m_PickupSelectionController; // 0xD8

	// Methods

	// RVA: 0x1ADF828 Offset: 0x1ADF828 VA: 0x1ADF828
	public static ResourceID GetResourceID() { }

	// RVA: 0x1ADF8D4 Offset: 0x1ADF8D4 VA: 0x1ADF8D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1ADFC08 Offset: 0x1ADFC08 VA: 0x1ADFC08 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1AE0060 Offset: 0x1AE0060 VA: 0x1AE0060 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1AE0134 Offset: 0x1AE0134 VA: 0x1AE0134 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1ADFECC Offset: 0x1ADFECC VA: 0x1ADFECC
	private void CreateClickMask() { }

	// RVA: 0x1AE02E8 Offset: 0x1AE02E8 VA: 0x1AE02E8
	public void RegisterPickupSelectionController(UIBaseController controller) { }

	// RVA: 0x1AE0350 Offset: 0x1AE0350 VA: 0x1AE0350
	private bool CanCheckOutsideClick() { }

	// RVA: 0x1AE026C Offset: 0x1AE026C VA: 0x1AE026C
	private void DestroyClickMask() { }

	// RVA: 0x1AE0678 Offset: 0x1AE0678 VA: 0x1AE0678
	private void OnGamePlayBtnClick() { }

	// RVA: 0x1AE06D4 Offset: 0x1AE06D4 VA: 0x1AE06D4
	private void OnPlayerListBtnClick() { }

	// RVA: 0x1AE0730 Offset: 0x1AE0730 VA: 0x1AE0730
	private void OnHistoryBtnClick() { }

	// RVA: 0x1AE078C Offset: 0x1AE078C VA: 0x1AE078C
	private void OnCloseBtnClick() { }

	// RVA: 0x1AE07E8 Offset: 0x1AE07E8 VA: 0x1AE07E8
	public bool OpenGamePlayCommonWithTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1ADFD14 Offset: 0x1ADFD14 VA: 0x1ADFD14
	private void SwitchTab(UIHudAdminAbusePanelController.EAdminAbuseTab tab) { }

	// RVA: 0x1AE09A8 Offset: 0x1AE09A8 VA: 0x1AE09A8
	private UIHudAdminAbuseSubPanelBase GetOrCreateTabPanel(UIHudAdminAbusePanelController.EAdminAbuseTab tab) { }

	// RVA: 0x1AE0CB0 Offset: 0x1AE0CB0 VA: 0x1AE0CB0
	private void RefreshTabSelectedState(UIHudAdminAbusePanelController.EAdminAbuseTab tab) { }

	// RVA: 0x1AE0D68 Offset: 0x1AE0D68 VA: 0x1AE0D68
	public void .ctor() { }

	// RVA: 0x1AE0E20 Offset: 0x1AE0E20 VA: 0x1AE0E20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AE0E28 Offset: 0x1AE0E28 VA: 0x1AE0E28
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1AE0E30 Offset: 0x1AE0E30 VA: 0x1AE0E30
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1AE0E38 Offset: 0x1AE0E38 VA: 0x1AE0E38
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAdminAbuseTab // TypeDefIndex: 15794
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbusePanelController.EAdminAbuseTab GamePlay = 0;
	public const UIHudAdminAbusePanelController.EAdminAbuseTab PlayerList = 1;
	public const UIHudAdminAbusePanelController.EAdminAbuseTab History = 2;
}
