// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDownloadCentreTabItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16491
{

	// Fields
	private UIDownloadCentreTabItemView m_View; // 0xB0
	private uint m_CategoryTypeId; // 0xB8
	private PatchOptionalTypeManagerData m_ShowData; // 0xC0
	private bool m_IsSelected; // 0xC8
	private EDownloadContextState m_LastShowState; // 0xCC
	private DownloadInfoGroup m_DownloadInfo; // 0xD0
	private UIModelOptionalDownload m_Model; // 0xD8
	private UIDownloadCentreController m_Parent; // 0xE0
	private const string TABREWARDSELECTEDNAME = "UI_Icon_gift03";
	private const string TABREWARDUNSELECTEDNAME = "UI_Icon_gift02";
	private const string PrecentStr = "{0}%";
	private const uint DownloadPrecentUint = 100;
	private bool m_OptimizePrecentStr; // 0xE8
	private MutableString m_ShowDownloadedTextSb; // 0xF0

	// Methods

	// RVA: 0x1DDE398 Offset: 0x1DDE398 VA: 0x1DDE398 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DDE89C Offset: 0x1DDE89C VA: 0x1DDE89C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DDE940 Offset: 0x1DDE940 VA: 0x1DDE940
	public void SetViewData(uint typeId) { }

	// RVA: 0x1DDF11C Offset: 0x1DDF11C VA: 0x1DDF11C
	public void SetParent(UIDownloadCentreController parentCtrl) { }

	// RVA: 0x1DDF184 Offset: 0x1DDF184 VA: 0x1DDF184 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DDF1E0 Offset: 0x1DDF1E0 VA: 0x1DDF1E0
	public void SetHighLightBGState(bool show) { }

	// RVA: 0x1DDF2A0 Offset: 0x1DDF2A0 VA: 0x1DDF2A0
	public void OnItemBtnClick() { }

	// RVA: 0x1DDF374 Offset: 0x1DDF374 VA: 0x1DDF374
	public void OnTabItemSelect(uint selectedTypeId) { }

	// RVA: 0x1DDF56C Offset: 0x1DDF56C VA: 0x1DDF56C
	private void Update() { }

	// RVA: 0x1DDF6A4 Offset: 0x1DDF6A4 VA: 0x1DDF6A4
	private void RefreshProgressText_Old(bool forceRefresh = false) { }

	// RVA: 0x1DDF9B4 Offset: 0x1DDF9B4 VA: 0x1DDF9B4
	private void RefreshProgressText_New(bool forceRefresh = false) { }

	// RVA: 0x1DDF5D4 Offset: 0x1DDF5D4 VA: 0x1DDF5D4
	private void RefreshProgressText(bool forceRefresh = false) { }

	// RVA: 0x1DDFE2C Offset: 0x1DDFE2C VA: 0x1DDFE2C
	private void StartBtnClick() { }

	// RVA: 0x1DDFEA0 Offset: 0x1DDFEA0 VA: 0x1DDFEA0
	private void PauseBtnClick() { }

	// RVA: 0x1DDFF04 Offset: 0x1DDFF04 VA: 0x1DDFF04
	private void PendingBtnClick() { }

	// RVA: 0x1DDFF68 Offset: 0x1DDFF68 VA: 0x1DDFF68
	private void InitBtnShowState() { }

	// RVA: 0x1DDEAB4 Offset: 0x1DDEAB4 VA: 0x1DDEAB4
	private void ChangeBtnShowState(bool forceRefresh = false) { }

	// RVA: 0x1DDEC84 Offset: 0x1DDEC84 VA: 0x1DDEC84
	private void RefreshRewardBtnState() { }

	// RVA: 0x1DE0130 Offset: 0x1DE0130 VA: 0x1DE0130
	public void SwitchShowState() { }

	// RVA: 0x1DE023C Offset: 0x1DE023C VA: 0x1DE023C
	private void OnRewardBtnClick() { }

	// RVA: 0x1DE009C Offset: 0x1DE009C VA: 0x1DE009C
	private EActivity.State GetpriorityState(EActivity.State old_state, EActivity.State new_state) { }

	// RVA: 0x1DE0418 Offset: 0x1DE0418 VA: 0x1DE0418 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DE054C Offset: 0x1DE054C VA: 0x1DE054C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DE0600 Offset: 0x1DE0600 VA: 0x1DE0600
	public void .ctor() { }

	// RVA: 0x1DE0688 Offset: 0x1DE0688 VA: 0x1DE0688
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DE0690 Offset: 0x1DE0690 VA: 0x1DE0690
	public void <>iFixBaseProxy_OnUIDestory() { }
}
