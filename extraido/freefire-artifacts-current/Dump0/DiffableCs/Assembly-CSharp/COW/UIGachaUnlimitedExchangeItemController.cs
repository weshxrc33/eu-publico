// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaUnlimitedExchangeItemController : UIBaseController // TypeDefIndex: 20937
{

	// Fields
	public UIGachaUnlimitedExchangeItemView m_View; // 0xB0
	public StatndardItemMiniData m_Data; // 0xB8
	private uint m_GachaID; // 0xC0
	private ChestSpecialExchangeDesc m_ExchangeItemInfo; // 0xC8

	// Methods

	// RVA: 0x32F8BE4 Offset: 0x32F8BE4 VA: 0x32F8BE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x32F8C90 Offset: 0x32F8C90 VA: 0x32F8C90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32F8EC4 Offset: 0x32F8EC4 VA: 0x32F8EC4
	public void SetViewInfo(uint gachaID, ChestSpecialExchangeDesc info, bool hasTween = true) { }

	// RVA: 0x32F909C Offset: 0x32F909C VA: 0x32F909C
	public void RefreshView() { }

	// RVA: 0x32F9640 Offset: 0x32F9640 VA: 0x32F9640
	private void SetExchangeInfo() { }

	// RVA: 0x32F97F0 Offset: 0x32F97F0 VA: 0x32F97F0
	private void OnBtnTipClick() { }

	// RVA: 0x32F9544 Offset: 0x32F9544 VA: 0x32F9544
	public void SetQualityBG() { }

	// RVA: 0x32F9190 Offset: 0x32F9190 VA: 0x32F9190
	public void RefreshBaseItemView(BaseItemInfo info) { }

	// RVA: 0x32F925C Offset: 0x32F925C VA: 0x32F925C
	public void SetLimitTitleState(bool show) { }

	// RVA: 0x32F92D8 Offset: 0x32F92D8 VA: 0x32F92D8
	public void SetClaimedState(bool show) { }

	// RVA: 0x32F944C Offset: 0x32F944C VA: 0x32F944C
	public void SetLadderGotState(bool show) { }

	// RVA: 0x32F93D0 Offset: 0x32F93D0 VA: 0x32F93D0
	public void SetHighLightState(bool show) { }

	// RVA: 0x32F9354 Offset: 0x32F9354 VA: 0x32F9354
	public void SetGreyBGState(bool show) { }

	// RVA: 0x32F94C8 Offset: 0x32F94C8 VA: 0x32F94C8
	public void SetOwnedState(bool show) { }

	// RVA: 0x32F9934 Offset: 0x32F9934 VA: 0x32F9934 Slot: 40
	public override void Hide() { }

	// RVA: 0x32F9AA4 Offset: 0x32F9AA4 VA: 0x32F9AA4 Slot: 39
	public override void Show() { }

	// RVA: 0x32F9C14 Offset: 0x32F9C14 VA: 0x32F9C14
	public void .ctor() { }

	// RVA: 0x32F9C9C Offset: 0x32F9C9C VA: 0x32F9C9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32F9CA4 Offset: 0x32F9CA4 VA: 0x32F9CA4
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x32F9CAC Offset: 0x32F9CAC VA: 0x32F9CAC
	public void <>iFixBaseProxy_Show() { }
}
