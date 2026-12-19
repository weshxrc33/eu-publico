// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFlashStoreGmesShortagePopWndController : UIPopupWindowController // TypeDefIndex: 16700
{

	// Fields
	private const string NAME = "ShortagePopWnd";
	protected const string FLASH_GEMS_ICON = "FF_UI_FlashStore_PurpleDiamond";
	protected const string GEMS_ICON = "FF_UI_FlashStore_Diamond";
	protected UIFlashStoreShortagePopWndView m_View; // 0xF0

	// Methods

	// RVA: 0x1EF5474 Offset: 0x1EF5474 VA: 0x1EF5474
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EF5520 Offset: 0x1EF5520 VA: 0x1EF5520 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EF5798 Offset: 0x1EF5798 VA: 0x1EF5798 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1EF56B0 Offset: 0x1EF56B0 VA: 0x1EF56B0
	private void InitViewData() { }

	// RVA: 0x1EF58E8 Offset: 0x1EF58E8 VA: 0x1EF58E8
	public void ShowFlashGemsAndGemsInsufficientData(uint flashGemsShortageCnt = 0, uint gemsShortageCnt = 0) { }

	// RVA: 0x1EF5D24 Offset: 0x1EF5D24 VA: 0x1EF5D24
	public void ShowFlashGemsInsufficientData(uint shortageCnt = 0) { }

	// RVA: 0x1EF602C Offset: 0x1EF602C VA: 0x1EF602C
	public void ShowGemsInsufficientData(uint shortageCnt = 0) { }

	// RVA: 0x1EF6334 Offset: 0x1EF6334 VA: 0x1EF6334
	private void OnGemsObtainBtnClick() { }

	// RVA: 0x1EF64B4 Offset: 0x1EF64B4 VA: 0x1EF64B4
	private void OnPeriodicGemsObtainBtnClick() { }

	// RVA: 0x1EF66A4 Offset: 0x1EF66A4 VA: 0x1EF66A4
	public void .ctor() { }

	// RVA: 0x1EF66AC Offset: 0x1EF66AC VA: 0x1EF66AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EF66B4 Offset: 0x1EF66B4 VA: 0x1EF66B4
	public void <>iFixBaseProxy_OnUIClose() { }
}
