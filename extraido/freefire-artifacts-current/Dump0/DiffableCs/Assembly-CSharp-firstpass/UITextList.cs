// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour // TypeDefIndex: 41816
{

	// Fields
	public UILabel textLabel; // 0x20
	public UIProgressBar scrollBar; // 0x28
	public UITextList.Style style; // 0x30
	public int paragraphHistory; // 0x34
	protected char[] mSeparator; // 0x38
	protected float mScroll; // 0x40
	protected int mTotalLines; // 0x44
	protected int mLastWidth; // 0x48
	protected int mLastHeight; // 0x4C
	private BetterList<UITextList.Paragraph> mParagraphs; // 0x50
	private static Dictionary<string, BetterList<UITextList.Paragraph>> mHistory; // 0x0

	// Properties
	protected BetterList<UITextList.Paragraph> paragraphs { get; }
	public bool isValid { get; }
	public float scrollValue { get; set; }
	protected float lineHeight { get; }
	protected int scrollHeight { get; }

	// Methods

	// RVA: 0x13FA898 Offset: 0x13FA898 VA: 0x13FA898
	protected BetterList<UITextList.Paragraph> get_paragraphs() { }

	// RVA: 0x13FAA08 Offset: 0x13FAA08 VA: 0x13FAA08
	public bool get_isValid() { }

	// RVA: 0x13FAB00 Offset: 0x13FAB00 VA: 0x13FAB00
	public float get_scrollValue() { }

	// RVA: 0x13FAB08 Offset: 0x13FAB08 VA: 0x13FAB08
	public void set_scrollValue(float value) { }

	// RVA: 0x13FB0B8 Offset: 0x13FB0B8 VA: 0x13FB0B8
	protected float get_lineHeight() { }

	// RVA: 0x13FB194 Offset: 0x13FB194 VA: 0x13FB194
	protected int get_scrollHeight() { }

	// RVA: 0x13FB2F8 Offset: 0x13FB2F8 VA: 0x13FB2F8
	public bool NeedScrollBar() { }

	// RVA: 0x13FB314 Offset: 0x13FB314 VA: 0x13FB314
	public void Clear() { }

	// RVA: 0x13FB374 Offset: 0x13FB374 VA: 0x13FB374
	private void Start() { }

	// RVA: 0x13FB574 Offset: 0x13FB574 VA: 0x13FB574
	private void Update() { }

	// RVA: 0x13FB90C Offset: 0x13FB90C VA: 0x13FB90C
	public void OnScroll(float val) { }

	// RVA: 0x13FBA14 Offset: 0x13FBA14 VA: 0x13FBA14
	public void OnDrag(Vector2 delta) { }

	// RVA: 0x13FBB1C Offset: 0x13FBB1C VA: 0x13FBB1C
	private void OnScrollBar() { }

	// RVA: 0x13FBB8C Offset: 0x13FBB8C VA: 0x13FBB8C
	public void Add(string text) { }

	// RVA: 0x13FBB94 Offset: 0x13FBB94 VA: 0x13FBB94
	protected void Add(string text, bool updateVisible) { }

	// RVA: 0x13FB5D4 Offset: 0x13FB5D4 VA: 0x13FB5D4
	protected void Rebuild() { }

	// RVA: 0x13FAC00 Offset: 0x13FAC00 VA: 0x13FAC00
	protected void UpdateVisibleText() { }

	// RVA: 0x13FBCB8 Offset: 0x13FBCB8 VA: 0x13FBCB8
	public void .ctor() { }

	// RVA: 0x13FBD4C Offset: 0x13FBD4C VA: 0x13FBD4C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Style // TypeDefIndex: 41814
{

	// Fields
	public int value__; // 0x0
	public const UITextList.Style Text = 0;
	public const UITextList.Style Chat = 1;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
protected class Paragraph // TypeDefIndex: 41815
{

	// Fields
	public string text; // 0x10
	public string[] lines; // 0x18

	// Methods

	// RVA: 0x13FBCB0 Offset: 0x13FBCB0 VA: 0x13FBCB0
	public void .ctor() { }
}
