// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudGrid : UGCUIPanel // TypeDefIndex: 33572
{

	// Fields
	private int m_LayoutType; // 0x120
	private UGCHudGrid.Corner m_ContentOrigin; // 0x124
	private UGCHudGrid.Axis m_FillDirection; // 0x128
	private Vector2 m_CellSize; // 0x12C
	private Vector2 m_Space; // 0x134
	private UGCHudGrid.Cons m_Constraint; // 0x13C
	private Vector2 m_OffsetUpDown; // 0x140
	private Vector2 m_OffsetLeftRight; // 0x148
	private int m_ConstraintCount; // 0x150
	private List<UGCUIBehaviour> m_Children; // 0x158

	// Properties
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

	// RVA: 0x59D2D8C Offset: 0x59D2D8C VA: 0x59D2D8C
	public List<UGCUIBehaviour> get_Children() { }

	// RVA: 0x59D2DEC Offset: 0x59D2DEC VA: 0x59D2DEC
	public int get_LayoutType() { }

	// RVA: 0x59D2E4C Offset: 0x59D2E4C VA: 0x59D2E4C
	public void set_LayoutType(int value) { }

	// RVA: 0x59D2EB4 Offset: 0x59D2EB4 VA: 0x59D2EB4
	public int get_ContentOrigin() { }

	// RVA: 0x59D2F14 Offset: 0x59D2F14 VA: 0x59D2F14
	public void set_ContentOrigin(int value) { }

	// RVA: 0x59D2F7C Offset: 0x59D2F7C VA: 0x59D2F7C
	public int get_FillDirection() { }

	// RVA: 0x59D2FDC Offset: 0x59D2FDC VA: 0x59D2FDC
	public void set_FillDirection(int value) { }

	// RVA: 0x59D3044 Offset: 0x59D3044 VA: 0x59D3044
	public Vector2 get_CellSize() { }

	// RVA: 0x59D30AC Offset: 0x59D30AC VA: 0x59D30AC
	public void set_CellSize(Vector2 value) { }

	// RVA: 0x59D312C Offset: 0x59D312C VA: 0x59D312C
	public Vector2 get_Space() { }

	// RVA: 0x59D3194 Offset: 0x59D3194 VA: 0x59D3194
	public void set_Space(Vector2 value) { }

	// RVA: 0x59D3214 Offset: 0x59D3214 VA: 0x59D3214
	public int get_Constraint() { }

	// RVA: 0x59D3274 Offset: 0x59D3274 VA: 0x59D3274
	public void set_Constraint(int value) { }

	// RVA: 0x59D32DC Offset: 0x59D32DC VA: 0x59D32DC
	public int get_ConstraintCount() { }

	// RVA: 0x59D333C Offset: 0x59D333C VA: 0x59D333C
	public void set_ConstraintCount(int value) { }

	// RVA: 0x59D33A4 Offset: 0x59D33A4 VA: 0x59D33A4
	public Vector2 get_OffsetUpDown() { }

	// RVA: 0x59D340C Offset: 0x59D340C VA: 0x59D340C
	public void set_OffsetUpDown(Vector2 value) { }

	// RVA: 0x59D348C Offset: 0x59D348C VA: 0x59D348C
	public Vector2 get_OffsetLeftRight() { }

	// RVA: 0x59D34F4 Offset: 0x59D34F4 VA: 0x59D34F4
	public void set_OffsetLeftRight(Vector2 value) { }

	// RVA: 0x59D3574 Offset: 0x59D3574 VA: 0x59D3574 Slot: 25
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59D35D4 Offset: 0x59D35D4 VA: 0x59D35D4
	public void AddChild(UGCUIBehaviour child) { }

	// RVA: 0x59D3720 Offset: 0x59D3720 VA: 0x59D3720
	public void RemoveChild(UGCUIBehaviour child) { }

	// RVA: 0x59D3894 Offset: 0x59D3894 VA: 0x59D3894 Slot: 31
	public override void RefreshGrid() { }

	// RVA: 0x59D3C30 Offset: 0x59D3C30 VA: 0x59D3C30
	public void RefreshGridLayout() { }

	// RVA: 0x59D4E10 Offset: 0x59D4E10 VA: 0x59D4E10
	protected void SetGridChildAlongAxis(UGCUIBehaviour child, int posX, int posY) { }

	// RVA: 0x59D4400 Offset: 0x59D4400 VA: 0x59D4400
	public void RefreshFillLayout() { }

	// RVA: 0x59D57A8 Offset: 0x59D57A8 VA: 0x59D57A8
	public void .ctor() { }

	// RVA: 0x59D58B4 Offset: 0x59D58B4 VA: 0x59D58B4
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59D58BC Offset: 0x59D58BC VA: 0x59D58BC
	public void <>iFixBaseProxy_RefreshGrid() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Corner // TypeDefIndex: 33567
{

	// Fields
	public int value__; // 0x0
	public const UGCHudGrid.Corner UpperLeft = 0;
	public const UGCHudGrid.Corner UpperRight = 1;
	public const UGCHudGrid.Corner LowerLeft = 2;
	public const UGCHudGrid.Corner LowerRight = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Axis // TypeDefIndex: 33568
{

	// Fields
	public int value__; // 0x0
	public const UGCHudGrid.Axis Horizontal = 0;
	public const UGCHudGrid.Axis Vertical = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Cons // TypeDefIndex: 33569
{

	// Fields
	public int value__; // 0x0
	public const UGCHudGrid.Cons Flexible = 0;
	public const UGCHudGrid.Cons FixedRowCount = 1;
	public const UGCHudGrid.Cons FixedColumnCount = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33570
{

	// Fields
	public static readonly UGCHudGrid.<>c <>9; // 0x0
	public static Comparison<UGCUIBehaviour> <>9__45_0; // 0x8

	// Methods

	// RVA: 0x59D58C4 Offset: 0x59D58C4 VA: 0x59D58C4
	private static void .cctor() { }

	// RVA: 0x59D5928 Offset: 0x59D5928 VA: 0x59D5928
	public void .ctor() { }

	// RVA: 0x59D5930 Offset: 0x59D5930 VA: 0x59D5930
	internal int <RefreshGrid>b__45_0(UGCUIBehaviour a, UGCUIBehaviour b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 33571
{

	// Fields
	public UGCUIBehaviour child; // 0x10

	// Methods

	// RVA: 0x59D388C Offset: 0x59D388C VA: 0x59D388C
	public void .ctor() { }

	// RVA: 0x59D598C Offset: 0x59D598C VA: 0x59D598C
	internal bool <RemoveChild>b__0(UGCUIBehaviour e) { }
}
