// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIDownloadCentreSettingWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16488
{

	// Fields
	private UIDownloadCentreSettingWndView m_View; // 0xF0
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xF8
	private static Vector3 REPAIRLABELPOS; // 0x0
	private static Vector3 REPAIRLABELPOSWITHERROR; // 0xC

	// Methods

	// RVA: 0x1DC1280 Offset: 0x1DC1280 VA: 0x1DC1280
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DC1324 Offset: 0x1DC1324 VA: 0x1DC1324 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DC17A4 Offset: 0x1DC17A4 VA: 0x1DC17A4
	private void SetViewData() { }

	// RVA: 0x1DC18DC Offset: 0x1DC18DC VA: 0x1DC18DC
	private void RefreshRepairShowState() { }

	// RVA: 0x1DC1BDC Offset: 0x1DC1BDC VA: 0x1DC1BDC
	private void InitBtnState() { }

	// RVA: 0x1DC1D48 Offset: 0x1DC1D48 VA: 0x1DC1D48 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1DC1DAC Offset: 0x1DC1DAC VA: 0x1DC1DAC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1DC1E08 Offset: 0x1DC1E08 VA: 0x1DC1E08 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1DC1E64 Offset: 0x1DC1E64 VA: 0x1DC1E64
	private void OnConfirmBtnClick() { }

	// RVA: 0x1DC1EC0 Offset: 0x1DC1EC0 VA: 0x1DC1EC0
	private void OnRepairBtnClick() { }

	// RVA: 0x1DC20C8 Offset: 0x1DC20C8 VA: 0x1DC20C8
	private void OnClearToggleBtnClick() { }

	// RVA: 0x1DC21D4 Offset: 0x1DC21D4 VA: 0x1DC21D4
	private void OnDownLoadToggleOffBtnClick() { }

	// RVA: 0x1DC22E0 Offset: 0x1DC22E0 VA: 0x1DC22E0
	private void OnDownLoadToggleOnBtnClick() { }

	// RVA: 0x1DC2518 Offset: 0x1DC2518 VA: 0x1DC2518
	private void OnClearTipsClick() { }

	// RVA: 0x1DC273C Offset: 0x1DC273C VA: 0x1DC273C Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x1DC2794 Offset: 0x1DC2794 VA: 0x1DC2794 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DC2858 Offset: 0x1DC2858 VA: 0x1DC2858 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DC28DC Offset: 0x1DC28DC VA: 0x1DC28DC
	public void .ctor() { }

	// RVA: 0x1DC28E4 Offset: 0x1DC28E4 VA: 0x1DC28E4
	private static void .cctor() { }

	// RVA: 0x1DC2944 Offset: 0x1DC2944 VA: 0x1DC2944
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DC294C Offset: 0x1DC294C VA: 0x1DC294C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1DC2954 Offset: 0x1DC2954 VA: 0x1DC2954
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1DC295C Offset: 0x1DC295C VA: 0x1DC295C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1DC2964 Offset: 0x1DC2964 VA: 0x1DC2964
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
