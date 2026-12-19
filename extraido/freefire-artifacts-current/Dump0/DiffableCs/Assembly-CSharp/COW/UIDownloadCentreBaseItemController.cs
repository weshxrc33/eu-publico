// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDownloadCentreBaseItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16477
{

	// Fields
	protected UIButton downloadBtn; // 0xC8
	protected UIButton pauseDownloadBtn; // 0xD0
	protected UIButton inPendingBtn; // 0xD8
	protected UISprite rewardIcon; // 0xE0
	protected UIButton rewardBtn; // 0xE8
	protected GameObject rewardEffect; // 0xF0
	protected UISprite progressBar; // 0xF8
	protected UILabel progressLabel; // 0x100
	protected UILabel title; // 0x108
	protected GameObject finishIcon; // 0x110
	protected UILabel rewardNum; // 0x118
	protected GameObject downloadingEffect; // 0x120
	protected GameObject recommendTagIcon; // 0x128
	protected UIButton rewardTip; // 0x130
	protected UIToggle deletedToggle; // 0x138
	protected UILabel deletedStroage; // 0x140
	protected BoxCollider containerDragCollider; // 0x148
	protected GameObject downloadState; // 0x150
	protected GameObject deleteState; // 0x158
	protected GameObject mask; // 0x160
	protected UIModelOptionalDownload m_Model; // 0x168
	protected uint m_OptionalReDefId; // 0x170
	protected PatchOptionalResManagerData m_ManagerShowData; // 0x178
	protected PatchOptionalCategoryManagerData m_DownloadShowInfo; // 0x180
	protected EDownloadContextState m_LastDownloadState; // 0x188
	protected TagDownloadInfo m_DownloadInfo; // 0x190
	protected UIDownloadCentreController parentCtrl; // 0x198
	protected bool rewardTipsShow; // 0x1A0
	private float m_PreDownloadedSize; // 0x1A4
	private float m_PreDeletedDownloadedSize; // 0x1A8
	private float m_PreTotalZipSize; // 0x1AC
	private uint m_PreDownloadTagId; // 0x1B0
	private MutableString m_ShowDownloadedTextSb; // 0x1B8
	private MutableString m_ShowTotalZipTextSb; // 0x1C0
	private EDownloadCentreDownloadState m_LastContextState; // 0x1C8

	// Methods

	// RVA: 0x1DB4914 Offset: 0x1DB4914 VA: 0x1DB4914 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DB4CDC Offset: 0x1DB4CDC VA: 0x1DB4CDC
	private void OnStartDownloadClick() { }

	// RVA: 0x1DB4E40 Offset: 0x1DB4E40 VA: 0x1DB4E40
	private void OnPauseDownloadClick() { }

	// RVA: 0x1DB4EB8 Offset: 0x1DB4EB8 VA: 0x1DB4EB8
	private void OnPendingBtnClick() { }

	// RVA: 0x1DB4F30 Offset: 0x1DB4F30 VA: 0x1DB4F30
	protected void OnRewardTipsBtnClick() { }

	// RVA: 0x1DB50F4 Offset: 0x1DB50F4 VA: 0x1DB50F4
	protected void OnDeletedToggleClick() { }

	// RVA: 0x1DB5664 Offset: 0x1DB5664 VA: 0x1DB5664
	private void OnRewardBtnClick() { }

	// RVA: 0x1DB5830 Offset: 0x1DB5830 VA: 0x1DB5830 Slot: 66
	protected virtual void InitRewardTipsShow() { }

	// RVA: 0x1DB5C3C Offset: 0x1DB5C3C VA: 0x1DB5C3C Slot: 67
	protected virtual void BtnGroupInit(bool forceRefresh = false) { }

	// RVA: 0x1DB61E8 Offset: 0x1DB61E8 VA: 0x1DB61E8
	protected bool CheckShowRewardBtnShowState() { }

	// RVA: 0x1DB63B8 Offset: 0x1DB63B8 VA: 0x1DB63B8
	protected void RefreshDownloadingEffect(EDownloadContextState CurrentState) { }

	// RVA: 0x1DB6724 Offset: 0x1DB6724 VA: 0x1DB6724
	private void Update() { }

	// RVA: 0x1DB67C4 Offset: 0x1DB67C4 VA: 0x1DB67C4 Slot: 68
	protected virtual void RefreshProgress() { }

	// RVA: 0x1DB6E54 Offset: 0x1DB6E54 VA: 0x1DB6E54
	private void RefreshProgress_Old(EDownloadCentreDownloadState state) { }

	// RVA: 0x1DB6974 Offset: 0x1DB6974 VA: 0x1DB6974
	private void RefreshProgress_New(EDownloadCentreDownloadState state) { }

	// RVA: 0x1DB7130 Offset: 0x1DB7130 VA: 0x1DB7130
	private void InitRewardRelativeShow() { }

	// RVA: 0x1DB5AF0 Offset: 0x1DB5AF0 VA: 0x1DB5AF0
	private void RefreshRecommendShow(bool show) { }

	// RVA: 0x1DB73BC Offset: 0x1DB73BC VA: 0x1DB73BC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1DB75C0 Offset: 0x1DB75C0 VA: 0x1DB75C0
	private void CheckThisOptionalIsDeleted() { }

	// RVA: 0x1DB77EC Offset: 0x1DB77EC VA: 0x1DB77EC
	public void ClearToggleState() { }

	// RVA: 0x1DB78CC Offset: 0x1DB78CC VA: 0x1DB78CC
	public void ClickToggleState() { }

	// RVA: 0x1DB79F8 Offset: 0x1DB79F8 VA: 0x1DB79F8 Slot: 69
	public virtual void SwitchShowDownloadOrDeletedState() { }

	// RVA: 0x1DB6550 Offset: 0x1DB6550 VA: 0x1DB6550
	public void ChangeToggleShowState() { }

	// RVA: 0x1DB7D58 Offset: 0x1DB7D58 VA: 0x1DB7D58 Slot: 70
	public virtual void SetParent(UIDownloadCentreController downloadCentreCtrl) { }

	// RVA: 0x1DB7DC0 Offset: 0x1DB7DC0 VA: 0x1DB7DC0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DB7E74 Offset: 0x1DB7E74 VA: 0x1DB7E74 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DB807C Offset: 0x1DB807C VA: 0x1DB807C
	public void .ctor() { }

	// RVA: 0x1DB8084 Offset: 0x1DB8084 VA: 0x1DB8084
	public void <>iFixBaseProxy_OnUIInit() { }
}
