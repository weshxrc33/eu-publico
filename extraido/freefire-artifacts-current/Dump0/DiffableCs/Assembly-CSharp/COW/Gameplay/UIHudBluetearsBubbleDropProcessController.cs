// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class UIHudBluetearsBubbleDropProcessController : UIBaseController, IGameMissionTopEventUI, IGameMissionCountdownUI // TypeDefIndex: 32748
{

	// Fields
	private UIHudBluetearsBubbleDropProcessView m_View; // 0xB0
	private List<UIHudBluetearsBubbleDropProcessController.DropProcessTimeRange> m_DropTimeRanges; // 0xB8
	private List<UIHudBluetearsBubbleDropProcessIcon> m_IconLst; // 0xC0
	private List<int> m_DropTimes; // 0xC8
	private float m_DropWaitTime; // 0xD0
	private StringBuilder m_Timer; // 0xD8
	private int m_CurLeftTime; // 0xE0
	private float m_UpdateIntervalElapsedTime; // 0xE4

	// Properties
	public bool HasCountdown { get; }

	// Methods

	// RVA: 0x56FE1A8 Offset: 0x56FE1A8 VA: 0x56FE1A8 Slot: 58
	public bool get_HasCountdown() { }

	// RVA: 0x56FE294 Offset: 0x56FE294 VA: 0x56FE294
	public static ResourceID GetResourceID() { }

	// RVA: 0x56FE340 Offset: 0x56FE340 VA: 0x56FE340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x56FE698 Offset: 0x56FE698 VA: 0x56FE698 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x56FED0C Offset: 0x56FED0C VA: 0x56FED0C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x56FE70C Offset: 0x56FE70C VA: 0x56FE70C
	private void InitIconLst() { }

	// RVA: 0x56FED78 Offset: 0x56FED78 VA: 0x56FED78
	private void OnSyncDropProcess() { }

	// RVA: 0x56FEB8C Offset: 0x56FEB8C VA: 0x56FEB8C
	private void UpdateUIView() { }

	// RVA: 0x56FEDD8 Offset: 0x56FEDD8 VA: 0x56FEDD8
	private void UpdateTimeProcess(float curServerTime) { }

	// RVA: 0x56FF274 Offset: 0x56FF274 VA: 0x56FF274
	private void UpdateTimeLabel(int timeLeft) { }

	// RVA: 0x56FF0A8 Offset: 0x56FF0A8 VA: 0x56FF0A8
	private float CalProgress(float curServerTime) { }

	// RVA: 0x56FF430 Offset: 0x56FF430 VA: 0x56FF430
	private void Update() { }

	// RVA: 0x56FF520 Offset: 0x56FF520 VA: 0x56FF520
	private void UpdateByInterval(float deltaTime) { }

	// RVA: 0x56FF5C8 Offset: 0x56FF5C8 VA: 0x56FF5C8 Slot: 57
	private void IGameMissionTopEventUI.InitDataOnOpenFromGameMissionUI(object data) { }

	// RVA: 0x56FF630 Offset: 0x56FF630 VA: 0x56FF630 Slot: 56
	private float IGameMissionTopEventUI.NeedHeight() { }

	// RVA: 0x56FF6A4 Offset: 0x56FF6A4 VA: 0x56FF6A4
	public void .ctor() { }

	// RVA: 0x56FF72C Offset: 0x56FF72C VA: 0x56FF72C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x56FF734 Offset: 0x56FF734 VA: 0x56FF734
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x56FF73C Offset: 0x56FF73C VA: 0x56FF73C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DropProcessTimeRange // TypeDefIndex: 32747
{

	// Fields
	public float Start; // 0x10
	public float End; // 0x14

	// Methods

	// RVA: 0x56FF744 Offset: 0x56FF744 VA: 0x56FF744
	public void .ctor(float start, float end) { }
}
