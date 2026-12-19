// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudLayout : UGCHudWidget // TypeDefIndex: 33587
{

	// Fields
	private int m_LayoutType; // 0x118
	private UGCHudLayout.Corner m_ContentOrigin; // 0x11C
	private UGCHudLayout.Axis m_FillDirection; // 0x120
	private Vector2 m_CellSize; // 0x124
	private Vector2 m_Space; // 0x12C
	private UGCHudLayout.Cons m_Constraint; // 0x134
	private Vector2 m_OffsetUpDown; // 0x138
	private Vector2 m_OffsetLeftRight; // 0x140
	private int m_ConstraintCount; // 0x148
	private List<UGCUIBehaviour> m_Children; // 0x150
	private readonly List<UGCUIBehaviour> m_SubtreeRefreshChildren; // 0x158
	private bool m_NeedRefresh; // 0x160
	private bool m_IsRefreshing; // 0x161
	private UGCHudLayout.LayoutSortType m_SortType; // 0x164
	private bool m_IgnoreInactive; // 0x168

	// Properties
	public bool NeedRefresh { get; set; }
	public int SortType { get; set; }
	public bool IgnoreInactive { get; }
	public List<UGCUIBehaviour> Children { get; }
	public int LayoutType { get; set; }
	public int ContentOrigin { get; set; }
	public int FillDirection { get; set; }
	public Vector2 CellSize { get; set; }
	public Vector2 Space { get; set; }
	public int Constraint { get; set; }
	public int ConstraintCount { get; set; }
	public Vector2 OffsetUpDown { get; set; }
	public Vector2 OffsetLeftRight { get; set; }

	// Methods

	// RVA: 0x59DC2B4 Offset: 0x59DC2B4 VA: 0x59DC2B4
	public bool get_NeedRefresh() { }

	// RVA: 0x59DC314 Offset: 0x59DC314 VA: 0x59DC314
	public void set_NeedRefresh(bool value) { }

	// RVA: 0x59DC37C Offset: 0x59DC37C VA: 0x59DC37C
	public int get_SortType() { }

	// RVA: 0x59DC3DC Offset: 0x59DC3DC VA: 0x59DC3DC
	public void set_SortType(int value) { }

	// RVA: 0x59DC444 Offset: 0x59DC444 VA: 0x59DC444
	public bool get_IgnoreInactive() { }

	// RVA: 0x59DC4A4 Offset: 0x59DC4A4 VA: 0x59DC4A4
	public void SetIgnoreInactive(bool value) { }

	// RVA: 0x59DC53C Offset: 0x59DC53C VA: 0x59DC53C
	public List<UGCUIBehaviour> get_Children() { }

	// RVA: 0x59DC59C Offset: 0x59DC59C VA: 0x59DC59C
	public int get_LayoutType() { }

	// RVA: 0x59DC5FC Offset: 0x59DC5FC VA: 0x59DC5FC
	public void set_LayoutType(int value) { }

	// RVA: 0x59DC664 Offset: 0x59DC664 VA: 0x59DC664
	public int get_ContentOrigin() { }

	// RVA: 0x59DC6C4 Offset: 0x59DC6C4 VA: 0x59DC6C4
	public void set_ContentOrigin(int value) { }

	// RVA: 0x59DC72C Offset: 0x59DC72C VA: 0x59DC72C
	public int get_FillDirection() { }

	// RVA: 0x59DC78C Offset: 0x59DC78C VA: 0x59DC78C
	public void set_FillDirection(int value) { }

	// RVA: 0x59DC7F4 Offset: 0x59DC7F4 VA: 0x59DC7F4
	public Vector2 get_CellSize() { }

	// RVA: 0x59DC85C Offset: 0x59DC85C VA: 0x59DC85C
	public void set_CellSize(Vector2 value) { }

	// RVA: 0x59DC8DC Offset: 0x59DC8DC VA: 0x59DC8DC
	public Vector2 get_Space() { }

	// RVA: 0x59DC944 Offset: 0x59DC944 VA: 0x59DC944
	public void set_Space(Vector2 value) { }

	// RVA: 0x59DC9C4 Offset: 0x59DC9C4 VA: 0x59DC9C4
	public int get_Constraint() { }

	// RVA: 0x59DCA24 Offset: 0x59DCA24 VA: 0x59DCA24
	public void set_Constraint(int value) { }

	// RVA: 0x59DCA8C Offset: 0x59DCA8C VA: 0x59DCA8C
	public int get_ConstraintCount() { }

	// RVA: 0x59DCAEC Offset: 0x59DCAEC VA: 0x59DCAEC
	public void set_ConstraintCount(int value) { }

	// RVA: 0x59DCB54 Offset: 0x59DCB54 VA: 0x59DCB54
	public Vector2 get_OffsetUpDown() { }

	// RVA: 0x59DCBBC Offset: 0x59DCBBC VA: 0x59DCBBC
	public void set_OffsetUpDown(Vector2 value) { }

	// RVA: 0x59DCC3C Offset: 0x59DCC3C VA: 0x59DCC3C
	public Vector2 get_OffsetLeftRight() { }

	// RVA: 0x59DCCA4 Offset: 0x59DCCA4 VA: 0x59DCCA4
	public void set_OffsetLeftRight(Vector2 value) { }

	// RVA: 0x59DCD24 Offset: 0x59DCD24 VA: 0x59DCD24 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59DCD84 Offset: 0x59DCD84 VA: 0x59DCD84
	public void AddChild(UGCUIBehaviour child) { }

	// RVA: 0x59DCF74 Offset: 0x59DCF74 VA: 0x59DCF74
	public void RemoveChild(UGCUIBehaviour child) { }

	// RVA: 0x59DD19C Offset: 0x59DD19C VA: 0x59DD19C
	private void OnChildActiveChanged() { }

	// RVA: 0x59DD228 Offset: 0x59DD228 VA: 0x59DD228 Slot: 31
	public override void RefreshGrid() { }

	// RVA: 0x59DD28C Offset: 0x59DD28C VA: 0x59DD28C
	public void RefreshLayout() { }

	// RVA: 0x59DEFD4 Offset: 0x59DEFD4 VA: 0x59DEFD4
	private void Update() { }

	// RVA: 0x59DF244 Offset: 0x59DF244 VA: 0x59DF244 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59DF034 Offset: 0x59DF034 VA: 0x59DF034
	private void RefreshIfDirty() { }

	// RVA: 0x59DF2B0 Offset: 0x59DF2B0 VA: 0x59DF2B0
	public void InorderSetSizeAndPosition(Transform trs) { }

	// RVA: 0x59DD710 Offset: 0x59DD710 VA: 0x59DD710
	public void RefreshGridLayout() { }

	// RVA: 0x59DF56C Offset: 0x59DF56C VA: 0x59DF56C
	protected bool SetGridChildAlongAxis(UGCUIBehaviour child, int posX, int posY) { }

	// RVA: 0x59DDF80 Offset: 0x59DDF80 VA: 0x59DDF80
	public void RefreshFillLayout() { }

	// RVA: 0x59E0D28 Offset: 0x59E0D28 VA: 0x59E0D28
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x59E0E7C Offset: 0x59E0E7C VA: 0x59E0E7C
	private int <RefreshLayout>b__62_0(UGCUIBehaviour a, UGCUIBehaviour b) { }

	[CompilerGenerated]
	// RVA: 0x59E0F64 Offset: 0x59E0F64 VA: 0x59E0F64
	private int <RefreshLayout>b__62_1(UGCUIBehaviour a, UGCUIBehaviour b) { }

	[CompilerGenerated]
	// RVA: 0x59E10C8 Offset: 0x59E10C8 VA: 0x59E10C8
	private int <RefreshLayout>b__62_2(UGCUIBehaviour a, UGCUIBehaviour b) { }

	// RVA: 0x59E1208 Offset: 0x59E1208 VA: 0x59E1208
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59E1210 Offset: 0x59E1210 VA: 0x59E1210
	public void <>iFixBaseProxy_RefreshGrid() { }

	// RVA: 0x59E1218 Offset: 0x59E1218 VA: 0x59E1218
	public void <>iFixBaseProxy_OnInternalEnable() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Corner // TypeDefIndex: 33582
{

	// Fields
	public int value__; // 0x0
	public const UGCHudLayout.Corner UpperLeft = 0;
	public const UGCHudLayout.Corner UpperRight = 1;
	public const UGCHudLayout.Corner LowerLeft = 2;
	public const UGCHudLayout.Corner LowerRight = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Axis // TypeDefIndex: 33583
{

	// Fields
	public int value__; // 0x0
	public const UGCHudLayout.Axis Horizontal = 0;
	public const UGCHudLayout.Axis Vertical = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Cons // TypeDefIndex: 33584
{

	// Fields
	public int value__; // 0x0
	public const UGCHudLayout.Cons Flexible = 0;
	public const UGCHudLayout.Cons FixedRowCount = 1;
	public const UGCHudLayout.Cons FixedColumnCount = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LayoutSortType // TypeDefIndex: 33585
{

	// Fields
	public int value__; // 0x0
	public const UGCHudLayout.LayoutSortType SortByHierarchy = 0;
	public const UGCHudLayout.LayoutSortType SortByPriorityHighToLow = 1;
	public const UGCHudLayout.LayoutSortType SortByPriorityLowToHigh = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 33586
{

	// Fields
	public UGCUIBehaviour child; // 0x10

	// Methods

	// RVA: 0x59DD194 Offset: 0x59DD194 VA: 0x59DD194
	public void .ctor() { }

	// RVA: 0x59E1220 Offset: 0x59E1220 VA: 0x59E1220
	internal bool <RemoveChild>b__0(UGCUIBehaviour e) { }
}
