// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWB_Gacha_TW_ExchangeItemController : UIBaseController // TypeDefIndex: 20852
{

	// Fields
	public UIWB_Gacha_TW_ExchangeItemView m_View; // 0xB0
	public StatndardItemMiniData m_Data; // 0xB8
	private uint m_GachaID; // 0xC0
	private ChestSpecialExchangeDesc m_ExchangeItemInfo; // 0xC8
	public uint ExchangeNum; // 0xD0

	// Methods

	// RVA: 0x32AFA24 Offset: 0x32AFA24 VA: 0x32AFA24
	public static ResourceID GetResourceID() { }

	// RVA: 0x32AFAD8 Offset: 0x32AFAD8 VA: 0x32AFAD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32AFD0C Offset: 0x32AFD0C VA: 0x32AFD0C
	public void SetViewInfo(uint gachaID, ChestSpecialExchangeDesc info) { }

	// RVA: 0x32AFFEC Offset: 0x32AFFEC VA: 0x32AFFEC
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x32AFEC0 Offset: 0x32AFEC0 VA: 0x32AFEC0
	public void RefreshView() { }

	// RVA: 0x32B05D0 Offset: 0x32B05D0 VA: 0x32B05D0
	private void SetExchangeInfo() { }

	// RVA: 0x32B0864 Offset: 0x32B0864 VA: 0x32B0864
	public void ShowHideExchangeContainer(bool active) { }

	// RVA: 0x32B0784 Offset: 0x32B0784 VA: 0x32B0784
	private void ShowHideExchangeContainerInternal(bool active) { }

	// RVA: 0x32B08F8 Offset: 0x32B08F8 VA: 0x32B08F8
	public void OnItemBtnClicked() { }

	// RVA: 0x32B0958 Offset: 0x32B0958 VA: 0x32B0958
	private void OnBtnTipClick() { }

	// RVA: 0x32B04D4 Offset: 0x32B04D4 VA: 0x32B04D4
	public void SetQualityBG() { }

	// RVA: 0x32B00F0 Offset: 0x32B00F0 VA: 0x32B00F0
	public void RefreshBaseItemView(BaseItemInfo info) { }

	// RVA: 0x32B01BC Offset: 0x32B01BC VA: 0x32B01BC
	public void SetLimitTitleState(bool show) { }

	// RVA: 0x32B0238 Offset: 0x32B0238 VA: 0x32B0238
	public void SetClaimedState(bool show) { }

	// RVA: 0x32B03DC Offset: 0x32B03DC VA: 0x32B03DC
	public void SetLadderGotState(bool show) { }

	// RVA: 0x32B0330 Offset: 0x32B0330 VA: 0x32B0330
	public void SetHighLightState(bool show) { }

	// RVA: 0x32B02B4 Offset: 0x32B02B4 VA: 0x32B02B4
	public void SetGreyBGState(bool show) { }

	// RVA: 0x32B0458 Offset: 0x32B0458 VA: 0x32B0458
	public void SetOwnedState(bool show) { }

	// RVA: 0x32B0D8C Offset: 0x32B0D8C VA: 0x32B0D8C Slot: 40
	public override void Hide() { }

	// RVA: 0x32B0EFC Offset: 0x32B0EFC VA: 0x32B0EFC Slot: 39
	public override void Show() { }

	// RVA: 0x32B106C Offset: 0x32B106C VA: 0x32B106C
	public void .ctor() { }

	// RVA: 0x32B10F4 Offset: 0x32B10F4 VA: 0x32B10F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32B10FC Offset: 0x32B10FC VA: 0x32B10FC
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x32B1104 Offset: 0x32B1104 VA: 0x32B1104
	public void <>iFixBaseProxy_Show() { }
}
