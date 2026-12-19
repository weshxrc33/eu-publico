// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITopAlarmTipsManager : SingletonModule<UITopAlarmTipsManager>, IUIModelDataChangeObserver // TypeDefIndex: 27856
{

	// Fields
	private const float SurvivorBoardcastDurationSec = 2.5;
	private readonly Dictionary<int, UITopAlarmTipsManager.TopAlarmTipConfig> m_TipConfigMap; // 0x18
	private readonly List<int> m_SurvivorRemainCounts; // 0x20
	private UIBaseController m_CurrentController; // 0x28
	private IUITopAlarmTip m_CurrentTip; // 0x30
	private ETopAlarmTipType m_CurrentTipType; // 0x38
	private ETopAlarmTipPriority m_CurrentPriority; // 0x3C
	private uint m_CurrentDelayCallID; // 0x40
	private UIModelMatch m_MatchModel; // 0x48
	private int m_SurvivorShowedIndex; // 0x50

	// Properties
	public bool IsLocAirdropAlarmTipsShowing { get; }

	// Methods

	// RVA: 0x4FB2EE8 Offset: 0x4FB2EE8 VA: 0x4FB2EE8
	public bool get_IsLocAirdropAlarmTipsShowing() { }

	// RVA: 0x4FB2F68 Offset: 0x4FB2F68 VA: 0x4FB2F68 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4FB3400 Offset: 0x4FB3400 VA: 0x4FB3400 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4FB32B4 Offset: 0x4FB32B4 VA: 0x4FB32B4
	public void RegisterTip(ETopAlarmTipType tipType, ETopAlarmTipPriority priority, Vector3 localPosition, EUIAnchor anchor, UITopAlarmTipCreator creator) { }

	// RVA: 0x4FB35FC Offset: 0x4FB35FC VA: 0x4FB35FC
	public bool TryShow(ETopAlarmTipType tipType, object viewData, float durationSec) { }

	[IDTag(1)]
	// RVA: 0x4FB3EA8 Offset: 0x4FB3EA8 VA: 0x4FB3EA8
	public bool TryShowLocAirdropAlarmTips() { }

	[IDTag(0)]
	// RVA: 0x4FB3F04 Offset: 0x4FB3F04 VA: 0x4FB3F04
	public bool TryShowLocAirdropAlarmTips(UIHudLocAirdropAlarmTipsViewData viewData) { }

	// RVA: 0x4FB3FBC Offset: 0x4FB3FBC VA: 0x4FB3FBC
	public bool TryShowNormalAirdropAlarmTips() { }

	// RVA: 0x4FB4060 Offset: 0x4FB4060 VA: 0x4FB4060
	public bool TryShowOldFFAlarmTips() { }

	// RVA: 0x4FB4134 Offset: 0x4FB4134 VA: 0x4FB4134
	public void SetupSurvivorRemainBoardcast() { }

	// RVA: 0x4FB3498 Offset: 0x4FB3498 VA: 0x4FB3498
	public void CleanupInGame() { }

	// RVA: 0x4FB46CC Offset: 0x4FB46CC VA: 0x4FB46CC Slot: 12
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4FB4AB0 Offset: 0x4FB4AB0 VA: 0x4FB4AB0 Slot: 13
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4FB3D28 Offset: 0x4FB3D28 VA: 0x4FB3D28
	private void StartAutoHide(float durationSec) { }

	// RVA: 0x4FB4C2C Offset: 0x4FB4C2C VA: 0x4FB4C2C
	private void OnCurrentTipTimeout() { }

	// RVA: 0x4FB3B34 Offset: 0x4FB3B34 VA: 0x4FB3B34
	private void CloseCurrentTip(bool interrupted, bool notifyLocAirdropFinished = true) { }

	// RVA: 0x4FB4C98 Offset: 0x4FB4C98 VA: 0x4FB4C98
	private void FinishCloseCurrentTip(UIBaseController controller, IUITopAlarmTip tip, ETopAlarmTipType tipType, bool notifyLocAirdropFinished) { }

	// RVA: 0x4FB4B3C Offset: 0x4FB4B3C VA: 0x4FB4B3C
	private void CancelCurrentDelayCall() { }

	// RVA: 0x4FB43FC Offset: 0x4FB43FC VA: 0x4FB43FC
	private void CleanupSurvivorRemainBoardcast() { }

	// RVA: 0x4FB4480 Offset: 0x4FB4480 VA: 0x4FB4480
	private void ParseSurvivorRemainBoard(string survivorRemainBoard, uint curGroup) { }

	// RVA: 0x4FB496C Offset: 0x4FB496C VA: 0x4FB496C
	private void TryShowSurvivorRemainBoardcast(int remainingPlayerCount) { }

	// RVA: 0x4FB4E98 Offset: 0x4FB4E98 VA: 0x4FB4E98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TopAlarmTipConfig // TypeDefIndex: 27854
{

	// Fields
	public readonly ETopAlarmTipPriority Priority; // 0x10
	public readonly Vector3 LocalPosition; // 0x14
	public readonly EUIAnchor Anchor; // 0x20
	public readonly UITopAlarmTipCreator Creator; // 0x28

	// Methods

	// RVA: 0x4FB358C Offset: 0x4FB358C VA: 0x4FB358C
	public void .ctor(ETopAlarmTipPriority priority, Vector3 localPosition, EUIAnchor anchor, UITopAlarmTipCreator creator) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 27855
{

	// Fields
	public UITopAlarmTipsManager <>4__this; // 0x10
	public UIBaseController controller; // 0x18
	public IUITopAlarmTip tip; // 0x20
	public ETopAlarmTipType tipType; // 0x28
	public bool notifyLocAirdropFinished; // 0x2C

	// Methods

	// RVA: 0x4FB4C90 Offset: 0x4FB4C90 VA: 0x4FB4C90
	public void .ctor() { }

	// RVA: 0x4FB4F9C Offset: 0x4FB4F9C VA: 0x4FB4F9C
	internal void <CloseCurrentTip>b__0() { }
}
