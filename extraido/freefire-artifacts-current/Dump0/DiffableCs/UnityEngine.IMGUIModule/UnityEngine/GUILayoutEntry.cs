// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
internal class GUILayoutEntry // TypeDefIndex: 44001
{

	// Fields
	public float minWidth; // 0x10
	public float maxWidth; // 0x14
	public float minHeight; // 0x18
	public float maxHeight; // 0x1C
	public Rect rect; // 0x20
	public int stretchWidth; // 0x30
	public int stretchHeight; // 0x34
	public bool consideredForMargin; // 0x38
	private GUIStyle m_Style; // 0x40
	internal static Rect kDummyRect; // 0x0
	protected static int indent; // 0x10

	// Properties
	public GUIStyle style { get; set; }
	public virtual int marginLeft { get; }
	public virtual int marginRight { get; }
	public virtual int marginTop { get; }
	public virtual int marginBottom { get; }
	public int marginHorizontal { get; }
	public int marginVertical { get; }

	// Methods

	// RVA: 0x8DE3598 Offset: 0x8DE3598 VA: 0x8DE3598
	public GUIStyle get_style() { }

	// RVA: 0x8DDC7E8 Offset: 0x8DDC7E8 VA: 0x8DDC7E8
	public void set_style(GUIStyle value) { }

	// RVA: 0x8DE35A0 Offset: 0x8DE35A0 VA: 0x8DE35A0 Slot: 4
	public virtual int get_marginLeft() { }

	// RVA: 0x8DE3668 Offset: 0x8DE3668 VA: 0x8DE3668 Slot: 5
	public virtual int get_marginRight() { }

	// RVA: 0x8DE3730 Offset: 0x8DE3730 VA: 0x8DE3730 Slot: 6
	public virtual int get_marginTop() { }

	// RVA: 0x8DE37F8 Offset: 0x8DE37F8 VA: 0x8DE37F8 Slot: 7
	public virtual int get_marginBottom() { }

	// RVA: 0x8DE38C0 Offset: 0x8DE38C0 VA: 0x8DE38C0
	public int get_marginHorizontal() { }

	// RVA: 0x8DE3914 Offset: 0x8DE3914 VA: 0x8DE3914
	public int get_marginVertical() { }

	// RVA: 0x8DE3968 Offset: 0x8DE3968 VA: 0x8DE3968
	public void .ctor(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style) { }

	// RVA: 0x8DE3A64 Offset: 0x8DE3A64 VA: 0x8DE3A64 Slot: 8
	public virtual void CalcWidth() { }

	// RVA: 0x8DE3A68 Offset: 0x8DE3A68 VA: 0x8DE3A68 Slot: 9
	public virtual void CalcHeight() { }

	// RVA: 0x8DE3A6C Offset: 0x8DE3A6C VA: 0x8DE3A6C Slot: 10
	public virtual void SetHorizontal(float x, float width) { }

	// RVA: 0x8DE3A78 Offset: 0x8DE3A78 VA: 0x8DE3A78 Slot: 11
	public virtual void SetVertical(float y, float height) { }

	// RVA: 0x8DE3A84 Offset: 0x8DE3A84 VA: 0x8DE3A84 Slot: 12
	protected virtual void ApplyStyleSettings(GUIStyle style) { }

	// RVA: 0x8DE3BAC Offset: 0x8DE3BAC VA: 0x8DE3BAC Slot: 13
	public virtual void ApplyOptions(GUILayoutOption[] options) { }

	// RVA: 0x8DE3EC4 Offset: 0x8DE3EC4 VA: 0x8DE3EC4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DE448C Offset: 0x8DE448C VA: 0x8DE448C
	private static void .cctor() { }
}
