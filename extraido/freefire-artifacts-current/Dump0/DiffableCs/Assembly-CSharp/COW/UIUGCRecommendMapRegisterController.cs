// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCRecommendMapRegisterController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23766
{

	// Fields
	private const string ClickPageName = "UGCCLSourceNewbie";
	private UIUGCRecommendMapRegisterView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private UIModelMapOpeningInfo m_MapModel; // 0xC0
	private UIModelOptionalDownload m_ModelDownload; // 0xC8
	private UIModelUser m_ModelUser; // 0xD0
	private UIModelGroup m_GroupModel; // 0xD8
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0xE0
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0xE8
	private bool m_MapRequestStarted; // 0xF0
	private bool m_StartClickBeforeResDownloadLogged; // 0xF1
	private bool m_StartClickAfterResDownloadLogged; // 0xF2
	private bool m_IsSmallSizeResAutoDownloadStarted; // 0xF3
	private bool m_NeedCheckDismiss; // 0xF4
	private uint m_CloseBtnDelayCallID; // 0xF8
	private bool m_CloseBtnDelayScheduled; // 0xFC
	private SceneEditSlotInfo m_Info; // 0x100
	private int m_ResDownloadAttemptCnt; // 0x108
	private float m_ResDownloadStartTime; // 0x10C
	private EventLogger.EventTypeUGCCLSourceNewbieResDownloadStatus.EFailReason m_ResDownloadFailReason; // 0x110
	private bool m_HasPendingResDownloadFailLog; // 0x114
	private int m_PendingResDownloadFailDurationSec; // 0x118
	private int m_PendingResDownloadFailAttemptCnt; // 0x11C

	// Methods

	// RVA: 0x40F548C Offset: 0x40F548C VA: 0x40F548C
	public static ResourceID GetResourceID() { }

	// RVA: 0x40F5538 Offset: 0x40F5538 VA: 0x40F5538 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40F6230 Offset: 0x40F6230 VA: 0x40F6230
	private void OnRoomMatchMakingShow() { }

	// RVA: 0x40F62F4 Offset: 0x40F62F4 VA: 0x40F62F4
	private void OnMatchMakingStateChange() { }

	[IDTag(1)]
	// RVA: 0x40F683C Offset: 0x40F683C VA: 0x40F683C
	private void OnGroupChangeNtf(GroupLeaveNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x40F68EC Offset: 0x40F68EC VA: 0x40F68EC
	private void OnGroupChangeNtf() { }

	// RVA: 0x40F6948 Offset: 0x40F6948 VA: 0x40F6948
	private void OnGroupDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x40F5F90 Offset: 0x40F5F90 VA: 0x40F5F90
	public void SetViewData() { }

	// RVA: 0x40F7498 Offset: 0x40F7498 VA: 0x40F7498
	private void OnBtnCloseClick() { }

	// RVA: 0x40F7740 Offset: 0x40F7740 VA: 0x40F7740
	private void DoClose(bool autoSkip = false) { }

	// RVA: 0x40F799C Offset: 0x40F799C VA: 0x40F799C
	private void OnBtnConfirmBtnClick() { }

	// RVA: 0x40F7A08 Offset: 0x40F7A08 VA: 0x40F7A08
	private void LogStartBtnClick() { }

	// RVA: 0x40F7BE8 Offset: 0x40F7BE8 VA: 0x40F7BE8
	private bool IsMapResReadyForStart() { }

	// RVA: 0x40F6A14 Offset: 0x40F6A14 VA: 0x40F6A14
	private void OnBtnConfirmClick(bool autoLeaveGroup = false) { }

	// RVA: 0x40F84AC Offset: 0x40F84AC VA: 0x40F84AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40F8840 Offset: 0x40F8840 VA: 0x40F8840 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40F8A10 Offset: 0x40F8A10 VA: 0x40F8A10 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40F7CF0 Offset: 0x40F7CF0 VA: 0x40F7CF0
	private bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x40F8ACC Offset: 0x40F8ACC VA: 0x40F8ACC
	private bool CheckResourceInfoStateReady(EUGCMapResourceInfoState resInfoState) { }

	// RVA: 0x40F9190 Offset: 0x40F9190 VA: 0x40F9190
	private void ShowDownload() { }

	// RVA: 0x40F9280 Offset: 0x40F9280 VA: 0x40F9280
	private void HideDownload() { }

	// RVA: 0x40F648C Offset: 0x40F648C VA: 0x40F648C
	private void RefreshBtnConfirm(bool enable) { }

	// RVA: 0x40F65B8 Offset: 0x40F65B8 VA: 0x40F65B8
	private void RefreshBtnConfirmByDownloadState() { }

	[IDTag(1)]
	// RVA: 0x40F9370 Offset: 0x40F9370 VA: 0x40F9370
	private void TrackResDownloadStatus() { }

	[IDTag(0)]
	// RVA: 0x40F8CBC Offset: 0x40F8CBC VA: 0x40F8CBC
	private void TrackResDownloadStatus(bool needToDownload) { }

	// RVA: 0x40F9670 Offset: 0x40F9670 VA: 0x40F9670
	private void OnOptionalResDownloadFailed(OptionalResourceFileDownloadFailedContext ctx) { }

	// RVA: 0x40F9424 Offset: 0x40F9424 VA: 0x40F9424
	private void FlushResDownloadFailLog() { }

	// RVA: 0x40F78B0 Offset: 0x40F78B0 VA: 0x40F78B0
	private void SendResDownloadFailActionLog(EventLogger.EventTypeUGCCLSourceNewbieFlowFailAction.EAction action) { }

	// RVA: 0x40F9784 Offset: 0x40F9784 VA: 0x40F9784
	private bool IsResDownloadTaskFile(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x40F95D8 Offset: 0x40F95D8 VA: 0x40F95D8
	private int GetResDownloadDurationSec() { }

	// RVA: 0x40F950C Offset: 0x40F950C VA: 0x40F950C
	private string GetResDownloadLogWorkshopCode() { }

	// RVA: 0x40F8EBC Offset: 0x40F8EBC VA: 0x40F8EBC
	private void OnUGCResDownloaderClick() { }

	// RVA: 0x40F98B8 Offset: 0x40F98B8 VA: 0x40F98B8
	private bool IsInMatchMaking() { }

	// RVA: 0x40F82F8 Offset: 0x40F82F8 VA: 0x40F82F8
	private void HideCloseBtnWithDelay() { }

	// RVA: 0x40F9970 Offset: 0x40F9970 VA: 0x40F9970
	private void ShowCloseBtn() { }

	// RVA: 0x40F6740 Offset: 0x40F6740 VA: 0x40F6740
	private void RefreshCloseBtnVisible() { }

	// RVA: 0x40F8520 Offset: 0x40F8520 VA: 0x40F8520
	private void CancelCloseBtnDelayCall() { }

	// RVA: 0x40F70E8 Offset: 0x40F70E8 VA: 0x40F70E8
	private void RefreshMapInfo(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40F99CC Offset: 0x40F99CC VA: 0x40F99CC
	private void RefreshCDNMapIcon(string url) { }

	// RVA: 0x40F9B6C Offset: 0x40F9B6C VA: 0x40F9B6C
	private void RefreshLocalMapIcon(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40F8614 Offset: 0x40F8614 VA: 0x40F8614
	private void ReleaseLocalMapTexture() { }

	// RVA: 0x40FA328 Offset: 0x40FA328 VA: 0x40FA328
	private void RedepthMiniMapPanel() { }

	// RVA: 0x40F9F68 Offset: 0x40F9F68 VA: 0x40F9F68
	private void ReSizeMapSize() { }

	// RVA: 0x40F5ED0 Offset: 0x40F5ED0 VA: 0x40F5ED0
	private void SwitchCaption(string caption) { }

	// RVA: 0x40FA43C Offset: 0x40FA43C VA: 0x40FA43C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40FA4D4 Offset: 0x40FA4D4 VA: 0x40FA4D4
	private void <OnUIInit>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x40FA548 Offset: 0x40FA548 VA: 0x40FA548
	private void <OnBtnCloseClick>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x40FA550 Offset: 0x40FA550 VA: 0x40FA550
	private void <RefreshCDNMapIcon>b__61_0() { }

	// RVA: 0x40FA644 Offset: 0x40FA644 VA: 0x40FA644
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40FA64C Offset: 0x40FA64C VA: 0x40FA64C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 23765
{

	// Fields
	public string workshopCode; // 0x10
	public UIUGCRecommendMapRegisterController <>4__this; // 0x18

	// Methods

	// RVA: 0x40F70E0 Offset: 0x40F70E0 VA: 0x40F70E0
	public void .ctor() { }

	// RVA: 0x40FA654 Offset: 0x40FA654 VA: 0x40FA654
	internal void <SetViewData>b__0(WorkshopBasicInfo data) { }

	// RVA: 0x40FA800 Offset: 0x40FA800 VA: 0x40FA800
	internal void <SetViewData>b__1(UIModelSceneEdit.EWorkshopDetailFetchFailReason reason) { }
}
