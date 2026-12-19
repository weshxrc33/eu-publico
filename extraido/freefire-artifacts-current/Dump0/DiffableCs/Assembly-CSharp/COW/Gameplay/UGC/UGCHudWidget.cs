// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudWidget : UGCUIWidget // TypeDefIndex: 33600
{

	// Fields
	public Action<UGCHudWidget.HorizontalAlignmentEnum> onHorizontalAlignmentChangedAction; // 0xF8
	public Action<UGCHudWidget.VerticalAlignmentEnum> onVerticalAlignmentChangedAction; // 0x100
	private UGCHudWidget.HorizontalAlignmentEnum m_HorizontalAlignment; // 0x108
	private UGCHudWidget.VerticalAlignmentEnum m_VerticalAlignment; // 0x10C
	private UIWidget.Pivot m_AlignmentPivot; // 0x110
	private bool m_CustomAdapt; // 0x114

	// Properties
	public bool ColliderEnabled { get; set; }
	public UGCHudWidget ParentWidget { get; }
	public UGCHudWidget.HorizontalAlignmentEnum AlignmentHorizontal { get; set; }
	public UGCHudWidget.VerticalAlignmentEnum AlignmentVertical { get; set; }
	public Vector2 AlignmentPivotOffset { get; }
	public float LocalEulerAngleZ { get; set; }
	public bool CustomAdapt { get; set; }
	public bool IsFirstChild { get; }

	// Methods

	// RVA: 0x59EA210 Offset: 0x59EA210 VA: 0x59EA210
	public bool get_ColliderEnabled() { }

	// RVA: 0x59EA390 Offset: 0x59EA390 VA: 0x59EA390
	public void set_ColliderEnabled(bool value) { }

	// RVA: 0x59EA518 Offset: 0x59EA518 VA: 0x59EA518
	public UGCHudWidget get_ParentWidget() { }

	// RVA: 0x59EA620 Offset: 0x59EA620 VA: 0x59EA620
	public UGCHudWidget.HorizontalAlignmentEnum get_AlignmentHorizontal() { }

	// RVA: 0x59EA680 Offset: 0x59EA680 VA: 0x59EA680
	public void set_AlignmentHorizontal(UGCHudWidget.HorizontalAlignmentEnum value) { }

	// RVA: 0x59EA984 Offset: 0x59EA984 VA: 0x59EA984
	public UGCHudWidget.VerticalAlignmentEnum get_AlignmentVertical() { }

	// RVA: 0x59EA9E4 Offset: 0x59EA9E4 VA: 0x59EA9E4
	public void set_AlignmentVertical(UGCHudWidget.VerticalAlignmentEnum value) { }

	// RVA: 0x59EAB54 Offset: 0x59EAB54 VA: 0x59EAB54
	public Vector2 get_AlignmentPivotOffset() { }

	// RVA: 0x59EABB8 Offset: 0x59EABB8 VA: 0x59EABB8
	public float get_LocalEulerAngleZ() { }

	// RVA: 0x59EAC30 Offset: 0x59EAC30 VA: 0x59EAC30
	public void set_LocalEulerAngleZ(float value) { }

	// RVA: 0x59EAD20 Offset: 0x59EAD20 VA: 0x59EAD20
	public bool get_CustomAdapt() { }

	// RVA: 0x59EAD80 Offset: 0x59EAD80 VA: 0x59EAD80
	public void set_CustomAdapt(bool value) { }

	// RVA: 0x59EADF4 Offset: 0x59EADF4 VA: 0x59EADF4
	public bool get_IsFirstChild() { }

	// RVA: 0x59EA770 Offset: 0x59EA770 VA: 0x59EA770
	private void UpdateAnchor() { }

	// RVA: 0x59EA904 Offset: 0x59EA904 VA: 0x59EA904
	private void SetHorizontalAlignmentDirty() { }

	// RVA: 0x59EAAD4 Offset: 0x59EAAD4 VA: 0x59EAAD4
	private void SetVerticalAlignmentDirty() { }

	// RVA: 0x59DBF80 Offset: 0x59DBF80 VA: 0x59DBF80 Slot: 8
	protected override void OnInternalDestroy() { }

	// RVA: 0x59DB6DC Offset: 0x59DB6DC VA: 0x59DB6DC
	public void .ctor() { }

	// RVA: 0x59EAEB8 Offset: 0x59EAEB8 VA: 0x59EAEB8
	public void <>iFixBaseProxy_OnInternalDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HorizontalAlignmentEnum // TypeDefIndex: 33598
{

	// Fields
	public int value__; // 0x0
	public const UGCHudWidget.HorizontalAlignmentEnum Left = 0;
	public const UGCHudWidget.HorizontalAlignmentEnum Center = 1;
	public const UGCHudWidget.HorizontalAlignmentEnum Right = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VerticalAlignmentEnum // TypeDefIndex: 33599
{

	// Fields
	public int value__; // 0x0
	public const UGCHudWidget.VerticalAlignmentEnum Top = 0;
	public const UGCHudWidget.VerticalAlignmentEnum Center = 1;
	public const UGCHudWidget.VerticalAlignmentEnum Bottom = 2;
}
