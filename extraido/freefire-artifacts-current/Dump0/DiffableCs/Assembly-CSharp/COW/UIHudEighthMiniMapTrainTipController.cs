// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudEighthMiniMapTrainTipController : UIBaseController // TypeDefIndex: 16602
{

	// Fields
	private UIHudEighthMiniMapTrainTipView m_View; // 0xB0
	private float TrainAppearTime; // 0xB8
	private float TrainWaitTime; // 0xBC
	private float m_CenterOneWaveProgressPercent; // 0xC0
	private List<float> m_AllWaveArrivedTimeList; // 0xC8
	private List<float> m_AllWaveLeaveTimeList; // 0xD0
	private UITimeLabelHelper m_LeftTimeHelper; // 0xD8
	private int m_LastPassedWaveIndex; // 0xE0
	private int m_CurDetailShowWaveIndex; // 0xE4
	private UIHudEighthMiniMapTrainTipController.EWaveState m_CurDetailShowWaveState; // 0xE8
	private uint m_DelayHideTicket; // 0xEC

	// Methods

	// RVA: 0x1E52E88 Offset: 0x1E52E88 VA: 0x1E52E88
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E52F34 Offset: 0x1E52F34 VA: 0x1E52F34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E530B0 Offset: 0x1E530B0 VA: 0x1E530B0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1E531C0 Offset: 0x1E531C0 VA: 0x1E531C0
	public void SetShowData(float curServerTime, List<int> allWaveArrivedTime) { }

	// RVA: 0x1E5366C Offset: 0x1E5366C VA: 0x1E5366C
	private void UpdateShowView(float curServerTime) { }

	// RVA: 0x1E53830 Offset: 0x1E53830 VA: 0x1E53830
	private void RefreshCurWaveInfo(int newIndex, UIHudEighthMiniMapTrainTipController.EWaveState newState) { }

	// RVA: 0x1E53B98 Offset: 0x1E53B98 VA: 0x1E53B98
	private void Update() { }

	// RVA: 0x1E53A80 Offset: 0x1E53A80 VA: 0x1E53A80
	private void DelayHideEffect() { }

	// RVA: 0x1E53CA0 Offset: 0x1E53CA0 VA: 0x1E53CA0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E53D88 Offset: 0x1E53D88 VA: 0x1E53D88
	private void <DelayHideEffect>b__19_0() { }

	// RVA: 0x1E53DB0 Offset: 0x1E53DB0 VA: 0x1E53DB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E53DB8 Offset: 0x1E53DB8 VA: 0x1E53DB8
	public void <>iFixBaseProxy_OnUIReInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EWaveState // TypeDefIndex: 16601
{

	// Fields
	public int value__; // 0x0
	public const UIHudEighthMiniMapTrainTipController.EWaveState EWaveState_Invalid = 0;
	public const UIHudEighthMiniMapTrainTipController.EWaveState EWaveState_Wait = 1;
	public const UIHudEighthMiniMapTrainTipController.EWaveState EWaveState_Active = 2;
	public const UIHudEighthMiniMapTrainTipController.EWaveState EWaveState_Passed = 3;
}
