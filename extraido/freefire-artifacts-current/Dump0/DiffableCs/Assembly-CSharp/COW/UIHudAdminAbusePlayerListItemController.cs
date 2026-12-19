// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAdminAbusePlayerListItemController : UIEasyListItemController // TypeDefIndex: 15810
{

	// Fields
	private UIHudAdminAbusePlayerListGroupItemView m_View; // 0xC8
	private PlayerListPlayerData m_Data; // 0xD0
	private AdminAbusePlayerBuffIcons m_BuffIcons; // 0xD8
	private bool m_IsSingleMode; // 0xE0
	public static bool IsSingleMode; // 0x0

	// Properties
	internal PlayerListPlayerData Data { get; }

	// Methods

	// RVA: 0x1AEA900 Offset: 0x1AEA900 VA: 0x1AEA900
	internal PlayerListPlayerData get_Data() { }

	// RVA: 0x1AECAA0 Offset: 0x1AECAA0 VA: 0x1AECAA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AECB94 Offset: 0x1AECB94 VA: 0x1AECB94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AED334 Offset: 0x1AED334 VA: 0x1AED334 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AECE10 Offset: 0x1AECE10 VA: 0x1AECE10
	private void InjectComponentsFromView() { }

	// RVA: 0x1AED4A4 Offset: 0x1AED4A4 VA: 0x1AED4A4 Slot: 56
	public override void SetViewData(object data, int dataIndex) { }

	// RVA: 0x1AEC5BC Offset: 0x1AEC5BC VA: 0x1AEC5BC
	public void RefreshRow(PlayerListPlayerData data) { }

	// RVA: 0x1AE9E04 Offset: 0x1AE9E04 VA: 0x1AE9E04
	public void RefreshStateIcons() { }

	// RVA: 0x1AEDEDC Offset: 0x1AEDEDC VA: 0x1AEDEDC
	private void OnBuffStatesClick() { }

	// RVA: 0x1AEAB58 Offset: 0x1AEAB58 VA: 0x1AEAB58
	public void SetSelected(bool selected) { }

	// RVA: 0x1AED588 Offset: 0x1AED588 VA: 0x1AED588
	private UIHudAdminAbusePlayerListController GetListController() { }

	// RVA: 0x1AEE024 Offset: 0x1AEE024 VA: 0x1AEE024
	private UIHudAdminAbusePanelController GetPanelController() { }

	// RVA: 0x1AEE144 Offset: 0x1AEE144 VA: 0x1AEE144
	private void OnSelectBtnClick() { }

	// RVA: 0x1AEE224 Offset: 0x1AEE224 VA: 0x1AEE224
	private void OnOperationBtnClick() { }

	// RVA: 0x1AEE75C Offset: 0x1AEE75C VA: 0x1AEE75C
	public void .ctor() { }

	// RVA: 0x1AEE764 Offset: 0x1AEE764 VA: 0x1AEE764
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AEE76C Offset: 0x1AEE76C VA: 0x1AEE76C
	public void <>iFixBaseProxy_OnUIClose() { }
}
