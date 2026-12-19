// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardItemMiniController : UIEasyListItemController // TypeDefIndex: 19232
{

	// Fields
	public UIStandardItemMiniView m_View; // 0xC8
	public StatndardItemMiniData m_Data; // 0xD0
	public bool ForceFullScreenPreview; // 0xD8
	public bool FullScreenPreviewForVoicePackage; // 0xD9
	private bool m_NeedTween; // 0xDA
	protected bool m_DetailItemShowTypeIcon; // 0xDB
	protected bool m_ShowItemCount; // 0xDC

	// Properties
	public int Width { get; }
	public int Height { get; }

	// Methods

	// RVA: 0x2AFBE58 Offset: 0x2AFBE58 VA: 0x2AFBE58
	public int get_Width() { }

	// RVA: 0x2AFBEC0 Offset: 0x2AFBEC0 VA: 0x2AFBEC0
	public int get_Height() { }

	// RVA: 0x2AFBF30 Offset: 0x2AFBF30 VA: 0x2AFBF30 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2AFBF8C Offset: 0x2AFBF8C VA: 0x2AFBF8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AFC038 Offset: 0x2AFC038 VA: 0x2AFC038 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AFC1E4 Offset: 0x2AFC1E4 VA: 0x2AFC1E4
	public void SetForceShowTime() { }

	// RVA: 0x2AFC258 Offset: 0x2AFC258 VA: 0x2AFC258
	public void SetStandItemMiniData(StatndardItemMiniData data, bool hasTween = true, Action onIconLoadFinished) { }

	// RVA: 0x2AFC304 Offset: 0x2AFC304 VA: 0x2AFC304
	public void RefreshView(Action onIconLoadFinished) { }

	// RVA: 0x2AFC840 Offset: 0x2AFC840 VA: 0x2AFC840
	private void RefreshLimitLabel() { }

	// RVA: 0x2AFC900 Offset: 0x2AFC900 VA: 0x2AFC900
	public UIDragScrollView GetItemDragView() { }

	// RVA: 0x2AFC960 Offset: 0x2AFC960 VA: 0x2AFC960
	public void UpdateQuantityLabel(string newCount) { }

	// RVA: 0x2AFC9DC Offset: 0x2AFC9DC VA: 0x2AFC9DC
	public void SetActiveQualityBg(bool active) { }

	[IDTag(1)]
	// RVA: 0x2AFCAC0 Offset: 0x2AFCAC0 VA: 0x2AFCAC0
	public void SetQualityBG(bool show) { }

	[IDTag(0)]
	// RVA: 0x2AFCB40 Offset: 0x2AFCB40 VA: 0x2AFCB40 Slot: 64
	public virtual void SetQualityBG() { }

	// RVA: 0x2AFCC38 Offset: 0x2AFCC38 VA: 0x2AFCC38
	public void ShowExpireTime(bool isShow) { }

	// RVA: 0x2AFC440 Offset: 0x2AFC440 VA: 0x2AFC440
	public void RefreshBaseItemView(BaseItemInfo info, Action onIconLoadFinished) { }

	// RVA: 0x2AFCDC8 Offset: 0x2AFCDC8 VA: 0x2AFCDC8
	public void SetQuantityLabelZero() { }

	// RVA: 0x2AFCE30 Offset: 0x2AFCE30 VA: 0x2AFCE30
	public void SetBtnClickEvent(bool useFullScreen = true) { }

	// RVA: 0x2AFCF88 Offset: 0x2AFCF88 VA: 0x2AFCF88
	public void ClearBtnClickEvent() { }

	// RVA: 0x2AFD040 Offset: 0x2AFD040 VA: 0x2AFD040
	public void SetItemBtnState(bool show) { }

	// RVA: 0x2AFD0C0 Offset: 0x2AFD0C0 VA: 0x2AFD0C0
	public void SetCustomBtnClickEvent(EventDelegate.Callback action) { }

	// RVA: 0x2AFD1BC Offset: 0x2AFD1BC VA: 0x2AFD1BC
	public void EnableItemBtn() { }

	// RVA: 0x2AFD228 Offset: 0x2AFD228 VA: 0x2AFD228
	public void DisableItemBtn() { }

	// RVA: 0x2AFD294 Offset: 0x2AFD294 VA: 0x2AFD294
	public void SetDetailTypeIconView(bool show) { }

	// RVA: 0x2AFD2FC Offset: 0x2AFD2FC VA: 0x2AFD2FC
	public void SetShowItemCount(bool show) { }

	// RVA: 0x2AFD35C Offset: 0x2AFD35C VA: 0x2AFD35C Slot: 65
	public virtual void ShowItemPreview() { }

	// RVA: 0x2AFD430 Offset: 0x2AFD430 VA: 0x2AFD430 Slot: 66
	public virtual void ShowFullScreenPreview() { }

	// RVA: 0x2AFD660 Offset: 0x2AFD660 VA: 0x2AFD660
	private bool CanUseFullScreenPreview(uint itemId) { }

	// RVA: 0x2AFD700 Offset: 0x2AFD700 VA: 0x2AFD700
	private bool IsVoicePackageItem(uint itemId) { }

	// RVA: 0x2AFD824 Offset: 0x2AFD824 VA: 0x2AFD824
	public void SetLimitLabelState(bool show) { }

	// RVA: 0x2AFC514 Offset: 0x2AFC514 VA: 0x2AFC514
	public void SetLimitTitleState(bool show) { }

	// RVA: 0x2AFC7CC Offset: 0x2AFC7CC VA: 0x2AFC7CC
	public void SetClaimableState(bool show) { }

	// RVA: 0x2AFC588 Offset: 0x2AFC588 VA: 0x2AFC588
	public void SetClaimedState(bool show) { }

	// RVA: 0x2AFC6E4 Offset: 0x2AFC6E4 VA: 0x2AFC6E4
	public void SetLadderGotState(bool show) { }

	// RVA: 0x2AFC670 Offset: 0x2AFC670 VA: 0x2AFC670
	public void SetHighLightState(bool show) { }

	// RVA: 0x2AFC5FC Offset: 0x2AFC5FC VA: 0x2AFC5FC
	public void SetGreyBGState(bool show) { }

	// RVA: 0x2AFC758 Offset: 0x2AFC758 VA: 0x2AFC758
	public void SetOwnedState(bool show) { }

	// RVA: 0x2AFD8AC Offset: 0x2AFD8AC VA: 0x2AFD8AC
	public void SetDownloadInfoState(bool show) { }

	// RVA: 0x2AFD928 Offset: 0x2AFD928 VA: 0x2AFD928 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2AFDA68 Offset: 0x2AFDA68 VA: 0x2AFDA68
	public void SetTweenEnable(bool enable) { }

	// RVA: 0x2AFDAE4 Offset: 0x2AFDAE4 VA: 0x2AFDAE4
	public void SetQuantityIgnoreOne(bool ignore) { }

	// RVA: 0x2AFDB54 Offset: 0x2AFDB54 VA: 0x2AFDB54
	public void .ctor() { }

	// RVA: 0x2AFDB6C Offset: 0x2AFDB6C VA: 0x2AFDB6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AFDB74 Offset: 0x2AFDB74 VA: 0x2AFDB74
	public ResourceID <>iFixBaseProxy_GetResID() { }
}
