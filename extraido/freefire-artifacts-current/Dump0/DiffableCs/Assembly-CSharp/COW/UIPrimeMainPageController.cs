// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeMainPageController : UIBaseController // TypeDefIndex: 18293
{

	// Fields
	private UIPrimeMainPageView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private uint m_CurrentShowLevel; // 0xC0
	private List<UIPrimePrivilegeNormalItemController> m_PrivilegeCtrls; // 0xC8
	private uint m_NextLevelPrivilegeId; // 0xD0
	private UIPrimePrivilegeBadgeController m_BadgeController; // 0xD8
	private const float PROGRESS_ANIMATION_DURATION = 1;
	private float m_ProgressAnimationDuration; // 0xE0
	private Coroutine m_ProgressAnimationCoroutine; // 0xE8
	private uint m_ProgressAnimationTimerID; // 0xF0

	// Methods

	// RVA: 0x26F506C Offset: 0x26F506C VA: 0x26F506C
	public static ResourceID GetResourceID() { }

	// RVA: 0x26F5118 Offset: 0x26F5118 VA: 0x26F5118 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26F55B4 Offset: 0x26F55B4 VA: 0x26F55B4
	private void OnEnable() { }

	// RVA: 0x26F5710 Offset: 0x26F5710 VA: 0x26F5710
	private void OnDisable() { }

	// RVA: 0x26F5DA4 Offset: 0x26F5DA4 VA: 0x26F5DA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26F5514 Offset: 0x26F5514 VA: 0x26F5514
	public void InitMainPageInfo() { }

	// RVA: 0x26F5E94 Offset: 0x26F5E94 VA: 0x26F5E94
	private void RefreshMainPage() { }

	// RVA: 0x26F5F14 Offset: 0x26F5F14 VA: 0x26F5F14
	private void RefreshLeftBadge() { }

	// RVA: 0x26F6128 Offset: 0x26F6128 VA: 0x26F6128
	private void RefreshLevelInfo() { }

	// RVA: 0x26F5614 Offset: 0x26F5614 VA: 0x26F5614
	private void UpdateProgress() { }

	// RVA: 0x26F7560 Offset: 0x26F7560 VA: 0x26F7560
	private void SetMaxLevelLabel() { }

	// RVA: 0x26F7C08 Offset: 0x26F7C08 VA: 0x26F7C08
	private void RefreshPrimePointsLabelStyle(bool isMax) { }

	// RVA: 0x26F584C Offset: 0x26F584C VA: 0x26F584C
	private int GetLevelNeedPoint() { }

	// RVA: 0x26F5994 Offset: 0x26F5994 VA: 0x26F5994
	private void UpdateProgressDirectly(int levelNeedPoint) { }

	// RVA: 0x26F647C Offset: 0x26F647C VA: 0x26F647C
	private void RefreshChargeDesc() { }

	// RVA: 0x26F6C74 Offset: 0x26F6C74 VA: 0x26F6C74
	private void RefreshPrivileges() { }

	// RVA: 0x26F7440 Offset: 0x26F7440 VA: 0x26F7440
	private void RefreshSwitchBtn() { }

	// RVA: 0x26F7828 Offset: 0x26F7828 VA: 0x26F7828
	private bool CheckShouldPlayProgressAnimation(int levelNeedPoint) { }

	// RVA: 0x26F78F8 Offset: 0x26F78F8 VA: 0x26F78F8
	private void UpdateProgressByAnimation(int levelNeedPoint) { }

	[IteratorStateMachine]
	// RVA: 0x26F7D90 Offset: 0x26F7D90 VA: 0x26F7D90
	private IEnumerator PlayProgressAnimationCoroutine(int levelNeedPoint) { }

	// RVA: 0x26F76E4 Offset: 0x26F76E4 VA: 0x26F76E4
	private void ResetProgressUpdateState() { }

	// RVA: 0x26F7E84 Offset: 0x26F7E84 VA: 0x26F7E84
	private void OnSwitchLeftBtnClick() { }

	// RVA: 0x26F7EF0 Offset: 0x26F7EF0 VA: 0x26F7EF0
	private void OnSwitchRightBtnClick() { }

	// RVA: 0x26F7F5C Offset: 0x26F7F5C VA: 0x26F7F5C
	private void OnGotoTopupClick() { }

	// RVA: 0x26F80A8 Offset: 0x26F80A8 VA: 0x26F80A8
	private void OnNextLevelBtnClick() { }

	// RVA: 0x26F8260 Offset: 0x26F8260 VA: 0x26F8260
	public void .ctor() { }

	// RVA: 0x26F8324 Offset: 0x26F8324 VA: 0x26F8324
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26F832C Offset: 0x26F832C VA: 0x26F832C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 18291
{

	// Fields
	public UIPrimeMainPageController <>4__this; // 0x10
	public int levelNeedPoint; // 0x18

	// Methods

	// RVA: 0x26F7D88 Offset: 0x26F7D88 VA: 0x26F7D88
	public void .ctor() { }

	// RVA: 0x26F8334 Offset: 0x26F8334 VA: 0x26F8334
	internal void <UpdateProgressByAnimation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnimationCoroutine>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18292
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimeMainPageController <>4__this; // 0x20
	public int levelNeedPoint; // 0x28
	private float <elapsedTime>5__2; // 0x2C
	private float <progressAnimationStartValue>5__3; // 0x30
	private float <progressAnimationTargetValue>5__4; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26F7E58 Offset: 0x26F7E58 VA: 0x26F7E58
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26F849C Offset: 0x26F849C VA: 0x26F849C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26F84A0 Offset: 0x26F84A0 VA: 0x26F84A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26F8D8C Offset: 0x26F8D8C VA: 0x26F8D8C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26F8D94 Offset: 0x26F8D94 VA: 0x26F8D94 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26F8DD4 Offset: 0x26F8DD4 VA: 0x26F8DD4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
