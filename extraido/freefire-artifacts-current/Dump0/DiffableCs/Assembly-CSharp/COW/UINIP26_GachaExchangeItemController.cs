// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26_GachaExchangeItemController : UIBaseController // TypeDefIndex: 22884
{

	// Fields
	public UINIP26_GachaExchangeItemView m_View; // 0xB0
	public StatndardItemMiniData m_Data; // 0xB8
	private uint m_GachaID; // 0xC0
	private ChestSpecialExchangeDesc m_ExchangeItemInfo; // 0xC8

	// Methods

	// RVA: 0x3D0D4D4 Offset: 0x3D0D4D4 VA: 0x3D0D4D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D0D588 Offset: 0x3D0D588 VA: 0x3D0D588 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D0D724 Offset: 0x3D0D724 VA: 0x3D0D724
	public void SetViewInfo(uint gachaID, ChestSpecialExchangeDesc info, bool hasTween = true) { }

	// RVA: 0x3D0D8FC Offset: 0x3D0D8FC VA: 0x3D0D8FC
	public void RefreshView() { }

	// RVA: 0x3D0DF28 Offset: 0x3D0DF28 VA: 0x3D0DF28
	private void SetExchangeInfo() { }

	// RVA: 0x3D0E198 Offset: 0x3D0E198 VA: 0x3D0E198
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x3D0E29C Offset: 0x3D0E29C VA: 0x3D0E29C
	public void ShowHideExchangeContainer(bool active) { }

	// RVA: 0x3D0E0D8 Offset: 0x3D0E0D8 VA: 0x3D0E0D8
	private void ShowHideExchangeContainerInternal(bool active) { }

	// RVA: 0x3D0E330 Offset: 0x3D0E330 VA: 0x3D0E330
	public void OnItemBtnClicked() { }

	// RVA: 0x3D0E390 Offset: 0x3D0E390 VA: 0x3D0E390
	private void OnBtnTipClick() { }

	// RVA: 0x3D0DE2C Offset: 0x3D0DE2C VA: 0x3D0DE2C
	public void SetQualityBG() { }

	// RVA: 0x3D0DA80 Offset: 0x3D0DA80 VA: 0x3D0DA80
	public void RefreshBaseItemView(BaseItemInfo info) { }

	// RVA: 0x3D0DB44 Offset: 0x3D0DB44 VA: 0x3D0DB44
	public void SetLimitTitleState(bool show) { }

	// RVA: 0x3D0DBC0 Offset: 0x3D0DBC0 VA: 0x3D0DBC0
	public void SetClaimedState(bool show) { }

	// RVA: 0x3D0DD34 Offset: 0x3D0DD34 VA: 0x3D0DD34
	public void SetLadderGotState(bool show) { }

	// RVA: 0x3D0DCB8 Offset: 0x3D0DCB8 VA: 0x3D0DCB8
	public void SetHighLightState(bool show) { }

	// RVA: 0x3D0DC3C Offset: 0x3D0DC3C VA: 0x3D0DC3C
	public void SetGreyBGState(bool show) { }

	// RVA: 0x3D0DDB0 Offset: 0x3D0DDB0 VA: 0x3D0DDB0
	public void SetOwnedState(bool show) { }

	// RVA: 0x3D0E4D4 Offset: 0x3D0E4D4 VA: 0x3D0E4D4 Slot: 40
	public override void Hide() { }

	// RVA: 0x3D0E644 Offset: 0x3D0E644 VA: 0x3D0E644 Slot: 39
	public override void Show() { }

	// RVA: 0x3D0E7B4 Offset: 0x3D0E7B4 VA: 0x3D0E7B4
	public void .ctor() { }

	// RVA: 0x3D0E83C Offset: 0x3D0E83C VA: 0x3D0E83C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D0E844 Offset: 0x3D0E844 VA: 0x3D0E844
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3D0E84C Offset: 0x3D0E84C VA: 0x3D0E84C
	public void <>iFixBaseProxy_Show() { }
}
