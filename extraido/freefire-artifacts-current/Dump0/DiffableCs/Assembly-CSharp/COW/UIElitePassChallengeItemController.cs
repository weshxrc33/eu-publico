// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIElitePassChallengeItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 20430
{

	// Fields
	private UIElitePassChallengeItemView m_View; // 0xB0
	private UIModelBooyahPass m_BPModel; // 0xB8
	private EPChallengeInfo m_ChallengeInfo; // 0xC0
	private UIElitePassChallengeItemController.EPBtnState m_BtnState; // 0xC8
	private List<UIStandardItemMiniController> m_Rewards; // 0xD0
	private string PREFIX_TEAM_WORK; // 0xD8
	private string RANK_TASK; // 0xE0
	private uint DelayCallID; // 0xE8
	private string GoPosString; // 0xF0
	private int m_Index; // 0xF8

	// Methods

	// RVA: 0x308CD18 Offset: 0x308CD18 VA: 0x308CD18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x308D27C Offset: 0x308D27C VA: 0x308D27C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x308D344 Offset: 0x308D344 VA: 0x308D344
	public static ResourceID GetResourceID() { }

	// RVA: 0x308D0C0 Offset: 0x308D0C0 VA: 0x308D0C0
	private void InitLabel() { }

	// RVA: 0x308D3F0 Offset: 0x308D3F0 VA: 0x308D3F0
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x308D6F8 Offset: 0x308D6F8 VA: 0x308D6F8
	private void InitView(object data, int data_index) { }

	// RVA: 0x308E7B8 Offset: 0x308E7B8 VA: 0x308E7B8
	public void SetRefreshBtn() { }

	// RVA: 0x308E8C0 Offset: 0x308E8C0 VA: 0x308E8C0
	private void OnClaimBtnClick() { }

	// RVA: 0x308EA48 Offset: 0x308EA48 VA: 0x308EA48
	private void OnRefreshBtnClick() { }

	// RVA: 0x308EDDC Offset: 0x308EDDC VA: 0x308EDDC
	private void OnGoTaskBtnClick() { }

	// RVA: 0x308E03C Offset: 0x308E03C VA: 0x308E03C
	private void SetButtonState(EPTarget_Status taskState, bool isEPPlayer, bool isLock, bool isEPOnlyTask) { }

	// RVA: 0x308E340 Offset: 0x308E340 VA: 0x308E340
	private void SetReward(BaseItemInfo[] lst) { }

	// RVA: 0x308EFEC Offset: 0x308EFEC VA: 0x308EFEC Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x308F080 Offset: 0x308F080 VA: 0x308F080 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x308F118 Offset: 0x308F118 VA: 0x308F118 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x308F194 Offset: 0x308F194 VA: 0x308F194
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x308F29C Offset: 0x308F29C VA: 0x308F29C
	private void <OnRefreshBtnClick>b__19_0() { }

	// RVA: 0x308F2DC Offset: 0x308F2DC VA: 0x308F2DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x308F2E4 Offset: 0x308F2E4 VA: 0x308F2E4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPBtnState // TypeDefIndex: 20428
{

	// Fields
	public int value__; // 0x0
	public const UIElitePassChallengeItemController.EPBtnState OnGoing = 0;
	public const UIElitePassChallengeItemController.EPBtnState Lock = 1;
	public const UIElitePassChallengeItemController.EPBtnState Claimed = 2;
	public const UIElitePassChallengeItemController.EPBtnState Reached = 3;
	public const UIElitePassChallengeItemController.EPBtnState ReachedButIsNotEP = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 20429
{

	// Fields
	public UIElitePassChallengeItemController <>4__this; // 0x10
	public object data; // 0x18
	public int data_index; // 0x20

	// Methods

	// RVA: 0x308D6F0 Offset: 0x308D6F0 VA: 0x308D6F0
	public void .ctor() { }

	// RVA: 0x308F2EC Offset: 0x308F2EC VA: 0x308F2EC
	internal void <SetViewData>b__0() { }
}
