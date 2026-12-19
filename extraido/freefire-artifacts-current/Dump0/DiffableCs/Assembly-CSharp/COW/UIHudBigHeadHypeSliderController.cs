// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBigHeadHypeSliderController : UIBaseController // TypeDefIndex: 21135
{

	// Fields
	private UIHudBigHeadHypeProcessBarView m_View; // 0xB0
	private bool m_TutShowed; // 0xB8
	private const float m_HypeResetValue = 0;
	private ushort m_CurrentHypeValue; // 0xBA
	private ushort m_LastHypeValue; // 0xBC
	private ushort m_MaxHypeValue; // 0xBE
	protected ushort m_CurrentHypeLevel; // 0xC0
	private ushort m_MaxHypeLevel; // 0xC2
	private float m_HypeChangeProcess; // 0xC4
	private const int m_SliderChangeSpeed = 3;
	private Dictionary<ushort, Transform> m_LevelUpBlockDic; // 0xC8
	private Dictionary<ushort, Transform> m_LevelBgDic; // 0xD0
	private int TOTAL_BAR_WIDTH; // 0xD8
	private const float m_HypeValueChangedPassedTime = 2;
	private bool m_HypeValueHadChanged; // 0xDC
	private float m_Timer; // 0xE0
	private bool m_IsFootball; // 0xE4
	private uint m_BuffLevelDelayCall; // 0xE8
	private int m_CurrentBuffID; // 0xEC
	private UIClickMask m_ClickMask; // 0xF0

	// Properties
	public bool HadHypeValueChanged { get; set; }

	// Methods

	// RVA: 0x340476C Offset: 0x340476C VA: 0x340476C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3404818 Offset: 0x3404818 VA: 0x3404818 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x340521C Offset: 0x340521C VA: 0x340521C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3405650 Offset: 0x3405650 VA: 0x3405650
	protected void OnHypeLevelChange(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x3405980 Offset: 0x3405980 VA: 0x3405980
	public bool get_HadHypeValueChanged() { }

	// RVA: 0x34059E0 Offset: 0x34059E0 VA: 0x34059E0
	public void set_HadHypeValueChanged(bool value) { }

	// RVA: 0x3405AA4 Offset: 0x3405AA4 VA: 0x3405AA4
	protected void Update() { }

	// RVA: 0x3405D2C Offset: 0x3405D2C VA: 0x3405D2C
	private void ShowSliderValueChange(float progress) { }

	// RVA: 0x3405C78 Offset: 0x3405C78 VA: 0x3405C78
	private void OnFootBallRadiusChange(float radius) { }

	// RVA: 0x3405E08 Offset: 0x3405E08 VA: 0x3405E08
	private void OnFootBallStatusChange(bool flag) { }

	// RVA: 0x3405E9C Offset: 0x3405E9C VA: 0x3405E9C
	private void OnHypeValueChange(ushort value, ushort value1) { }

	// RVA: 0x34060CC Offset: 0x34060CC VA: 0x34060CC
	private void OnMaxHypeValueChange(ushort value) { }

	// RVA: 0x3406134 Offset: 0x3406134 VA: 0x3406134
	private void OnMaxHypeLevelChange(ushort value) { }

	// RVA: 0x34061A0 Offset: 0x34061A0 VA: 0x34061A0
	private void UpdateBarItem() { }

	// RVA: 0x3405F38 Offset: 0x3405F38 VA: 0x3405F38
	private void RefreshHypeValueState() { }

	// RVA: 0x3406244 Offset: 0x3406244 VA: 0x3406244
	private void ResetLevelBlockStateAndSliderBgPos(ushort newLevel) { }

	// RVA: 0x3405860 Offset: 0x3405860 VA: 0x3405860
	private void ShowHypeLevelUpAnim() { }

	// RVA: 0x3405FE4 Offset: 0x3405FE4 VA: 0x3405FE4
	private void ShowHypeChangeEffect(bool isIncreasing) { }

	// RVA: 0x34064C4 Offset: 0x34064C4 VA: 0x34064C4
	private void OnPlayerRevive() { }

	// RVA: 0x3406538 Offset: 0x3406538 VA: 0x3406538
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x34065B4 Offset: 0x34065B4 VA: 0x34065B4
	private void OnBuffIconPressed(GameObject go) { }

	// RVA: 0x34067DC Offset: 0x34067DC VA: 0x34067DC
	private void OnSyncBuffState(UiBigHeadModeOnSyncPlayerBuffContext ctx) { }

	// RVA: 0x3406EFC Offset: 0x3406EFC VA: 0x3406EFC
	public void .ctor() { }

	// RVA: 0x3406F94 Offset: 0x3406F94 VA: 0x3406F94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3406F9C Offset: 0x3406F9C VA: 0x3406F9C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 21134
{

	// Fields
	public GameObject go; // 0x10

	// Methods

	// RVA: 0x3406FA4 Offset: 0x3406FA4 VA: 0x3406FA4
	public void .ctor() { }

	// RVA: 0x3406FAC Offset: 0x3406FAC VA: 0x3406FAC
	internal void <OnSyncBuffState>b__0() { }
}
