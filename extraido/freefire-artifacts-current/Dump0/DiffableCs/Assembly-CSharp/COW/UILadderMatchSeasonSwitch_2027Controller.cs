// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchSeasonSwitch_2027Controller : UIBaseController // TypeDefIndex: 17334
{

	// Fields
	private UILadderMatchSeasonSwitch_2027View m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderBR; // 0xB8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xC0
	private ResourceID m_SeasonSwitchUIFXResID; // 0xC8
	private GameObject m_SeasonSwitchUIFX; // 0xD0
	private ResourceID m_WinPassUIFXResID; // 0xD8
	private GameObject m_WinPassUIFX; // 0xE0
	private List<UILadderMatchWinPassPreheatItemController> m_RewardItemCtrlList; // 0xE8

	// Methods

	// RVA: 0x21F0378 Offset: 0x21F0378 VA: 0x21F0378
	public static ResourceID GetResourceID() { }

	// RVA: 0x21F042C Offset: 0x21F042C VA: 0x21F042C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21F0660 Offset: 0x21F0660 VA: 0x21F0660 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21F06C4 Offset: 0x21F06C4 VA: 0x21F06C4
	private void LoadSeasonSwitchUIFX() { }

	// RVA: 0x21F0818 Offset: 0x21F0818 VA: 0x21F0818
	private void LoadWinPassUIFX() { }

	// RVA: 0x21F096C Offset: 0x21F096C VA: 0x21F096C
	public void SetSeasonSwitchView(JAOINJHFCPM matchMode, bool isWinPass = false) { }

	// RVA: 0x21F16F0 Offset: 0x21F16F0 VA: 0x21F16F0
	public void SetWinPassPreheatView(JAOINJHFCPM matchMode, int openSeasonID) { }

	// RVA: 0x21F1094 Offset: 0x21F1094 VA: 0x21F1094
	private void SetUIFXView(bool isWinpass) { }

	// RVA: 0x21F1158 Offset: 0x21F1158 VA: 0x21F1158
	private void ShowNextWinPassReward(JAOINJHFCPM matchMode) { }

	// RVA: 0x21F1D4C Offset: 0x21F1D4C VA: 0x21F1D4C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21F1E40 Offset: 0x21F1E40 VA: 0x21F1E40
	private void <SetSeasonSwitchView>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x21F1EA0 Offset: 0x21F1EA0 VA: 0x21F1EA0
	private void <SetSeasonSwitchView>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x21F1EF0 Offset: 0x21F1EF0 VA: 0x21F1EF0
	private void <SetWinPassPreheatView>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x21F1F50 Offset: 0x21F1F50 VA: 0x21F1F50
	private void <SetWinPassPreheatView>b__14_1() { }

	// RVA: 0x21F1FA0 Offset: 0x21F1FA0 VA: 0x21F1FA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21F1FA8 Offset: 0x21F1FA8 VA: 0x21F1FA8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
