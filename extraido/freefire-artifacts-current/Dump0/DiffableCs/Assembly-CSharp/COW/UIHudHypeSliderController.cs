// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHypeSliderController : UIBaseController // TypeDefIndex: 21494
{

	// Fields
	private UIHudHypeProcessBarView m_View; // 0xB0
	private const float m_HypeResetValue = 0;
	private ushort m_CurrentHypeValue; // 0xB8
	private ushort m_LastHypeValue; // 0xBA
	private ushort m_MaxHypeValue; // 0xBC
	protected ushort m_CurrentHypeLevel; // 0xBE
	private ushort m_MaxHypeLevel; // 0xC0
	private float m_HypeChangeProcess; // 0xC4
	private const int m_SliderChangeSpeed = 3;
	private Dictionary<ushort, Transform> m_LevelUpBlockDic; // 0xC8
	private Dictionary<ushort, Transform> m_LevelBgDic; // 0xD0
	private int TOTAL_BAR_WIDTH; // 0xD8
	private const float m_HypeValueChangedPassedTime = 2;
	private bool m_HypeValueHadChanged; // 0xDC
	private float m_Timer; // 0xE0
	private bool m_IsFootball; // 0xE4

	// Properties
	public bool HadHypeValueChanged { get; set; }

	// Methods

	// RVA: 0x35DB66C Offset: 0x35DB66C VA: 0x35DB66C
	public static ResourceID GetResourceID() { }

	// RVA: 0x35DB718 Offset: 0x35DB718 VA: 0x35DB718
	public bool get_HadHypeValueChanged() { }

	// RVA: 0x35DB778 Offset: 0x35DB778 VA: 0x35DB778
	public void set_HadHypeValueChanged(bool value) { }

	// RVA: 0x35DB83C Offset: 0x35DB83C VA: 0x35DB83C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35DC0F4 Offset: 0x35DC0F4 VA: 0x35DC0F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35DC484 Offset: 0x35DC484 VA: 0x35DC484
	protected void Update() { }

	// RVA: 0x35DC694 Offset: 0x35DC694 VA: 0x35DC694
	private void ShowSliderValueChange(float progress) { }

	// RVA: 0x35DC770 Offset: 0x35DC770 VA: 0x35DC770
	private void OnFootBallRadiusChange(float radius) { }

	// RVA: 0x35DC8F0 Offset: 0x35DC8F0 VA: 0x35DC8F0
	private void OnFootBallStatusChange(bool flag) { }

	// RVA: 0x35DC9A0 Offset: 0x35DC9A0 VA: 0x35DC9A0
	private void OnHypeValueChange(ushort value, ushort value1) { }

	// RVA: 0x35DCBD0 Offset: 0x35DCBD0 VA: 0x35DCBD0 Slot: 56
	protected virtual void OnHypeLevelChange(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x35DCFF8 Offset: 0x35DCFF8 VA: 0x35DCFF8
	private void OnMaxHypeValueChange(ushort value) { }

	// RVA: 0x35DD060 Offset: 0x35DD060 VA: 0x35DD060
	private void OnMaxHypeLevelChange(ushort value) { }

	// RVA: 0x35DD0CC Offset: 0x35DD0CC VA: 0x35DD0CC
	private void UpdateBarItem() { }

	// RVA: 0x35DCA3C Offset: 0x35DCA3C VA: 0x35DCA3C
	private void RefreshHypeValueState() { }

	// RVA: 0x35DCDB8 Offset: 0x35DCDB8 VA: 0x35DCDB8
	private void ResetLevelBlockStateAndSliderBgPos(ushort newLevel) { }

	// RVA: 0x35DD468 Offset: 0x35DD468 VA: 0x35DD468 Slot: 57
	protected virtual void ShowMaxHypeLevelEffect(bool _needshow) { }

	// RVA: 0x35DCC98 Offset: 0x35DCC98 VA: 0x35DCC98
	private void ShowHypeLevelUpAnim() { }

	// RVA: 0x35DCAE8 Offset: 0x35DCAE8 VA: 0x35DCAE8
	private void ShowHypeChangeEffect(bool isIncreasing) { }

	// RVA: 0x35DD52C Offset: 0x35DD52C VA: 0x35DD52C
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x35DD5A8 Offset: 0x35DD5A8 VA: 0x35DD5A8
	public void .ctor() { }

	// RVA: 0x35DD640 Offset: 0x35DD640 VA: 0x35DD640
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35DD648 Offset: 0x35DD648 VA: 0x35DD648
	public void <>iFixBaseProxy_OnUIDestory() { }
}
