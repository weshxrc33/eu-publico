// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPopupMessageBoxController : UIPopupSpecialWindowController // TypeDefIndex: 22999
{

	// Fields
	private UIPopupMessageBoxView m_View; // 0xF0
	protected UIPopupMessageBoxController.EButtonStyle m_ButtonStyle; // 0xF8
	protected bool m_NoCloseButton; // 0xFC
	protected Action m_OnOK; // 0x100
	protected Action m_OnCancel; // 0x108
	protected Action m_OnClose; // 0x110
	protected Action m_OnBeforeForceClose; // 0x118
	private float m_DuraTime; // 0x120
	private bool m_IsRetry; // 0x124
	private uint m_LastTime; // 0x128
	private int m_DelayTime; // 0x12C
	private uint m_DelayCallTid; // 0x130
	private string m_OkTextKey; // 0x138
	private int m_DelayShowOK; // 0x140

	// Methods

	// RVA: 0x3D65854 Offset: 0x3D65854 VA: 0x3D65854
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D65900 Offset: 0x3D65900 VA: 0x3D65900 Slot: 14
	protected override void Awake() { }

	// RVA: 0x3D65970 Offset: 0x3D65970 VA: 0x3D65970 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D65F04 Offset: 0x3D65F04 VA: 0x3D65F04 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D660BC Offset: 0x3D660BC VA: 0x3D660BC Slot: 65
	public override void BeforeForceClose() { }

	// RVA: 0x3D65CEC Offset: 0x3D65CEC VA: 0x3D65CEC
	private void SetBGAlpha() { }

	// RVA: 0x3D66148 Offset: 0x3D66148 VA: 0x3D66148
	public void ShowStandardMessageBox(string info, UIPopupMessageBoxController.EStandardMessageBoxType mbType, Action onOK, Action onCancel, UIPopupMessageBoxController.EButtonStyle buttonStyle = 1, bool isColorfulInfo = false, string note = "", Transform par, string okTextKey = "", Func<bool> confirmDelayCallFunc, Action onBeforeForceClose, string cancelTextKey = "", Action onClose) { }

	// RVA: 0x3D66E94 Offset: 0x3D66E94 VA: 0x3D66E94
	protected void ActivateDelayExit() { }

	// RVA: 0x3D67024 Offset: 0x3D67024 VA: 0x3D67024
	protected void UpdateDelayExitView() { }

	[IDTag(1)]
	// RVA: 0x3D672B4 Offset: 0x3D672B4 VA: 0x3D672B4
	public void ShowMessageBox(string title, string info, UIPopupMessageBoxController.EButtonStyle buttonStyle = 2, Action onOK, Action onCancel, bool isColorfulInfo = false) { }

	[IDTag(0)]
	// RVA: 0x3D67594 Offset: 0x3D67594 VA: 0x3D67594
	public void ShowMessageBox(UIPopupMessageBoxController.MessageBoxInfo info) { }

	// RVA: 0x3D67854 Offset: 0x3D67854 VA: 0x3D67854
	public void SetRetryStatus(uint time) { }

	// RVA: 0x3D67944 Offset: 0x3D67944 VA: 0x3D67944
	private void UpdateRetryStatus(uint time) { }

	// RVA: 0x3D67B3C Offset: 0x3D67B3C VA: 0x3D67B3C
	private void Update() { }

	// RVA: 0x3D67BFC Offset: 0x3D67BFC VA: 0x3D67BFC
	private void OnBtnOKClick() { }

	// RVA: 0x3D67CA4 Offset: 0x3D67CA4 VA: 0x3D67CA4
	protected void OnBtnCancelClick() { }

	// RVA: 0x3D66BEC Offset: 0x3D66BEC VA: 0x3D66BEC
	protected void UpdateView() { }

	// RVA: 0x3D67D4C Offset: 0x3D67D4C VA: 0x3D67D4C Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3D67E04 Offset: 0x3D67E04 VA: 0x3D67E04 Slot: 79
	public override void OnEnterButtonClick() { }

	// RVA: 0x3D67E84 Offset: 0x3D67E84 VA: 0x3D67E84
	public void SetPopupMessageInfo(string message) { }

	// RVA: 0x3D67F18 Offset: 0x3D67F18 VA: 0x3D67F18 Slot: 39
	public override void Show() { }

	// RVA: 0x3D68040 Offset: 0x3D68040 VA: 0x3D68040
	public void SetOfflineTipsVisible(bool visible) { }

	// RVA: 0x3D680BC Offset: 0x3D680BC VA: 0x3D680BC
	public void OpenOfflinePlayTips(Action onOfflinePlayClick) { }

	// RVA: 0x3D681D8 Offset: 0x3D681D8 VA: 0x3D681D8
	public void SetTipContainerVisible(bool visible) { }

	// RVA: 0x3D68254 Offset: 0x3D68254 VA: 0x3D68254
	public void OpenWorkshopReportTip(Action onFeedbackClick) { }

	// RVA: 0x3D6836C Offset: 0x3D6836C VA: 0x3D6836C
	public void .ctor() { }

	// RVA: 0x3D68404 Offset: 0x3D68404 VA: 0x3D68404
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x3D6840C Offset: 0x3D6840C VA: 0x3D6840C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D68414 Offset: 0x3D68414 VA: 0x3D68414
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D6841C Offset: 0x3D6841C VA: 0x3D6841C
	public void <>iFixBaseProxy_BeforeForceClose() { }

	// RVA: 0x3D68424 Offset: 0x3D68424 VA: 0x3D68424
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x3D6842C Offset: 0x3D6842C VA: 0x3D6842C
	public void <>iFixBaseProxy_OnEnterButtonClick() { }

	// RVA: 0x3D68434 Offset: 0x3D68434 VA: 0x3D68434
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EButtonStyle // TypeDefIndex: 22996
{

	// Fields
	public int value__; // 0x0
	public const UIPopupMessageBoxController.EButtonStyle None = 0;
	public const UIPopupMessageBoxController.EButtonStyle OKOnly = 1;
	public const UIPopupMessageBoxController.EButtonStyle OKCancel = 2;
	public const UIPopupMessageBoxController.EButtonStyle OKClose = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStandardMessageBoxType // TypeDefIndex: 22997
{

	// Fields
	public int value__; // 0x0
	public const UIPopupMessageBoxController.EStandardMessageBoxType Info = 0;
	public const UIPopupMessageBoxController.EStandardMessageBoxType Suggestion = 1;
	public const UIPopupMessageBoxController.EStandardMessageBoxType Warning = 2;
	public const UIPopupMessageBoxController.EStandardMessageBoxType Error = 3;
	public const UIPopupMessageBoxController.EStandardMessageBoxType Hint = 4;
	public const UIPopupMessageBoxController.EStandardMessageBoxType Exception = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MessageBoxInfo // TypeDefIndex: 22998
{

	// Fields
	public string Title; // 0x10
	public string Info; // 0x18
	public string OKText; // 0x20
	public string CancelText; // 0x28
	public UIPopupMessageBoxController.EButtonStyle ButtonStyle; // 0x30
	public Action OnOK; // 0x38
	public Action OnCancel; // 0x40
	public Action OnClose; // 0x48
	public bool NoCloseButton; // 0x50
	public string note; // 0x58
	public int DelayShowOK; // 0x60

	// Methods

	// RVA: 0x3D6843C Offset: 0x3D6843C VA: 0x3D6843C
	public void .ctor() { }
}
