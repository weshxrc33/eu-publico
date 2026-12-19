// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_CustomTC_MainController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14894
{

	// Fields
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC0
	private UIBigEvent_CustomTC_MainView m_View; // 0xC8
	private UIBigEvent_CustomTC_DecipherPopupWndController m_DecipherPopupWndCtrl; // 0xD0
	private bool m_PieceInit; // 0xD8
	private List<UIBigEvent_CustomTC_PieceItemController> m_PieceItemList; // 0xE0
	private ResourceID m_TCRewardPreviewVFXResID; // 0xE8
	private GameObject m_TCRewardPreviewVFXGO; // 0xF0
	private ResourceID m_TCMainInVFXResID; // 0xF8
	private GameObject m_TCMainInVFXGO; // 0x100
	private ResourceID m_TCMainFirstInVFXResID; // 0x108
	private GameObject m_TCMainFirstInVFXGO; // 0x110
	private ResourceID m_TCMainBGVFXResID; // 0x118
	private GameObject m_TCMainBGVFXGO; // 0x120
	private ResourceID m_TCCirculateBoxRewardVFXResID; // 0x128
	private GameObject m_TCCirculateBoxRewardVFXGO; // 0x130
	private ResourceID m_TCCirculateBoxVFXResID; // 0x138
	private GameObject m_TCCirculateBoxVFXGO; // 0x140
	private ResourceID m_ProgressVFXResID; // 0x148
	private GameObject m_ProgressVFXGo; // 0x150
	private Animation m_ProgressAnimation; // 0x158
	private float m_ProgressTime; // 0x160
	private uint m_OldProgress; // 0x164
	private const string TC_MAIN_IN_ANIM = "UIFX_Jumpsuit23B_Main_01";
	private const string TC_PROGRESS_LOOP_ANIM = "UIFX_Jumpsuit23B_TCBoxBtn_Ani_C02_Loop";
	private const string TC_PROGRESS_ONCE_ANIM = "UIFX_Jumpsuit23B_TCBoxBtn_Ani_C02_Once";
	private const uint TC_MAIN_LOCK_COLOR = 285197251;
	private uint m_OutAnimationPieceId; // 0x168
	private float m_DelayInAnimTime; // 0x16C
	private uint m_DelayInAnimTimeKey; // 0x170
	private ClientActivityDesc m_ShareActivity; // 0x178
	private CustomTCPieceInfo m_CirculatInfo; // 0x180
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x188
	private uint m_ShareStatus; // 0x18C

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x178FA34 Offset: 0x178FA34 VA: 0x178FA34 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x178FA3C Offset: 0x178FA3C VA: 0x178FA3C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x178FA44 Offset: 0x178FA44 VA: 0x178FA44
	public static ResourceID GetResourceID() { }

	// RVA: 0x178FAE8 Offset: 0x178FAE8 VA: 0x178FAE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17900D4 Offset: 0x17900D4 VA: 0x17900D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17908B0 Offset: 0x17908B0 VA: 0x17908B0
	private void OnClickDecipherBtn() { }

	// RVA: 0x1790914 Offset: 0x1790914 VA: 0x1790914
	private void OnClickPreviewBtn() { }

	// RVA: 0x1790AE4 Offset: 0x1790AE4 VA: 0x1790AE4
	private void OnClickShareBtn() { }

	// RVA: 0x1790EFC Offset: 0x1790EFC VA: 0x1790EFC
	private void OnShareClose() { }

	// RVA: 0x1790FEC Offset: 0x1790FEC VA: 0x1790FEC
	private void OnCirculateBoxPrgressBtn() { }

	// RVA: 0x1791278 Offset: 0x1791278 VA: 0x1791278
	private void OnCirculateBoxBtn() { }

	// RVA: 0x178A734 Offset: 0x178A734 VA: 0x178A734
	public bool GetDecipherGuide(out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x1791558 Offset: 0x1791558 VA: 0x1791558 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x179163C Offset: 0x179163C VA: 0x179163C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1792D28 Offset: 0x1792D28 VA: 0x1792D28
	private void OnDecipherClose(uint pieceId) { }

	// RVA: 0x17932DC Offset: 0x17932DC VA: 0x17932DC
	private void PlayCirculateBoxIn() { }

	// RVA: 0x17930AC Offset: 0x17930AC VA: 0x17930AC
	public void StartProgressAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x17938C4 Offset: 0x17938C4 VA: 0x17938C4
	private IEnumerator ScrollProgress() { }

	// RVA: 0x1792738 Offset: 0x1792738 VA: 0x1792738
	public void CreatePiece() { }

	// RVA: 0x17901A0 Offset: 0x17901A0 VA: 0x17901A0
	private void ClearPieceItem() { }

	// RVA: 0x1787CDC Offset: 0x1787CDC VA: 0x1787CDC
	public void RefreshAllView() { }

	// RVA: 0x17921F0 Offset: 0x17921F0 VA: 0x17921F0
	public void RefreshView() { }

	// RVA: 0x1791CBC Offset: 0x1791CBC VA: 0x1791CBC
	private void RefreshTokenView() { }

	// RVA: 0x1788F08 Offset: 0x1788F08 VA: 0x1788F08
	public void OnPopupWindowListChange() { }

	// RVA: 0x1793AE8 Offset: 0x1793AE8 VA: 0x1793AE8
	private void CheckPieceOutAniamton() { }

	// RVA: 0x179204C Offset: 0x179204C VA: 0x179204C
	public void RefreshShareState() { }

	// RVA: 0x1793E84 Offset: 0x1793E84 VA: 0x1793E84 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x1793FD8 Offset: 0x1793FD8 VA: 0x1793FD8 Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x1794048 Offset: 0x1794048 VA: 0x1794048 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x1793F0C Offset: 0x1793F0C VA: 0x1793F0C
	private void SubmitShareActivity() { }

	// RVA: 0x1793D90 Offset: 0x1793D90 VA: 0x1793D90
	private void HideSharImage() { }

	// RVA: 0x1793970 Offset: 0x1793970 VA: 0x1793970
	private void RefreshPieceItem() { }

	// RVA: 0x1793358 Offset: 0x1793358 VA: 0x1793358
	private void RefreshViewCirculateBoxView() { }

	// RVA: 0x17940B8 Offset: 0x17940B8 VA: 0x17940B8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x17899AC Offset: 0x17899AC VA: 0x17899AC
	public void PlayAnimationFirstIn() { }

	// RVA: 0x17896E8 Offset: 0x17896E8 VA: 0x17896E8
	public void PlayAnimationIn() { }

	// RVA: 0x1794128 Offset: 0x1794128 VA: 0x1794128
	public void PlayAfterAnimationIn() { }

	// RVA: 0x17942B8 Offset: 0x17942B8 VA: 0x17942B8
	private void ShowPeakDayPopWnd() { }

	// RVA: 0x179441C Offset: 0x179441C VA: 0x179441C
	private void InitEffectVFX() { }

	// RVA: 0x1790350 Offset: 0x1790350 VA: 0x1790350
	private void DestoryEffectVFX() { }

	// RVA: 0x1794A24 Offset: 0x1794A24 VA: 0x1794A24 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1794BD0 Offset: 0x1794BD0 VA: 0x1794BD0 Slot: 59
	public EBigEventTemplateType GetTemplateType() { }

	// RVA: 0x1794B70 Offset: 0x1794B70 VA: 0x1794B70 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x1794C28 Offset: 0x1794C28 VA: 0x1794C28
	private void InitCDN() { }

	// RVA: 0x1795500 Offset: 0x1795500 VA: 0x1795500
	public void .ctor() { }

	// RVA: 0x1795618 Offset: 0x1795618 VA: 0x1795618
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1795620 Offset: 0x1795620 VA: 0x1795620
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1795628 Offset: 0x1795628 VA: 0x1795628
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x1795630 Offset: 0x1795630 VA: 0x1795630
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x1795638 Offset: 0x1795638 VA: 0x1795638
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }

	// RVA: 0x1795640 Offset: 0x1795640 VA: 0x1795640
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShareStatus // TypeDefIndex: 14892
{

	// Fields
	public int value__; // 0x0
	public const UIBigEvent_CustomTC_MainController.ShareStatus Sharing = 1;
	public const UIBigEvent_CustomTC_MainController.ShareStatus Submit = 2;
	public const UIBigEvent_CustomTC_MainController.ShareStatus Receive = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollProgress>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14893
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomTC_MainController <>4__this; // 0x20
	private int <FinalCount>5__2; // 0x28
	private float <deltaCount>5__3; // 0x2C
	private float <NowCount>5__4; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1795648 Offset: 0x1795648 VA: 0x1795648
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1795674 Offset: 0x1795674 VA: 0x1795674 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1795678 Offset: 0x1795678 VA: 0x1795678 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17959BC Offset: 0x17959BC VA: 0x17959BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17959C4 Offset: 0x17959C4 VA: 0x17959C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1795A04 Offset: 0x1795A04 VA: 0x1795A04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
