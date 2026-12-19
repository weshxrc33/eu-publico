// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditUGCRankRewardLevelUpController : UIPopupWindowController // TypeDefIndex: 18881
{

	// Fields
	private UISceneEditUGCRankRewardLevelUpController.UIRewardState m_UIState; // 0xF0
	private UISceneEditUGCRankRewardLevelUpView m_View; // 0xF8
	private GameObject m_ModelChest; // 0x100
	private List<WorkshopLevelReward> m_RewardInfoList; // 0x108
	private Transform[] m_AwardGridArray; // 0x110
	private List<UIStandardItemMAXBController> itemCtrlList; // 0x118

	// Methods

	// RVA: 0x292DB6C Offset: 0x292DB6C VA: 0x292DB6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x292DC18 Offset: 0x292DC18 VA: 0x292DC18 Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x292E038 Offset: 0x292E038 VA: 0x292E038
	private IEnumerator AutoCrateChest() { }

	// RVA: 0x292E114 Offset: 0x292E114 VA: 0x292E114 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x292E230 Offset: 0x292E230 VA: 0x292E230
	private void GoToNextStep() { }

	// RVA: 0x292E970 Offset: 0x292E970 VA: 0x292E970
	private void OnContinueClick() { }

	// RVA: 0x292E4E8 Offset: 0x292E4E8 VA: 0x292E4E8
	private void OnClickChest() { }

	// RVA: 0x292E9D0 Offset: 0x292E9D0 VA: 0x292E9D0
	private void OnClickRewardView() { }

	// RVA: 0x292EA34 Offset: 0x292EA34 VA: 0x292EA34
	public void SetViewData(CSClaimWorkshopLevelRewardRes data, uint beforeLv, uint afterLv) { }

	// RVA: 0x292E2F8 Offset: 0x292E2F8 VA: 0x292E2F8
	private void CreateChest() { }

	[IteratorStateMachine]
	// RVA: 0x292ED78 Offset: 0x292ED78 VA: 0x292ED78
	private IEnumerator OpenChestCoroutine() { }

	// RVA: 0x292EE54 Offset: 0x292EE54 VA: 0x292EE54
	public void ShowChestReward() { }

	// RVA: 0x292F404 Offset: 0x292F404 VA: 0x292F404
	private void OnPlayRewardAudio(string audioName) { }

	// RVA: 0x292F560 Offset: 0x292F560 VA: 0x292F560
	public void .ctor() { }

	// RVA: 0x292F5EC Offset: 0x292F5EC VA: 0x292F5EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x292F5F4 Offset: 0x292F5F4 VA: 0x292F5F4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UIRewardState // TypeDefIndex: 18877
{

	// Fields
	public int value__; // 0x0
	public const UISceneEditUGCRankRewardLevelUpController.UIRewardState None = 0;
	public const UISceneEditUGCRankRewardLevelUpController.UIRewardState LevelShow = 1;
	public const UISceneEditUGCRankRewardLevelUpController.UIRewardState ChestShow = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18878
{

	// Fields
	public static readonly UISceneEditUGCRankRewardLevelUpController.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x292F5FC Offset: 0x292F5FC VA: 0x292F5FC
	private static void .cctor() { }

	// RVA: 0x292F660 Offset: 0x292F660 VA: 0x292F660
	public void .ctor() { }

	// RVA: 0x292F668 Offset: 0x292F668 VA: 0x292F668
	internal CommonRewardItemInfo <OnClickChest>b__13_0(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoCrateChest>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18879
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISceneEditUGCRankRewardLevelUpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x292E0E8 Offset: 0x292E0E8 VA: 0x292E0E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x292F674 Offset: 0x292F674 VA: 0x292F674 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x292F678 Offset: 0x292F678 VA: 0x292F678 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x292F790 Offset: 0x292F790 VA: 0x292F790 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x292F798 Offset: 0x292F798 VA: 0x292F798 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x292F7D8 Offset: 0x292F7D8 VA: 0x292F7D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenChestCoroutine>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18880
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISceneEditUGCRankRewardLevelUpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x292EE28 Offset: 0x292EE28 VA: 0x292EE28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x292F7E0 Offset: 0x292F7E0 VA: 0x292F7E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x292F7E4 Offset: 0x292F7E4 VA: 0x292F7E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x292F920 Offset: 0x292F920 VA: 0x292F920 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x292F928 Offset: 0x292F928 VA: 0x292F928 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x292F968 Offset: 0x292F968 VA: 0x292F968 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
