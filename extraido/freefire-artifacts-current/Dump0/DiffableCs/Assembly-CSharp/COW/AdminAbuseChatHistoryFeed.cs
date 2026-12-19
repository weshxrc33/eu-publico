// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class AdminAbuseChatHistoryFeed // TypeDefIndex: 15668
{

	// Fields
	private const float ScrollBottomTolerance = 10;
	private readonly IAdminAbuseHistoryItemOwner m_ItemOwner; // 0x10
	private readonly CreateAdminAbuseHistoryItemDelegate m_CreateItem; // 0x18
	private readonly Action<UIModelAdminAbuse.DisplayEntry> m_ItemClick; // 0x20
	private readonly HistoryItemStyle m_Style; // 0x28
	private readonly float m_ItemSpacing; // 0x4C
	private readonly float m_MinHeight; // 0x50
	private readonly int m_MaxVisibleCount; // 0x54
	private UITable2 m_Table; // 0x58
	private UIScrollView m_ScrollView; // 0x60
	private UIAdminAbuseChatHistoryItemController m_MeasureItem; // 0x68
	private bool m_RuntimeReady; // 0x70
	private UIBaseScene.AsyncUICreationRequest m_MeasureCreation; // 0x78
	private int m_BaseDepth; // 0x80
	private int m_RenderedMaxLineCount; // 0x84
	private List<AdminAbuseChatHistoryFeed.RenderedRow> m_RenderedRows; // 0x88
	private readonly Dictionary<AdminAbuseChatHistoryFeed.LayoutKey, AdminAbuseChatHistoryFeed.CachedLayout> m_LayoutCache; // 0x90
	private readonly LinkedList<AdminAbuseChatHistoryFeed.LayoutKey> m_LayoutLru; // 0x98
	private UIAdminAbuseChatHistoryItemController.LayoutResult m_LastLayout; // 0xA0
	private AdminAbuseChatHistoryFeed.LayoutKey m_LastLayoutKey; // 0xA8
	private UIAdminAbuseChatHistoryItemController.LayoutEnvironment m_Environment; // 0x190
	private bool m_LayoutChanged; // 0x240
	private List<AdminAbuseChatHistoryFeed.RenderedRow> m_NextRows; // 0x248
	private readonly HashSet<AdminAbuseChatHistoryFeed.StableKey> m_PreviousKeys; // 0x250
	private readonly AdminAbuseChatHistoryFeed.Anchor m_Anchor; // 0x258
	[CompilerGenerated]
	private bool <LastRefreshEndedAtBottom>k__BackingField; // 0x260

	// Properties
	public bool IsRuntimeReady { get; }
	public UITable2 Table { get; }
	public bool LastRefreshEndedAtBottom { get; set; }

	// Methods

	// RVA: 0x1A3C174 Offset: 0x1A3C174 VA: 0x1A3C174
	public void .ctor(IAdminAbuseHistoryItemOwner itemOwner, CreateAdminAbuseHistoryItemDelegate createItem, HistoryItemStyle style, float itemSpacing, float minHeight, int maxVisibleCount) { }

	// RVA: 0x1A3C1A8 Offset: 0x1A3C1A8 VA: 0x1A3C1A8
	public void .ctor(IAdminAbuseHistoryItemOwner itemOwner, CreateAdminAbuseHistoryItemDelegate createItem, HistoryItemStyle style, float itemSpacing, float minHeight, int maxVisibleCount, Action<UIModelAdminAbuse.DisplayEntry> itemClick) { }

	// RVA: 0x1A3C4C4 Offset: 0x1A3C4C4 VA: 0x1A3C4C4
	public void SetDepth(int baseDepth) { }

	// RVA: 0x1A3C6EC Offset: 0x1A3C6EC VA: 0x1A3C6EC
	public bool get_IsRuntimeReady() { }

	// RVA: 0x1A3C744 Offset: 0x1A3C744 VA: 0x1A3C744
	public UITable2 get_Table() { }

	[CompilerGenerated]
	// RVA: 0x1A3C79C Offset: 0x1A3C79C VA: 0x1A3C79C
	public bool get_LastRefreshEndedAtBottom() { }

	[CompilerGenerated]
	// RVA: 0x1A3C7A4 Offset: 0x1A3C7A4 VA: 0x1A3C7A4
	private void set_LastRefreshEndedAtBottom(bool value) { }

	// RVA: 0x1A3C7AC Offset: 0x1A3C7AC VA: 0x1A3C7AC
	public bool Setup(UITable2 table, UIScrollView scrollView, Transform measureItemParent) { }

	// RVA: 0x1A3CC10 Offset: 0x1A3CC10 VA: 0x1A3CC10
	public bool TryPrepareRuntime(UITable2 table, UIScrollView scrollView, Transform measureItemParent) { }

	// RVA: 0x1A3CF88 Offset: 0x1A3CF88 VA: 0x1A3CF88
	private UITable2.IUITable2Item CreateTableItem() { }

	// RVA: 0x1A3D0A4 Offset: 0x1A3D0A4 VA: 0x1A3D0A4
	public float MeasureHeight(UIModelAdminAbuse.DisplayEntry entry, float rowWidth) { }

	// RVA: 0x1A3D9E8 Offset: 0x1A3D9E8 VA: 0x1A3D9E8
	private static bool IsRenderableEntry(UIModelAdminAbuse.DisplayEntry entry, float now) { }

	// RVA: 0x1A3DA84 Offset: 0x1A3DA84 VA: 0x1A3DA84
	private void CaptureEnvironment() { }

	// RVA: 0x1A3D218 Offset: 0x1A3D218 VA: 0x1A3D218
	private bool TryMeasureHeight(UIModelAdminAbuse.DisplayEntry entry, AdminAbuseChatHistoryFeed.StableKey stableKey, float rowWidth, HistoryItemStyle style, out float height) { }

	// RVA: 0x1A3CB28 Offset: 0x1A3CB28 VA: 0x1A3CB28
	public void ClearHeightCache() { }

	// RVA: 0x1A3DC2C Offset: 0x1A3DC2C VA: 0x1A3DC2C
	public int Refresh(IList<UIModelAdminAbuse.DisplayEntry> sourceEntries, float rowWidth, bool forceScrollToBottom) { }

	// RVA: 0x1A3DCDC Offset: 0x1A3DCDC VA: 0x1A3DCDC
	public bool TryRefresh(IList<UIModelAdminAbuse.DisplayEntry> sourceEntries, float rowWidth, bool forceScrollToBottom, out int newMessageCount) { }

	// RVA: 0x1A3FB0C Offset: 0x1A3FB0C VA: 0x1A3FB0C
	private void EnsureVisibleRowViews() { }

	// RVA: 0x1A3F054 Offset: 0x1A3F054 VA: 0x1A3F054
	private bool TryApplyIncrementalRefresh(List<AdminAbuseChatHistoryFeed.RenderedRow> nextRows, float rowWidth, UITable2.Margin margin, HashSet<AdminAbuseChatHistoryFeed.StableKey> previousKeys, HistoryItemStyle rowStyle) { }

	// RVA: 0x1A3F39C Offset: 0x1A3F39C VA: 0x1A3F39C
	private void ApplyTopItemTopOffset() { }

	// RVA: 0x1A3FF6C Offset: 0x1A3FF6C VA: 0x1A3FF6C
	private float GetTopItemTopOffset() { }

	// RVA: 0x1A3F7B8 Offset: 0x1A3F7B8 VA: 0x1A3F7B8
	public void ScrollToBottom() { }

	// RVA: 0x1A3E640 Offset: 0x1A3E640 VA: 0x1A3E640
	public bool IsAtBottom() { }

	// RVA: 0x1A3EC04 Offset: 0x1A3EC04 VA: 0x1A3EC04
	private HashSet<AdminAbuseChatHistoryFeed.StableKey> CaptureRenderedKeys() { }

	// RVA: 0x1A3D1B4 Offset: 0x1A3D1B4 VA: 0x1A3D1B4
	private static AdminAbuseChatHistoryFeed.StableKey GetStableEntryKey(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A3F70C Offset: 0x1A3F70C VA: 0x1A3F70C
	private void LogLayoutSnapshot(string stage) { }

	// RVA: 0x1A3E84C Offset: 0x1A3E84C VA: 0x1A3E84C
	private AdminAbuseChatHistoryFeed.Anchor CaptureAnchor() { }

	// RVA: 0x1A3F960 Offset: 0x1A3F960 VA: 0x1A3F960
	private void RestoreAnchor(AdminAbuseChatHistoryFeed.Anchor anchor) { }

	// RVA: 0x1A3FFD0 Offset: 0x1A3FFD0 VA: 0x1A3FFD0
	private int FindRowIndex(AdminAbuseChatHistoryFeed.StableKey stableKey) { }

	[CompilerGenerated]
	// RVA: 0x1A400E0 Offset: 0x1A400E0 VA: 0x1A400E0
	private bool <Setup>b__41_0() { }

	[CompilerGenerated]
	// RVA: 0x1A4014C Offset: 0x1A4014C VA: 0x1A4014C
	private void <Setup>b__41_1(UIAdminAbuseChatHistoryItemController item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct RenderedRow // TypeDefIndex: 15661
{

	// Fields
	public UIModelAdminAbuse.DisplayEntry Entry; // 0x0
	public AdminAbuseChatHistoryFeed.StableKey StableKey; // 0x8
	public float Height; // 0x18
	public UIAdminAbuseChatHistoryItemController.LayoutResult Layout; // 0x20
	public AdminAbuseChatHistoryFeed.LayoutKey LayoutKey; // 0x28
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Anchor // TypeDefIndex: 15662
{

	// Fields
	public AdminAbuseChatHistoryFeed.StableKey StableKey; // 0x10
	public readonly List<AdminAbuseChatHistoryFeed.StableKey> FollowingStableKeys; // 0x20
	public readonly List<AdminAbuseChatHistoryFeed.StableKey> PrecedingStableKeys; // 0x28
	public float TopOffset; // 0x30
	public int OldIndex; // 0x34

	// Methods

	// RVA: 0x1A3C414 Offset: 0x1A3C414 VA: 0x1A3C414
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct StableKey : IEquatable<AdminAbuseChatHistoryFeed.StableKey> // TypeDefIndex: 15663
{

	// Fields
	public ulong EntryID; // 0x0
	public int VisualType; // 0x8

	// Methods

	[IDTag(0)]
	// RVA: 0x1A402F8 Offset: 0x1A402F8 VA: 0x1A402F8 Slot: 4
	public bool Equals(AdminAbuseChatHistoryFeed.StableKey other) { }

	[IDTag(1)]
	// RVA: 0x1A40438 Offset: 0x1A40438 VA: 0x1A40438 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1A40578 Offset: 0x1A40578 VA: 0x1A40578 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1A3ED38 Offset: 0x1A3ED38 VA: 0x1A3ED38
	public static bool op_Equality(AdminAbuseChatHistoryFeed.StableKey left, AdminAbuseChatHistoryFeed.StableKey right) { }

	// RVA: 0x1A3FE6C Offset: 0x1A3FE6C VA: 0x1A3FE6C
	public static bool op_Inequality(AdminAbuseChatHistoryFeed.StableKey left, AdminAbuseChatHistoryFeed.StableKey right) { }

	// RVA: 0x1A40678 Offset: 0x1A40678 VA: 0x1A40678
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x1A40768 Offset: 0x1A40768 VA: 0x1A40768
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct LayoutKey : IEquatable<AdminAbuseChatHistoryFeed.LayoutKey> // TypeDefIndex: 15664
{

	// Fields
	public AdminAbuseChatHistoryFeed.StableKey Stable; // 0x0
	public float Width; // 0x10
	public int MaxLines; // 0x14
	public string Text; // 0x18
	public string Sender; // 0x20
	public int Speaker; // 0x28
	public uint ContentID; // 0x2C
	public int TextType; // 0x30
	public UIAdminAbuseChatHistoryItemController.LayoutEnvironment Environment; // 0x34

	// Methods

	[IDTag(0)]
	// RVA: 0x1A409D4 Offset: 0x1A409D4 VA: 0x1A409D4 Slot: 4
	public bool Equals(AdminAbuseChatHistoryFeed.LayoutKey other) { }

	[IDTag(1)]
	// RVA: 0x1A40C70 Offset: 0x1A40C70 VA: 0x1A40C70 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1A40DA8 Offset: 0x1A40DA8 VA: 0x1A40DA8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1A40F6C Offset: 0x1A40F6C VA: 0x1A40F6C
	public static bool op_Equality(AdminAbuseChatHistoryFeed.LayoutKey left, AdminAbuseChatHistoryFeed.LayoutKey right) { }

	// RVA: 0x1A3EE30 Offset: 0x1A3EE30 VA: 0x1A3EE30
	public static bool op_Inequality(AdminAbuseChatHistoryFeed.LayoutKey left, AdminAbuseChatHistoryFeed.LayoutKey right) { }

	// RVA: 0x1A410B0 Offset: 0x1A410B0 VA: 0x1A410B0
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x1A41220 Offset: 0x1A41220 VA: 0x1A41220
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CachedLayout // TypeDefIndex: 15665
{

	// Fields
	public float Height; // 0x10
	public UIAdminAbuseChatHistoryItemController.LayoutResult Layout; // 0x18
	public LinkedListNode<AdminAbuseChatHistoryFeed.LayoutKey> Node; // 0x20

	// Methods

	// RVA: 0x1A3DC24 Offset: 0x1A3DC24 VA: 0x1A3DC24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class DeferredHistoryItem : UITable2.IUITable2Item // TypeDefIndex: 15667
{

	// Fields
	private readonly AdminAbuseChatHistoryFeed m_Feed; // 0x10
	public UIAdminAbuseChatHistoryItemController View; // 0x18
	private UIBaseScene.AsyncUICreationRequest m_Request; // 0x20
	private bool m_Visible; // 0x28
	private int m_Index; // 0x2C
	private object m_Data; // 0x30
	private object m_State; // 0x38
	private Vector2 m_Position; // 0x40
	private uint m_Version; // 0x48

	// Methods

	// RVA: 0x1A3D070 Offset: 0x1A3D070 VA: 0x1A3D070
	public void .ctor(AdminAbuseChatHistoryFeed feed) { }

	// RVA: 0x1A41370 Offset: 0x1A41370 VA: 0x1A41370 Slot: 4
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1A414B0 Offset: 0x1A414B0 VA: 0x1A414B0 Slot: 5
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1A415AC Offset: 0x1A415AC VA: 0x1A415AC Slot: 6
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1A3FBFC Offset: 0x1A3FBFC VA: 0x1A3FBFC
	public void EnsureView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 15666
{

	// Fields
	public uint version; // 0x10
	public AdminAbuseChatHistoryFeed.DeferredHistoryItem <>4__this; // 0x18

	// Methods

	// RVA: 0x1A41700 Offset: 0x1A41700 VA: 0x1A41700
	public void .ctor() { }

	// RVA: 0x1A41708 Offset: 0x1A41708 VA: 0x1A41708
	internal bool <EnsureView>b__0() { }

	// RVA: 0x1A417F0 Offset: 0x1A417F0 VA: 0x1A417F0
	internal void <EnsureView>b__1(UIAdminAbuseChatHistoryItemController item) { }
}
