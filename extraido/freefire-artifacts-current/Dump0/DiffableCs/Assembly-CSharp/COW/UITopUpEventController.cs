// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITopUpEventController : UIPreviewBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23600
{

	// Fields
	private const uint TOTALWIDTH = 510;
	private const uint AWARDEXPRESSION = 1;
	private const uint MAX_ITEM_CNT = 7;
	private const uint MIN_PROGRESSBAR_LENGTH = 50;
	private UITopUpEventController.TopUpEventPageType m_TopUpEventPageType; // 0xC8
	private int m_CurrentSubTabIndex; // 0xCC
	private AwardDesc m_CurrentPreviewItem; // 0xD0
	private bool m_IsInPreview; // 0xD8
	private ActivityGroupDesc m_GroupDesc; // 0xE0
	private List<UITopUpEventItemController> m_ItemControllers; // 0xE8
	private List<UITopUpEventProgressItemController> m_ProgressItemControllers; // 0xF0
	private UITopUpEventView m_View; // 0xF8
	private UIModelActivity m_Model; // 0x100
	private bool m_ShowModel; // 0x108
	private List<uint> m_CanClaimActivityIDList; // 0x110
	protected bool m_IsHideByPreviewPop; // 0x118

	// Methods

	// RVA: 0x404B5E4 Offset: 0x404B5E4 VA: 0x404B5E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x404B690 Offset: 0x404B690 VA: 0x404B690 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x404B71C Offset: 0x404B71C VA: 0x404B71C Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x404B77C Offset: 0x404B77C VA: 0x404B77C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x404B15C Offset: 0x404B15C VA: 0x404B15C
	public void OnPreviewStateChange(bool needShow, bool needRefresh = false) { }

	// RVA: 0x404BDD8 Offset: 0x404BDD8 VA: 0x404BDD8
	private void OpenPreviewInternal() { }

	// RVA: 0x404BD60 Offset: 0x404BD60 VA: 0x404BD60
	private void HidePreview() { }

	// RVA: 0x404BE58 Offset: 0x404BE58 VA: 0x404BE58 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x404BB50 Offset: 0x404BB50 VA: 0x404BB50
	private void RefreshPreviewItem() { }

	// RVA: 0x404BFB8 Offset: 0x404BFB8 VA: 0x404BFB8 Slot: 73
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x404C018 Offset: 0x404C018 VA: 0x404C018
	private void ShowPreview(UiTopupEventItemClickContext ctx) { }

	// RVA: 0x404C26C Offset: 0x404C26C VA: 0x404C26C
	public void RefreshContent() { }

	// RVA: 0x404C3A0 Offset: 0x404C3A0 VA: 0x404C3A0
	private void RefreshViewInternal() { }

	// RVA: 0x404C418 Offset: 0x404C418 VA: 0x404C418
	public void GotoByParams(UIPaymentController.PaymentGotoParams parameters) { }

	// RVA: 0x4049668 Offset: 0x4049668 VA: 0x4049668
	public void SetViewData(ActivityGroupDesc activityGroupDesc, bool isInternal = false) { }

	// RVA: 0x404C558 Offset: 0x404C558 VA: 0x404C558
	private void RefreshAllClaimBtn(List<ClientActivityDesc> activityDescList) { }

	[IteratorStateMachine]
	// RVA: 0x404C85C Offset: 0x404C85C VA: 0x404C85C
	private IEnumerator IERefreshArrowObject() { }

	// RVA: 0x404C938 Offset: 0x404C938 VA: 0x404C938
	private void OnCDNLoaded() { }

	// RVA: 0x40494CC Offset: 0x40494CC VA: 0x40494CC
	public void SetPageType(UITopUpEventController.TopUpEventPageType type) { }

	// RVA: 0x404C9CC Offset: 0x404C9CC VA: 0x404C9CC Slot: 91
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x404CA58 Offset: 0x404CA58 VA: 0x404CA58 Slot: 90
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x404CB70 Offset: 0x404CB70 VA: 0x404CB70
	private int SortByCondtionValue(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x404B4F4 Offset: 0x404B4F4 VA: 0x404B4F4
	public void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x404CBFC Offset: 0x404CBFC VA: 0x404CBFC
	private void OnClaimAllBtnClick() { }

	// RVA: 0x404CCE4 Offset: 0x404CCE4 VA: 0x404CCE4
	private void OnClickHintBtn() { }

	// RVA: 0x404CE10 Offset: 0x404CE10 VA: 0x404CE10
	public void .ctor() { }

	// RVA: 0x404CF4C Offset: 0x404CF4C VA: 0x404CF4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x404CF54 Offset: 0x404CF54 VA: 0x404CF54
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x404CF5C Offset: 0x404CF5C VA: 0x404CF5C
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TopUpEventPageType // TypeDefIndex: 23598
{

	// Fields
	public int value__; // 0x0
	public const UITopUpEventController.TopUpEventPageType Payment = 0;
	public const UITopUpEventController.TopUpEventPageType Activity = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IERefreshArrowObject>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23599
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITopUpEventController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x404C90C Offset: 0x404C90C VA: 0x404C90C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x404CF64 Offset: 0x404CF64 VA: 0x404CF64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x404CF68 Offset: 0x404CF68 VA: 0x404CF68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x404CFF8 Offset: 0x404CFF8 VA: 0x404CFF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x404D000 Offset: 0x404D000 VA: 0x404D000 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x404D040 Offset: 0x404D040 VA: 0x404D040 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
