// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHippoCrisisGameInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 24060
{

	// Fields
	private UIHudHippoCrisisGameInfoView m_View; // 0xB0
	private List<PKGHLOGJMBM> m_IncomeLst; // 0xB8
	private Dictionary<uint, PKGHLOGJMBM> m_IncomeDic; // 0xC0
	private UIHudHippoCrisisIncomeDetailPopOverController m_PopOverController; // 0xC8
	private uint m_CurLevel; // 0xD0
	private uint m_CurScore; // 0xD4
	private List<uint> m_HasShowLevels; // 0xD8
	private UIModelHippoCrisis m_ModelHC; // 0xE0
	private List<Transform> m_LevelVfxs; // 0xE8

	// Methods

	// RVA: 0x4260694 Offset: 0x4260694 VA: 0x4260694
	public static ResourceID GetResourceID() { }

	// RVA: 0x4260740 Offset: 0x4260740 VA: 0x4260740 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4261474 Offset: 0x4261474 VA: 0x4261474 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x42614D8 Offset: 0x42614D8 VA: 0x42614D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x426139C Offset: 0x426139C VA: 0x426139C
	public void ShowScore(bool b) { }

	// RVA: 0x426158C Offset: 0x426158C VA: 0x426158C
	private void OpenDetailPop() { }

	// RVA: 0x4261A04 Offset: 0x4261A04 VA: 0x4261A04
	private void OnLocalPlayerIncomeChange(uint oldval, uint newval) { }

	// RVA: 0x4261F44 Offset: 0x4261F44 VA: 0x4261F44
	private void ShowNoti() { }

	// RVA: 0x4261210 Offset: 0x4261210 VA: 0x4261210
	private void UpdateGradeUI() { }

	// RVA: 0x4261D20 Offset: 0x4261D20 VA: 0x4261D20
	private void PlayAnim(uint level) { }

	// RVA: 0x4261C14 Offset: 0x4261C14 VA: 0x4261C14
	private uint GetScoreLevel(uint score) { }

	// RVA: 0x426222C Offset: 0x426222C VA: 0x426222C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4262640 Offset: 0x4262640 VA: 0x4262640
	private void OnPlayerKillCountChanged(uint playerId, int value) { }

	// RVA: 0x42622F8 Offset: 0x42622F8 VA: 0x42622F8
	private void UpdateKillCount() { }

	// RVA: 0x426290C Offset: 0x426290C VA: 0x426290C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x426299C Offset: 0x426299C VA: 0x426299C
	public void .ctor() { }

	// RVA: 0x4262B50 Offset: 0x4262B50 VA: 0x4262B50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4262B58 Offset: 0x4262B58 VA: 0x4262B58
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x4262B60 Offset: 0x4262B60 VA: 0x4262B60
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24059
{

	// Fields
	public static readonly UIHudHippoCrisisGameInfoController.<>c <>9; // 0x0
	public static Comparison<PKGHLOGJMBM> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x4262B68 Offset: 0x4262B68 VA: 0x4262B68
	private static void .cctor() { }

	// RVA: 0x4262BCC Offset: 0x4262BCC VA: 0x4262BCC
	public void .ctor() { }

	// RVA: 0x4262BD4 Offset: 0x4262BD4 VA: 0x4262BD4
	internal int <OnUIInit>b__10_0(PKGHLOGJMBM a, PKGHLOGJMBM b) { }
}
