// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAdminAbuseChatHistoryItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 15692
{

	// Fields
	private const float HistoryItemMinHeight = 44;
	private const string NormalSpaceText = " ";
	private const string NormalColonText = "    ";
	private const float RtlContentGap = 4;
	private const char NormalIndentGlyph = '.';
	private const int NormalIndentMeasureWidth = 100000;
	private const int StickerBaseSize = 120;
	private const float StickerDisplaySize = 64;
	private UIAdminAbuseChatHistoryItemController.LayoutResult m_PreformattedLayout; // 0xB0
	private string m_PreformattedText; // 0xB8
	private readonly Dictionary<string, float> m_WidthCache; // 0xC0
	private UIAdminAbuseChatHistoryItemController.FontEnvironment m_WidthEnvironment; // 0xC8
	private readonly Dictionary<int, string> m_IndentCache; // 0xF8
	private UIAdminAbuseChatHistoryItemView m_View; // 0x100
	private IAdminAbuseHistoryItemOwner m_Owner; // 0x108
	private UIScrollView m_HistoryScroll; // 0x110
	private UIModelAdminAbuse.DisplayEntry m_Entry; // 0x118
	private Action<UIModelAdminAbuse.DisplayEntry> m_OnItemClick; // 0x120
	private BoxCollider m_InteractionCollider; // 0x128
	private UISprite m_InteractionSprite; // 0x130
	private bool m_IsTable2Visible; // 0x138
	private Vector2 m_TablePosition; // 0x13C
	private Vector2 m_VisualSize; // 0x144
	private float m_Height; // 0x14C
	private float m_LocalVisualCenterY; // 0x150
	private bool m_HasStableLayout; // 0x154
	private int m_DebugTableIndex; // 0x158
	private HistoryItemStyle m_DebugStyle; // 0x15C
	private float m_StickerBaseLocalY; // 0x180
	private bool m_MeasuringLayout; // 0x184
	private uint m_StickerBindingVersion; // 0x188
	private AdminAbuseIconLoader.AsyncSpriteBinding m_StickerBinding; // 0x190
	private ResourceID m_StickerResourceID; // 0x198
	private int m_ContentLabelBaseHeight; // 0x19C
	private int m_ContentLabel1BaseHeight; // 0x1A0
	private int m_ContentLabel2BaseHeight; // 0x1A4
	private UILabel m_NormalContentLabel; // 0x1A8
	private bool m_LayoutFontFailed; // 0x1B0
	private LocComponent m_NameLoc; // 0x1B8
	private LocComponent m_ContentLoc; // 0x1C0
	private LocComponent m_ContentLoc1; // 0x1C8
	private LocComponent m_ContentLoc2; // 0x1D0
	private UIAdminAbuseChatHistoryItemController.RowData m_PendingRow; // 0x1D8
	private float m_NextRowRetryTime; // 0x1E0

	// Properties
	public string FormattedText { get; }
	public float Height { get; }
	public ulong BoundEntryID { get; }

	// Methods

	// RVA: 0x1A54B84 Offset: 0x1A54B84 VA: 0x1A54B84
	public UIAdminAbuseChatHistoryItemController.LayoutEnvironment GetLayoutEnvironment() { }

	// RVA: 0x1A54C9C Offset: 0x1A54C9C VA: 0x1A54C9C
	private static UIAdminAbuseChatHistoryItemController.FontEnvironment GetFontEnvironment(UILabel label) { }

	// RVA: 0x1A54EEC Offset: 0x1A54EEC VA: 0x1A54EEC
	public UIAdminAbuseChatHistoryItemController.LayoutResult CaptureLayout() { }

	// RVA: 0x1A54FB0 Offset: 0x1A54FB0 VA: 0x1A54FB0
	public string get_FormattedText() { }

	// RVA: 0x1A55068 Offset: 0x1A55068 VA: 0x1A55068
	private string GetIndentString(int count) { }

	// RVA: 0x1A551BC Offset: 0x1A551BC VA: 0x1A551BC
	private bool TryPrepareFont(UILabel label) { }

	// RVA: 0x1A559DC Offset: 0x1A559DC VA: 0x1A559DC
	private static bool IsSelfEntry(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A55AE0 Offset: 0x1A55AE0 VA: 0x1A55AE0
	public bool TryPrepareLayoutFonts(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A55D20 Offset: 0x1A55D20 VA: 0x1A55D20
	public float get_Height() { }

	// RVA: 0x1A55D78 Offset: 0x1A55D78 VA: 0x1A55D78
	public ulong get_BoundEntryID() { }

	// RVA: 0x1A55DE8 Offset: 0x1A55DE8 VA: 0x1A55DE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A55E94 Offset: 0x1A55E94 VA: 0x1A55E94
	private static void Log(string message, bool warning = false) { }

	// RVA: 0x1A55F08 Offset: 0x1A55F08 VA: 0x1A55F08 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(1)]
	// RVA: 0x1A56810 Offset: 0x1A56810 VA: 0x1A56810
	public void BindOwner(IAdminAbuseHistoryItemOwner owner, UIScrollView historyScroll) { }

	[IDTag(0)]
	// RVA: 0x1A56890 Offset: 0x1A56890 VA: 0x1A56890
	public void BindOwner(IAdminAbuseHistoryItemOwner owner, UIScrollView historyScroll, Action<UIModelAdminAbuse.DisplayEntry> onItemClick) { }

	[IDTag(1)]
	// RVA: 0x1A56AB0 Offset: 0x1A56AB0 VA: 0x1A56AB0
	public void ApplyEntry(UIModelAdminAbuse.DisplayEntry entry, float rowWidth) { }

	[IDTag(0)]
	// RVA: 0x1A56BA0 Offset: 0x1A56BA0 VA: 0x1A56BA0
	public void ApplyEntry(UIModelAdminAbuse.DisplayEntry entry, float rowWidth, HistoryItemStyle style) { }

	// RVA: 0x1A58788 Offset: 0x1A58788 VA: 0x1A58788
	private void ConfigureNormalContentLabel(UILabel label, float rowWidth, HistoryItemStyle style) { }

	// RVA: 0x1A58DA8 Offset: 0x1A58DA8 VA: 0x1A58DA8
	private static bool IsCompactStyle(HistoryItemStyle style) { }

	// RVA: 0x1A58704 Offset: 0x1A58704 VA: 0x1A58704
	private static float GetNormalLeftInset(HistoryItemStyle style) { }

	// RVA: 0x1A5A034 Offset: 0x1A5A034 VA: 0x1A5A034
	private static float GetNormalRightInset(HistoryItemStyle style) { }

	// RVA: 0x1A5A0B8 Offset: 0x1A5A0B8 VA: 0x1A5A0B8
	private Bounds GetNormalNameBounds() { }

	// RVA: 0x1A5A234 Offset: 0x1A5A234 VA: 0x1A5A234
	private float MeasureNormalSpaceWidth(UILabel label) { }

	// RVA: 0x1A58EE0 Offset: 0x1A58EE0 VA: 0x1A58EE0
	private string BuildNormalContentText(string content, bool singleLine) { }

	// RVA: 0x1A5A748 Offset: 0x1A5A748 VA: 0x1A5A748
	private string BuildNormalIndent(float targetWidth, float trailingWidth) { }

	// RVA: 0x1A5975C Offset: 0x1A5975C VA: 0x1A5975C
	private void PositionNormalSticker() { }

	// RVA: 0x1A5A348 Offset: 0x1A5A348 VA: 0x1A5A348
	private float MeasureNormalTextWidth(UILabel label, string text) { }

	// RVA: 0x1A59E4C Offset: 0x1A59E4C VA: 0x1A59E4C
	private void FinalizeNormalLayout(float desiredHeight, float rowWidth, bool showSticker) { }

	// RVA: 0x1A59320 Offset: 0x1A59320 VA: 0x1A59320
	private void ApplyContentLabelStyle(UILabel label, int baseHeight, HistoryItemStyle style, string text, bool secondProcessPass) { }

	// RVA: 0x1A59DA0 Offset: 0x1A59DA0 VA: 0x1A59DA0
	private static float ResolveTextRowHeight(HistoryItemStyle style, float contentHeight) { }

	// RVA: 0x1A57B50 Offset: 0x1A57B50 VA: 0x1A57B50
	private void ApplySpecialEntry(UIModelAdminAbuse.DisplayEntry entry, float rowWidth, HistoryItemStyle style) { }

	[IDTag(1)]
	// RVA: 0x1A5AAFC Offset: 0x1A5AAFC VA: 0x1A5AAFC
	public float MeasureHeight(UIModelAdminAbuse.DisplayEntry entry, float rowWidth) { }

	[IDTag(0)]
	// RVA: 0x1A5AC84 Offset: 0x1A5AC84 VA: 0x1A5AC84
	public float MeasureHeight(UIModelAdminAbuse.DisplayEntry entry, float rowWidth, HistoryItemStyle style) { }

	// RVA: 0x1A5AD78 Offset: 0x1A5AD78 VA: 0x1A5AD78
	public bool TryMeasureHeight(UIModelAdminAbuse.DisplayEntry entry, float rowWidth, HistoryItemStyle style, out float height) { }

	// RVA: 0x1A54638 Offset: 0x1A54638 VA: 0x1A54638
	public void SetDepth(int baseDepth) { }

	// RVA: 0x1A5AEF0 Offset: 0x1A5AEF0 VA: 0x1A5AEF0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1A5B338 Offset: 0x1A5B338 VA: 0x1A5B338
	private void LateUpdate() { }

	// RVA: 0x1A5B3EC Offset: 0x1A5B3EC VA: 0x1A5B3EC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1A5B468 Offset: 0x1A5B468 VA: 0x1A5B468 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1A579DC Offset: 0x1A579DC VA: 0x1A579DC
	private void ClearStickerBinding() { }

	// RVA: 0x1A5959C Offset: 0x1A5959C VA: 0x1A5959C
	private void RestoreStickerBinding() { }

	// RVA: 0x1A5B4F8 Offset: 0x1A5B4F8 VA: 0x1A5B4F8
	private void OnDisable() { }

	// RVA: 0x1A5B550 Offset: 0x1A5B550 VA: 0x1A5B550
	private void OnEnable() { }

	// RVA: 0x1A5B5A8 Offset: 0x1A5B5A8 VA: 0x1A5B5A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A59A38 Offset: 0x1A59A38 VA: 0x1A59A38
	public void SetVisualSize(float width, float height) { }

	// RVA: 0x1A5B20C Offset: 0x1A5B20C VA: 0x1A5B20C
	private void ApplyPosition() { }

	// RVA: 0x1A5B60C Offset: 0x1A5B60C VA: 0x1A5B60C
	private string GetDebugStyleName() { }

	// RVA: 0x1A56604 Offset: 0x1A56604 VA: 0x1A56604
	private void ConfigureDragSurface() { }

	// RVA: 0x1A56944 Offset: 0x1A56944 VA: 0x1A56944
	private void UpdateInteractionSurface() { }

	// RVA: 0x1A5B918 Offset: 0x1A5B918 VA: 0x1A5B918
	private void OnItemClick() { }

	// RVA: 0x1A5B9D0 Offset: 0x1A5B9D0 VA: 0x1A5B9D0
	internal static bool IsCopyableEntry(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A5BA9C Offset: 0x1A5BA9C VA: 0x1A5BA9C
	internal static bool IsReportableEntry(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A5B764 Offset: 0x1A5B764 VA: 0x1A5B764
	private void EnsureDragScrollView(GameObject target) { }

	// RVA: 0x1A5BBD4 Offset: 0x1A5BBD4 VA: 0x1A5BBD4
	public void .ctor() { }

	// RVA: 0x1A5BD90 Offset: 0x1A5BD90 VA: 0x1A5BD90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A5BD98 Offset: 0x1A5BD98 VA: 0x1A5BD98
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class RowData // TypeDefIndex: 15687
{

	// Fields
	public UIModelAdminAbuse.DisplayEntry Entry; // 0x10
	public HistoryItemStyle Style; // 0x18
	public float Width; // 0x3C
	public float Height; // 0x40
	public UIAdminAbuseChatHistoryItemController.LayoutResult Layout; // 0x48

	// Methods

	// RVA: 0x1A5BDA0 Offset: 0x1A5BDA0 VA: 0x1A5BDA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct FontEnvironment : IEquatable<UIAdminAbuseChatHistoryItemController.FontEnvironment> // TypeDefIndex: 15688
{

	// Fields
	public int BitmapFont; // 0x0
	public int TrueTypeFont; // 0x4
	public int FontSize; // 0x8
	public int FontStyle; // 0xC
	public float SpacingX; // 0x10
	public float SpacingY; // 0x14
	public Vector3 Scale; // 0x18
	public int ScreenWidth; // 0x24
	public int ScreenHeight; // 0x28

	// Methods

	[IDTag(0)]
	// RVA: 0x1A5BDA8 Offset: 0x1A5BDA8 VA: 0x1A5BDA8 Slot: 4
	public bool Equals(UIAdminAbuseChatHistoryItemController.FontEnvironment other) { }

	[IDTag(1)]
	// RVA: 0x1A5BF38 Offset: 0x1A5BF38 VA: 0x1A5BF38 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1A5C040 Offset: 0x1A5C040 VA: 0x1A5C040 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1A5C1C8 Offset: 0x1A5C1C8 VA: 0x1A5C1C8
	public static bool op_Equality(UIAdminAbuseChatHistoryItemController.FontEnvironment left, UIAdminAbuseChatHistoryItemController.FontEnvironment right) { }

	// RVA: 0x1A5A9DC Offset: 0x1A5A9DC VA: 0x1A5A9DC
	public static bool op_Inequality(UIAdminAbuseChatHistoryItemController.FontEnvironment left, UIAdminAbuseChatHistoryItemController.FontEnvironment right) { }

	// RVA: 0x1A5C270 Offset: 0x1A5C270 VA: 0x1A5C270
	public int <>iFixBaseProxy_GetHashCode() { }

	// RVA: 0x1A5C360 Offset: 0x1A5C360 VA: 0x1A5C360
	public bool <>iFixBaseProxy_Equals(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct LayoutEnvironment : IEquatable<UIAdminAbuseChatHistoryItemController.LayoutEnvironment> // TypeDefIndex: 15689
{

	// Fields
	public UIAdminAbuseChatHistoryItemController.FontEnvironment Name; // 0x0
	public UIAdminAbuseChatHistoryItemController.FontEnvironment Content; // 0x2C
	public UIAdminAbuseChatHistoryItemController.FontEnvironment Content2; // 0x58
	public UIAdminAbuseChatHistoryItemController.FontEnvironment Content1; // 0x84

	// Methods

	[IDTag(0)]
	// RVA: 0x1A5C460 Offset: 0x1A5C460 VA: 0x1A5C460 Slot: 4
	public bool Equals(UIAdminAbuseChatHistoryItemController.LayoutEnvironment other) { }

	[IDTag(1)]
	// RVA: 0x1A5C5D8 Offset: 0x1A5C5D8 VA: 0x1A5C5D8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1A5C700 Offset: 0x1A5C700 VA: 0x1A5C700 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1A5C7B4 Offset: 0x1A5C7B4 VA: 0x1A5C7B4
	public static bool op_Equality(UIAdminAbuseChatHistoryItemController.LayoutEnvironment left, UIAdminAbuseChatHistoryItemController.LayoutEnvironment right) { }

	// RVA: 0x1A5C8C8 Offset: 0x1A5C8C8 VA: 0x1A5C8C8
	public static bool op_Inequality(UIAdminAbuseChatHistoryItemController.LayoutEnvironment left, UIAdminAbuseChatHistoryItemController.LayoutEnvironment right) { }

	// RVA: 0x1A5C9E0 Offset: 0x1A5C9E0 VA: 0x1A5C9E0
	public int <>iFixBaseProxy_GetHashCode() { }

	// RVA: 0x1A5CB10 Offset: 0x1A5CB10 VA: 0x1A5CB10
	public bool <>iFixBaseProxy_Equals(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class LayoutResult // TypeDefIndex: 15690
{

	// Fields
	public string Text; // 0x10
	public float Height; // 0x18
	public float CenterY; // 0x1C

	// Methods

	// RVA: 0x1A54FA8 Offset: 0x1A54FA8 VA: 0x1A54FA8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 15691
{

	// Fields
	public UIAdminAbuseChatHistoryItemController <>4__this; // 0x10
	public uint version; // 0x18

	// Methods

	// RVA: 0x1A5B4F0 Offset: 0x1A5B4F0 VA: 0x1A5B4F0
	public void .ctor() { }

	// RVA: 0x1A5CC50 Offset: 0x1A5CC50 VA: 0x1A5CC50
	internal bool <RestoreStickerBinding>b__0() { }
}
