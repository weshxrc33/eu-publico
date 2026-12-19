// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UITutorialLoadingController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23645
{

	// Fields
	private UITutorialLoadingView m_View; // 0xB0
	private List<TutorialLoadingCDNInfo> m_TutorialLoadingCdnInfos; // 0xB8
	private List<UITutorialLoadingItemController> m_LoadingItemControllers; // 0xC0
	private uint m_AutoScrollDelayCallID; // 0xC8
	private int m_LastIndex; // 0xCC
	private Vector2 m_Size; // 0xD0
	private UIModelOptionalDownload m_Model; // 0xD8
	private UIModelForceTutorial m_ModelForceTutorial; // 0xE0
	private float m_Time; // 0xE8
	private Action m_LoadAction; // 0xF0
	private Action m_FailAction; // 0xF8
	private const uint DOWNLOAD_TAGID = 9999;
	private int m_TutorialLoadingFailType; // 0x100

	// Methods

	// RVA: 0x406E75C Offset: 0x406E75C VA: 0x406E75C
	public static ResourceID GetResourceID() { }

	// RVA: 0x406E808 Offset: 0x406E808 VA: 0x406E808 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x406F680 Offset: 0x406F680 VA: 0x406F680 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x406F6E4 Offset: 0x406F6E4 VA: 0x406F6E4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x406F8C0 Offset: 0x406F8C0 VA: 0x406F8C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x406EDDC Offset: 0x406EDDC VA: 0x406EDDC
	private void InitCdnInfos() { }

	// RVA: 0x406F98C Offset: 0x406F98C VA: 0x406F98C
	private void ProcessCDNUrlData() { }

	// RVA: 0x406EFD4 Offset: 0x406EFD4 VA: 0x406EFD4
	public void SetViewData() { }

	// RVA: 0x406EE3C Offset: 0x406EE3C VA: 0x406EE3C
	private void SetPanelSize() { }

	// RVA: 0x406FCEC Offset: 0x406FCEC VA: 0x406FCEC
	private void OnAutoScrollHLItem() { }

	// RVA: 0x406FDDC Offset: 0x406FDDC VA: 0x406FDDC
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x406EB54 Offset: 0x406EB54 VA: 0x406EB54
	private void SetDefaultCdn() { }

	// RVA: 0x406EC54 Offset: 0x406EC54 VA: 0x406EC54
	private void GetOptioanlDownload() { }

	// RVA: 0x406FF20 Offset: 0x406FF20 VA: 0x406FF20
	private void Update() { }

	// RVA: 0x406F554 Offset: 0x406F554 VA: 0x406F554
	private void SetProcessForceTutorialFlag() { }

	// RVA: 0x407031C Offset: 0x407031C VA: 0x407031C
	private void OnTutorialGameDownLoadFinish() { }

	// RVA: 0x4070398 Offset: 0x4070398 VA: 0x4070398
	public void SetCallBackAction(Action loadAction, Action failAction) { }

	// RVA: 0x4070424 Offset: 0x4070424 VA: 0x4070424 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4070674 Offset: 0x4070674 VA: 0x4070674 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4070700 Offset: 0x4070700 VA: 0x4070700
	public void .ctor() { }

	// RVA: 0x40707C4 Offset: 0x40707C4 VA: 0x40707C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40707CC Offset: 0x40707CC VA: 0x40707CC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x40707D4 Offset: 0x40707D4 VA: 0x40707D4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x40707DC Offset: 0x40707DC VA: 0x40707DC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETutorialLoadingFailType // TypeDefIndex: 23644
{

	// Fields
	public int value__; // 0x0
	public const UITutorialLoadingController.ETutorialLoadingFailType Success = 0;
	public const UITutorialLoadingController.ETutorialLoadingFailType DownloadInfoNull = 1;
	public const UITutorialLoadingController.ETutorialLoadingFailType DownloadTimeOut = 2;
	public const UITutorialLoadingController.ETutorialLoadingFailType DownloadError = 3;
	public const UITutorialLoadingController.ETutorialLoadingFailType Max = 4;
}
