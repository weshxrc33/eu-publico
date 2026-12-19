// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[VisibleToOtherModules]
internal class GUILayoutGroup : GUILayoutEntry // TypeDefIndex: 44002
{

	// Fields
	public List<GUILayoutEntry> entries; // 0x48
	public bool isVertical; // 0x50
	public bool resetCoords; // 0x51
	public float spacing; // 0x54
	public bool sameSize; // 0x58
	public bool isWindow; // 0x59
	public int windowID; // 0x5C
	private int m_Cursor; // 0x60
	protected int m_StretchableCountX; // 0x64
	protected int m_StretchableCountY; // 0x68
	protected bool m_UserSpecifiedWidth; // 0x6C
	protected bool m_UserSpecifiedHeight; // 0x6D
	protected float m_ChildMinWidth; // 0x70
	protected float m_ChildMaxWidth; // 0x74
	protected float m_ChildMinHeight; // 0x78
	protected float m_ChildMaxHeight; // 0x7C
	protected int m_MarginLeft; // 0x80
	protected int m_MarginRight; // 0x84
	protected int m_MarginTop; // 0x88
	protected int m_MarginBottom; // 0x8C
	private static readonly GUILayoutEntry none; // 0x0

	// Properties
	public override int marginLeft { get; }
	public override int marginRight { get; }
	public override int marginTop { get; }
	public override int marginBottom { get; }

	// Methods

	// RVA: 0x8DE44E4 Offset: 0x8DE44E4 VA: 0x8DE44E4 Slot: 4
	public override int get_marginLeft() { }

	// RVA: 0x8DE44EC Offset: 0x8DE44EC VA: 0x8DE44EC Slot: 5
	public override int get_marginRight() { }

	// RVA: 0x8DE44F4 Offset: 0x8DE44F4 VA: 0x8DE44F4 Slot: 6
	public override int get_marginTop() { }

	// RVA: 0x8DE44FC Offset: 0x8DE44FC VA: 0x8DE44FC Slot: 7
	public override int get_marginBottom() { }

	// RVA: 0x8DDC6AC Offset: 0x8DDC6AC VA: 0x8DDC6AC
	public void .ctor() { }

	// RVA: 0x8DE4504 Offset: 0x8DE4504 VA: 0x8DE4504 Slot: 13
	public override void ApplyOptions(GUILayoutOption[] options) { }

	// RVA: 0x8DE4620 Offset: 0x8DE4620 VA: 0x8DE4620 Slot: 12
	protected override void ApplyStyleSettings(GUIStyle style) { }

	// RVA: 0x8DDCFD8 Offset: 0x8DDCFD8 VA: 0x8DDCFD8
	public void ResetCursor() { }

	// RVA: 0x8DE4730 Offset: 0x8DE4730 VA: 0x8DE4730 Slot: 8
	public override void CalcWidth() { }

	// RVA: 0x8DE505C Offset: 0x8DE505C VA: 0x8DE505C Slot: 10
	public override void SetHorizontal(float x, float width) { }

	// RVA: 0x8DE5A80 Offset: 0x8DE5A80 VA: 0x8DE5A80 Slot: 9
	public override void CalcHeight() { }

	// RVA: 0x8DE62B4 Offset: 0x8DE62B4 VA: 0x8DE62B4 Slot: 11
	public override void SetVertical(float y, float height) { }

	// RVA: 0x8DE6CB8 Offset: 0x8DE6CB8 VA: 0x8DE6CB8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DE7084 Offset: 0x8DE7084 VA: 0x8DE7084
	private static void .cctor() { }
}
