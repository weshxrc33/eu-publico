// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewDownloadInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22818
{

	// Fields
	private UINewDownloadInfoView m_View; // 0xB0
	private Action m_Callback1; // 0xB8
	private Action m_Callback2; // 0xC0
	private DownloadShowStyle m_style; // 0xC8
	private EDownloadShowState m_DownloadState; // 0xCC
	public Action DownloadStateChangeCallback; // 0xD0
	public Action DownLoadStateChangeToNotDownLoading; // 0xD8
	private List<ResourceID> m_downloadlist; // 0xE0
	private bool m_NeedShowAll; // 0xE8
	private bool m_NeedShowCommon; // 0xE9
	private ResDownloadType m_DownloadType; // 0xEC
	private bool m_OnlyShowIcon; // 0xF0
	private bool m_NotShowDownloadTxt; // 0xF1
	private List<ResVersionInfo.FileInfo> m_NeedDownloadFileInfoList; // 0xF8
	private uint m_MapConfig; // 0x100
	private const string PRECENT = "{0} %";
	private bool m_HasBranchGroup; // 0x104
	private uint m_itemid; // 0x108
	private DownloadInfoSpecific m_downloadinfo; // 0x110
	private string m_CustomStyle1PreDownloadTxt; // 0x118
	private string m_DownloadingTxt; // 0x120
	private bool m_IsInGame; // 0x128

	// Methods

	// RVA: 0x3C7F838 Offset: 0x3C7F838 VA: 0x3C7F838
	public void RefreshItemId(uint id, DownloadInfoSpecific downloadInfo) { }

	// RVA: 0x3C7F8B8 Offset: 0x3C7F8B8 VA: 0x3C7F8B8
	public DownloadInfoSpecific GetDownloadInfo() { }

	// RVA: 0x3C7F910 Offset: 0x3C7F910 VA: 0x3C7F910
	public uint GetItemId() { }

	// RVA: 0x3C7F968 Offset: 0x3C7F968 VA: 0x3C7F968
	public void RefreshMainGroup(bool flag) { }

	// RVA: 0x3C7FB88 Offset: 0x3C7FB88 VA: 0x3C7FB88
	public void ActiveStyle1DownloadBg() { }

	// RVA: 0x3C7FC54 Offset: 0x3C7FC54 VA: 0x3C7FC54
	public void RefreshBranchGroup(bool flag) { }

	// RVA: 0x3C7FD38 Offset: 0x3C7FD38 VA: 0x3C7FD38
	public bool GetMainGroupVisble() { }

	// RVA: 0x3C7FD90 Offset: 0x3C7FD90 VA: 0x3C7FD90
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C7FE3C Offset: 0x3C7FE3C VA: 0x3C7FE3C Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3C7FE98 Offset: 0x3C7FE98 VA: 0x3C7FE98
	public EDownloadShowState GetDownloadState(bool forceUpdate = false) { }

	// RVA: 0x3C80110 Offset: 0x3C80110 VA: 0x3C80110 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C801A8 Offset: 0x3C801A8 VA: 0x3C801A8 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C80234 Offset: 0x3C80234 VA: 0x3C80234 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C808EC Offset: 0x3C808EC VA: 0x3C808EC
	private void OnDownloadALL() { }

	// RVA: 0x3C7FF04 Offset: 0x3C7FF04 VA: 0x3C7FF04
	private void UpdateDownloadState() { }

	// RVA: 0x3C7FB14 Offset: 0x3C7FB14 VA: 0x3C7FB14
	private void OnDownloadStateChange() { }

	// RVA: 0x3C80BF4 Offset: 0x3C80BF4 VA: 0x3C80BF4
	public void SetDownLoadStateChangeToNotDownLoading(Action action) { }

	// RVA: 0x3C80AE8 Offset: 0x3C80AE8 VA: 0x3C80AE8
	private void OnDownloadStateChangeToNotDownLoading() { }

	// RVA: 0x3C80C5C Offset: 0x3C80C5C VA: 0x3C80C5C
	public void SetDownloadTxtColor(Color color) { }

	// RVA: 0x3C80DE4 Offset: 0x3C80DE4 VA: 0x3C80DE4
	public void SetStyle1DownloadIconDepth(int depth) { }

	// RVA: 0x3C80E60 Offset: 0x3C80E60 VA: 0x3C80E60
	public void RefreshDownloadStyle1AlphaAndScale(float alpha, float scale) { }

	// RVA: 0x3C80FAC Offset: 0x3C80FAC VA: 0x3C80FAC
	private void UpdateUIDownloadStyle1() { }

	// RVA: 0x3C814F4 Offset: 0x3C814F4 VA: 0x3C814F4
	private void UpdateUIDownloadStyle2() { }

	// RVA: 0x3C81808 Offset: 0x3C81808 VA: 0x3C81808
	public void SetHotFixDownloadBtn8Pos(Vector3 pos) { }

	// RVA: 0x3C818B8 Offset: 0x3C818B8 VA: 0x3C818B8
	public void SetDownloadIcon8Pos(Vector3 pos) { }

	// RVA: 0x3C81968 Offset: 0x3C81968 VA: 0x3C81968
	public void SetDownloadTxt8Pos(Vector3 pos) { }

	// RVA: 0x3C81A18 Offset: 0x3C81A18 VA: 0x3C81A18
	public void SetDownloadIcon1Pos(Vector3 pos) { }

	// RVA: 0x3C81AD0 Offset: 0x3C81AD0 VA: 0x3C81AD0
	public void SetDownloadIcon6Pos(Vector3 pos) { }

	// RVA: 0x3C81BB8 Offset: 0x3C81BB8 VA: 0x3C81BB8
	public void SetDownloadIconing1Pos(Vector3 pos) { }

	// RVA: 0x3C80870 Offset: 0x3C80870 VA: 0x3C80870
	public void ShowNewNodeEffect(bool show) { }

	// RVA: 0x3C81C70 Offset: 0x3C81C70 VA: 0x3C81C70
	public void ShowDownloadBg1(bool show) { }

	// RVA: 0x3C81CEC Offset: 0x3C81CEC VA: 0x3C81CEC
	public void HideHotFixDownloadTxt4() { }

	// RVA: 0x3C81DC8 Offset: 0x3C81DC8 VA: 0x3C81DC8
	private void UpdateUIDownloadStyle4() { }

	// RVA: 0x3C82058 Offset: 0x3C82058 VA: 0x3C82058
	private void UpdateUIDownloadStyle5() { }

	// RVA: 0x3C822C8 Offset: 0x3C822C8 VA: 0x3C822C8
	private void UpdateUIDownloadStyle3() { }

	// RVA: 0x3C82640 Offset: 0x3C82640 VA: 0x3C82640
	private void UpdateUIDownloadStyle6() { }

	// RVA: 0x3C82A58 Offset: 0x3C82A58 VA: 0x3C82A58
	private void UpdateUIDownloadStyle7() { }

	// RVA: 0x3C82DC0 Offset: 0x3C82DC0 VA: 0x3C82DC0
	private void UpdateUIDownloadStyle8() { }

	// RVA: 0x3C8311C Offset: 0x3C8311C VA: 0x3C8311C
	private void OnDownload() { }

	// RVA: 0x3C83390 Offset: 0x3C83390 VA: 0x3C83390
	public void OnDownloadExternal() { }

	// RVA: 0x3C833F0 Offset: 0x3C833F0 VA: 0x3C833F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C834D4 Offset: 0x3C834D4 VA: 0x3C834D4
	public void SetHasBranchInfo(bool flag) { }

	// RVA: 0x3C8353C Offset: 0x3C8353C VA: 0x3C8353C
	public void RefreshAllDownloadDataInfo(DownloadShowAllInfo info) { }

	// RVA: 0x3C83708 Offset: 0x3C83708 VA: 0x3C83708
	public void RefreshCommonDownloadDataInfo(DownloadShowInfo info) { }

	// RVA: 0x3C841A4 Offset: 0x3C841A4 VA: 0x3C841A4
	public void DisAbleStyleBoxSize() { }

	// RVA: 0x3C842CC Offset: 0x3C842CC VA: 0x3C842CC
	public void SetStyleBoxSize(int sizeX, int sizeY, int depth = 0, bool enableBoxCollider = true) { }

	// RVA: 0x3C847A0 Offset: 0x3C847A0 VA: 0x3C847A0
	public void SetBoxColliderRegion(Vector3 center, Vector3 size) { }

	// RVA: 0x3C84A40 Offset: 0x3C84A40 VA: 0x3C84A40
	private UIButton TryGetDownloadBtn() { }

	// RVA: 0x3C84C84 Offset: 0x3C84C84 VA: 0x3C84C84
	public void AttachDragScrollViewOnDownloadBtn(UIScrollView targetScrollView) { }

	// RVA: 0x3C84F1C Offset: 0x3C84F1C VA: 0x3C84F1C
	private void Update() { }

	// RVA: 0x3C850A0 Offset: 0x3C850A0 VA: 0x3C850A0
	public void Download() { }

	// RVA: 0x3C850F8 Offset: 0x3C850F8 VA: 0x3C850F8
	public string GetDownloadingProcessText() { }

	// RVA: 0x3C8527C Offset: 0x3C8527C VA: 0x3C8527C
	public float GetCurrentDownloadSize(out float remainDownloadSize, out long totalNeedDownloadSize) { }

	// RVA: 0x3C85330 Offset: 0x3C85330 VA: 0x3C85330
	public void SetMainGroupRoate(Vector3 roate) { }

	// RVA: 0x3C85404 Offset: 0x3C85404 VA: 0x3C85404
	public void .ctor() { }

	// RVA: 0x3C85510 Offset: 0x3C85510 VA: 0x3C85510
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3C8558C Offset: 0x3C8558C VA: 0x3C8558C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C85594 Offset: 0x3C85594 VA: 0x3C85594
	public void <>iFixBaseProxy_OnUIDestory() { }
}
