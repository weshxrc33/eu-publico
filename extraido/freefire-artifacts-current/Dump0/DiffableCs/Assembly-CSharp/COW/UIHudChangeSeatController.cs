// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudChangeSeatController : UIBaseController // TypeDefIndex: 21217
{

	// Fields
	private UIHudChangeSeatView m_View; // 0xB0
	private UIHudChangeSeatController.EButtonStage m_CurrentStage; // 0xB8
	private byte m_PendingRequestID; // 0xBC
	private UIHudChangeSeatController.CDData[] m_CDData; // 0xC0
	private uint m_SeatIDOnReq; // 0xC8
	private const uint SEAT_ID_BIAS = 1;
	private uint m_CDTweenDelay; // 0xCC

	// Methods

	// RVA: 0x3465CA0 Offset: 0x3465CA0 VA: 0x3465CA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3465D4C Offset: 0x3465D4C VA: 0x3465D4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34664B8 Offset: 0x34664B8 VA: 0x34664B8
	private void OnConfirmClick() { }

	// RVA: 0x3466930 Offset: 0x3466930 VA: 0x3466930 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3466B9C Offset: 0x3466B9C VA: 0x3466B9C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3466DA4 Offset: 0x3466DA4 VA: 0x3466DA4
	private void Update() { }

	// RVA: 0x3466C58 Offset: 0x3466C58 VA: 0x3466C58
	private void RefreshCD(UIHudChangeSeatController.CDData currentCDData) { }

	// RVA: 0x3466E28 Offset: 0x3466E28 VA: 0x3466E28
	private void OnCannonStateChanged(bool flag) { }

	// RVA: 0x3466F60 Offset: 0x3466F60 VA: 0x3466F60
	private void OnGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x3467188 Offset: 0x3467188 VA: 0x3467188
	private void OnAskChangeSeat(byte value) { }

	// RVA: 0x3466530 Offset: 0x3466530 VA: 0x3466530
	private void OnBtnChangeSeat() { }

	// RVA: 0x34673D0 Offset: 0x34673D0 VA: 0x34673D0
	private void ChangeStage(UIHudChangeSeatController.EButtonStage newStage) { }

	// RVA: 0x34675D8 Offset: 0x34675D8 VA: 0x34675D8
	private void ShowCDTimeTween() { }

	// RVA: 0x34663BC Offset: 0x34663BC VA: 0x34663BC
	private void HideCDTimeTween() { }

	// RVA: 0x3467768 Offset: 0x3467768 VA: 0x3467768
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3467814 Offset: 0x3467814 VA: 0x3467814
	private void <OnUIInit>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x3467980 Offset: 0x3467980 VA: 0x3467980
	private void <OnUIInit>b__9_1() { }

	// RVA: 0x3467988 Offset: 0x3467988 VA: 0x3467988
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3467990 Offset: 0x3467990 VA: 0x3467990
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3467998 Offset: 0x3467998 VA: 0x3467998
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EButtonStage // TypeDefIndex: 21215
{

	// Fields
	public int value__; // 0x0
	public const UIHudChangeSeatController.EButtonStage Reqeust = 0;
	public const UIHudChangeSeatController.EButtonStage Confirmation = 1;
	public const UIHudChangeSeatController.EButtonStage NB = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CDData // TypeDefIndex: 21216
{

	// Fields
	public UIHudChangeSeatController.EButtonStage Stage; // 0x10
	public bool IsInCD; // 0x14
	public float EndCDGameTime; // 0x18
	public float Duration; // 0x1C
	public UIProgressBar ProgressBar; // 0x20
	public Action CDFinished; // 0x28

	// Methods

	// RVA: 0x346646C Offset: 0x346646C VA: 0x346646C
	public void .ctor(UIHudChangeSeatController.EButtonStage stage, UIProgressBar progressBar) { }

	// RVA: 0x3467558 Offset: 0x3467558 VA: 0x3467558
	public bool IsButtonEnable() { }
}
