// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchSeasonSwitchController : UIBaseController // TypeDefIndex: 22432
{

	// Fields
	private UILadderMatchSeasonSwitchView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderBR; // 0xB8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xC0
	private ResourceID m_SeasonSwitchUIFXResID; // 0xC8
	private GameObject m_SeasonSwitchUIFX; // 0xD0
	private ResourceID m_WinPassUIFXResID; // 0xD8
	private GameObject m_WinPassUIFX; // 0xE0
	private List<UILadderMatchWinPassPreheatItemController> m_RewardItemCtrlList; // 0xE8

	// Methods

	// RVA: 0x3ABF39C Offset: 0x3ABF39C VA: 0x3ABF39C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ABF448 Offset: 0x3ABF448 VA: 0x3ABF448 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ABF67C Offset: 0x3ABF67C VA: 0x3ABF67C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3ABF6E0 Offset: 0x3ABF6E0 VA: 0x3ABF6E0
	private void LoadSeasonSwitchUIFX() { }

	// RVA: 0x3ABF834 Offset: 0x3ABF834 VA: 0x3ABF834
	private void LoadWinPassUIFX() { }

	// RVA: 0x3ABF988 Offset: 0x3ABF988 VA: 0x3ABF988
	public void SetSeasonSwitchView(JAOINJHFCPM matchMode, bool isWinPass = false) { }

	// RVA: 0x3AC0704 Offset: 0x3AC0704 VA: 0x3AC0704
	public void SetWinPassPreheatView(JAOINJHFCPM matchMode, int openSeasonID) { }

	// RVA: 0x3AC00B0 Offset: 0x3AC00B0 VA: 0x3AC00B0
	private void SetUIFXView(bool isWinpass) { }

	// RVA: 0x3AC0174 Offset: 0x3AC0174 VA: 0x3AC0174
	private void ShowNextWinPassReward(JAOINJHFCPM matchMode) { }

	// RVA: 0x3AC10E4 Offset: 0x3AC10E4 VA: 0x3AC10E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3AC11D8 Offset: 0x3AC11D8 VA: 0x3AC11D8
	private void <SetSeasonSwitchView>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x3AC1238 Offset: 0x3AC1238 VA: 0x3AC1238
	private void <SetSeasonSwitchView>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x3AC1288 Offset: 0x3AC1288 VA: 0x3AC1288
	private void <SetWinPassPreheatView>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x3AC12E8 Offset: 0x3AC12E8 VA: 0x3AC12E8
	private void <SetWinPassPreheatView>b__14_1() { }

	// RVA: 0x3AC1338 Offset: 0x3AC1338 VA: 0x3AC1338
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AC1340 Offset: 0x3AC1340 VA: 0x3AC1340
	public void <>iFixBaseProxy_OnUIDestory() { }
}
