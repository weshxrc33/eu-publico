// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudWeRunModeCountdownController : UIBaseController // TypeDefIndex: 24065
{

	// Fields
	private static int PHASE_PREPARE_COUNT_DOWN_SEC; // 0x0
	private static int PHASE_FIGHT_START_LAST_SEC; // 0x4
	private static int PHASE_FIGHT_COUNT_DOWN_LAST_SEC; // 0x8
	private UIHudWeRunModeCountdownView m_View; // 0xB0
	private uint m_EndTime; // 0xB8
	private uint m_StartTime; // 0xBC
	private int mSeconds; // 0xC0
	private FDCCCNCBBIP m_CurPhase; // 0xC4
	private StringBuilder m_Timer; // 0xC8
	private uint min; // 0xD0
	private uint sec; // 0xD4
	private bool m_IsPreparePhaseEndCountDownEffect; // 0xD8
	private bool m_IsFightPhaseStartEffect; // 0xD9
	private bool m_IsFightPhaseCountDownEffect; // 0xDA
	private int m_FightPhaseCountDownShowIndex; // 0xDC
	private bool hasPlayRetreatVoice; // 0xE0

	// Methods

	// RVA: 0x4265444 Offset: 0x4265444 VA: 0x4265444
	public static ResourceID GetResourceID() { }

	// RVA: 0x42654F0 Offset: 0x42654F0 VA: 0x42654F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4265DB0 Offset: 0x4265DB0 VA: 0x4265DB0
	public void UpdatePhase(FDCCCNCBBIP phase, uint endTime, uint startTime) { }

	// RVA: 0x4265EE0 Offset: 0x4265EE0 VA: 0x4265EE0
	private void Update() { }

	// RVA: 0x4265740 Offset: 0x4265740 VA: 0x4265740
	private void RefreshPreparePhaseNormalCountDown(bool isShow) { }

	// RVA: 0x42657D8 Offset: 0x42657D8 VA: 0x42657D8
	private void RefreshPreparePhaseEndCountDownEffect(bool isShow) { }

	// RVA: 0x42659A8 Offset: 0x42659A8 VA: 0x42659A8
	private void RefreshFightPhaseStartEffect(bool isShow) { }

	// RVA: 0x4265AFC Offset: 0x4265AFC VA: 0x4265AFC
	private void RefreshFightPhaseCountDownEffect(bool isShow, bool isLastShow) { }

	// RVA: 0x42662CC Offset: 0x42662CC VA: 0x42662CC
	private void RefreshCountDownLabel(UILabel uiLabel) { }

	// RVA: 0x4266790 Offset: 0x4266790 VA: 0x4266790
	private void PlayRetreatVoice() { }

	// RVA: 0x426645C Offset: 0x426645C VA: 0x426645C
	private void PlayStartVoice() { }

	// RVA: 0x4266B7C Offset: 0x4266B7C VA: 0x4266B7C
	public int GetCurCountDownLeftSec() { }

	// RVA: 0x4266C3C Offset: 0x4266C3C VA: 0x4266C3C
	public void .ctor() { }

	// RVA: 0x4266CC4 Offset: 0x4266CC4 VA: 0x4266CC4
	private static void .cctor() { }

	// RVA: 0x4266D1C Offset: 0x4266D1C VA: 0x4266D1C
	public void <>iFixBaseProxy_OnUIInit() { }
}
