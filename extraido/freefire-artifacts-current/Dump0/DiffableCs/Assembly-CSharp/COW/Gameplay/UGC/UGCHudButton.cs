// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[RequireComponent]
public class UGCHudButton : UGCHudWidget // TypeDefIndex: 33563
{

	// Fields
	protected UIButton m_Button; // 0x118
	public UISprite m_Sprite; // 0x120
	protected BoxCollider m_Col; // 0x128
	private bool m_IsFEButton; // 0x130
	private Color m_NormalColor; // 0x134
	private Color m_DisableColor; // 0x144
	private Color m_PressedColor; // 0x154
	private float m_Alpha; // 0x164

	// Properties
	public UIButton Button { get; }
	public UISprite Image { get; }
	public BoxCollider Col { get; }
	public bool IsFEButton { get; set; }
	public Color NormalColor { get; set; }
	public Color DisableColor { get; set; }
	public Color PressedColor { get; set; }
	public float Alpha { get; set; }

	// Methods

	// RVA: 0x59CC614 Offset: 0x59CC614 VA: 0x59CC614 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59CC674 Offset: 0x59CC674 VA: 0x59CC674
	public UIButton get_Button() { }

	// RVA: 0x59CC784 Offset: 0x59CC784 VA: 0x59CC784
	public UISprite get_Image() { }

	// RVA: 0x59CC88C Offset: 0x59CC88C VA: 0x59CC88C
	public BoxCollider get_Col() { }

	// RVA: 0x59CC99C Offset: 0x59CC99C VA: 0x59CC99C
	public bool get_IsFEButton() { }

	// RVA: 0x59CC9FC Offset: 0x59CC9FC VA: 0x59CC9FC
	public void set_IsFEButton(bool value) { }

	// RVA: 0x59CD1FC Offset: 0x59CD1FC VA: 0x59CD1FC
	public Color get_NormalColor() { }

	// RVA: 0x59CD26C Offset: 0x59CD26C VA: 0x59CD26C
	public void set_NormalColor(Color value) { }

	// RVA: 0x59CD314 Offset: 0x59CD314 VA: 0x59CD314
	public Color get_DisableColor() { }

	// RVA: 0x59CD384 Offset: 0x59CD384 VA: 0x59CD384
	public void set_DisableColor(Color value) { }

	// RVA: 0x59CD42C Offset: 0x59CD42C VA: 0x59CD42C
	public Color get_PressedColor() { }

	// RVA: 0x59CD49C Offset: 0x59CD49C VA: 0x59CD49C
	public void set_PressedColor(Color value) { }

	// RVA: 0x59CD544 Offset: 0x59CD544 VA: 0x59CD544
	public float get_Alpha() { }

	// RVA: 0x59CD5A4 Offset: 0x59CD5A4 VA: 0x59CD5A4
	public void set_Alpha(float value) { }

	// RVA: 0x59CD61C Offset: 0x59CD61C VA: 0x59CD61C Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59CD874 Offset: 0x59CD874 VA: 0x59CD874 Slot: 16
	public override void AddDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x59CCAB4 Offset: 0x59CCAB4 VA: 0x59CCAB4
	public void RefreshButton() { }

	// RVA: 0x59CD9FC Offset: 0x59CD9FC VA: 0x59CD9FC Slot: 32
	public override void RefreshSprite() { }

	// RVA: 0x59CDC34 Offset: 0x59CDC34 VA: 0x59CDC34
	public void .ctor() { }

	// RVA: 0x59CDC44 Offset: 0x59CDC44 VA: 0x59CDC44
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59CDCA0 Offset: 0x59CDCA0 VA: 0x59CDCA0
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59CDCA8 Offset: 0x59CDCA8 VA: 0x59CDCA8
	public void <>iFixBaseProxy_AddDragScrollView(UIScrollView P0) { }

	// RVA: 0x59CDCB0 Offset: 0x59CDCB0 VA: 0x59CDCB0
	public void <>iFixBaseProxy_RefreshSprite() { }
}
