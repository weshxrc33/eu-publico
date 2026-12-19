// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISecondConfirmContoller : UIPopupWindowController // TypeDefIndex: 23455
{

	// Fields
	protected UISecondConfirmView m_View; // 0xF0
	private List<BaseItemInfo> m_Items; // 0xF8
	private string m_OneText; // 0x100
	private string m_CheckBoxText; // 0x108
	private string m_SpriteName; // 0x110
	private string m_SpriteLabelText; // 0x118
	private bool m_ForceFullScreen; // 0x120
	private Action m_ConfirmAction; // 0x128
	private Action m_CancelAction; // 0x130
	private Action m_OnDestroyAction; // 0x138
	private Action<bool> m_CheckBoxSelectedAction; // 0x140
	protected bool m_AutoCloseOnConfirm; // 0x148
	private bool m_CloseEnabled; // 0x149
	private List<ResourceID> m_IconResList; // 0x150
	private ulong m_EndTime; // 0x158
	private uint m_DelayCall; // 0x160
	private string m_CountDownLabelFormat; // 0x168
	private Action m_OnCountDownFinished; // 0x170

	// Methods

	// RVA: 0x3FC8C80 Offset: 0x3FC8C80 VA: 0x3FC8C80
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FC8D2C Offset: 0x3FC8D2C VA: 0x3FC8D2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FC9080 Offset: 0x3FC9080 VA: 0x3FC9080 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FC927C Offset: 0x3FC927C VA: 0x3FC927C
	private void OnAssetRefresh() { }

	// RVA: 0x3FC92E0 Offset: 0x3FC92E0 VA: 0x3FC92E0
	protected void OnCancelClick() { }

	// RVA: 0x3FC935C Offset: 0x3FC935C VA: 0x3FC935C Slot: 78
	protected virtual void OnConfirmClick() { }

	// RVA: 0x3FC9400 Offset: 0x3FC9400 VA: 0x3FC9400
	private void OnCheckBoxClick() { }

	// RVA: 0x3FC9498 Offset: 0x3FC9498 VA: 0x3FC9498
	public void SetData(UISecondConfirmContoller.Style style, List<BaseItemInfo> goods, string oneText = "", string CheckBoxText = "", bool autoCheck = false, bool forceFullScreen = false, string spriteLabelText = "", string strSpriteRes = "", List<ResourceID> iconResList) { }

	// RVA: 0x3FC9754 Offset: 0x3FC9754 VA: 0x3FC9754
	private void CreateIconGoodss() { }

	// RVA: 0x3FC9988 Offset: 0x3FC9988 VA: 0x3FC9988
	private void CreateTextGoods() { }

	// RVA: 0x3FCA1B4 Offset: 0x3FCA1B4 VA: 0x3FCA1B4
	private void CreateTextWithIconGoods() { }

	// RVA: 0x3FC9D30 Offset: 0x3FC9D30 VA: 0x3FC9D30
	private void CreateOneText() { }

	// RVA: 0x3FC9E74 Offset: 0x3FC9E74 VA: 0x3FC9E74
	private void CreateCheckBoxText(bool autoCheck = false) { }

	// RVA: 0x3FCA024 Offset: 0x3FCA024 VA: 0x3FCA024
	private void CreateSpriteLabel() { }

	// RVA: 0x3FCA8A0 Offset: 0x3FCA8A0 VA: 0x3FCA8A0
	public bool IsCheckBoxSelected() { }

	// RVA: 0x3FCA908 Offset: 0x3FCA908 VA: 0x3FCA908
	public void RefreshSLLabel(string text) { }

	// RVA: 0x3FCA984 Offset: 0x3FCA984 VA: 0x3FCA984
	public void SetTitle(string title) { }

	// RVA: 0x3FCA9F0 Offset: 0x3FCA9F0 VA: 0x3FCA9F0
	public void SetConfirmBtnText(string text) { }

	// RVA: 0x3FCAA64 Offset: 0x3FCAA64 VA: 0x3FCAA64
	public void SetCancelBtnText(string text) { }

	// RVA: 0x3FCAAD8 Offset: 0x3FCAAD8 VA: 0x3FCAAD8
	public void SetConfirmBtnTextWithCountDownAction(string format, int duration, Action onCountDownFinish) { }

	// RVA: 0x3FCAC64 Offset: 0x3FCAC64 VA: 0x3FCAC64
	private void CountDown() { }

	// RVA: 0x3FC91C0 Offset: 0x3FC91C0 VA: 0x3FC91C0
	private void CancelCountDown() { }

	// RVA: 0x3FCADAC Offset: 0x3FCADAC VA: 0x3FCADAC
	public void SetConfirmText(string text) { }

	// RVA: 0x3FCAE20 Offset: 0x3FCAE20 VA: 0x3FCAE20
	public void ShowCancelButton() { }

	// RVA: 0x3FCAE98 Offset: 0x3FCAE98 VA: 0x3FCAE98
	public void SetConfirmCallback(Action action) { }

	// RVA: 0x3FCAF00 Offset: 0x3FCAF00 VA: 0x3FCAF00
	public void SetAutoCloseOnConfirm(bool autoClose) { }

	// RVA: 0x3FCAF68 Offset: 0x3FCAF68 VA: 0x3FCAF68
	public void SetCloseEnabled(bool enabled) { }

	// RVA: 0x3FCAFE8 Offset: 0x3FCAFE8 VA: 0x3FCAFE8 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3FCB068 Offset: 0x3FCB068 VA: 0x3FCB068
	public void SetCancelCallback(Action action) { }

	// RVA: 0x3FCB0D0 Offset: 0x3FCB0D0 VA: 0x3FCB0D0
	public void SetCloseCallback(EventDelegate.Callback action) { }

	// RVA: 0x3FCB1B8 Offset: 0x3FCB1B8 VA: 0x3FCB1B8
	public void SetOnDestroyCallback(Action action) { }

	// RVA: 0x3FCB220 Offset: 0x3FCB220 VA: 0x3FCB220
	public void SetCheckboxCallback(Action<bool> action) { }

	// RVA: 0x3FCB290 Offset: 0x3FCB290 VA: 0x3FCB290 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x3FCB398 Offset: 0x3FCB398 VA: 0x3FCB398
	public void .ctor() { }

	// RVA: 0x3FCB3A8 Offset: 0x3FCB3A8 VA: 0x3FCB3A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FCB3B0 Offset: 0x3FCB3B0 VA: 0x3FCB3B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3FCB3B8 Offset: 0x3FCB3B8 VA: 0x3FCB3B8
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x3FCB3C0 Offset: 0x3FCB3C0 VA: 0x3FCB3C0
	public void <>iFixBaseProxy_EnterByReturn() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Style // TypeDefIndex: 23454
{

	// Fields
	public int value__; // 0x0
	public const UISecondConfirmContoller.Style IconGoods = 0;
	public const UISecondConfirmContoller.Style TextGoods = 1;
	public const UISecondConfirmContoller.Style OneText = 2;
	public const UISecondConfirmContoller.Style CheckBoxText = 3;
	public const UISecondConfirmContoller.Style SpriteLabel = 4;
	public const UISecondConfirmContoller.Style TextWithIconGoods = 5;
}
