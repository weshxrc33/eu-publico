// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisGuideController : UIBaseController // TypeDefIndex: 17955
{

	// Fields
	private UIHudMetropolisGuideView m_View; // 0xB0
	private uint m_LastGuideMissionId; // 0xB8
	private UIHudMetropolisNewMissionGuideController m_HudNewMissionGuide; // 0xC0
	private Coroutine m_EffectCoroutine; // 0xC8

	// Methods

	// RVA: 0x2525D08 Offset: 0x2525D08 VA: 0x2525D08
	public static ResourceID GetResourceID() { }

	// RVA: 0x2525DB4 Offset: 0x2525DB4 VA: 0x2525DB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2526548 Offset: 0x2526548 VA: 0x2526548 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2526694 Offset: 0x2526694 VA: 0x2526694
	public void ShowContent(bool isShow) { }

	// RVA: 0x2526710 Offset: 0x2526710 VA: 0x2526710
	public Vector3 GetTokenFlyStartPos() { }

	// RVA: 0x2526780 Offset: 0x2526780 VA: 0x2526780
	private void OnClickMissionBtn() { }

	// RVA: 0x2526840 Offset: 0x2526840 VA: 0x2526840
	private void OnClickGuideBtn() { }

	// RVA: 0x2526A68 Offset: 0x2526A68 VA: 0x2526A68
	private void OnRefreshGuideMission() { }

	// RVA: 0x25271D4 Offset: 0x25271D4 VA: 0x25271D4
	private void OnUpdateGuideMissionData(uint missionId) { }

	[IteratorStateMachine]
	// RVA: 0x2527124 Offset: 0x2527124 VA: 0x2527124
	private IEnumerator PlayAnim() { }

	// RVA: 0x2526F58 Offset: 0x2526F58 VA: 0x2526F58
	private void UpdateMissionData(GNHDFAMHMPH mission) { }

	// RVA: 0x252624C Offset: 0x252624C VA: 0x252624C
	private void OnUpdateBonus() { }

	// RVA: 0x2527368 Offset: 0x2527368 VA: 0x2527368
	public void .ctor() { }

	// RVA: 0x25273F0 Offset: 0x25273F0 VA: 0x25273F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25273F8 Offset: 0x25273F8 VA: 0x25273F8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17954
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisGuideController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x252733C Offset: 0x252733C VA: 0x252733C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2527400 Offset: 0x2527400 VA: 0x2527400 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2527404 Offset: 0x2527404 VA: 0x2527404 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2527560 Offset: 0x2527560 VA: 0x2527560 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2527568 Offset: 0x2527568 VA: 0x2527568 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x25275A8 Offset: 0x25275A8 VA: 0x25275A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
