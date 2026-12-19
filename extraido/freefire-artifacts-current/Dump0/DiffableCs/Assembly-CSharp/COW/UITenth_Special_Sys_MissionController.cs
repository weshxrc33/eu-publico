// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_MissionController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15264
{

	// Fields
	private const float MissionProgressGrowthDuration = 0.5;
	private const float MissionProgressRewardFlowLockDuration = 3;
	private UITenth_Special_Sys_MissionWndView m_View; // 0xB0
	private List<UITenth_Special_Sys_MissionItemController> m_ItemCtrlList; // 0xB8
	private UIModelActivity m_ModelActivity; // 0xC0
	private UIModelTenth_Special_Sys m_Model; // 0xC8
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xD0
	private List<GameObject> m_ProgressFlyEffects; // 0xD8
	private GameObject m_ProgressFlashEffect; // 0xE0
	private uint m_ProgressFlashDelayKey; // 0xE8
	private uint m_FragmentItemId; // 0xEC
	private uint m_ProgressEventId; // 0xF0
	private float m_MissionProgressRewardFlowStartTime; // 0xF4
	private float m_MissionProgressGrowthStartValue; // 0xF8
	private float m_MissionProgressGrowthTargetValue; // 0xFC
	private float m_MissionProgressGrowthStartTime; // 0x100
	private uint m_MissionProgressGrowthTotalCount; // 0x104
	private uint m_MissionProgressGrowthDelayKey; // 0x108
	private int m_MissionProgressGrowthSoundTicket; // 0x10C

	// Methods

	// RVA: 0x1906F90 Offset: 0x1906F90 VA: 0x1906F90
	public static ResourceID GetResourceID() { }

	// RVA: 0x190703C Offset: 0x190703C VA: 0x190703C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19025C4 Offset: 0x19025C4 VA: 0x19025C4
	public void SetPanelDepth(int depth) { }

	// RVA: 0x1907444 Offset: 0x1907444 VA: 0x1907444
	public void BeginMissionProgressRewardFlow() { }

	// RVA: 0x1901D74 Offset: 0x1901D74 VA: 0x1901D74
	public void Refresh() { }

	// RVA: 0x1907584 Offset: 0x1907584 VA: 0x1907584
	private void OnHelpBtnClick() { }

	// RVA: 0x1907708 Offset: 0x1907708 VA: 0x1907708 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1907E48 Offset: 0x1907E48 VA: 0x1907E48 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1907F10 Offset: 0x1907F10 VA: 0x1907F10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1907F74 Offset: 0x1907F74 VA: 0x1907F74
	private void ResetMissionProgress() { }

	// RVA: 0x19074A4 Offset: 0x19074A4 VA: 0x19074A4
	private void RefreshMissionProgress() { }

	// RVA: 0x1907FE0 Offset: 0x1907FE0 VA: 0x1907FE0
	private void CalculateMissionProgress(out float taskProgress, out string progressText) { }

	// RVA: 0x190841C Offset: 0x190841C VA: 0x190841C
	private void OnMissionRewardPopupClosed(UiTenthSpecialSysMissionRewardPopupClosedContext context) { }

	// RVA: 0x19089F0 Offset: 0x19089F0 VA: 0x19089F0
	private bool CanPlayMissionProgressFly() { }

	// RVA: 0x19084A4 Offset: 0x19084A4 VA: 0x19084A4
	private void PlayMissionProgressFlyEffect(Vector3 startPosition) { }

	// RVA: 0x1908B04 Offset: 0x1908B04 VA: 0x1908B04
	private void OnMissionProgressFlyArrived() { }

	// RVA: 0x1908BC0 Offset: 0x1908BC0 VA: 0x1908BC0
	private void PlayProgressFlashEffect(float taskProgress) { }

	// RVA: 0x1909000 Offset: 0x1909000 VA: 0x1909000
	private void StartMissionProgressGrowth(float taskProgress) { }

	// RVA: 0x19092AC Offset: 0x19092AC VA: 0x19092AC
	private void OnMissionProgressGrowthHeartbeat() { }

	// RVA: 0x1909254 Offset: 0x1909254 VA: 0x1909254
	private void CompleteMissionProgressGrowth() { }

	// RVA: 0x19093D0 Offset: 0x19093D0 VA: 0x19093D0
	private void RefreshMissionProgressGrowthText(float taskProgress) { }

	// RVA: 0x1907A24 Offset: 0x1907A24 VA: 0x1907A24
	private void StopMissionProgressGrowth() { }

	// RVA: 0x19096D8 Offset: 0x19096D8 VA: 0x19096D8
	private void StopMissionProgressGrowthSound() { }

	// RVA: 0x190978C Offset: 0x190978C VA: 0x190978C
	private bool RemoveProgressFlyEffect(GameObject effect) { }

	// RVA: 0x1907C78 Offset: 0x1907C78 VA: 0x1907C78
	private void ClearProgressFlashEffect(bool cancelDelay = true) { }

	// RVA: 0x1907AE0 Offset: 0x1907AE0 VA: 0x1907AE0
	private void ClearMissionProgressFlyEffect() { }

	// RVA: 0x19098D4 Offset: 0x19098D4 VA: 0x19098D4
	public void .ctor() { }

	// RVA: 0x19099EC Offset: 0x19099EC VA: 0x19099EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19099F4 Offset: 0x19099F4 VA: 0x19099F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15261
{

	// Fields
	public static readonly UITenth_Special_Sys_MissionController.<>c <>9; // 0x0
	public static Comparison<ClientActivityDesc> <>9__23_0; // 0x8

	// Methods

	// RVA: 0x19099FC Offset: 0x19099FC VA: 0x19099FC
	private static void .cctor() { }

	// RVA: 0x1909A60 Offset: 0x1909A60 VA: 0x1909A60
	public void .ctor() { }

	// RVA: 0x1909A68 Offset: 0x1909A68 VA: 0x1909A68
	internal int <Refresh>b__23_0(ClientActivityDesc a, ClientActivityDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 15262
{

	// Fields
	public UITenth_Special_Sys_MissionController <>4__this; // 0x10
	public GameObject flyEffect; // 0x18

	// Methods

	// RVA: 0x1909A94 Offset: 0x1909A94 VA: 0x1909A94
	public void .ctor() { }

	// RVA: 0x1909A9C Offset: 0x1909A9C VA: 0x1909A9C
	internal void <PlayMissionProgressFlyEffect>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 15263
{

	// Fields
	public UITenth_Special_Sys_MissionController <>4__this; // 0x10
	public uint delayKey; // 0x18

	// Methods

	// RVA: 0x1909AF4 Offset: 0x1909AF4 VA: 0x1909AF4
	public void .ctor() { }

	// RVA: 0x1909AFC Offset: 0x1909AFC VA: 0x1909AFC
	internal void <PlayProgressFlashEffect>b__0() { }
}
