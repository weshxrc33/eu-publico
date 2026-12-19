// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAdminAbuseStickerController : UIChatStickerController // TypeDefIndex: 15706
{

	// Fields
	private List<ChatStickerData> m_CurrentStickerData; // 0xE8
	private List<ChatStickerPrice> m_StickerGroups; // 0xF0
	private UIWidget m_StickerBounds; // 0xF8
	private UIWidget m_TabBounds; // 0x100
	private UIPanel m_TabPanel; // 0x108
	private Bounds m_StickerCell; // 0x110
	private float m_CellWidth; // 0x128
	private float m_CellHeight; // 0x12C
	private int m_LastSpriteFirst; // 0x130
	private int m_LastTabFirst; // 0x134
	private int m_LastSpriteCount; // 0x138
	private int m_LastTabCount; // 0x13C
	private int m_VirtualGeneration; // 0x140
	private int m_SpriteCreatesPending; // 0x144
	private int m_TabCreatesPending; // 0x148
	private bool m_WasVisible; // 0x14C
	private bool m_IsIdleHidden; // 0x14D
	private uint m_IdleTrimTicket; // 0x150
	private readonly List<StickerSpriteView> m_StickerSpriteViewList; // 0x158
	private readonly List<StickerTabView> m_StickerTabViewList; // 0x160
	private bool m_HasVirtualSticker; // 0x168
	private readonly Dictionary<StickerSpriteView, ChatStickerData> m_BoundStickers; // 0x170
	private readonly Dictionary<StickerTabView, ChatStickerPrice> m_BoundTabs; // 0x178
	private readonly Dictionary<UISprite, AdminAbuseIconLoader.AsyncSpriteBinding> m_IconBindings; // 0x180
	private const int PopupTipsDepth = 1000;
	private Func<ChatStickerData, bool> m_SelectionCallback; // 0x188
	private bool m_RequireOwned; // 0x190
	private bool m_AllowPurchase; // 0x191
	private Coroutine m_LayoutRefreshCoroutine; // 0x198

	// Properties
	protected override IList<StickerSpriteView> PresentedStickerViews { get; }
	protected override bool IsStickerTabsPresented { get; }
	protected override bool AllowPurchase { get; }
	protected override bool RequireOwnedForSelection { get; }

	// Methods

	// RVA: 0x1A63A38 Offset: 0x1A63A38 VA: 0x1A63A38 Slot: 66
	protected override IList<StickerSpriteView> get_PresentedStickerViews() { }

	// RVA: 0x1A63A90 Offset: 0x1A63A90 VA: 0x1A63A90 Slot: 67
	protected override bool get_IsStickerTabsPresented() { }

	// RVA: 0x1A63AE8 Offset: 0x1A63AE8 VA: 0x1A63AE8 Slot: 64
	protected override void PresentStickerItems(List<ChatStickerData> list) { }

	// RVA: 0x1A652FC Offset: 0x1A652FC VA: 0x1A652FC Slot: 65
	protected override void PresentStickerTabs(List<ChatStickerPrice> groups) { }

	// RVA: 0x1A654F8 Offset: 0x1A654F8 VA: 0x1A654F8
	private void BindActivityIcon(UISprite sprite, ResourceID id) { }

	// RVA: 0x1A63FFC Offset: 0x1A63FFC VA: 0x1A63FFC
	private void ClearActivityIcon(UISprite sprite) { }

	// RVA: 0x1A65678 Offset: 0x1A65678 VA: 0x1A65678
	private void ClearActivityIcons() { }

	// RVA: 0x1A65970 Offset: 0x1A65970 VA: 0x1A65970
	private static UIWidget CreateVirtualBounds(Transform parent, string name) { }

	// RVA: 0x1A63D08 Offset: 0x1A63D08 VA: 0x1A63D08
	private void EnsureVirtualLayout() { }

	// RVA: 0x1A64190 Offset: 0x1A64190 VA: 0x1A64190
	private void UpdateVirtualBounds() { }

	// RVA: 0x1A65C20 Offset: 0x1A65C20 VA: 0x1A65C20
	private void Update() { }

	// RVA: 0x1A66030 Offset: 0x1A66030 VA: 0x1A66030
	private void OnDisable() { }

	// RVA: 0x1A65444 Offset: 0x1A65444 VA: 0x1A65444
	private void CancelIdleTrim() { }

	// RVA: 0x1A65D24 Offset: 0x1A65D24 VA: 0x1A65D24
	private void BeginIdleTrim() { }

	// RVA: 0x1A66088 Offset: 0x1A66088 VA: 0x1A66088
	private void TrimIdleViews() { }

	// RVA: 0x1A6661C Offset: 0x1A6661C VA: 0x1A6661C
	private void QueueTemplateClone(bool tab) { }

	// RVA: 0x1A64868 Offset: 0x1A64868 VA: 0x1A64868
	private void RefreshVirtualWindows() { }

	// RVA: 0x1A66910 Offset: 0x1A66910 VA: 0x1A66910 Slot: 58
	protected override bool get_AllowPurchase() { }

	// RVA: 0x1A66968 Offset: 0x1A66968 VA: 0x1A66968 Slot: 59
	protected override bool get_RequireOwnedForSelection() { }

	[IDTag(1)]
	// RVA: 0x1A669C0 Offset: 0x1A669C0 VA: 0x1A669C0
	public void SetSelectionCallback(Func<ChatStickerData, bool> selectionCallback) { }

	[IDTag(0)]
	// RVA: 0x1A66A74 Offset: 0x1A66A74 VA: 0x1A66A74
	public void SetSelectionCallback(Func<ChatStickerData, bool> selectionCallback, bool requireOwned, bool allowPurchase) { }

	// RVA: 0x1A66B04 Offset: 0x1A66B04 VA: 0x1A66B04
	public void ClearSelectionCallback() { }

	// RVA: 0x1A66B70 Offset: 0x1A66B70 VA: 0x1A66B70 Slot: 61
	protected override void OnSelectionReset() { }

	// RVA: 0x1A66BDC Offset: 0x1A66BDC VA: 0x1A66BDC Slot: 62
	protected override void OnMallPurchasePopupShown(UIMallPurchaseController popup) { }

	// RVA: 0x1A66CC4 Offset: 0x1A66CC4 VA: 0x1A66CC4 Slot: 63
	protected override bool TryHandleInsufficientCurrency(EInventory.CurrencyType currencyType) { }

	// RVA: 0x1A66E10 Offset: 0x1A66E10 VA: 0x1A66E10 Slot: 60
	protected override bool TryHandleStickerSelection(ChatStickerData stickerData) { }

	// RVA: 0x1A67060 Offset: 0x1A67060 VA: 0x1A67060
	public void RefreshStickerView() { }

	// RVA: 0x1A670C4 Offset: 0x1A670C4 VA: 0x1A670C4
	private void ScheduleLayoutRefresh() { }

	[IteratorStateMachine]
	// RVA: 0x1A672F4 Offset: 0x1A672F4 VA: 0x1A672F4
	private IEnumerator RefreshLayoutNextFrame() { }

	// RVA: 0x1A673A0 Offset: 0x1A673A0 VA: 0x1A673A0
	private void LogStickerLabels() { }

	// RVA: 0x1A67274 Offset: 0x1A67274 VA: 0x1A67274
	private void StopLayoutRefresh() { }

	// RVA: 0x1A67D78 Offset: 0x1A67D78 VA: 0x1A67D78 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1A67E7C Offset: 0x1A67E7C VA: 0x1A67E7C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1A67F48 Offset: 0x1A67F48 VA: 0x1A67F48 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1A68014 Offset: 0x1A68014 VA: 0x1A68014
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A680B8 Offset: 0x1A680B8 VA: 0x1A680B8
	public void .ctor() { }

	// RVA: 0x1A6829C Offset: 0x1A6829C VA: 0x1A6829C
	public IList<StickerSpriteView> <>iFixBaseProxy_get_PresentedStickerViews() { }

	// RVA: 0x1A682A4 Offset: 0x1A682A4 VA: 0x1A682A4
	public bool <>iFixBaseProxy_get_IsStickerTabsPresented() { }

	// RVA: 0x1A682AC Offset: 0x1A682AC VA: 0x1A682AC
	public void <>iFixBaseProxy_PresentStickerItems(List<ChatStickerData> P0) { }

	// RVA: 0x1A682B4 Offset: 0x1A682B4 VA: 0x1A682B4
	public void <>iFixBaseProxy_PresentStickerTabs(List<ChatStickerPrice> P0) { }

	// RVA: 0x1A682BC Offset: 0x1A682BC VA: 0x1A682BC
	public bool <>iFixBaseProxy_get_AllowPurchase() { }

	// RVA: 0x1A682C4 Offset: 0x1A682C4 VA: 0x1A682C4
	public bool <>iFixBaseProxy_get_RequireOwnedForSelection() { }

	// RVA: 0x1A682CC Offset: 0x1A682CC VA: 0x1A682CC
	public void <>iFixBaseProxy_OnSelectionReset() { }

	// RVA: 0x1A682D4 Offset: 0x1A682D4 VA: 0x1A682D4
	public void <>iFixBaseProxy_OnMallPurchasePopupShown(UIMallPurchaseController P0) { }

	// RVA: 0x1A682DC Offset: 0x1A682DC VA: 0x1A682DC
	public bool <>iFixBaseProxy_TryHandleInsufficientCurrency(EInventory.CurrencyType P0) { }

	// RVA: 0x1A682E4 Offset: 0x1A682E4 VA: 0x1A682E4
	public bool <>iFixBaseProxy_TryHandleStickerSelection(ChatStickerData P0) { }

	// RVA: 0x1A682EC Offset: 0x1A682EC VA: 0x1A682EC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1A682F4 Offset: 0x1A682F4 VA: 0x1A682F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1A682FC Offset: 0x1A682FC VA: 0x1A682FC
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 15703
{

	// Fields
	public UIAdminAbuseStickerController <>4__this; // 0x10
	public UISprite sprite; // 0x18

	// Methods

	// RVA: 0x1A68304 Offset: 0x1A68304 VA: 0x1A68304
	public void .ctor() { }

	// RVA: 0x1A6830C Offset: 0x1A6830C VA: 0x1A6830C
	internal bool <BindActivityIcon>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 15704
{

	// Fields
	public int generation; // 0x10
	public UIAdminAbuseStickerController <>4__this; // 0x18
	public bool tab; // 0x20
	public bool pending; // 0x21
	public Action releasePending; // 0x28
	public Func<bool> valid; // 0x30

	// Methods

	// RVA: 0x1A68444 Offset: 0x1A68444 VA: 0x1A68444
	public void .ctor() { }

	// RVA: 0x1A6844C Offset: 0x1A6844C VA: 0x1A6844C
	internal void <QueueTemplateClone>b__0() { }

	// RVA: 0x1A6849C Offset: 0x1A6849C VA: 0x1A6849C
	internal bool <QueueTemplateClone>b__1() { }

	// RVA: 0x1A685EC Offset: 0x1A685EC VA: 0x1A685EC
	internal void <QueueTemplateClone>b__2(Action finished) { }

	// RVA: 0x1A68BAC Offset: 0x1A68BAC VA: 0x1A68BAC
	internal void <QueueTemplateClone>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshLayoutNextFrame>d__61 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15705
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAdminAbuseStickerController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A68BE4 Offset: 0x1A68BE4 VA: 0x1A68BE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A68C10 Offset: 0x1A68C10 VA: 0x1A68C10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A68C14 Offset: 0x1A68C14 VA: 0x1A68C14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A69010 Offset: 0x1A69010 VA: 0x1A69010 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A69018 Offset: 0x1A69018 VA: 0x1A69018 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A69058 Offset: 0x1A69058 VA: 0x1A69058 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
