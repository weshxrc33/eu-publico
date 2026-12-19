// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCDebuggerOpen : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19434
{

	// Fields
	private UIUGCDebuggerOpenView m_View; // 0xF0
	private UIModelUGCDebugger m_Debugger; // 0xF8
	private int m_Height; // 0x100
	public static readonly string DefaultMode; // 0x0
	private bool m_exportingData; // 0x104
	private readonly float m_ResDownloadCheckCoolingTime; // 0x108
	private const int MAX_GEM_COUNT = 999;
	private float m_ResDownloadCheckCoolingStart; // 0x10C
	private bool m_IsDownloadStarted; // 0x110
	private string m_FromGraphId; // 0x118
	private bool m_IsPremiumViper; // 0x120
	private uint m_PremiumGemCount; // 0x124
	private UIPopMenuSmallControlerForScrollPanel m_PlayerDropDown; // 0x128
	private Dictionary<string, Dictionary<string, LocalSheetItemData>> m_DatabaseData; // 0x130
	private uint m_CurrentSlotID; // 0x138
	private int m_CurrentPlayerIndex; // 0x13C
	private float m_reqDebugTime; // 0x140
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x148

	// Properties
	private bool IsFillFullBot { get; }
	private bool IsStrictMode { get; }
	private bool IsStartFromCurCamera { get; }

	// Methods

	// RVA: 0x2BAEB18 Offset: 0x2BAEB18 VA: 0x2BAEB18
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BAEBC4 Offset: 0x2BAEBC4 VA: 0x2BAEBC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BAFBC0 Offset: 0x2BAFBC0 VA: 0x2BAFBC0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2BB0AA0 Offset: 0x2BB0AA0 VA: 0x2BB0AA0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2BB0B04 Offset: 0x2BB0B04 VA: 0x2BB0B04
	private bool get_IsFillFullBot() { }

	// RVA: 0x2BB0B74 Offset: 0x2BB0B74 VA: 0x2BB0B74
	private bool get_IsStrictMode() { }

	// RVA: 0x2BB0BE4 Offset: 0x2BB0BE4 VA: 0x2BB0BE4
	private bool get_IsStartFromCurCamera() { }

	// RVA: 0x2BB0C54 Offset: 0x2BB0C54 VA: 0x2BB0C54
	private void OnToggleFullBot() { }

	// RVA: 0x2BB0CEC Offset: 0x2BB0CEC VA: 0x2BB0CEC
	private void OnToggleStrictMode() { }

	// RVA: 0x2BB0D84 Offset: 0x2BB0D84 VA: 0x2BB0D84
	private void OnToggleStartMode() { }

	// RVA: 0x2BB0E28 Offset: 0x2BB0E28 VA: 0x2BB0E28
	private void OnToggleLookMode() { }

	// RVA: 0x2BB0EF8 Offset: 0x2BB0EF8 VA: 0x2BB0EF8
	private void OnToggleDebuggerMode() { }

	// RVA: 0x2BB1048 Offset: 0x2BB1048 VA: 0x2BB1048
	private void OnClickGoCreatBtn() { }

	// RVA: 0x2BB11D0 Offset: 0x2BB11D0 VA: 0x2BB11D0
	private void OnPremiumVipSwitchChanged(UIToggleButton toggle) { }

	// RVA: 0x2BB12B8 Offset: 0x2BB12B8 VA: 0x2BB12B8
	private void OnSlidePremiumGemCount() { }

	// RVA: 0x2BB14B4 Offset: 0x2BB14B4 VA: 0x2BB14B4
	private void OnInputPremiumGemCount() { }

	// RVA: 0x2BB15F0 Offset: 0x2BB15F0 VA: 0x2BB15F0
	private static void OnHandleReturnToEdit() { }

	// RVA: 0x2BB176C Offset: 0x2BB176C VA: 0x2BB176C
	public void OnButtonStartDebug(bool forceDebugMode = false) { }

	// RVA: 0x2BB216C Offset: 0x2BB216C VA: 0x2BB216C
	private void StartDebug() { }

	// RVA: 0x2BB1B64 Offset: 0x2BB1B64 VA: 0x2BB1B64
	private bool CheckNeedDownloadAndPopup() { }

	// RVA: 0x2BAF7C4 Offset: 0x2BAF7C4 VA: 0x2BAF7C4
	private bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x2BB26B4 Offset: 0x2BB26B4 VA: 0x2BB26B4
	private void OnDownloaderClicked() { }

	// RVA: 0x2BB2A04 Offset: 0x2BB2A04 VA: 0x2BB2A04
	private void OnCancelDownload() { }

	// RVA: 0x2BB283C Offset: 0x2BB283C VA: 0x2BB283C
	private void ShowDownloader() { }

	// RVA: 0x2BB2920 Offset: 0x2BB2920 VA: 0x2BB2920
	private void HideDownloader() { }

	// RVA: 0x2BB2AC0 Offset: 0x2BB2AC0 VA: 0x2BB2AC0
	public void OpenDebugFromGraph(string graphId) { }

	// RVA: 0x2BB2B3C Offset: 0x2BB2B3C VA: 0x2BB2B3C
	public void ChangeDebuggerTogglesShow(bool show) { }

	// RVA: 0x2BB2CA0 Offset: 0x2BB2CA0 VA: 0x2BB2CA0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2BB2D70 Offset: 0x2BB2D70 VA: 0x2BB2D70 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2BB2DFC Offset: 0x2BB2DFC VA: 0x2BB2DFC
	public void UpdateReqDebugTime() { }

	// RVA: 0x2BB2F4C Offset: 0x2BB2F4C VA: 0x2BB2F4C Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x2BB2FB8 Offset: 0x2BB2FB8 VA: 0x2BB2FB8
	public void SwitchToDatabaseTab() { }

	// RVA: 0x2BB3050 Offset: 0x2BB3050 VA: 0x2BB3050
	private void OnToggleSetUp(UIToggleButton selectBtn) { }

	// RVA: 0x2BB31C4 Offset: 0x2BB31C4 VA: 0x2BB31C4
	private void RefreshPlayerDropDown() { }

	// RVA: 0x2BB3514 Offset: 0x2BB3514 VA: 0x2BB3514
	private void GeneratePlayerMenuData() { }

	// RVA: 0x2BB3440 Offset: 0x2BB3440 VA: 0x2BB3440
	private void OnPlayerDropDownItemSelected(object data) { }

	// RVA: 0x2BB3B0C Offset: 0x2BB3B0C VA: 0x2BB3B0C
	private void RefreshPlayerDataList(int playerIndex) { }

	// RVA: 0x2BB50AC Offset: 0x2BB50AC VA: 0x2BB50AC
	private void AdjustPlayerDropDownDepth() { }

	// RVA: 0x2BB4F8C Offset: 0x2BB4F8C VA: 0x2BB4F8C
	private void UpdateSavedDataBgHeight(int itemCount) { }

	// RVA: 0x2BB4BB4 Offset: 0x2BB4BB4 VA: 0x2BB4BB4
	private Dictionary<string, LocalSheetItemData> GetDefaultPlayerAttributeData(string userID = "") { }

	// RVA: 0x2BB39E8 Offset: 0x2BB39E8 VA: 0x2BB39E8
	private int GetMaxPlayerCount() { }

	// RVA: 0x2BB51EC Offset: 0x2BB51EC VA: 0x2BB51EC Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2BB534C Offset: 0x2BB534C VA: 0x2BB534C Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2BB4464 Offset: 0x2BB4464 VA: 0x2BB4464
	public Dictionary<string, Dictionary<string, LocalSheetItemData>> ParseDebugDatabaseSheet(uint slotID) { }

	// RVA: 0x2BB5438 Offset: 0x2BB5438 VA: 0x2BB5438 Slot: 40
	public override void Hide() { }

	// RVA: 0x2BB54A4 Offset: 0x2BB54A4 VA: 0x2BB54A4
	private void OnClickResetAllPlayerAttributes() { }

	// RVA: 0x2BAFC90 Offset: 0x2BAFC90 VA: 0x2BAFC90
	private void SaveDatabaseDataToLocal() { }

	// RVA: 0x2BB57B8 Offset: 0x2BB57B8 VA: 0x2BB57B8
	public void .ctor() { }

	// RVA: 0x2BB57D0 Offset: 0x2BB57D0 VA: 0x2BB57D0
	private static void .cctor() { }

	// RVA: 0x2BB583C Offset: 0x2BB583C VA: 0x2BB583C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BB5844 Offset: 0x2BB5844 VA: 0x2BB5844
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2BB584C Offset: 0x2BB584C VA: 0x2BB584C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2BB5854 Offset: 0x2BB5854 VA: 0x2BB5854
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x2BB585C Offset: 0x2BB585C VA: 0x2BB585C
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DownloadInfoForLocalTest // TypeDefIndex: 19431
{

	// Fields
	public UGCSimpleDownloadTask DownloadTask; // 0x10
	public Action OnConfirm; // 0x18
	public Action OnCancel; // 0x20

	// Methods

	// RVA: 0x2BB26AC Offset: 0x2BB26AC VA: 0x2BB26AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19432
{

	// Fields
	public static readonly UIUGCDebuggerOpen.<>c <>9; // 0x0
	public static ImporterFunc<double, float> <>9__65_0; // 0x8

	// Methods

	// RVA: 0x2BB5864 Offset: 0x2BB5864 VA: 0x2BB5864
	private static void .cctor() { }

	// RVA: 0x2BB58C8 Offset: 0x2BB58C8 VA: 0x2BB58C8
	public void .ctor() { }

	// RVA: 0x2BB58D0 Offset: 0x2BB58D0 VA: 0x2BB58D0
	internal float <ParseDebugDatabaseSheet>b__65_0(double input) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 19433
{

	// Fields
	public UIUGCDebuggerOpen <>4__this; // 0x10
	public BNOIPMIBMLF game; // 0x18
	public UIModelSceneEdit sceneEdit; // 0x20

	// Methods

	// RVA: 0x2BB1B5C Offset: 0x2BB1B5C VA: 0x2BB1B5C
	public void .ctor() { }

	// RVA: 0x2BB5958 Offset: 0x2BB5958 VA: 0x2BB5958
	internal void <OnButtonStartDebug>b__0(EExportFailReason reason) { }
}
