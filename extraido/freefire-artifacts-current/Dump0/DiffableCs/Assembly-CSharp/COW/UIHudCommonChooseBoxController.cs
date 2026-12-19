// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCommonChooseBoxController : UIPopupWindowController // TypeDefIndex: 21247
{

	// Fields
	private UIHudCommonChooseBoxView m_View; // 0xF0
	private UIHudCommonChooseBoxController.OnBtnClicked m_OnAcceptBtnClicked; // 0xF8
	private UIHudCommonChooseBoxController.OnBtnClicked m_OnRejectBtnClicked; // 0x100
	private UIHudCommonChooseBoxController.OnBtnClicked m_OnCountDownEnd; // 0x108
	private UIHudCommonChooseBoxController.OnBtnClicked m_OnToggleChange; // 0x110
	private uint m_CountDownDelayCall; // 0x118
	private float m_CountDownTime; // 0x11C
	private float m_CD; // 0x120
	private CommonChooseBoxData m_Data; // 0x128

	// Properties
	public CommonChooseBoxData Data { get; }

	// Methods

	// RVA: 0x347BC44 Offset: 0x347BC44 VA: 0x347BC44
	public CommonChooseBoxData get_Data() { }

	// RVA: 0x347BC9C Offset: 0x347BC9C VA: 0x347BC9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x347BD48 Offset: 0x347BD48 VA: 0x347BD48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x347C030 Offset: 0x347C030 VA: 0x347C030 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x347C0FC Offset: 0x347C0FC VA: 0x347C0FC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x347C15C Offset: 0x347C15C VA: 0x347C15C
	private void OnAcceptBtnClicked() { }

	// RVA: 0x347C1DC Offset: 0x347C1DC VA: 0x347C1DC
	private void OnRejectBtnClicked() { }

	// RVA: 0x347C25C Offset: 0x347C25C VA: 0x347C25C
	private void OnClickToggle() { }

	// RVA: 0x347C2DC Offset: 0x347C2DC VA: 0x347C2DC
	private void Update() { }

	// RVA: 0x347C3E0 Offset: 0x347C3E0 VA: 0x347C3E0
	private string GetTimeString() { }

	// RVA: 0x347C494 Offset: 0x347C494 VA: 0x347C494
	private void RefreshCountTime(float countDownTime) { }

	// RVA: 0x347C62C Offset: 0x347C62C VA: 0x347C62C
	private void UpdateAnchors() { }

	// RVA: 0x347C6B0 Offset: 0x347C6B0 VA: 0x347C6B0
	public bool IsIgnoreToggleSelected() { }

	// RVA: 0x347C718 Offset: 0x347C718 VA: 0x347C718
	public void SetMaskActive(bool isActive) { }

	// RVA: 0x347C78C Offset: 0x347C78C VA: 0x347C78C
	public void SetUIData(string title, CommonChooseBoxData data, bool needChooseBtns = true, float countDownTime = 0, bool needIgnoreToggle = false, string ignoreLabel = "", UIHudCommonChooseBoxController.OnBtnClicked acceptBtnClick, UIHudCommonChooseBoxController.OnBtnClicked rejectBtnClick, UIHudCommonChooseBoxController.OnBtnClicked onCountDownEnd, UIHudCommonChooseBoxController.OnBtnClicked onToggleChange) { }

	// RVA: 0x347D724 Offset: 0x347D724 VA: 0x347D724
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x347D72C Offset: 0x347D72C VA: 0x347D72C
	private void <RefreshCountTime>b__21_0() { }

	// RVA: 0x347D768 Offset: 0x347D768 VA: 0x347D768
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x347D770 Offset: 0x347D770 VA: 0x347D770
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x347D778 Offset: 0x347D778 VA: 0x347D778
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnBtnClicked : MulticastDelegate // TypeDefIndex: 21246
{

	// Methods

	// RVA: 0x347D9F8 Offset: 0x347D9F8 VA: 0x347D9F8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x347DB1C Offset: 0x347DB1C VA: 0x347DB1C Slot: 13
	public virtual void Invoke(UIHudCommonChooseBoxController ctrl);

	// RVA: 0x347DB30 Offset: 0x347DB30 VA: 0x347DB30 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIHudCommonChooseBoxController ctrl, AsyncCallback callback, object object);

	// RVA: 0x347DB80 Offset: 0x347DB80 VA: 0x347DB80 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
