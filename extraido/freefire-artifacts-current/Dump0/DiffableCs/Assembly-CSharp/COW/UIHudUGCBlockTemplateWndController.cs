// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCBlockTemplateWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 13894
{

	// Fields
	public static bool IsOpenedFromLocalFileManager; // 0x0
	private UIHudUGCBlockTemplateWndView m_View; // 0xF0
	private UGCAssetExplorer m_Explorer; // 0xF8
	private List<BlockTemplateData> m_CustomDataList; // 0x100
	private List<BlockTemplateData> m_LibraryDataList; // 0x108
	private BlockTemplateData m_CurrentData; // 0x110
	private string m_CustomSelectedID; // 0x118
	private string m_LibrarySelectedID; // 0x120
	private int m_TipPadding; // 0x128
	private int m_TipDescBgMinHeight; // 0x12C
	private int m_TipDescBgPadding; // 0x130
	private UIRoot m_UIRoot; // 0x138
	private Transform m_TipTrs; // 0x140
	private List<UIWorkshopModeTagController> m_Tags; // 0x148
	private Dictionary<int, string> m_TagData; // 0x150
	protected UIClickMask m_UIClickMask; // 0x158

	// Methods

	// RVA: 0x6D94238 Offset: 0x6D94238 VA: 0x6D94238
	public static ResourceID GetResourceID() { }

	// RVA: 0x6D942E4 Offset: 0x6D942E4 VA: 0x6D942E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6D94A3C Offset: 0x6D94A3C VA: 0x6D94A3C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x6D94AB8 Offset: 0x6D94AB8 VA: 0x6D94AB8
	public void ShowTutorial() { }

	// RVA: 0x6D94BD8 Offset: 0x6D94BD8 VA: 0x6D94BD8
	private void RefreshTipPosition() { }

	// RVA: 0x6D94F00 Offset: 0x6D94F00 VA: 0x6D94F00
	private void RefreshMask() { }

	[IteratorStateMachine]
	// RVA: 0x6D9508C Offset: 0x6D9508C VA: 0x6D9508C
	private IEnumerator RefreshMaskCoroutine() { }

	// RVA: 0x6D95160 Offset: 0x6D95160 VA: 0x6D95160
	private void RefreshTipContent() { }

	// RVA: 0x6D940A0 Offset: 0x6D940A0 VA: 0x6D940A0
	public void OnItemSelect(BlockTemplateData blockTemplateData, Transform tipTrs) { }

	// RVA: 0x6D955B8 Offset: 0x6D955B8 VA: 0x6D955B8
	public void UnSelectItem() { }

	// RVA: 0x6D957BC Offset: 0x6D957BC VA: 0x6D957BC
	private void OnCloseBtnClick() { }

	// RVA: 0x6D95860 Offset: 0x6D95860 VA: 0x6D95860
	private void OnWebViewBtnClick() { }

	// RVA: 0x6D95B4C Offset: 0x6D95B4C VA: 0x6D95B4C
	private void OnTipEditBtnClick() { }

	// RVA: 0x6D95D58 Offset: 0x6D95D58 VA: 0x6D95D58
	private void OnTipDeleteBtnClick() { }

	// RVA: 0x6D960BC Offset: 0x6D960BC VA: 0x6D960BC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x6D96194 Offset: 0x6D96194 VA: 0x6D96194 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x6D961FC Offset: 0x6D961FC VA: 0x6D961FC
	private void OnToggleSelect(UIToggleButton btn) { }

	// RVA: 0x6D96710 Offset: 0x6D96710 VA: 0x6D96710
	private void OnBlockTemplateDragOut() { }

	// RVA: 0x6D96768 Offset: 0x6D96768 VA: 0x6D96768
	private void OnUIBlockTemplateSave() { }

	// RVA: 0x6D967CC Offset: 0x6D967CC VA: 0x6D967CC
	public void SelectCustomTemplateById(string assetId) { }

	// RVA: 0x6D96A4C Offset: 0x6D96A4C VA: 0x6D96A4C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6D96B24 Offset: 0x6D96B24 VA: 0x6D96B24
	private bool <UnSelectItem>b__25_0(BlockTemplateData item) { }

	[CompilerGenerated]
	// RVA: 0x6D96B44 Offset: 0x6D96B44 VA: 0x6D96B44
	private bool <UnSelectItem>b__25_1(BlockTemplateData item) { }

	[CompilerGenerated]
	// RVA: 0x6D96B64 Offset: 0x6D96B64 VA: 0x6D96B64
	private void <OnTipDeleteBtnClick>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x6D96C60 Offset: 0x6D96C60 VA: 0x6D96C60
	private void <OnTipDeleteBtnClick>b__29_1() { }

	[CompilerGenerated]
	// RVA: 0x6D96C64 Offset: 0x6D96C64 VA: 0x6D96C64
	private void <OnTipDeleteBtnClick>b__29_2() { }

	[CompilerGenerated]
	// RVA: 0x6D96C68 Offset: 0x6D96C68 VA: 0x6D96C68
	private bool <OnToggleSelect>b__32_0(BlockTemplateData item) { }

	[CompilerGenerated]
	// RVA: 0x6D96C88 Offset: 0x6D96C88 VA: 0x6D96C88
	private bool <OnToggleSelect>b__32_1(BlockTemplateData item) { }

	// RVA: 0x6D96CA8 Offset: 0x6D96CA8 VA: 0x6D96CA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6D96CB0 Offset: 0x6D96CB0 VA: 0x6D96CB0
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshMaskCoroutine>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13893
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUGCBlockTemplateWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6D95134 Offset: 0x6D95134 VA: 0x6D95134
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6D96CB8 Offset: 0x6D96CB8 VA: 0x6D96CB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6D96CBC Offset: 0x6D96CBC VA: 0x6D96CBC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6D96D3C Offset: 0x6D96D3C VA: 0x6D96D3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6D96D44 Offset: 0x6D96D44 VA: 0x6D96D44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6D96D84 Offset: 0x6D96D84 VA: 0x6D96D84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
