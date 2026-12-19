// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVirtualBrandItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23994
{

	// Fields
	private UIVirtualBrandItemView m_View; // 0xC8
	private uint m_uBrandID; // 0xD0
	private UIModelVirtualBrand m_model; // 0xD8
	private VirtualBrandLogoDesc m_logoDesc; // 0xE0
	private bool m_bIsWarmUp; // 0xE8
	private const string WARM_UP_LABEL_KEY = "T_36_DY_VB_WARMUP";
	private const string WARM_UP_TIPS_KEY = "T_37_DY_COMINGSOON";
	private const string WARM_UP_LABEL_COLOR = "#515d70";
	private const string WARM_UP_IMAGE_DEFAULT = "FF_UI_VirtualBrand_Logo_Unknown";
	private bool m_bisEasyList; // 0xE9
	private string m_brandName; // 0xF0
	private UINewDownloadInfoController m_downloadController; // 0xF8

	// Methods

	// RVA: 0x421EC44 Offset: 0x421EC44 VA: 0x421EC44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x421EF0C Offset: 0x421EF0C VA: 0x421EF0C
	private void SetDownLoadController() { }

	// RVA: 0x421F188 Offset: 0x421F188 VA: 0x421F188
	private void OnClickDesgar() { }

	// RVA: 0x421F2BC Offset: 0x421F2BC VA: 0x421F2BC
	private void ShowDownloadWnd(uint brandID) { }

	// RVA: 0x421F82C Offset: 0x421F82C VA: 0x421F82C
	private void DownloadAllBrandAb(bool flag) { }

	// RVA: 0x421F8B0 Offset: 0x421F8B0 VA: 0x421F8B0
	private void OnCliCkBtn() { }

	// RVA: 0x421F9DC Offset: 0x421F9DC VA: 0x421F9DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x421DB5C Offset: 0x421DB5C VA: 0x421DB5C
	public void SetGridOrEasyList(bool isEasyList = true) { }

	// RVA: 0x421FA88 Offset: 0x421FA88 VA: 0x421FA88 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x4220174 Offset: 0x4220174 VA: 0x4220174 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x42202EC Offset: 0x42202EC VA: 0x42202EC
	private void GotoShowCase() { }

	// RVA: 0x42204C4 Offset: 0x42204C4 VA: 0x42204C4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x422063C Offset: 0x422063C VA: 0x422063C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x42206C8 Offset: 0x42206C8 VA: 0x42206C8
	public void .ctor() { }

	// RVA: 0x422073C Offset: 0x422073C VA: 0x422073C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4220744 Offset: 0x4220744 VA: 0x4220744
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 23993
{

	// Fields
	public UIModelOptionalDownload modelDownload; // 0x10
	public ResDownloadType resType; // 0x18
	public uint tag; // 0x1C
	public UIVirtualBrandItemController <>4__this; // 0x20

	// Methods

	// RVA: 0x422074C Offset: 0x422074C VA: 0x422074C
	public void .ctor() { }

	// RVA: 0x4220754 Offset: 0x4220754 VA: 0x4220754
	internal void <ShowDownloadWnd>b__0() { }
}
