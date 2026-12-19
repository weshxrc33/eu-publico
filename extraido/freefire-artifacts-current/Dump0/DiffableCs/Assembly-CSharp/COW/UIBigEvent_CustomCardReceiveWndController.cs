// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCardReceiveWndController : UIBaseController, IUIModelDataChangeObserver, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14853
{

	// Fields
	private UIBigEvent_CustomCardReceiveWndView m_View; // 0xB0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xB8
	private UIModelFriends m_UIModelFriends; // 0xC0
	private List<UIModelBigEvent_CustomCard.CardWishData> m_CardWishDatas; // 0xC8
	private List<CustomCard_CardData> m_CardDatas; // 0xD0
	private UIBigEvent_CustomCard_ProfileInfoController m_ProfileInfoController; // 0xD8
	private string m_strWishKey; // 0xE0
	private Coroutine m_DelayRunGuideQueueCoroutine; // 0xE8
	private UIBigEvent_CustomCardReceiveWndController.ProfileInfoShowStatusData m_Status; // 0xF0
	private List<uint> m_DisplayCards; // 0x110
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x118

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x176C430 Offset: 0x176C430 VA: 0x176C430
	public static ResourceID GetResourceID() { }

	// RVA: 0x176C4DC Offset: 0x176C4DC VA: 0x176C4DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x176C734 Offset: 0x176C734 VA: 0x176C734 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x176C88C Offset: 0x176C88C VA: 0x176C88C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x176CD4C Offset: 0x176CD4C VA: 0x176CD4C
	private void Update() { }

	// RVA: 0x176D2D0 Offset: 0x176D2D0 VA: 0x176D2D0
	private void RefershCardList() { }

	// RVA: 0x176D994 Offset: 0x176D994 VA: 0x176D994
	private CSCustomCardReceiveListRes.receiveCardInfo GetReceiveCardInfo(uint id) { }

	// RVA: 0x176D50C Offset: 0x176D50C VA: 0x176D50C
	private void CorrectProfileInfoShowStatusData() { }

	// RVA: 0x176D0CC Offset: 0x176D0CC VA: 0x176D0CC
	private void GetNextWishCardProfileInfo() { }

	// RVA: 0x176D890 Offset: 0x176D890 VA: 0x176D890
	private void SetWishGuide() { }

	[IteratorStateMachine]
	// RVA: 0x176DC3C Offset: 0x176DC3C VA: 0x176DC3C
	private IEnumerator DelayRunGuideQueueCoroutine() { }

	// RVA: 0x176DD10 Offset: 0x176DD10 VA: 0x176DD10 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x176DE68 Offset: 0x176DE68 VA: 0x176DE68 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x176DF1C Offset: 0x176DF1C VA: 0x176DF1C Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x176E054 Offset: 0x176E054 VA: 0x176E054 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x176E0BC Offset: 0x176E0BC VA: 0x176E0BC Slot: 63
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x176E114 Offset: 0x176E114 VA: 0x176E114 Slot: 60
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x176E11C Offset: 0x176E11C VA: 0x176E11C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x176C9B0 Offset: 0x176C9B0 VA: 0x176C9B0 Slot: 62
	public void OnTemplateUIInit() { }

	// RVA: 0x176E124 Offset: 0x176E124 VA: 0x176E124
	public void .ctor() { }

	// RVA: 0x176E1DC Offset: 0x176E1DC VA: 0x176E1DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x176E1E4 Offset: 0x176E1E4 VA: 0x176E1E4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x176E1EC Offset: 0x176E1EC VA: 0x176E1EC
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ProfileInfoShowStatusData // TypeDefIndex: 14851
{

	// Fields
	public int index; // 0x0
	public ulong account_id; // 0x8
	public bool success; // 0x10
	public uint card_id; // 0x14
	public uint serial; // 0x18

	// Methods

	// RVA: 0x176C828 Offset: 0x176C828 VA: 0x176C828
	public void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRunGuideQueueCoroutine>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14852
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomCardReceiveWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x176DCE4 Offset: 0x176DCE4 VA: 0x176DCE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x176E2AC Offset: 0x176E2AC VA: 0x176E2AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x176E2B0 Offset: 0x176E2B0 VA: 0x176E2B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x176E460 Offset: 0x176E460 VA: 0x176E460 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x176E468 Offset: 0x176E468 VA: 0x176E468 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x176E4A8 Offset: 0x176E4A8 VA: 0x176E4A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
