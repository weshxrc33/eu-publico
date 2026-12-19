// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/Input Field")]
public class UIInput : MonoBehaviour // TypeDefIndex: 41788
{

	// Fields
	public static UIInput current; // 0x0
	public static UIInput selection; // 0x8
	public UILabel label; // 0x20
	public UIInput.InputType inputType; // 0x28
	public UIInput.OnReturnKey onReturnKey; // 0x2C
	public UIInput.KeyboardType keyboardType; // 0x30
	public bool hideInput; // 0x34
	public bool lockToEnd; // 0x35
	public bool selectAllTextOnFocus; // 0x36
	public UIInput.Validation validation; // 0x38
	public int characterLimit; // 0x3C
	public string savedAs; // 0x40
	[SerializeField]
	[HideInInspector]
	private GameObject selectOnTab; // 0x48
	public Color activeTextColor; // 0x50
	public Color caretColor; // 0x60
	public Color selectionColor; // 0x70
	public List<EventDelegate> onSubmit; // 0x80
	public List<EventDelegate> onChange; // 0x88
	public UIInput.OnValidate onValidate; // 0x90
	public UIInput.OnGetFocus onGetFocus; // 0x98
	public UIInput.OnLostFocus onLostFocus; // 0xA0
	public UIInput.OnUGCProcess onUGCProcess; // 0xA8
	[SerializeField]
	[HideInInspector]
	protected string mValue; // 0xB0
	protected string mDefaultText; // 0xB8
	protected Color mDefaultColor; // 0xC0
	protected float mPosition; // 0xD0
	protected bool mDoInit; // 0xD4
	protected NGUIText.Alignment mAlignment; // 0xD8
	protected bool mLoadSavedValue; // 0xDC
	protected static int mDrawStart; // 0x10
	protected static string mLastIME; // 0x18
	public static bool optimizeKeyborad; // 0x20
	private static readonly string ArabicExtraString; // 0x28
	protected static TouchScreenKeyboard mKeyboard; // 0x30
	private static bool mWaitForKeyboard; // 0x38
	protected int mSelectionStart; // 0xE0
	protected int mSelectionEnd; // 0xE4
	protected UITexture mHighlight; // 0xE8
	protected UITexture mCaret; // 0xF0
	protected Texture2D mBlankTex; // 0xF8
	protected float mNextBlink; // 0x100
	protected float mLastAlpha; // 0x104
	protected string mCached; // 0x108
	protected int mSelectMe; // 0x110
	protected int mSelectTime; // 0x114
	protected bool mStarted; // 0x118
	public static Func<string, bool, string> DisplayModifier_Global; // 0x40
	public static Func<UIInput, string> DefaultTextProvider_Global; // 0x48
	public Func<string, bool, string> DisplayModifier; // 0x120
	public Func<UIInput, string> DefaultTextProvider; // 0x128
	private bool _Inspect; // 0x130
	private UICamera mCam; // 0x138
	private bool mEllipsis; // 0x140
	private static int mIgnoreKey; // 0x50

	// Properties
	public string defaultText { get; set; }
	public Color defaultColor { get; set; }
	public bool inputShouldBeHidden { get; }
	[Obsolete("Use UIInput.value instead")]
	public string text { get; set; }
	public string value { get; set; }
	[Obsolete("Use UIInput.isSelected instead")]
	public bool selected { get; set; }
	public bool isSelected { get; set; }
	public int cursorPosition { get; set; }
	public int selectionStart { get; set; }
	public int selectionEnd { get; set; }
	public UITexture caret { get; }

	// Methods

	// RVA: 0x1521144 Offset: 0x1521144 VA: 0x1521144
	public string get_defaultText() { }

	// RVA: 0x152142C Offset: 0x152142C VA: 0x152142C
	public void set_defaultText(string value) { }

	// RVA: 0x15224F8 Offset: 0x15224F8 VA: 0x15224F8
	public Color get_defaultColor() { }

	// RVA: 0x1522530 Offset: 0x1522530 VA: 0x1522530
	public void set_defaultColor(Color value) { }

	// RVA: 0x1522730 Offset: 0x1522730 VA: 0x1522730
	public bool get_inputShouldBeHidden() { }

	// RVA: 0x152280C Offset: 0x152280C VA: 0x152280C
	public string get_text() { }

	// RVA: 0x1522874 Offset: 0x1522874 VA: 0x1522874
	public void set_text(string value) { }

	// RVA: 0x1522840 Offset: 0x1522840 VA: 0x1522840
	public string get_value() { }

	// RVA: 0x152287C Offset: 0x152287C VA: 0x152287C
	public void set_value(string value) { }

	// RVA: 0x1522884 Offset: 0x1522884 VA: 0x1522884
	public void Set(string value, bool notify = true) { }

	// RVA: 0x1523654 Offset: 0x1523654 VA: 0x1523654
	public bool get_selected() { }

	// RVA: 0x1523718 Offset: 0x1523718 VA: 0x1523718
	public void set_selected(bool value) { }

	// RVA: 0x152266C Offset: 0x152266C VA: 0x152266C
	public bool get_isSelected() { }

	// RVA: 0x152371C Offset: 0x152371C VA: 0x152371C
	public void set_isSelected(bool value) { }

	// RVA: 0x1523A44 Offset: 0x1523A44 VA: 0x1523A44
	public int get_cursorPosition() { }

	// RVA: 0x1523C74 Offset: 0x1523C74 VA: 0x1523C74
	public void set_cursorPosition(int value) { }

	// RVA: 0x1523E70 Offset: 0x1523E70 VA: 0x1523E70
	public int get_selectionStart() { }

	// RVA: 0x1524090 Offset: 0x1524090 VA: 0x1524090
	public void set_selectionStart(int value) { }

	// RVA: 0x152428C Offset: 0x152428C VA: 0x152428C
	public int get_selectionEnd() { }

	// RVA: 0x15244BC Offset: 0x15244BC VA: 0x15244BC
	public void set_selectionEnd(int value) { }

	// RVA: 0x15246B8 Offset: 0x15246B8 VA: 0x15246B8
	public UITexture get_caret() { }

	// RVA: 0x1522E74 Offset: 0x1522E74 VA: 0x1522E74
	public string Validate(string val) { }

	// RVA: 0x15230CC Offset: 0x15230CC VA: 0x15230CC
	private void _MaybeLog(string method, string format, object[] args) { }

	// RVA: 0x15246C0 Offset: 0x15246C0 VA: 0x15246C0
	public void Start() { }

	// RVA: 0x1521178 Offset: 0x1521178 VA: 0x1521178
	protected void Init() { }

	// RVA: 0x1523328 Offset: 0x1523328 VA: 0x1523328
	protected void SaveToPlayerPrefs(string val) { }

	// RVA: 0x1524B4C Offset: 0x1524B4C VA: 0x1524B4C Slot: 4
	public virtual void OnSelect(bool isSelected) { }

	// RVA: 0x1524B58 Offset: 0x1524B58 VA: 0x1524B58
	protected void OnSelectEvent() { }

	// RVA: 0x1524D40 Offset: 0x1524D40 VA: 0x1524D40
	protected void OnDeselectEvent() { }

	// RVA: 0x1525490 Offset: 0x1525490 VA: 0x1525490 Slot: 5
	protected virtual void Update() { }

	// RVA: 0x15272F0 Offset: 0x15272F0 VA: 0x15272F0
	private void OnKey(KeyCode key) { }

	// RVA: 0x1526EBC Offset: 0x1526EBC VA: 0x1526EBC
	protected void DoBackspace() { }

	// RVA: 0x1527510 Offset: 0x1527510 VA: 0x1527510 Slot: 6
	protected virtual void Insert(string text) { }

	// RVA: 0x1527930 Offset: 0x1527930 VA: 0x1527930
	protected string GetLeftText() { }

	// RVA: 0x15279E0 Offset: 0x15279E0 VA: 0x15279E0
	protected string GetRightText() { }

	// RVA: 0x1527A70 Offset: 0x1527A70 VA: 0x1527A70
	protected string GetSelection() { }

	// RVA: 0x1527B00 Offset: 0x1527B00 VA: 0x1527B00
	protected int GetCharUnderMouse() { }

	// RVA: 0x1527EE0 Offset: 0x1527EE0 VA: 0x1527EE0 Slot: 7
	protected virtual void OnPress(bool isPressed) { }

	// RVA: 0x15280C4 Offset: 0x15280C4 VA: 0x15280C4 Slot: 8
	protected virtual void OnDrag(Vector2 delta) { }

	// RVA: 0x15281F0 Offset: 0x15281F0 VA: 0x15281F0
	private void OnDisable() { }

	// RVA: 0x1528220 Offset: 0x1528220 VA: 0x1528220 Slot: 9
	protected virtual void Cleanup() { }

	// RVA: 0x1526F50 Offset: 0x1526F50 VA: 0x1526F50
	public void Submit() { }

	// RVA: 0x1521474 Offset: 0x1521474 VA: 0x1521474
	public void UpdateLabel() { }

	// RVA: 0x1528924 Offset: 0x1528924 VA: 0x1528924 Slot: 10
	protected virtual char Validate(string text, int pos, char ch) { }

	// RVA: 0x1523394 Offset: 0x1523394 VA: 0x1523394
	protected void ExecuteOnChange() { }

	// RVA: 0x1528D24 Offset: 0x1528D24 VA: 0x1528D24
	public void RemoveFocus() { }

	// RVA: 0x1528DD0 Offset: 0x1528DD0 VA: 0x1528DD0
	public void SaveValue() { }

	// RVA: 0x1524954 Offset: 0x1524954 VA: 0x1524954
	public void LoadValue() { }

	// RVA: 0x1528E3C Offset: 0x1528E3C VA: 0x1528E3C
	public static void ClearKeyboard() { }

	// RVA: 0x1529014 Offset: 0x1529014 VA: 0x1529014
	public void .ctor() { }

	// RVA: 0x152914C Offset: 0x152914C VA: 0x152914C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum InputType // TypeDefIndex: 41780
{

	// Fields
	public int value__; // 0x0
	public const UIInput.InputType Standard = 0;
	public const UIInput.InputType AutoCorrect = 1;
	public const UIInput.InputType Password = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Validation // TypeDefIndex: 41781
{

	// Fields
	public int value__; // 0x0
	public const UIInput.Validation None = 0;
	public const UIInput.Validation Integer = 1;
	public const UIInput.Validation Float = 2;
	public const UIInput.Validation Alphanumeric = 3;
	public const UIInput.Validation Username = 4;
	public const UIInput.Validation Name = 5;
	public const UIInput.Validation Filename = 6;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum KeyboardType // TypeDefIndex: 41782
{

	// Fields
	public int value__; // 0x0
	public const UIInput.KeyboardType Default = 0;
	public const UIInput.KeyboardType ASCIICapable = 1;
	public const UIInput.KeyboardType NumbersAndPunctuation = 2;
	public const UIInput.KeyboardType URL = 3;
	public const UIInput.KeyboardType NumberPad = 4;
	public const UIInput.KeyboardType PhonePad = 5;
	public const UIInput.KeyboardType NamePhonePad = 6;
	public const UIInput.KeyboardType EmailAddress = 7;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum OnReturnKey // TypeDefIndex: 41783
{

	// Fields
	public int value__; // 0x0
	public const UIInput.OnReturnKey Default = 0;
	public const UIInput.OnReturnKey Submit = 1;
	public const UIInput.OnReturnKey NewLine = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnValidate : MulticastDelegate // TypeDefIndex: 41784
{

	// Methods

	// RVA: 0x1529314 Offset: 0x1529314 VA: 0x1529314
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x15293D0 Offset: 0x15293D0 VA: 0x15293D0 Slot: 13
	public virtual char Invoke(string text, int charIndex, char addedChar);

	// RVA: 0x15293E4 Offset: 0x15293E4 VA: 0x15293E4 Slot: 14
	public virtual IAsyncResult BeginInvoke(string text, int charIndex, char addedChar, AsyncCallback callback, object object);

	// RVA: 0x15294D8 Offset: 0x15294D8 VA: 0x15294D8 Slot: 15
	public virtual char EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnGetFocus : MulticastDelegate // TypeDefIndex: 41785
{

	// Methods

	// RVA: 0x152955C Offset: 0x152955C VA: 0x152955C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x15295FC Offset: 0x15295FC VA: 0x15295FC Slot: 13
	public virtual void Invoke();

	// RVA: 0x1529610 Offset: 0x1529610 VA: 0x1529610 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1529668 Offset: 0x1529668 VA: 0x1529668 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnLostFocus : MulticastDelegate // TypeDefIndex: 41786
{

	// Methods

	// RVA: 0x15296CC Offset: 0x15296CC VA: 0x15296CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x152976C Offset: 0x152976C VA: 0x152976C Slot: 13
	public virtual void Invoke();

	// RVA: 0x1529780 Offset: 0x1529780 VA: 0x1529780 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x15297D8 Offset: 0x15297D8 VA: 0x15297D8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnUGCProcess : MulticastDelegate // TypeDefIndex: 41787
{

	// Methods

	// RVA: 0x1529864 Offset: 0x1529864 VA: 0x1529864
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1529918 Offset: 0x1529918 VA: 0x1529918 Slot: 13
	public virtual void Invoke(ref int mDrawStart);

	// RVA: 0x152992C Offset: 0x152992C VA: 0x152992C Slot: 14
	public virtual IAsyncResult BeginInvoke(ref int mDrawStart, AsyncCallback callback, object object);

	// RVA: 0x15299E8 Offset: 0x15299E8 VA: 0x15299E8 Slot: 15
	public virtual void EndInvoke(ref int mDrawStart, IAsyncResult result);
}
