// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudInput : UGCHudWidget // TypeDefIndex: 33577
{

	// Fields
	private UIInput m_Input; // 0x118
	protected UILabel m_Label; // 0x120
	private bool m_IsItalic; // 0x128
	private bool m_IsBold; // 0x129
	private UIWidget.Pivot m_LastPivot; // 0x12C
	private UGCHudWidget.HorizontalAlignmentEnum m_LabelAlignmentHorizontal; // 0x130
	private UGCHudWidget.VerticalAlignmentEnum m_LabelAlignmentVertical; // 0x134
	public UISprite m_Bg; // 0x138
	private int m_InitBgHeight; // 0x140
	private int m_InitInputHeight; // 0x144
	private UGCHudInput.InputWordWrap m_WordWrap; // 0x148
	private UGCHudInput.InputTransitionType m_TransitionType; // 0x14C
	private Color m_DefaultColor; // 0x150
	private Color m_PressedColor; // 0x160
	private Color m_DisabledColor; // 0x170
	public string LocKey; // 0x180
	private Color m_LabelColor; // 0x188

	// Properties
	public int InitBgHeight { get; set; }
	public int InitInputHeight { get; set; }
	public UIInput Input { get; }
	public UILabel Label { get; }
	public UISprite Bg { get; }
	public Color LabelColor { get; set; }
	public bool IsItalic { get; set; }
	public bool IsBold { get; set; }
	public bool IsUnderline { get; set; }
	public UGCHudInput.InputWordWrap WordWrap { get; set; }
	public UGCHudInput.InputTransitionType TransitionType { get; set; }
	public Color DefaultColor { get; set; }
	public Color PressedColor { get; set; }
	public Color DisabledColor { get; set; }
	public UGCHudWidget.HorizontalAlignmentEnum LabelAlignmentHorizontal { get; set; }
	public UGCHudWidget.VerticalAlignmentEnum LabelAlignmentVertical { get; set; }

	// Methods

	// RVA: 0x59D67B0 Offset: 0x59D67B0 VA: 0x59D67B0
	public int get_InitBgHeight() { }

	// RVA: 0x59D6810 Offset: 0x59D6810 VA: 0x59D6810
	public void set_InitBgHeight(int value) { }

	// RVA: 0x59D6878 Offset: 0x59D6878 VA: 0x59D6878
	public int get_InitInputHeight() { }

	// RVA: 0x59D68D8 Offset: 0x59D68D8 VA: 0x59D68D8
	public void set_InitInputHeight(int value) { }

	// RVA: 0x59D6940 Offset: 0x59D6940 VA: 0x59D6940 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59D69A0 Offset: 0x59D69A0 VA: 0x59D69A0
	public UIInput get_Input() { }

	// RVA: 0x59D6AB0 Offset: 0x59D6AB0 VA: 0x59D6AB0
	public UILabel get_Label() { }

	// RVA: 0x59D6BA0 Offset: 0x59D6BA0 VA: 0x59D6BA0
	public UISprite get_Bg() { }

	// RVA: 0x59D6CB0 Offset: 0x59D6CB0 VA: 0x59D6CB0
	public Color get_LabelColor() { }

	// RVA: 0x59D6D20 Offset: 0x59D6D20 VA: 0x59D6D20
	public void set_LabelColor(Color value) { }

	// RVA: 0x59D6E34 Offset: 0x59D6E34 VA: 0x59D6E34
	public bool get_IsItalic() { }

	// RVA: 0x59D6E94 Offset: 0x59D6E94 VA: 0x59D6E94
	public void set_IsItalic(bool value) { }

	// RVA: 0x59D7060 Offset: 0x59D7060 VA: 0x59D7060
	public bool get_IsBold() { }

	// RVA: 0x59D70C0 Offset: 0x59D70C0 VA: 0x59D70C0
	public void set_IsBold(bool value) { }

	// RVA: 0x59D712C Offset: 0x59D712C VA: 0x59D712C
	public bool get_IsUnderline() { }

	// RVA: 0x59D7198 Offset: 0x59D7198 VA: 0x59D7198
	public void set_IsUnderline(bool value) { }

	// RVA: 0x59D7224 Offset: 0x59D7224 VA: 0x59D7224
	public UGCHudInput.InputWordWrap get_WordWrap() { }

	// RVA: 0x59D7284 Offset: 0x59D7284 VA: 0x59D7284
	public void set_WordWrap(UGCHudInput.InputWordWrap value) { }

	// RVA: 0x59D744C Offset: 0x59D744C VA: 0x59D744C
	public UGCHudInput.InputTransitionType get_TransitionType() { }

	// RVA: 0x59D74AC Offset: 0x59D74AC VA: 0x59D74AC
	public void set_TransitionType(UGCHudInput.InputTransitionType value) { }

	// RVA: 0x59D7520 Offset: 0x59D7520 VA: 0x59D7520
	public Color get_DefaultColor() { }

	// RVA: 0x59D7590 Offset: 0x59D7590 VA: 0x59D7590
	public void set_DefaultColor(Color value) { }

	// RVA: 0x59D7680 Offset: 0x59D7680 VA: 0x59D7680
	public Color get_PressedColor() { }

	// RVA: 0x59D76F0 Offset: 0x59D76F0 VA: 0x59D76F0
	public void set_PressedColor(Color value) { }

	// RVA: 0x59D77E0 Offset: 0x59D77E0 VA: 0x59D77E0
	public Color get_DisabledColor() { }

	// RVA: 0x59D7850 Offset: 0x59D7850 VA: 0x59D7850
	public void set_DisabledColor(Color value) { }

	// RVA: 0x59D7940 Offset: 0x59D7940 VA: 0x59D7940
	public UGCHudWidget.HorizontalAlignmentEnum get_LabelAlignmentHorizontal() { }

	// RVA: 0x59D79A0 Offset: 0x59D79A0 VA: 0x59D79A0
	public void set_LabelAlignmentHorizontal(UGCHudWidget.HorizontalAlignmentEnum value) { }

	// RVA: 0x59D7CE8 Offset: 0x59D7CE8 VA: 0x59D7CE8
	public UGCHudWidget.VerticalAlignmentEnum get_LabelAlignmentVertical() { }

	// RVA: 0x59D7D48 Offset: 0x59D7D48 VA: 0x59D7D48
	public void set_LabelAlignmentVertical(UGCHudWidget.VerticalAlignmentEnum value) { }

	// RVA: 0x59D7DB4 Offset: 0x59D7DB4 VA: 0x59D7DB4 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59D80EC Offset: 0x59D80EC VA: 0x59D80EC Slot: 10
	protected override void OnInternalDisable() { }

	// RVA: 0x59D8424 Offset: 0x59D8424 VA: 0x59D8424
	private void OnColorTypeInputFocus() { }

	// RVA: 0x59D84A0 Offset: 0x59D84A0 VA: 0x59D84A0
	private void OnColorTypeInputLostFocus() { }

	// RVA: 0x59D7A0C Offset: 0x59D7A0C VA: 0x59D7A0C
	private void UpdateLabelAnchor() { }

	// RVA: 0x59D8540 Offset: 0x59D8540 VA: 0x59D8540
	private void BeforeInputRotationChanged() { }

	// RVA: 0x59D85B0 Offset: 0x59D85B0 VA: 0x59D85B0
	private void OnInputRotationChanged() { }

	// RVA: 0x59D6F00 Offset: 0x59D6F00 VA: 0x59D6F00
	private void SetBoldAndItalic() { }

	// RVA: 0x59D8620 Offset: 0x59D8620 VA: 0x59D8620 Slot: 15
	public override void RemoveDragScrollView() { }

	// RVA: 0x59D874C Offset: 0x59D874C VA: 0x59D874C Slot: 16
	public override void AddDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x59D88EC Offset: 0x59D88EC VA: 0x59D88EC Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59D8BF8 Offset: 0x59D8BF8 VA: 0x59D8BF8 Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59D8CFC Offset: 0x59D8CFC VA: 0x59D8CFC Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59D8FA0 Offset: 0x59D8FA0 VA: 0x59D8FA0
	public void Refresh() { }

	[IteratorStateMachine]
	// RVA: 0x59D9010 Offset: 0x59D9010 VA: 0x59D9010
	private IEnumerator RefreshColor() { }

	// RVA: 0x59D90C4 Offset: 0x59D90C4 VA: 0x59D90C4 Slot: 32
	public override void RefreshSprite() { }

	// RVA: 0x59D913C Offset: 0x59D913C VA: 0x59D913C
	public void .ctor() { }

	// RVA: 0x59D91C8 Offset: 0x59D91C8 VA: 0x59D91C8
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59D9224 Offset: 0x59D9224 VA: 0x59D9224
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59D922C Offset: 0x59D922C VA: 0x59D922C
	public void <>iFixBaseProxy_OnInternalDisable() { }

	// RVA: 0x59D9234 Offset: 0x59D9234 VA: 0x59D9234
	public void <>iFixBaseProxy_RemoveDragScrollView() { }

	// RVA: 0x59D923C Offset: 0x59D923C VA: 0x59D923C
	public void <>iFixBaseProxy_AddDragScrollView(UIScrollView P0) { }

	// RVA: 0x59D9244 Offset: 0x59D9244 VA: 0x59D9244
	public void <>iFixBaseProxy_SetParentHasChanged() { }

	// RVA: 0x59D9248 Offset: 0x59D9248 VA: 0x59D9248
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59D9250 Offset: 0x59D9250 VA: 0x59D9250
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }

	// RVA: 0x59D9258 Offset: 0x59D9258 VA: 0x59D9258
	public void <>iFixBaseProxy_RefreshSprite() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InputTransitionType // TypeDefIndex: 33574
{

	// Fields
	public int value__; // 0x0
	public const UGCHudInput.InputTransitionType Color = 0;
	public const UGCHudInput.InputTransitionType Sprite = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InputWordWrap // TypeDefIndex: 33575
{

	// Fields
	public int value__; // 0x0
	public const UGCHudInput.InputWordWrap Single = 0;
	public const UGCHudInput.InputWordWrap Multiple = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshColor>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33576
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCHudInput <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x59D92B4 Offset: 0x59D92B4 VA: 0x59D92B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x59D92E0 Offset: 0x59D92E0 VA: 0x59D92E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x59D92E4 Offset: 0x59D92E4 VA: 0x59D92E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x59D93FC Offset: 0x59D93FC VA: 0x59D93FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x59D9404 Offset: 0x59D9404 VA: 0x59D9404 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x59D9444 Offset: 0x59D9444 VA: 0x59D9444 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
