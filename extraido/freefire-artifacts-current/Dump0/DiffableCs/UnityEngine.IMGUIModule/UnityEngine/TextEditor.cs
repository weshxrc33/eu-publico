// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
public class TextEditor // TypeDefIndex: 44007
{

	// Fields
	public TouchScreenKeyboard keyboardOnScreen; // 0x10
	public int controlID; // 0x18
	public GUIStyle style; // 0x20
	public bool multiline; // 0x28
	public bool hasHorizontalCursorPos; // 0x29
	public bool isPasswordField; // 0x2A
	internal bool m_HasFocus; // 0x2B
	public Vector2 scrollOffset; // 0x2C
	private GUIContent m_Content; // 0x38
	private Rect m_Position; // 0x40
	private int m_CursorIndex; // 0x50
	private int m_SelectIndex; // 0x54
	private bool m_RevealCursor; // 0x58
	private bool m_MouseDragSelectsWholeWords; // 0x59
	private int m_DblClickInitPos; // 0x5C
	private TextEditor.DblClickSnapping m_DblClickSnap; // 0x60
	private bool m_bJustSelected; // 0x61
	private int m_iAltCursorPos; // 0x64

	// Properties
	public string text { get; set; }
	public Rect position { get; }
	internal virtual Rect localPosition { get; }
	public int cursorIndex { get; set; }
	public int selectIndex { get; set; }

	// Methods

	// RVA: 0x8DE78C8 Offset: 0x8DE78C8 VA: 0x8DE78C8
	public string get_text() { }

	// RVA: 0x8DE78E4 Offset: 0x8DE78E4 VA: 0x8DE78E4
	public void set_text(string value) { }

	// RVA: 0x8DE7A98 Offset: 0x8DE7A98 VA: 0x8DE7A98
	public Rect get_position() { }

	// RVA: 0x8DE7AA4 Offset: 0x8DE7AA4 VA: 0x8DE7AA4 Slot: 4
	internal virtual Rect get_localPosition() { }

	// RVA: 0x8DE7AB0 Offset: 0x8DE7AB0 VA: 0x8DE7AB0
	public int get_cursorIndex() { }

	// RVA: 0x8DE7AB8 Offset: 0x8DE7AB8 VA: 0x8DE7AB8
	public void set_cursorIndex(int value) { }

	// RVA: 0x8DE7B5C Offset: 0x8DE7B5C VA: 0x8DE7B5C
	public int get_selectIndex() { }

	// RVA: 0x8DE7B64 Offset: 0x8DE7B64 VA: 0x8DE7B64
	public void set_selectIndex(int value) { }

	// RVA: 0x8DE7BF8 Offset: 0x8DE7BF8 VA: 0x8DE7BF8
	private void ClearCursorPos() { }

	[RequiredByNativeCode]
	// RVA: 0x8DE7C08 Offset: 0x8DE7C08 VA: 0x8DE7C08
	public void .ctor() { }

	// RVA: 0x8DE7D88 Offset: 0x8DE7D88 VA: 0x8DE7D88
	public void OnFocus() { }

	// RVA: 0x8DE7E14 Offset: 0x8DE7E14 VA: 0x8DE7E14
	public void SelectAll() { }

	// RVA: 0x8DE7E64 Offset: 0x8DE7E64 VA: 0x8DE7E64
	public bool DeleteSelection() { }

	// RVA: 0x8DE8000 Offset: 0x8DE8000 VA: 0x8DE8000
	public void ReplaceSelection(string replace) { }

	// RVA: 0x8DE80C8 Offset: 0x8DE80C8 VA: 0x8DE80C8
	public void Copy() { }

	// RVA: 0x8DE81F0 Offset: 0x8DE81F0 VA: 0x8DE81F0
	private static string ReplaceNewlinesWithSpaces(string value) { }

	// RVA: 0x8DE828C Offset: 0x8DE828C VA: 0x8DE828C
	public bool Paste() { }

	// RVA: 0x8DE83A0 Offset: 0x8DE83A0 VA: 0x8DE83A0 Slot: 5
	internal virtual void OnCursorIndexChange() { }

	// RVA: 0x8DE83A4 Offset: 0x8DE83A4 VA: 0x8DE83A4 Slot: 6
	internal virtual void OnSelectIndexChange() { }

	// RVA: 0x8DE83A8 Offset: 0x8DE83A8 VA: 0x8DE83A8
	private void ClampTextIndex(ref int index) { }

	// RVA: 0x8DE7A30 Offset: 0x8DE7A30 VA: 0x8DE7A30
	private void EnsureValidCodePointIndex(ref int index) { }

	// RVA: 0x8DE83E8 Offset: 0x8DE83E8 VA: 0x8DE83E8
	private bool IsValidCodePointIndex(int index) { }

	// RVA: 0x8DE84D4 Offset: 0x8DE84D4 VA: 0x8DE84D4
	private int NextCodePointIndex(int index) { }
}

// Dll : UnityEngine.IMGUIModule.dll
// Namespace: 
public enum DblClickSnapping // TypeDefIndex: 44006
{

	// Fields
	public byte value__; // 0x0
	public const TextEditor.DblClickSnapping WORDS = 0;
	public const TextEditor.DblClickSnapping PARAGRAPHS = 1;
}
