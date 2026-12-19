// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMileStoneNavigationController : UINavigationController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 18002
{

	// Fields
	private UIMileStoneNavigationView m_View; // 0x128
	private uint m_VfxDelayCallId; // 0x130
	private UIModelAchievement m_ModelAchievement; // 0x138
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0x140
	private Animator m_WeaponProfAnimator; // 0x148
	private GameObject m_WeaponProfClickVFX; // 0x150
	private Animator m_AchieveAnimmator; // 0x158
	private GameObject m_AchieveClickVFX; // 0x160
	private bool m_IsLow; // 0x168
	private UITipsNormalController m_AchievementTipsCtrl; // 0x170
	private UITipsNormalController m_ProficiencyTipsCtrl; // 0x178

	// Methods

	// RVA: 0x2549944 Offset: 0x2549944 VA: 0x2549944
	public static ResourceID GetResourceID() { }

	// RVA: 0x25499F0 Offset: 0x25499F0 VA: 0x25499F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x254A35C Offset: 0x254A35C VA: 0x254A35C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x254A4B8 Offset: 0x254A4B8 VA: 0x254A4B8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x254A728 Offset: 0x254A728 VA: 0x254A728 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x254A944 Offset: 0x254A944 VA: 0x254A944 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x254AA08 Offset: 0x254AA08 VA: 0x254AA08
	private void UpdateWeaponProficiencyInfo() { }

	// RVA: 0x254AC50 Offset: 0x254AC50 VA: 0x254AC50
	private void UpdateAchievementInfo() { }

	// RVA: 0x254ADD8 Offset: 0x254ADD8 VA: 0x254ADD8
	private void OnWeaponProficiencyEntranceClicked() { }

	// RVA: 0x254B33C Offset: 0x254B33C VA: 0x254B33C
	private void OnAchievementEntranceClicked() { }

	// RVA: 0x254B1C8 Offset: 0x254B1C8 VA: 0x254B1C8
	private void ShowSystemNotOpenMsg() { }

	// RVA: 0x254A7F8 Offset: 0x254A7F8 VA: 0x254A7F8
	private void StopClickVfx() { }

	// RVA: 0x2549FF4 Offset: 0x2549FF4 VA: 0x2549FF4
	private void LoadAnimAndVFX() { }

	// RVA: 0x254A5AC Offset: 0x254A5AC VA: 0x254A5AC
	private void PlayAnimOnNavigationShowed() { }

	// RVA: 0x254B5C4 Offset: 0x254B5C4 VA: 0x254B5C4
	private void PlayAnimOnAchievementEntranceClick() { }

	// RVA: 0x254B060 Offset: 0x254B060 VA: 0x254B060
	private void PlayAnimOnWeaponProfEntranceClick() { }

	// RVA: 0x254B72C Offset: 0x254B72C VA: 0x254B72C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x254B840 Offset: 0x254B840 VA: 0x254B840 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x254A260 Offset: 0x254A260 VA: 0x254A260
	private void TryInitTips() { }

	// RVA: 0x254B8FC Offset: 0x254B8FC VA: 0x254B8FC Slot: 79
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x254BB98 Offset: 0x254BB98 VA: 0x254BB98
	public void .ctor() { }

	// RVA: 0x254BC20 Offset: 0x254BC20 VA: 0x254BC20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x254BC28 Offset: 0x254BC28 VA: 0x254BC28
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x254BC30 Offset: 0x254BC30 VA: 0x254BC30
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x254BC38 Offset: 0x254BC38 VA: 0x254BC38
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x254BC40 Offset: 0x254BC40 VA: 0x254BC40
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18001
{

	// Fields
	public static readonly UIMileStoneNavigationController.<>c <>9; // 0x0
	public static Action <>9__17_0; // 0x8
	public static Action <>9__18_0; // 0x10

	// Methods

	// RVA: 0x254BC48 Offset: 0x254BC48 VA: 0x254BC48
	private static void .cctor() { }

	// RVA: 0x254BCAC Offset: 0x254BCAC VA: 0x254BCAC
	public void .ctor() { }

	// RVA: 0x254BCB4 Offset: 0x254BCB4 VA: 0x254BCB4
	internal void <OnWeaponProficiencyEntranceClicked>b__17_0() { }

	// RVA: 0x254BD30 Offset: 0x254BD30 VA: 0x254BD30
	internal void <OnAchievementEntranceClicked>b__18_0() { }
}
