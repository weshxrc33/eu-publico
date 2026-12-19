// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCMyWorksPublishCheckController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23730
{

	// Fields
	private UIUGCMyWorksPublishCheckView m_View; // 0xF0
	private SceneEditSlotInfo m_CurSlotInfo; // 0xF8
	private UIModelSceneEdit m_ModelSceneEdit; // 0x100
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x108
	private UIWaitingForRequestCircleController m_LoadingUI; // 0x110
	private bool m_Published; // 0x118
	private int m_CheckUnaccessedIconWidth; // 0x11C
	private int m_CheckInvalidIconWidth; // 0x120
	private Action<uint, uint, bool> m_OnConfirmCallback; // 0x128
	private bool m_IsTutorialMode; // 0x130
	private bool m_TutorialDefaultsApplied; // 0x131
	private const string NameInputPlaceholderLocKey = "T_54_JH_WS_ENTERMAPNAME";
	private const string DescriptionInputPlaceholderLocKey = "T_54_JH_WS_ENTERMAPDESC";
	private const uint InputUneditedTextColor = 285175920;
	private int m_NameLabelWidth; // 0x134
	private Vector3 m_NameLabelPosition; // 0x138
	private float m_NameLostFocusDelay; // 0x144
	private string m_NamePrevValue; // 0x148
	private Coroutine m_NameLostFocusCoroutine; // 0x150
	private bool m_NameValidValue; // 0x158
	private bool m_NameChecking; // 0x159
	private bool m_NameFocused; // 0x15A
	private bool m_NameEditedValue; // 0x15B
	private int m_GenreLabelWidth; // 0x15C
	private Vector3 m_GenreLabelPosition; // 0x160
	private bool m_GenreEdited; // 0x16C
	private Vector3 m_TagTablePosition; // 0x170
	private Vector3 m_TagTxtPosition; // 0x17C
	private List<UIWorkshopTagsItemController> m_TagItemControllers; // 0x188
	private const float OverflowTagWidth = 40;
	private bool m_TagEdited; // 0x190
	private int m_DescriptionLabelWidth; // 0x194
	private Vector3 m_DescriptionLabelPosition; // 0x198
	private string m_DescriptionPrevValue; // 0x1A8
	private bool m_DescriptionEditedValue; // 0x1B0
	private bool m_DescriptionDirty; // 0x1B1
	private bool m_InGameDirty; // 0x1B2
	private bool m_DescriptionFocused; // 0x1B3
	private bool m_CoverDirty; // 0x1B4
	private byte[] m_ServerCoverBytes; // 0x1B8
	private UIModelSceneEdit_CDNDownLoad m_CoverDownload; // 0x1C0
	private UIModelSceneEdit_CDNDownLoad m_TutorialCoverDownload; // 0x1C8
	private bool m_TutorialCoverPending; // 0x1D0
	private bool m_OriginalEnablePreview; // 0x1D1
	private bool m_PreviewEdited; // 0x1D2
	[CompilerGenerated]
	private static Action<UIUGCMyWorksPublishCheckController> OnTutorialReady; // 0x0
	private static UIUGCMyWorksPublishCheckController s_ActiveInstance; // 0x8

	// Properties
	private bool m_NameValid { get; set; }
	private bool m_NameEdited { get; set; }
	private bool m_DescriptionEdited { get; set; }
	public static UIUGCMyWorksPublishCheckController ActiveInstance { get; }

	// Methods

	// RVA: 0x40C5B90 Offset: 0x40C5B90 VA: 0x40C5B90
	public static ResourceID GetResourceID() { }

	// RVA: 0x40C5C44 Offset: 0x40C5C44 VA: 0x40C5C44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40C5FD4 Offset: 0x40C5FD4 VA: 0x40C5FD4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x40C6F54 Offset: 0x40C6F54 VA: 0x40C6F54 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x40C7094 Offset: 0x40C7094 VA: 0x40C7094
	public void SetViewData(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40C7F04 Offset: 0x40C7F04 VA: 0x40C7F04
	private void ApplyModification() { }

	// RVA: 0x40C857C Offset: 0x40C857C VA: 0x40C857C
	private void OnResetModification() { }

	// RVA: 0x40C8AA8 Offset: 0x40C8AA8 VA: 0x40C8AA8
	public void SetConfirmCallback(Action<uint, uint, bool> callback) { }

	// RVA: 0x40C8B18 Offset: 0x40C8B18 VA: 0x40C8B18 Slot: 80
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40CA3B8 Offset: 0x40CA3B8 VA: 0x40CA3B8 Slot: 81
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40CA478 Offset: 0x40CA478 VA: 0x40CA478
	public void OpenLoadingUI() { }

	// RVA: 0x40C974C Offset: 0x40C974C VA: 0x40C974C
	private void CloseLoadingUI() { }

	// RVA: 0x40CA718 Offset: 0x40CA718 VA: 0x40CA718
	private void InitInputPlaceholder(UIInput input, string locKey) { }

	// RVA: 0x40CA924 Offset: 0x40CA924 VA: 0x40CA924
	private void ApplyInputTextColor(UIInput input, bool hasBeenEdited) { }

	// RVA: 0x40CAAF4 Offset: 0x40CAAF4 VA: 0x40CAAF4
	private bool get_m_NameValid() { }

	// RVA: 0x40C9848 Offset: 0x40C9848 VA: 0x40C9848
	private void set_m_NameValid(bool value) { }

	// RVA: 0x40CAB78 Offset: 0x40CAB78 VA: 0x40CAB78
	private bool get_m_NameEdited() { }

	// RVA: 0x40CABD8 Offset: 0x40CABD8 VA: 0x40CABD8
	private void set_m_NameEdited(bool value) { }

	// RVA: 0x40C60B0 Offset: 0x40C60B0 VA: 0x40C60B0
	private void OnUIOpenName() { }

	// RVA: 0x40CAC44 Offset: 0x40CAC44 VA: 0x40CAC44
	private bool IsNameLocalValid() { }

	[IteratorStateMachine]
	// RVA: 0x40CAD20 Offset: 0x40CAD20 VA: 0x40CAD20
	private IEnumerator OnLostFocusCoroutine() { }

	// RVA: 0x40C78B8 Offset: 0x40C78B8 VA: 0x40C78B8
	private void OnSetViewDataName() { }

	// RVA: 0x40C8044 Offset: 0x40C8044 VA: 0x40C8044
	private void OnConfirmName() { }

	// RVA: 0x40C874C Offset: 0x40C874C VA: 0x40C874C
	private void OnResetName() { }

	// RVA: 0x40CADD4 Offset: 0x40CADD4 VA: 0x40CADD4
	private void RefreshNameInputTextColor() { }

	// RVA: 0x40C98B4 Offset: 0x40C98B4 VA: 0x40C98B4
	private void RefreshNameCheck() { }

	// RVA: 0x40C91E0 Offset: 0x40C91E0 VA: 0x40C91E0
	private void OnNameDirtyWordCheck(bool access) { }

	// RVA: 0x40C638C Offset: 0x40C638C VA: 0x40C638C
	private void OnUIOpenGenre() { }

	// RVA: 0x40C793C Offset: 0x40C793C VA: 0x40C793C
	private void OnSetViewDataGenre() { }

	// RVA: 0x40CAEA4 Offset: 0x40CAEA4 VA: 0x40CAEA4
	private void RefreshGenre() { }

	// RVA: 0x40C81DC Offset: 0x40C81DC VA: 0x40C81DC
	private void OnConfirmGenre() { }

	// RVA: 0x40C8818 Offset: 0x40C8818 VA: 0x40C8818
	private void OnResetGenre() { }

	// RVA: 0x40CB014 Offset: 0x40CB014 VA: 0x40CB014
	private void RefreshGenreCheck() { }

	// RVA: 0x40C654C Offset: 0x40C654C VA: 0x40C654C
	private void OnUIOpenTag() { }

	// RVA: 0x40C79A4 Offset: 0x40C79A4 VA: 0x40C79A4
	private void OnSetViewDataTag() { }

	// RVA: 0x40C8260 Offset: 0x40C8260 VA: 0x40C8260
	private void OnConfirmTag() { }

	// RVA: 0x40C887C Offset: 0x40C887C VA: 0x40C887C
	private void OnResetTag() { }

	// RVA: 0x40CB9B8 Offset: 0x40CB9B8 VA: 0x40CB9B8
	private void RefreshTagCheck() { }

	// RVA: 0x40CB234 Offset: 0x40CB234 VA: 0x40CB234
	private void RefreshTagTable() { }

	// RVA: 0x40CBC10 Offset: 0x40CBC10 VA: 0x40CBC10
	private bool get_m_DescriptionEdited() { }

	// RVA: 0x40CBC70 Offset: 0x40CBC70 VA: 0x40CBC70
	private void set_m_DescriptionEdited(bool value) { }

	// RVA: 0x40C6734 Offset: 0x40C6734 VA: 0x40C6734
	private void OnUIOpenDescription() { }

	// RVA: 0x40C7A0C Offset: 0x40C7A0C VA: 0x40C7A0C
	private void OnSetViewDataDescription() { }

	// RVA: 0x40C82E4 Offset: 0x40C82E4 VA: 0x40C82E4
	private void OnConfirmDescription() { }

	// RVA: 0x40C88E0 Offset: 0x40C88E0 VA: 0x40C88E0
	private void OnResetDescription() { }

	// RVA: 0x40CBCDC Offset: 0x40CBCDC VA: 0x40CBCDC
	private void RefreshDescriptionInputTextColor() { }

	// RVA: 0x40C9CAC Offset: 0x40C9CAC VA: 0x40C9CAC
	private void RefreshDescriptionCheck() { }

	// RVA: 0x40CBDAC Offset: 0x40CBDAC VA: 0x40CBDAC
	private void RefreshCover() { }

	// RVA: 0x40C6A10 Offset: 0x40C6A10 VA: 0x40C6A10
	private void OnUIOpenCover() { }

	// RVA: 0x40C8418 Offset: 0x40C8418 VA: 0x40C8418
	private void OnConfirmCover() { }

	// RVA: 0x40C89B0 Offset: 0x40C89B0 VA: 0x40C89B0
	private void OnResetCover() { }

	// RVA: 0x40C7A90 Offset: 0x40C7A90 VA: 0x40C7A90
	private void OnSetViewDataCover() { }

	// RVA: 0x40CA044 Offset: 0x40CA044 VA: 0x40CA044
	private void RefreshCoverCheck() { }

	// RVA: 0x40C6C50 Offset: 0x40C6C50 VA: 0x40C6C50
	private void OnUIOpenPreview() { }

	// RVA: 0x40C7C6C Offset: 0x40C7C6C VA: 0x40C7C6C
	private void OnSetViewDataPreview() { }

	// RVA: 0x40C84C8 Offset: 0x40C84C8 VA: 0x40C84C8
	private void OnConfirmPreview() { }

	// RVA: 0x40C8A34 Offset: 0x40C8A34 VA: 0x40C8A34
	private void OnResetPreview() { }

	// RVA: 0x40CBF2C Offset: 0x40CBF2C VA: 0x40CBF2C
	private void OnBtnScenePreviewToggle() { }

	// RVA: 0x40CC064 Offset: 0x40CC064 VA: 0x40CC064
	private void OnBtnScenePreviewHelpClick() { }

	// RVA: 0x40CBEA4 Offset: 0x40CBEA4 VA: 0x40CBEA4
	private void RefreshPreviewState() { }

	// RVA: 0x40C6DA8 Offset: 0x40C6DA8 VA: 0x40C6DA8
	private void OnUIOpenBottom() { }

	// RVA: 0x40C7CE0 Offset: 0x40C7CE0 VA: 0x40C7CE0
	private void OnSetViewDataBottom() { }

	// RVA: 0x40C92B4 Offset: 0x40C92B4 VA: 0x40C92B4
	private void OnEditItemChanged() { }

	// RVA: 0x40CC290 Offset: 0x40CC290 VA: 0x40CC290
	private void RefreshBtnPublish() { }

	// RVA: 0x40CC3B0 Offset: 0x40CC3B0 VA: 0x40CC3B0
	private bool AllEditValid() { }

	// RVA: 0x40CC4C4 Offset: 0x40CC4C4 VA: 0x40CC4C4
	private bool AllEditEdited() { }

	// RVA: 0x40CC66C Offset: 0x40CC66C VA: 0x40CC66C
	private bool SomethingEdited() { }

	// RVA: 0x40CC848 Offset: 0x40CC848 VA: 0x40CC848
	private static bool ArrayEquals(uint[] a, uint[] b) { }

	// RVA: 0x40CC920 Offset: 0x40CC920 VA: 0x40CC920
	private void OnBtnReset() { }

	// RVA: 0x40CCB54 Offset: 0x40CCB54 VA: 0x40CCB54
	private void OnBtnCancel() { }

	// RVA: 0x40CCC0C Offset: 0x40CCC0C VA: 0x40CCC0C
	private void OnBtnPublish() { }

	[CompilerGenerated]
	// RVA: 0x40CD014 Offset: 0x40CD014 VA: 0x40CD014
	public static void add_OnTutorialReady(Action<UIUGCMyWorksPublishCheckController> value) { }

	[CompilerGenerated]
	// RVA: 0x40CD0E4 Offset: 0x40CD0E4 VA: 0x40CD0E4
	public static void remove_OnTutorialReady(Action<UIUGCMyWorksPublishCheckController> value) { }

	// RVA: 0x40CD1B4 Offset: 0x40CD1B4 VA: 0x40CD1B4
	public static UIUGCMyWorksPublishCheckController get_ActiveInstance() { }

	// RVA: 0x40C7D40 Offset: 0x40C7D40 VA: 0x40C7D40
	private void NotifyTutorialReady() { }

	// RVA: 0x40C7398 Offset: 0x40C7398 VA: 0x40C7398
	private void TryAutoApplyTutorialDefaults() { }

	// RVA: 0x40CDEE0 Offset: 0x40CDEE0 VA: 0x40CDEE0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x40CE214 Offset: 0x40CE214 VA: 0x40CE214
	public UIWidget GetTutorialPublishButtonWidget() { }

	// RVA: 0x40CD23C Offset: 0x40CD23C VA: 0x40CD23C
	public void ApplyTutorialDefaults(string mapName, string mapDescription, string mapGenreId, string mapTagIdsCsv, string mapCoverResId, string mapCoverCdnUrl) { }

	// RVA: 0x40CE904 Offset: 0x40CE904 VA: 0x40CE904
	private string ApplyTutorialCover(string mapCoverResId, string mapCoverCdnUrl) { }

	// RVA: 0x40CF088 Offset: 0x40CF088 VA: 0x40CF088
	private void StartTutorialCoverDownload(string cdnUrl) { }

	// RVA: 0x40CFC18 Offset: 0x40CFC18 VA: 0x40CFC18
	private void OnTutorialCoverDownloaded(byte[] bytes, string cdnUrl) { }

	// RVA: 0x40CF568 Offset: 0x40CF568 VA: 0x40CF568
	private void CommitTutorialCoverBytes(byte[] bytes, string sourceTag) { }

	// RVA: 0x40CFACC Offset: 0x40CFACC VA: 0x40CFACC
	private static string ResolveTutorialCoverDownloadUrl(string url) { }

	// RVA: 0x40CDFF4 Offset: 0x40CDFF4 VA: 0x40CDFF4
	private void CancelTutorialCoverDownload() { }

	// RVA: 0x40CE648 Offset: 0x40CE648 VA: 0x40CE648
	private static List<uint> ParseTutorialTagIds(string csv) { }

	// RVA: 0x40CFF68 Offset: 0x40CFF68 VA: 0x40CFF68
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40D0004 Offset: 0x40D0004 VA: 0x40D0004
	private void <OnUIOpenName>b__43_0() { }

	[CompilerGenerated]
	// RVA: 0x40D0184 Offset: 0x40D0184 VA: 0x40D0184
	private void <OnUIOpenName>b__43_1() { }

	[CompilerGenerated]
	// RVA: 0x40D02F0 Offset: 0x40D02F0 VA: 0x40D02F0
	private void <OnUIOpenName>b__43_2() { }

	[CompilerGenerated]
	// RVA: 0x40D0564 Offset: 0x40D0564 VA: 0x40D0564
	private void <OnUIOpenGenre>b__55_0() { }

	[CompilerGenerated]
	// RVA: 0x40D07F0 Offset: 0x40D07F0 VA: 0x40D07F0
	private void <OnUIOpenGenre>b__55_1(WorkshopGenreID data) { }

	[CompilerGenerated]
	// RVA: 0x40D0824 Offset: 0x40D0824 VA: 0x40D0824
	private void <OnUIOpenTag>b__66_0() { }

	[CompilerGenerated]
	// RVA: 0x40D0A04 Offset: 0x40D0A04 VA: 0x40D0A04
	private void <OnUIOpenTag>b__66_1(List<uint> data) { }

	[CompilerGenerated]
	// RVA: 0x40D0A38 Offset: 0x40D0A38 VA: 0x40D0A38
	private void <OnUIOpenDescription>b__82_0() { }

	[CompilerGenerated]
	// RVA: 0x40D0B24 Offset: 0x40D0B24 VA: 0x40D0B24
	private void <OnUIOpenDescription>b__82_1() { }

	[CompilerGenerated]
	// RVA: 0x40D0C90 Offset: 0x40D0C90 VA: 0x40D0C90
	private void <OnUIOpenDescription>b__82_2() { }

	[CompilerGenerated]
	// RVA: 0x40D0D00 Offset: 0x40D0D00 VA: 0x40D0D00
	private void <OnUIOpenCover>b__94_0() { }

	[CompilerGenerated]
	// RVA: 0x40D0F60 Offset: 0x40D0F60 VA: 0x40D0F60
	private void <OnUIOpenCover>b__94_1() { }

	[CompilerGenerated]
	// RVA: 0x40D1038 Offset: 0x40D1038 VA: 0x40D1038
	private void <OnUIOpenCover>b__94_2() { }

	[CompilerGenerated]
	// RVA: 0x40D103C Offset: 0x40D103C VA: 0x40D103C
	private void <OnSetViewDataCover>b__97_0(byte[] downloadedBytes) { }

	[CompilerGenerated]
	// RVA: 0x40D1068 Offset: 0x40D1068 VA: 0x40D1068
	private void <OnBtnReset>b__116_0() { }

	// RVA: 0x40D10CC Offset: 0x40D10CC VA: 0x40D10CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40D10D4 Offset: 0x40D10D4 VA: 0x40D10D4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x40D10DC Offset: 0x40D10DC VA: 0x40D10DC
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x40D10E4 Offset: 0x40D10E4 VA: 0x40D10E4
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 23727
{

	// Fields
	public UIUGCMyWorksPublishCheckController <>4__this; // 0x10
	public string cdnUrl; // 0x18

	// Methods

	// RVA: 0x40D10EC Offset: 0x40D10EC VA: 0x40D10EC
	public void .ctor() { }

	// RVA: 0x40D10F4 Offset: 0x40D10F4 VA: 0x40D10F4
	internal void <StartTutorialCoverDownload>b__0(byte[] downloadedBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 23728
{

	// Fields
	public UIInput input; // 0x10
	public Func<string, bool, string> originalDisplayModifier; // 0x18

	// Methods

	// RVA: 0x40D1118 Offset: 0x40D1118 VA: 0x40D1118
	public void .ctor() { }

	// RVA: 0x40D1120 Offset: 0x40D1120 VA: 0x40D1120
	internal string <InitInputPlaceholder>b__0(string text, bool fixArabic) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnLostFocusCoroutine>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23729
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCMyWorksPublishCheckController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40D11C4 Offset: 0x40D11C4 VA: 0x40D11C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40D11F0 Offset: 0x40D11F0 VA: 0x40D11F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40D11F4 Offset: 0x40D11F4 VA: 0x40D11F4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40D130C Offset: 0x40D130C VA: 0x40D130C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40D1314 Offset: 0x40D1314 VA: 0x40D1314 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40D1354 Offset: 0x40D1354 VA: 0x40D1354 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
