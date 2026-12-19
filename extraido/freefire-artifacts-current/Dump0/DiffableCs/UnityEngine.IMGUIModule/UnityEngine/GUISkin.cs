// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[ExecuteInEditMode]
[RequiredByNativeCode]
[AssetFileNameExtension("guiskin")]
[Serializable]
public sealed class GUISkin : ScriptableObject // TypeDefIndex: 43995
{

	// Fields
	[SerializeField]
	private Font m_Font; // 0x18
	[SerializeField]
	private GUIStyle m_box; // 0x20
	[SerializeField]
	private GUIStyle m_button; // 0x28
	[SerializeField]
	private GUIStyle m_toggle; // 0x30
	[SerializeField]
	private GUIStyle m_label; // 0x38
	[SerializeField]
	private GUIStyle m_textField; // 0x40
	[SerializeField]
	private GUIStyle m_textArea; // 0x48
	[SerializeField]
	private GUIStyle m_window; // 0x50
	[SerializeField]
	private GUIStyle m_horizontalSlider; // 0x58
	[SerializeField]
	private GUIStyle m_horizontalSliderThumb; // 0x60
	private GUIStyle m_horizontalSliderThumbExtent; // 0x68
	[SerializeField]
	private GUIStyle m_verticalSlider; // 0x70
	[SerializeField]
	private GUIStyle m_verticalSliderThumb; // 0x78
	private GUIStyle m_verticalSliderThumbExtent; // 0x80
	private GUIStyle m_SliderMixed; // 0x88
	[SerializeField]
	private GUIStyle m_horizontalScrollbar; // 0x90
	[SerializeField]
	private GUIStyle m_horizontalScrollbarThumb; // 0x98
	[SerializeField]
	private GUIStyle m_horizontalScrollbarLeftButton; // 0xA0
	[SerializeField]
	private GUIStyle m_horizontalScrollbarRightButton; // 0xA8
	[SerializeField]
	private GUIStyle m_verticalScrollbar; // 0xB0
	[SerializeField]
	private GUIStyle m_verticalScrollbarThumb; // 0xB8
	[SerializeField]
	private GUIStyle m_verticalScrollbarUpButton; // 0xC0
	[SerializeField]
	private GUIStyle m_verticalScrollbarDownButton; // 0xC8
	[SerializeField]
	private GUIStyle m_ScrollView; // 0xD0
	[SerializeField]
	internal GUIStyle[] m_CustomStyles; // 0xD8
	[SerializeField]
	private GUISettings m_Settings; // 0xE0
	internal static GUIStyle ms_Error; // 0x0
	private Dictionary<string, GUIStyle> m_Styles; // 0xE8
	internal static GUISkin.SkinChangedDelegate m_SkinChanged; // 0x8
	internal static GUISkin current; // 0x10

	// Properties
	public Font font { get; set; }
	public GUIStyle box { get; set; }
	public GUIStyle label { get; set; }
	public GUIStyle textField { get; set; }
	public GUIStyle textArea { get; set; }
	public GUIStyle button { get; set; }
	public GUIStyle toggle { get; set; }
	public GUIStyle window { get; set; }
	public GUIStyle horizontalSlider { get; set; }
	public GUIStyle horizontalSliderThumb { get; set; }
	internal GUIStyle horizontalSliderThumbExtent { get; set; }
	internal GUIStyle sliderMixed { get; set; }
	public GUIStyle verticalSlider { get; set; }
	public GUIStyle verticalSliderThumb { get; set; }
	internal GUIStyle verticalSliderThumbExtent { get; set; }
	public GUIStyle horizontalScrollbar { get; set; }
	public GUIStyle horizontalScrollbarThumb { get; set; }
	public GUIStyle horizontalScrollbarLeftButton { get; set; }
	public GUIStyle horizontalScrollbarRightButton { get; set; }
	public GUIStyle verticalScrollbar { get; set; }
	public GUIStyle verticalScrollbarThumb { get; set; }
	public GUIStyle verticalScrollbarUpButton { get; set; }
	public GUIStyle verticalScrollbarDownButton { get; set; }
	public GUIStyle scrollView { get; set; }
	public GUIStyle[] customStyles { get; set; }
	public GUISettings settings { get; }
	internal static GUIStyle error { get; }

	// Methods

	// RVA: 0x8DDD12C Offset: 0x8DDD12C VA: 0x8DDD12C
	public void .ctor() { }

	// RVA: 0x8DDD208 Offset: 0x8DDD208 VA: 0x8DDD208
	internal void OnEnable() { }

	// RVA: 0x8DDD338 Offset: 0x8DDD338 VA: 0x8DDD338
	internal static void CleanupRoots() { }

	// RVA: 0x8DDD39C Offset: 0x8DDD39C VA: 0x8DDD39C
	public Font get_font() { }

	// RVA: 0x8DDD3A4 Offset: 0x8DDD3A4 VA: 0x8DDD3A4
	public void set_font(Font value) { }

	// RVA: 0x8DDD5BC Offset: 0x8DDD5BC VA: 0x8DDD5BC
	public GUIStyle get_box() { }

	// RVA: 0x8DDD5C4 Offset: 0x8DDD5C4 VA: 0x8DDD5C4
	public void set_box(GUIStyle value) { }

	// RVA: 0x8DD8A18 Offset: 0x8DD8A18 VA: 0x8DD8A18
	public GUIStyle get_label() { }

	// RVA: 0x8DDD664 Offset: 0x8DDD664 VA: 0x8DDD664
	public void set_label(GUIStyle value) { }

	// RVA: 0x8DDD704 Offset: 0x8DDD704 VA: 0x8DDD704
	public GUIStyle get_textField() { }

	// RVA: 0x8DDD70C Offset: 0x8DDD70C VA: 0x8DDD70C
	public void set_textField(GUIStyle value) { }

	// RVA: 0x8DDD7AC Offset: 0x8DDD7AC VA: 0x8DDD7AC
	public GUIStyle get_textArea() { }

	// RVA: 0x8DDD7B4 Offset: 0x8DDD7B4 VA: 0x8DDD7B4
	public void set_textArea(GUIStyle value) { }

	// RVA: 0x8DDD854 Offset: 0x8DDD854 VA: 0x8DDD854
	public GUIStyle get_button() { }

	// RVA: 0x8DDD85C Offset: 0x8DDD85C VA: 0x8DDD85C
	public void set_button(GUIStyle value) { }

	// RVA: 0x8DDD8FC Offset: 0x8DDD8FC VA: 0x8DDD8FC
	public GUIStyle get_toggle() { }

	// RVA: 0x8DDD904 Offset: 0x8DDD904 VA: 0x8DDD904
	public void set_toggle(GUIStyle value) { }

	// RVA: 0x8DDD9A4 Offset: 0x8DDD9A4 VA: 0x8DDD9A4
	public GUIStyle get_window() { }

	// RVA: 0x8DDD9AC Offset: 0x8DDD9AC VA: 0x8DDD9AC
	public void set_window(GUIStyle value) { }

	// RVA: 0x8DDDA4C Offset: 0x8DDDA4C VA: 0x8DDDA4C
	public GUIStyle get_horizontalSlider() { }

	// RVA: 0x8DDDA54 Offset: 0x8DDDA54 VA: 0x8DDDA54
	public void set_horizontalSlider(GUIStyle value) { }

	// RVA: 0x8DDDAF4 Offset: 0x8DDDAF4 VA: 0x8DDDAF4
	public GUIStyle get_horizontalSliderThumb() { }

	// RVA: 0x8DDDAFC Offset: 0x8DDDAFC VA: 0x8DDDAFC
	public void set_horizontalSliderThumb(GUIStyle value) { }

	// RVA: 0x8DDDB9C Offset: 0x8DDDB9C VA: 0x8DDDB9C
	internal GUIStyle get_horizontalSliderThumbExtent() { }

	// RVA: 0x8DDDBA4 Offset: 0x8DDDBA4 VA: 0x8DDDBA4
	internal void set_horizontalSliderThumbExtent(GUIStyle value) { }

	// RVA: 0x8DDDC44 Offset: 0x8DDDC44 VA: 0x8DDDC44
	internal GUIStyle get_sliderMixed() { }

	// RVA: 0x8DDDC4C Offset: 0x8DDDC4C VA: 0x8DDDC4C
	internal void set_sliderMixed(GUIStyle value) { }

	// RVA: 0x8DDDCEC Offset: 0x8DDDCEC VA: 0x8DDDCEC
	public GUIStyle get_verticalSlider() { }

	// RVA: 0x8DDDCF4 Offset: 0x8DDDCF4 VA: 0x8DDDCF4
	public void set_verticalSlider(GUIStyle value) { }

	// RVA: 0x8DDDD94 Offset: 0x8DDDD94 VA: 0x8DDDD94
	public GUIStyle get_verticalSliderThumb() { }

	// RVA: 0x8DDDD9C Offset: 0x8DDDD9C VA: 0x8DDDD9C
	public void set_verticalSliderThumb(GUIStyle value) { }

	// RVA: 0x8DDDE3C Offset: 0x8DDDE3C VA: 0x8DDDE3C
	internal GUIStyle get_verticalSliderThumbExtent() { }

	// RVA: 0x8DDDE44 Offset: 0x8DDDE44 VA: 0x8DDDE44
	internal void set_verticalSliderThumbExtent(GUIStyle value) { }

	// RVA: 0x8DDDEE4 Offset: 0x8DDDEE4 VA: 0x8DDDEE4
	public GUIStyle get_horizontalScrollbar() { }

	// RVA: 0x8DDDEEC Offset: 0x8DDDEEC VA: 0x8DDDEEC
	public void set_horizontalScrollbar(GUIStyle value) { }

	// RVA: 0x8DDDF8C Offset: 0x8DDDF8C VA: 0x8DDDF8C
	public GUIStyle get_horizontalScrollbarThumb() { }

	// RVA: 0x8DDDF94 Offset: 0x8DDDF94 VA: 0x8DDDF94
	public void set_horizontalScrollbarThumb(GUIStyle value) { }

	// RVA: 0x8DDE034 Offset: 0x8DDE034 VA: 0x8DDE034
	public GUIStyle get_horizontalScrollbarLeftButton() { }

	// RVA: 0x8DDE03C Offset: 0x8DDE03C VA: 0x8DDE03C
	public void set_horizontalScrollbarLeftButton(GUIStyle value) { }

	// RVA: 0x8DDE0DC Offset: 0x8DDE0DC VA: 0x8DDE0DC
	public GUIStyle get_horizontalScrollbarRightButton() { }

	// RVA: 0x8DDE0E4 Offset: 0x8DDE0E4 VA: 0x8DDE0E4
	public void set_horizontalScrollbarRightButton(GUIStyle value) { }

	// RVA: 0x8DDE184 Offset: 0x8DDE184 VA: 0x8DDE184
	public GUIStyle get_verticalScrollbar() { }

	// RVA: 0x8DDE18C Offset: 0x8DDE18C VA: 0x8DDE18C
	public void set_verticalScrollbar(GUIStyle value) { }

	// RVA: 0x8DDE22C Offset: 0x8DDE22C VA: 0x8DDE22C
	public GUIStyle get_verticalScrollbarThumb() { }

	// RVA: 0x8DDE234 Offset: 0x8DDE234 VA: 0x8DDE234
	public void set_verticalScrollbarThumb(GUIStyle value) { }

	// RVA: 0x8DDE2D4 Offset: 0x8DDE2D4 VA: 0x8DDE2D4
	public GUIStyle get_verticalScrollbarUpButton() { }

	// RVA: 0x8DDE2DC Offset: 0x8DDE2DC VA: 0x8DDE2DC
	public void set_verticalScrollbarUpButton(GUIStyle value) { }

	// RVA: 0x8DDE37C Offset: 0x8DDE37C VA: 0x8DDE37C
	public GUIStyle get_verticalScrollbarDownButton() { }

	// RVA: 0x8DDE384 Offset: 0x8DDE384 VA: 0x8DDE384
	public void set_verticalScrollbarDownButton(GUIStyle value) { }

	// RVA: 0x8DDE424 Offset: 0x8DDE424 VA: 0x8DDE424
	public GUIStyle get_scrollView() { }

	// RVA: 0x8DDE42C Offset: 0x8DDE42C VA: 0x8DDE42C
	public void set_scrollView(GUIStyle value) { }

	// RVA: 0x8DDE4CC Offset: 0x8DDE4CC VA: 0x8DDE4CC
	public GUIStyle[] get_customStyles() { }

	// RVA: 0x8DDE4D4 Offset: 0x8DDE4D4 VA: 0x8DDE4D4
	public void set_customStyles(GUIStyle[] value) { }

	// RVA: 0x8DDE588 Offset: 0x8DDE588 VA: 0x8DDE588
	public GUISettings get_settings() { }

	// RVA: 0x8DDE590 Offset: 0x8DDE590 VA: 0x8DDE590
	internal static GUIStyle get_error() { }

	// RVA: 0x8DDD2A0 Offset: 0x8DDD2A0 VA: 0x8DDD2A0
	internal void Apply() { }

	// RVA: 0x8DDE85C Offset: 0x8DDE85C VA: 0x8DDE85C
	private void BuildStyleCache() { }

	// RVA: 0x8DE0AE4 Offset: 0x8DE0AE4 VA: 0x8DE0AE4
	public GUIStyle GetStyle(string styleName) { }

	// RVA: 0x8DE0DDC Offset: 0x8DE0DDC VA: 0x8DE0DDC
	public GUIStyle FindStyle(string styleName) { }

	// RVA: 0x8DD86A8 Offset: 0x8DD86A8 VA: 0x8DD86A8
	internal void MakeCurrent() { }

	// RVA: 0x8DE0E70 Offset: 0x8DE0E70 VA: 0x8DE0E70
	public IEnumerator GetEnumerator() { }
}

// Dll : UnityEngine.IMGUIModule.dll
// Namespace: 
internal sealed class SkinChangedDelegate : MulticastDelegate // TypeDefIndex: 43994
{

	// Methods

	// RVA: 0x8DE0F8C Offset: 0x8DE0F8C VA: 0x8DE0F8C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DE102C Offset: 0x8DE102C VA: 0x8DE102C Slot: 13
	public virtual void Invoke();
}
