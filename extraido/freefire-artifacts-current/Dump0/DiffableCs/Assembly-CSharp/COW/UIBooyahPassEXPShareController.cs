// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassEXPShareController : UIBaseController, IEasyList, IUIModelDataChangeObserver, IGuideQueueContainer // TypeDefIndex: 16018
{

	// Fields
	private UIModelBooyahPass m_ModelBooyahPass; // 0xB0
	private UIBooyahPassEXPShareView m_View; // 0xB8
	private GuideQueue m_GuideQueue; // 0xC0
	private List<BooyahPassShareExpData> m_palyerInfoList; // 0xC8
	private List<Action> m_ItemShareCtrlRefreshUIAction; // 0xD0
	private Coroutine m_PlayClaimVfxCoroutine; // 0xD8
	private Coroutine m_PlaySendVfxCoroutine; // 0xE0
	private float m_ClaimVfxTime; // 0xE8
	private float m_SendVfxTime; // 0xEC
	private float m_GainLabelVfxTime; // 0xF0
	private UIBooyahPassEXPShareController.ESendOrClaimBtnState m_BtnState; // 0xF4
	private const string GUIDE_EXPSHARE_STEP1_KEY = "BooyahPassExpShare_Step1_Account{0}";
	private const string GUIDE_EXPSHARE_STEP2_KEY = "BooyahPassExpShare_Step2_Account{0}";
	private static string GAINED_EXP_KEY; // 0x0

	// Methods

	// RVA: 0x1BAF568 Offset: 0x1BAF568 VA: 0x1BAF568
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BAF60C Offset: 0x1BAF60C VA: 0x1BAF60C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BAFE24 Offset: 0x1BAFE24 VA: 0x1BAFE24 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1BAFE8C Offset: 0x1BAFE8C VA: 0x1BAFE8C
	private void OnCloseBntClick() { }

	// RVA: 0x1BAFFC8 Offset: 0x1BAFFC8 VA: 0x1BAFFC8
	private void OnMaskClick() { }

	// RVA: 0x1BB0104 Offset: 0x1BB0104 VA: 0x1BB0104
	private void OnRuleClick() { }

	// RVA: 0x1BB057C Offset: 0x1BB057C VA: 0x1BB057C
	private void OnLeaderBoardBtnClick() { }

	// RVA: 0x1BB0734 Offset: 0x1BB0734 VA: 0x1BB0734
	private void OnAddFriendBtnClick() { }

	// RVA: 0x1BB08AC Offset: 0x1BB08AC VA: 0x1BB08AC
	private void OnAllClaimBtnClick() { }

	// RVA: 0x1BAFB3C Offset: 0x1BAFB3C VA: 0x1BAFB3C
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x1BAFD80 Offset: 0x1BAFD80 VA: 0x1BAFD80
	public void RefreshView() { }

	// RVA: 0x1BB0EA0 Offset: 0x1BB0EA0 VA: 0x1BB0EA0
	public void RefreshEasyList() { }

	// RVA: 0x1BAF89C Offset: 0x1BAF89C VA: 0x1BAF89C
	private void AddEventDelegate() { }

	// RVA: 0x1BB0B68 Offset: 0x1BB0B68 VA: 0x1BB0B68
	private void SetGainLabel() { }

	// RVA: 0x1BB0FD8 Offset: 0x1BB0FD8 VA: 0x1BB0FD8
	private void RefreshClaimOrSendBtn() { }

	// RVA: 0x1BB0D8C Offset: 0x1BB0D8C VA: 0x1BB0D8C
	private void RefreshUIStateByFriend() { }

	// RVA: 0x1BAFC78 Offset: 0x1BAFC78 VA: 0x1BAFC78
	private void SetGainLabelVfxTime() { }

	// RVA: 0x1BB1300 Offset: 0x1BB1300 VA: 0x1BB1300 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1BB1368 Offset: 0x1BB1368 VA: 0x1BB1368 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1BB1688 Offset: 0x1BB1688 VA: 0x1BB1688
	private void Update() { }

	// RVA: 0x1BB1C6C Offset: 0x1BB1C6C VA: 0x1BB1C6C Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1BB2114 Offset: 0x1BB2114 VA: 0x1BB2114 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1BB2198 Offset: 0x1BB2198 VA: 0x1BB2198
	private bool ShowExpShareItemClaimVfx(List<ulong> claimExpPlayerList) { }

	// RVA: 0x1BB17DC Offset: 0x1BB17DC VA: 0x1BB17DC
	private void RefreshUIAfterClaim(List<ulong> claimExpPlayerList, bool needRefreshEasyList, List<ulong> realSendPlayerList) { }

	// RVA: 0x1BB1928 Offset: 0x1BB1928 VA: 0x1BB1928
	private void RefreshUIAfterSend(ulong accountID, bool needRefreshEasyList) { }

	[IteratorStateMachine]
	// RVA: 0x1BB2994 Offset: 0x1BB2994 VA: 0x1BB2994
	private IEnumerator PlaySendVfx(Action sendAction, bool needRefreshEasyList) { }

	[IteratorStateMachine]
	// RVA: 0x1BB27DC Offset: 0x1BB27DC VA: 0x1BB27DC
	private IEnumerator PlayFlyAndShiningVfx(bool needRefreshEasyList, List<ulong> realSendPlayerList) { }

	// RVA: 0x1BB2AC4 Offset: 0x1BB2AC4 VA: 0x1BB2AC4
	private void RefreshShareItemUI() { }

	// RVA: 0x1BB2C98 Offset: 0x1BB2C98 VA: 0x1BB2C98 Slot: 62
	public GameObject GetGuideMask() { }

	// RVA: 0x1BB2D00 Offset: 0x1BB2D00 VA: 0x1BB2D00 Slot: 63
	public UICommonGuideController OpenGuideController(string stepKey) { }

	// RVA: 0x1BB2DF4 Offset: 0x1BB2DF4 VA: 0x1BB2DF4 Slot: 60
	public bool IsAvailable() { }

	// RVA: 0x1BB2EC8 Offset: 0x1BB2EC8 VA: 0x1BB2EC8 Slot: 61
	public bool IsStepAvailable(string stepKey, out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x1BB34FC Offset: 0x1BB34FC VA: 0x1BB34FC
	public void .ctor() { }

	// RVA: 0x1BB35B4 Offset: 0x1BB35B4 VA: 0x1BB35B4
	private static void .cctor() { }

	// RVA: 0x1BB3620 Offset: 0x1BB3620 VA: 0x1BB3620
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BB3628 Offset: 0x1BB3628 VA: 0x1BB3628
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESendOrClaimBtnState // TypeDefIndex: 16010
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassEXPShareController.ESendOrClaimBtnState None = 0;
	public const UIBooyahPassEXPShareController.ESendOrClaimBtnState Claim = 1;
	public const UIBooyahPassEXPShareController.ESendOrClaimBtnState Send = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 16011
{

	// Fields
	public ulong item; // 0x10

	// Methods

	// RVA: 0x1BB26FC Offset: 0x1BB26FC VA: 0x1BB26FC
	public void .ctor() { }

	// RVA: 0x1BB3630 Offset: 0x1BB3630 VA: 0x1BB3630
	internal bool <ShowExpShareItemClaimVfx>b__0(BooyahPassShareExpData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_1 // TypeDefIndex: 16012
{

	// Fields
	public int idIndex; // 0x10
	public UIBooyahPassEXPShareItemController itemCtrl; // 0x18
	public BooyahPassShareExpData tmpItem; // 0x20

	// Methods

	// RVA: 0x1BB2704 Offset: 0x1BB2704 VA: 0x1BB2704
	public void .ctor() { }

	// RVA: 0x1BB366C Offset: 0x1BB366C VA: 0x1BB366C
	internal void <ShowExpShareItemClaimVfx>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 16013
{

	// Fields
	public ulong accountID; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x1BB28B4 Offset: 0x1BB28B4 VA: 0x1BB28B4
	public void .ctor() { }

	// RVA: 0x1BB37B0 Offset: 0x1BB37B0 VA: 0x1BB37B0
	internal bool <RefreshUIAfterSend>b__0(BooyahPassShareExpData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_1 // TypeDefIndex: 16014
{

	// Fields
	public UIBooyahPassEXPShareItemController itemCtrl; // 0x10
	public BooyahPassShareExpData tmpItem; // 0x18
	public UIBooyahPassEXPShareController.<>c__DisplayClass39_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x1BB28BC Offset: 0x1BB28BC VA: 0x1BB28BC
	public void .ctor() { }

	// RVA: 0x1BB37EC Offset: 0x1BB37EC VA: 0x1BB37EC
	internal void <RefreshUIAfterSend>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 16015
{

	// Fields
	public ulong item; // 0x10

	// Methods

	// RVA: 0x1BB3938 Offset: 0x1BB3938 VA: 0x1BB3938
	public void .ctor() { }

	// RVA: 0x1BB3940 Offset: 0x1BB3940 VA: 0x1BB3940
	internal bool <PlayFlyAndShiningVfx>b__0(BooyahPassShareExpData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayFlyAndShiningVfx>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16016
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassEXPShareController <>4__this; // 0x20
	public bool needRefreshEasyList; // 0x28
	public List<ulong> realSendPlayerList; // 0x30
	private float <duration>5__2; // 0x38
	private List<UIBooyahPassEXPShareItemController> <shareItemCtrlList>5__3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BB2A98 Offset: 0x1BB2A98 VA: 0x1BB2A98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BB397C Offset: 0x1BB397C VA: 0x1BB397C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BB3980 Offset: 0x1BB3980 VA: 0x1BB3980 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BB4394 Offset: 0x1BB4394 VA: 0x1BB4394 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BB439C Offset: 0x1BB439C VA: 0x1BB439C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BB43DC Offset: 0x1BB43DC VA: 0x1BB43DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlaySendVfx>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16017
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassEXPShareController <>4__this; // 0x20
	public bool needRefreshEasyList; // 0x28
	public Action sendAction; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BB2A6C Offset: 0x1BB2A6C VA: 0x1BB2A6C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BB43E4 Offset: 0x1BB43E4 VA: 0x1BB43E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BB43E8 Offset: 0x1BB43E8 VA: 0x1BB43E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BB458C Offset: 0x1BB458C VA: 0x1BB458C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BB4594 Offset: 0x1BB4594 VA: 0x1BB4594 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BB45D4 Offset: 0x1BB45D4 VA: 0x1BB45D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
