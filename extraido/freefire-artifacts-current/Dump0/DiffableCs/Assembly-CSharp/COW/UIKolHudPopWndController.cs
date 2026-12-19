// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIKolHudPopWndController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19093
{

	// Fields
	private UIKolHudPopWndView m_View; // 0xF0
	private UIKolHudFastPreviewController m_HudFastPreviewController; // 0xF8
	private UIModelKolHud m_ModelKolHud; // 0x100
	private UIModelSetting m_ModelSetting; // 0x108
	private List<KolHudItemData> m_FilterKolItemDataList; // 0x110
	private uint m_FilterTagID; // 0x118
	private bool m_IsSearchEnable; // 0x11C
	private ulong m_SearchEndTime; // 0x120
	private const int SEARCH_COOLDOWN_SEC = 3;
	private uint m_SearchCountDownCallID; // 0x128
	private UIPopMenuSmallControler m_FilterCtrl; // 0x130
	private List<PopMenuData> m_FilterPopDatas; // 0x138
	private ulong m_SelectedAccountId; // 0x140
	private uint m_SelectedHudIndex; // 0x148
	private string m_SelectedHudDesc; // 0x150
	private bool m_IsUseSensitivity; // 0x158
	private UICommonGuideController m_GuideController; // 0x160
	private List<UIHudUploadTagController> m_TagControllerList; // 0x168
	private bool m_IsShowPreviewChosen; // 0x170

	// Methods

	// RVA: 0x2A269B0 Offset: 0x2A269B0 VA: 0x2A269B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A26A64 Offset: 0x2A26A64 VA: 0x2A26A64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A27288 Offset: 0x2A27288 VA: 0x2A27288 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2A274D4 Offset: 0x2A274D4 VA: 0x2A274D4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A276DC Offset: 0x2A276DC VA: 0x2A276DC
	private void InitFilterNode() { }

	// RVA: 0x2A2765C Offset: 0x2A2765C VA: 0x2A2765C
	private void InitKolItemList() { }

	// RVA: 0x2A27A18 Offset: 0x2A27A18 VA: 0x2A27A18
	private void InitShareCodeGuide() { }

	// RVA: 0x2A27CB8 Offset: 0x2A27CB8 VA: 0x2A27CB8
	private void RefreshKolItemList() { }

	// RVA: 0x2A28080 Offset: 0x2A28080 VA: 0x2A28080
	private void OnUseSensitivityChange() { }

	// RVA: 0x2A280F8 Offset: 0x2A280F8 VA: 0x2A280F8
	private void OnSearchEntrenceClick() { }

	// RVA: 0x2A281B0 Offset: 0x2A281B0 VA: 0x2A281B0
	private void OnClickClearButton() { }

	// RVA: 0x2A282A4 Offset: 0x2A282A4 VA: 0x2A282A4
	private void OnSearchInputChanged() { }

	// RVA: 0x2A28380 Offset: 0x2A28380 VA: 0x2A28380
	private void OnClickSearchButton() { }

	// RVA: 0x2A28558 Offset: 0x2A28558 VA: 0x2A28558
	private void OnSearchCountDownStarted() { }

	// RVA: 0x2A28738 Offset: 0x2A28738 VA: 0x2A28738
	private void OnSearchCountDownFinished() { }

	// RVA: 0x2A28604 Offset: 0x2A28604 VA: 0x2A28604
	private void SearchCountDown() { }

	// RVA: 0x2A28844 Offset: 0x2A28844 VA: 0x2A28844
	private void OnQuitSerachClick() { }

	// RVA: 0x2A28A10 Offset: 0x2A28A10 VA: 0x2A28A10
	private void OnFilterItemClick(object obj) { }

	// RVA: 0x2A28AFC Offset: 0x2A28AFC VA: 0x2A28AFC
	private void OnFilterClick() { }

	// RVA: 0x2A29120 Offset: 0x2A29120 VA: 0x2A29120
	private void OnQRCodeInputGetFocus() { }

	// RVA: 0x2A29230 Offset: 0x2A29230 VA: 0x2A29230
	private void OnUseShareCode() { }

	// RVA: 0x2A294E8 Offset: 0x2A294E8 VA: 0x2A294E8
	private void HandleUseHudSettingRes(CSUseHudSettingsShareCodeRes data) { }

	// RVA: 0x2A29C80 Offset: 0x2A29C80 VA: 0x2A29C80
	public void OnQrCodeSuccess(byte[] hud_settings, string playerName, ulong player_id) { }

	// RVA: 0x2A2A478 Offset: 0x2A2A478 VA: 0x2A2A478
	public void OnSureUseQrCode(byte[] hud_settings, string playerName, ulong player_id, bool isUseSensitivity) { }

	// RVA: 0x2A2A7B8 Offset: 0x2A2A7B8 VA: 0x2A2A7B8
	private void OnPreviewSensivityEntranceClick() { }

	// RVA: 0x2A2ACDC Offset: 0x2A2ACDC VA: 0x2A2ACDC
	private void OnClickCUseHudButton() { }

	// RVA: 0x2A2B38C Offset: 0x2A2B38C VA: 0x2A2B38C
	private void OnPreviewHudClick() { }

	// RVA: 0x2A2B598 Offset: 0x2A2B598 VA: 0x2A2B598
	private void OnClickDetailButton() { }

	// RVA: 0x2A2B6B0 Offset: 0x2A2B6B0 VA: 0x2A2B6B0
	private void OnClickScanQRButton() { }

	// RVA: 0x2A2B810 Offset: 0x2A2B810 VA: 0x2A2B810 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A2B874 Offset: 0x2A2B874 VA: 0x2A2B874 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A2BC84 Offset: 0x2A2BC84 VA: 0x2A2BC84 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A2BD40 Offset: 0x2A2BD40 VA: 0x2A2BD40 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2A2BE20 Offset: 0x2A2BE20 VA: 0x2A2BE20 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2A26828 Offset: 0x2A26828 VA: 0x2A26828
	public void RefreshKolItemChosen(uint hud_index, ulong account_id) { }

	// RVA: 0x2A2BB64 Offset: 0x2A2BB64 VA: 0x2A2BB64
	public void RefreshKolHudList(List<ulong> accountIdList, List<uint> hudIndexList) { }

	// RVA: 0x2A2BE90 Offset: 0x2A2BE90 VA: 0x2A2BE90
	public void RefreshFastPreview(KolHudDetail itemData, ulong account_id, uint hud_index) { }

	// RVA: 0x2A2C58C Offset: 0x2A2C58C VA: 0x2A2C58C
	public void RefreshShowPreviewChosen() { }

	// RVA: 0x2A2C5F0 Offset: 0x2A2C5F0 VA: 0x2A2C5F0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A2C760 Offset: 0x2A2C760 VA: 0x2A2C760
	private void <OnUIInit>b__20_0() { }

	// RVA: 0x2A2C764 Offset: 0x2A2C764 VA: 0x2A2C764
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A2C76C Offset: 0x2A2C76C VA: 0x2A2C76C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2A2C774 Offset: 0x2A2C774 VA: 0x2A2C774
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A2C77C Offset: 0x2A2C77C VA: 0x2A2C77C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19092
{

	// Fields
	public static readonly UIKolHudPopWndController.<>c <>9; // 0x0
	public static Action <>9__25_0; // 0x8

	// Methods

	// RVA: 0x2A2C784 Offset: 0x2A2C784 VA: 0x2A2C784
	private static void .cctor() { }

	// RVA: 0x2A2C7E8 Offset: 0x2A2C7E8 VA: 0x2A2C7E8
	public void .ctor() { }

	// RVA: 0x2A2C7F0 Offset: 0x2A2C7F0 VA: 0x2A2C7F0
	internal void <InitShareCodeGuide>b__25_0() { }
}
