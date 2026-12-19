// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHyperBookEntranceController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17076
{

	// Fields
	private const string PROGRESS_ICON_NAME = "ProgressIcon";
	private const string UNLOCK_ANIM_NAME = "VFX_UIHyperBookEntrance_lock01";
	private const string UNLOCK_ANIM_PLAYER_PREF_FORMAT_KEY = "HYPERBOOK_ENTRANCE_UNLOCK_ANIM_{0}_{1}";
	private uint m_BookID; // 0xAC
	private int m_Index; // 0xB0
	private uint m_EntranceGuideDelayCall; // 0xB4
	private UIHyperBookEntranceView m_View; // 0xB8
	private UINewDownloadInfoController m_DownloadInfoController; // 0xC0
	private List<ResourceID> m_NeedDownloadRes; // 0xC8
	private readonly List<Transform> m_ProgressUnlockIconList; // 0xD0

	// Methods

	// RVA: 0x20892C0 Offset: 0x20892C0 VA: 0x20892C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x208936C Offset: 0x208936C VA: 0x208936C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2089704 Offset: 0x2089704 VA: 0x2089704 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2089808 Offset: 0x2089808 VA: 0x2089808 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2089A1C Offset: 0x2089A1C VA: 0x2089A1C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x20898D4 Offset: 0x20898D4 VA: 0x20898D4
	private void OnNotifyAssetRefresh() { }

	// RVA: 0x208A1DC Offset: 0x208A1DC VA: 0x208A1DC
	private void OnDownloadBtnClick() { }

	// RVA: 0x208A66C Offset: 0x208A66C VA: 0x208A66C
	private void OnEntranceBtnClick() { }

	// RVA: 0x2089600 Offset: 0x2089600 VA: 0x2089600
	private void AddEventDelegate() { }

	// RVA: 0x208A974 Offset: 0x208A974 VA: 0x208A974
	private void SetupDownloadCtrl() { }

	// RVA: 0x208ACD8 Offset: 0x208ACD8 VA: 0x208ACD8
	private void SetupUnlockPageCount(int count) { }

	// RVA: 0x208AEAC Offset: 0x208AEAC VA: 0x208AEAC
	private void LoadStaticContent() { }

	// RVA: 0x2089AA8 Offset: 0x2089AA8 VA: 0x2089AA8
	private bool RefreshDynamicContent() { }

	// RVA: 0x208BD90 Offset: 0x208BD90 VA: 0x208BD90
	private void HideBook2DContentInternal() { }

	// RVA: 0x208BA74 Offset: 0x208BA74 VA: 0x208BA74
	private bool GetIsUnlockAnimPlayed() { }

	// RVA: 0x208BEA4 Offset: 0x208BEA4 VA: 0x208BEA4
	private void SetUnlockAnimPlayed() { }

	// RVA: 0x208B5F4 Offset: 0x208B5F4 VA: 0x208B5F4
	private void SetLockIconBgAlpha(float scale) { }

	// RVA: 0x208BBF4 Offset: 0x208BBF4 VA: 0x208BBF4
	private void PlayUnlockAnim() { }

	// RVA: 0x208C358 Offset: 0x208C358 VA: 0x208C358
	public void SetViewData(int index, uint bookItemID) { }

	// RVA: 0x208C3D8 Offset: 0x208C3D8 VA: 0x208C3D8
	public bool RefreshContent() { }

	// RVA: 0x208C438 Offset: 0x208C438 VA: 0x208C438
	public float GetUnlockAnimLength() { }

	// RVA: 0x208C5B8 Offset: 0x208C5B8 VA: 0x208C5B8
	public void HideBook2DContent() { }

	// RVA: 0x208B6BC Offset: 0x208B6BC VA: 0x208B6BC
	private bool IsBookEntranceTipsNeedShow() { }

	// RVA: 0x208C01C Offset: 0x208C01C VA: 0x208C01C
	private void ShowEntranceGuide() { }

	// RVA: 0x208C618 Offset: 0x208C618 VA: 0x208C618
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x208C724 Offset: 0x208C724 VA: 0x208C724
	private void <ShowEntranceGuide>b__33_0() { }

	// RVA: 0x208C850 Offset: 0x208C850 VA: 0x208C850
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x208C858 Offset: 0x208C858 VA: 0x208C858
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
