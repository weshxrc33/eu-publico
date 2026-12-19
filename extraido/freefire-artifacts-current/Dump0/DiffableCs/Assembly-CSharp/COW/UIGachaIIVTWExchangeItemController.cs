// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIIVTWExchangeItemController : UIBaseController // TypeDefIndex: 20903
{

	// Fields
	public UIGachaIIV1_TWIIVExchangeItemView m_View; // 0xB0
	public StatndardItemMiniData m_Data; // 0xB8
	private uint m_GachaID; // 0xC0
	private ChestSpecialExchangeDesc m_ExchangeItemInfo; // 0xC8
	public uint ExchangeNum; // 0xD0

	// Methods

	// RVA: 0x32DF8BC Offset: 0x32DF8BC VA: 0x32DF8BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x32DF970 Offset: 0x32DF970 VA: 0x32DF970 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32DFBCC Offset: 0x32DFBCC VA: 0x32DFBCC
	public void SetViewInfo(uint gachaID, ChestSpecialExchangeDesc info) { }

	// RVA: 0x32DFEAC Offset: 0x32DFEAC VA: 0x32DFEAC
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x32DFD80 Offset: 0x32DFD80 VA: 0x32DFD80
	public void RefreshView() { }

	// RVA: 0x32E0460 Offset: 0x32E0460 VA: 0x32E0460
	private void SetExchangeInfo() { }

	// RVA: 0x32E06F4 Offset: 0x32E06F4 VA: 0x32E06F4
	public void ShowHideExchangeContainer(bool active) { }

	// RVA: 0x32E0614 Offset: 0x32E0614 VA: 0x32E0614
	private void ShowHideExchangeContainerInternal(bool active) { }

	// RVA: 0x32E0788 Offset: 0x32E0788 VA: 0x32E0788
	public void OnItemBtnClicked() { }

	// RVA: 0x32E07E8 Offset: 0x32E07E8 VA: 0x32E07E8
	private void OnBtnTipClick() { }

	// RVA: 0x32E0364 Offset: 0x32E0364 VA: 0x32E0364
	public void SetQualityBG() { }

	// RVA: 0x32DFFB0 Offset: 0x32DFFB0 VA: 0x32DFFB0
	public void RefreshBaseItemView(BaseItemInfo info) { }

	// RVA: 0x32E007C Offset: 0x32E007C VA: 0x32E007C
	public void SetLimitTitleState(bool show) { }

	// RVA: 0x32E00F8 Offset: 0x32E00F8 VA: 0x32E00F8
	public void SetClaimedState(bool show) { }

	// RVA: 0x32E026C Offset: 0x32E026C VA: 0x32E026C
	public void SetLadderGotState(bool show) { }

	// RVA: 0x32E01F0 Offset: 0x32E01F0 VA: 0x32E01F0
	public void SetHighLightState(bool show) { }

	// RVA: 0x32E0174 Offset: 0x32E0174 VA: 0x32E0174
	public void SetGreyBGState(bool show) { }

	// RVA: 0x32E02E8 Offset: 0x32E02E8 VA: 0x32E02E8
	public void SetOwnedState(bool show) { }

	// RVA: 0x32E0C1C Offset: 0x32E0C1C VA: 0x32E0C1C Slot: 40
	public override void Hide() { }

	// RVA: 0x32E0D8C Offset: 0x32E0D8C VA: 0x32E0D8C Slot: 39
	public override void Show() { }

	// RVA: 0x32E0EFC Offset: 0x32E0EFC VA: 0x32E0EFC
	public void .ctor() { }

	// RVA: 0x32E0F84 Offset: 0x32E0F84 VA: 0x32E0F84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32E0F8C Offset: 0x32E0F8C VA: 0x32E0F8C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x32E0F94 Offset: 0x32E0F94 VA: 0x32E0F94
	public void <>iFixBaseProxy_Show() { }
}
