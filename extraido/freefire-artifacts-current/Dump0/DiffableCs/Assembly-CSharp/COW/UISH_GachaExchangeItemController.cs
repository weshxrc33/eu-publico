// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISH_GachaExchangeItemController : UIBaseController // TypeDefIndex: 23483
{

	// Fields
	public UISH_GachaExchangeItemView m_View; // 0xB0
	public StatndardItemMiniData m_Data; // 0xB8
	private uint m_GachaID; // 0xC0
	private ChestSpecialExchangeDesc m_ExchangeItemInfo; // 0xC8
	public uint ExchangeNum; // 0xD0

	// Methods

	// RVA: 0x3FE1574 Offset: 0x3FE1574 VA: 0x3FE1574
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FE1628 Offset: 0x3FE1628 VA: 0x3FE1628 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FE1884 Offset: 0x3FE1884 VA: 0x3FE1884
	public void SetViewInfo(uint gachaID, ChestSpecialExchangeDesc info) { }

	// RVA: 0x3FE1B64 Offset: 0x3FE1B64 VA: 0x3FE1B64
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x3FE1A38 Offset: 0x3FE1A38 VA: 0x3FE1A38
	public void RefreshView() { }

	// RVA: 0x3FE2118 Offset: 0x3FE2118 VA: 0x3FE2118
	private void SetExchangeInfo() { }

	// RVA: 0x3FE23AC Offset: 0x3FE23AC VA: 0x3FE23AC
	public void ShowHideExchangeContainer(bool active) { }

	// RVA: 0x3FE22CC Offset: 0x3FE22CC VA: 0x3FE22CC
	private void ShowHideExchangeContainerInternal(bool active) { }

	// RVA: 0x3FE2440 Offset: 0x3FE2440 VA: 0x3FE2440
	public void OnItemBtnClicked() { }

	// RVA: 0x3FE24A0 Offset: 0x3FE24A0 VA: 0x3FE24A0
	private void OnBtnTipClick() { }

	// RVA: 0x3FE201C Offset: 0x3FE201C VA: 0x3FE201C
	public void SetQualityBG() { }

	// RVA: 0x3FE1C68 Offset: 0x3FE1C68 VA: 0x3FE1C68
	public void RefreshBaseItemView(BaseItemInfo info) { }

	// RVA: 0x3FE1D34 Offset: 0x3FE1D34 VA: 0x3FE1D34
	public void SetLimitTitleState(bool show) { }

	// RVA: 0x3FE1DB0 Offset: 0x3FE1DB0 VA: 0x3FE1DB0
	public void SetClaimedState(bool show) { }

	// RVA: 0x3FE1F24 Offset: 0x3FE1F24 VA: 0x3FE1F24
	public void SetLadderGotState(bool show) { }

	// RVA: 0x3FE1EA8 Offset: 0x3FE1EA8 VA: 0x3FE1EA8
	public void SetHighLightState(bool show) { }

	// RVA: 0x3FE1E2C Offset: 0x3FE1E2C VA: 0x3FE1E2C
	public void SetGreyBGState(bool show) { }

	// RVA: 0x3FE1FA0 Offset: 0x3FE1FA0 VA: 0x3FE1FA0
	public void SetOwnedState(bool show) { }

	// RVA: 0x3FE28D4 Offset: 0x3FE28D4 VA: 0x3FE28D4 Slot: 40
	public override void Hide() { }

	// RVA: 0x3FE2A44 Offset: 0x3FE2A44 VA: 0x3FE2A44 Slot: 39
	public override void Show() { }

	// RVA: 0x3FE2BB4 Offset: 0x3FE2BB4 VA: 0x3FE2BB4
	public void .ctor() { }

	// RVA: 0x3FE2C3C Offset: 0x3FE2C3C VA: 0x3FE2C3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FE2C44 Offset: 0x3FE2C44 VA: 0x3FE2C44
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3FE2C4C Offset: 0x3FE2C4C VA: 0x3FE2C4C
	public void <>iFixBaseProxy_Show() { }
}
