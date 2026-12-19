// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICountDownController : UIBaseController // TypeDefIndex: 20274
{

	// Fields
	private List<string> m_IconList; // 0xB0
	private UICountDownView m_View; // 0xB8
	private UILabel m_UILabel; // 0xC0
	private Action m_CountDownIconClickHandler; // 0xC8

	// Methods

	// RVA: 0x2FD1EF8 Offset: 0x2FD1EF8 VA: 0x2FD1EF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FD1FA4 Offset: 0x2FD1FA4 VA: 0x2FD1FA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FD224C Offset: 0x2FD224C VA: 0x2FD224C
	public void SetIconShow(bool show) { }

	[Obsolete("This method is deprecated, please use RefreshCountDownNew instead.")]
	// RVA: 0x2FD22CC Offset: 0x2FD22CC VA: 0x2FD22CC
	public void RefreshCountDown(ulong end, string prefix = "", string suffix = "", bool formated = true, OnStarted onStarted, OnFinished onFinished, bool isStarted = true, bool shortDisplay = true) { }

	// RVA: 0x2FD24C0 Offset: 0x2FD24C0 VA: 0x2FD24C0
	public void RefreshCountDownNew(ulong end, string prefix = "", string suffix = "", bool formated = true, OnStarted onStarted, OnFinished onFinished, bool isStarted = true, bool shortDisplay = true) { }

	// RVA: 0x2FD26B8 Offset: 0x2FD26B8 VA: 0x2FD26B8
	public void SetIconStyle(UICountDownController.EIconType iconType) { }

	// RVA: 0x2FD27AC Offset: 0x2FD27AC VA: 0x2FD27AC
	public void SetStyle(UICountDownController.AlignmentType alignmentType = 0, UICountDownController.EIconType iconType = 0, UILabel.Effect labelStyle = 1, bool applyGradient = false, uint gradientTop = 16777215, uint gradientBottom = 0) { }

	// RVA: 0x2FD2D04 Offset: 0x2FD2D04 VA: 0x2FD2D04
	public void SetFontSize(int size) { }

	// RVA: 0x2FD2D70 Offset: 0x2FD2D70 VA: 0x2FD2D70
	public void SetColor(Color color) { }

	// RVA: 0x2FD2C98 Offset: 0x2FD2C98 VA: 0x2FD2C98
	public void SetLabelEffect(UILabel.Effect effectStyle) { }

	// RVA: 0x2FD2E40 Offset: 0x2FD2E40 VA: 0x2FD2E40
	public void SetLabelEffectColor(uint color, Vector2 effectSize) { }

	// RVA: 0x2FD2EF8 Offset: 0x2FD2EF8 VA: 0x2FD2EF8
	public void ShowCountDownBg(bool value) { }

	// RVA: 0x2FD2FD0 Offset: 0x2FD2FD0 VA: 0x2FD2FD0
	public void ShowCountDownBar(bool value) { }

	// RVA: 0x2FD3094 Offset: 0x2FD3094 VA: 0x2FD3094
	public void SetLabelText(string text) { }

	// RVA: 0x2FD3110 Offset: 0x2FD3110 VA: 0x2FD3110
	public void SetLabel(string value) { }

	// RVA: 0x2FD317C Offset: 0x2FD317C VA: 0x2FD317C
	public UILabel GetLabel() { }

	// RVA: 0x2FD31DC Offset: 0x2FD31DC VA: 0x2FD31DC
	public void Cancel() { }

	// RVA: 0x2FD324C Offset: 0x2FD324C VA: 0x2FD324C
	public void SetCountDownIconClickCallback(Action callback) { }

	// RVA: 0x2FD3368 Offset: 0x2FD3368 VA: 0x2FD3368
	private void OnCountDownIconClick() { }

	// RVA: 0x2FD33E4 Offset: 0x2FD33E4 VA: 0x2FD33E4
	public void SetDepth(int depth) { }

	// RVA: 0x2FD347C Offset: 0x2FD347C VA: 0x2FD347C
	public void ChangeParentWidgetWidth(int widget) { }

	// RVA: 0x2FD34F0 Offset: 0x2FD34F0 VA: 0x2FD34F0
	public void .ctor() { }

	// RVA: 0x2FD3750 Offset: 0x2FD3750 VA: 0x2FD3750
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AlignmentType // TypeDefIndex: 20272
{

	// Fields
	public int value__; // 0x0
	public const UICountDownController.AlignmentType LEFT = 0;
	public const UICountDownController.AlignmentType CENTER = 1;
	public const UICountDownController.AlignmentType RIGHT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIconType // TypeDefIndex: 20273
{

	// Fields
	public int value__; // 0x0
	public const UICountDownController.EIconType TIME1 = 0;
	public const UICountDownController.EIconType TIME2 = 1;
	public const UICountDownController.EIconType Lock = 2;
}
