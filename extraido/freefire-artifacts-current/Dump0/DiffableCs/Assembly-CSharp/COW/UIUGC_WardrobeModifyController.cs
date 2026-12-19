// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGC_WardrobeModifyController : UIPopupWindowController // TypeDefIndex: 19702
{

	// Fields
	private UIUGC_WardrobeModifyView m_View; // 0xF0
	private BCGALKMJJNN curStyle; // 0xF8
	private NIDLCLEDFGL lastStyle; // 0x100
	private UIUGC_WardrobeConfig defaultStyle; // 0x108
	private int curPartIndex; // 0x110
	private Color curColor1; // 0x114
	private Color curColor2; // 0x124
	private Color pantsColor; // 0x134

	// Methods

	// RVA: 0x2CF8FE8 Offset: 0x2CF8FE8 VA: 0x2CF8FE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CF9094 Offset: 0x2CF9094 VA: 0x2CF9094
	private void Awake() { }

	// RVA: 0x2CF90F8 Offset: 0x2CF90F8 VA: 0x2CF90F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CF9D64 Offset: 0x2CF9D64 VA: 0x2CF9D64
	private void OnStyleSelect(UIToggleButton selectButton) { }

	// RVA: 0x2CFA16C Offset: 0x2CFA16C VA: 0x2CFA16C
	private void OnPartSelect(UIToggleButton t) { }

	// RVA: 0x2CFA338 Offset: 0x2CFA338 VA: 0x2CFA338
	private void UpdateColorSelector(Color curColor) { }

	// RVA: 0x2CFA534 Offset: 0x2CFA534 VA: 0x2CFA534
	private void OnColorSelect(UIToggleButton t) { }

	// RVA: 0x2CFA8EC Offset: 0x2CFA8EC VA: 0x2CFA8EC
	private void OnRandom() { }

	// RVA: 0x2CF9AE0 Offset: 0x2CF9AE0 VA: 0x2CF9AE0
	public void SetCloth(NIDLCLEDFGL cloth) { }

	// RVA: 0x2CFA99C Offset: 0x2CFA99C VA: 0x2CFA99C
	private void OnLastStyle() { }

	// RVA: 0x2CFA64C Offset: 0x2CFA64C VA: 0x2CFA64C
	private void RefreshPreview() { }

	// RVA: 0x2CF9F60 Offset: 0x2CF9F60 VA: 0x2CF9F60
	private void OnConfirm() { }

	// RVA: 0x2CFAA18 Offset: 0x2CFAA18 VA: 0x2CFAA18
	private void OnClose() { }

	// RVA: 0x2CFAA7C Offset: 0x2CFAA7C VA: 0x2CFAA7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2CFAFBC Offset: 0x2CFAFBC VA: 0x2CFAFBC
	public void .ctor() { }

	// RVA: 0x2CFAFC4 Offset: 0x2CFAFC4 VA: 0x2CFAFC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CFAFCC Offset: 0x2CFAFCC VA: 0x2CFAFCC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
