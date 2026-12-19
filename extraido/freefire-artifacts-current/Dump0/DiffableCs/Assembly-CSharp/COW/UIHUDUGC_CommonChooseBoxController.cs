// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_CommonChooseBoxController : UIPopupWindowController // TypeDefIndex: 19567
{

	// Fields
	private UIHUDUGC_CommonChooseBoxView m_View; // 0xF0
	private UIHUDUGC_CommonChooseBoxController.OnBtnClicked m_OnAcceptBtnClicked; // 0xF8
	private UIHUDUGC_CommonChooseBoxController.OnBtnClicked m_OnRejectBtnClicked; // 0x100
	private UIHUDUGC_CommonChooseBoxController.OnBtnClicked m_OnCountDownEnd; // 0x108
	private UIHUDUGC_CommonChooseBoxController.OnBtnClicked m_OnToggleChange; // 0x110
	private uint m_CountDownDelayCall; // 0x118
	private float m_CountDownTime; // 0x11C
	private float m_CD; // 0x120
	private CommonChooseBoxData m_Data; // 0x128

	// Properties
	public CommonChooseBoxData Data { get; }

	// Methods

	// RVA: 0x2C3E324 Offset: 0x2C3E324 VA: 0x2C3E324
	public CommonChooseBoxData get_Data() { }

	// RVA: 0x2C3E37C Offset: 0x2C3E37C VA: 0x2C3E37C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C3E428 Offset: 0x2C3E428 VA: 0x2C3E428 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C3E710 Offset: 0x2C3E710 VA: 0x2C3E710 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C3E7DC Offset: 0x2C3E7DC VA: 0x2C3E7DC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2C3E83C Offset: 0x2C3E83C VA: 0x2C3E83C
	private void OnAcceptBtnClicked() { }

	// RVA: 0x2C3E8BC Offset: 0x2C3E8BC VA: 0x2C3E8BC
	private void OnRejectBtnClicked() { }

	// RVA: 0x2C3E93C Offset: 0x2C3E93C VA: 0x2C3E93C
	private void OnClickToggle() { }

	// RVA: 0x2C3E9BC Offset: 0x2C3E9BC VA: 0x2C3E9BC
	private void Update() { }

	// RVA: 0x2C3EAC0 Offset: 0x2C3EAC0 VA: 0x2C3EAC0
	private string GetTimeString() { }

	// RVA: 0x2C3EB74 Offset: 0x2C3EB74 VA: 0x2C3EB74
	private void RefreshCountTime(float countDownTime) { }

	// RVA: 0x2C3ED0C Offset: 0x2C3ED0C VA: 0x2C3ED0C
	private void UpdateAnchors() { }

	// RVA: 0x2C3ED90 Offset: 0x2C3ED90 VA: 0x2C3ED90
	public bool IsIgnoreToggleSelected() { }

	// RVA: 0x2C3EDF8 Offset: 0x2C3EDF8 VA: 0x2C3EDF8
	public void SetMaskActive(bool isActive) { }

	// RVA: 0x2C3EE6C Offset: 0x2C3EE6C VA: 0x2C3EE6C
	public void SetUIData(string title, CommonChooseBoxData data, bool needChooseBtns = true, float countDownTime = 0, bool needIgnoreToggle = false, string ignoreLabel = "", UIHUDUGC_CommonChooseBoxController.OnBtnClicked acceptBtnClick, UIHUDUGC_CommonChooseBoxController.OnBtnClicked rejectBtnClick, UIHUDUGC_CommonChooseBoxController.OnBtnClicked onCountDownEnd, UIHUDUGC_CommonChooseBoxController.OnBtnClicked onToggleChange) { }

	// RVA: 0x2C3FDB4 Offset: 0x2C3FDB4 VA: 0x2C3FDB4 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x2C3FE7C Offset: 0x2C3FE7C VA: 0x2C3FE7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C3FE84 Offset: 0x2C3FE84 VA: 0x2C3FE84
	private void <RefreshCountTime>b__21_0() { }

	// RVA: 0x2C3FEC0 Offset: 0x2C3FEC0 VA: 0x2C3FEC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C3FEC8 Offset: 0x2C3FEC8 VA: 0x2C3FEC8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2C3FED0 Offset: 0x2C3FED0 VA: 0x2C3FED0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2C3FED8 Offset: 0x2C3FED8 VA: 0x2C3FED8
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnBtnClicked : MulticastDelegate // TypeDefIndex: 19566
{

	// Methods

	// RVA: 0x2C40158 Offset: 0x2C40158 VA: 0x2C40158
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2C4027C Offset: 0x2C4027C VA: 0x2C4027C Slot: 13
	public virtual void Invoke(UIHUDUGC_CommonChooseBoxController ctrl);

	// RVA: 0x2C40290 Offset: 0x2C40290 VA: 0x2C40290 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIHUDUGC_CommonChooseBoxController ctrl, AsyncCallback callback, object object);

	// RVA: 0x2C402E0 Offset: 0x2C402E0 VA: 0x2C402E0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
