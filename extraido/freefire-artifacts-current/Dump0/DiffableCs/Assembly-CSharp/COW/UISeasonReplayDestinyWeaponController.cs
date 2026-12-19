// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonReplayDestinyWeaponController : UIBaseController, IUISeasonReplayItem // TypeDefIndex: 23412
{

	// Fields
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0xB0
	private UISeasonReplayDestinyWeaponOneController m_OneCtrl; // 0xB8
	private UISeasonReplayDestinyWeaponTwoController m_TwoCtrl; // 0xC0
	private UISeasonReplayDestinyWeaponThreeController m_ThreeCtrl; // 0xC8
	public static Dictionary<uint, string> DicWeaponTag_Key; // 0x0
	private bool m_IsBR; // 0xD0
	private EDestinyWeaponType m_PreviewType; // 0xD4

	// Methods

	// RVA: 0x3F6C954 Offset: 0x3F6C954 VA: 0x3F6C954
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F6CA00 Offset: 0x3F6CA00 VA: 0x3F6CA00
	private static void .cctor() { }

	// RVA: 0x3F6CB30 Offset: 0x3F6CB30 VA: 0x3F6CB30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F6CBF4 Offset: 0x3F6CBF4 VA: 0x3F6CBF4 Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x3F6D194 Offset: 0x3F6D194 VA: 0x3F6D194 Slot: 56
	public void Selected(bool isFirstEnter) { }

	[IteratorStateMachine]
	// RVA: 0x3F6D424 Offset: 0x3F6D424 VA: 0x3F6D424
	private IEnumerator DelayedAction(Action action) { }

	// RVA: 0x3F6D514 Offset: 0x3F6D514 VA: 0x3F6D514 Slot: 57
	public void UnSelected() { }

	// RVA: 0x3F6D6CC Offset: 0x3F6D6CC VA: 0x3F6D6CC Slot: 59
	public void HidePreview() { }

	// RVA: 0x3F6D860 Offset: 0x3F6D860 VA: 0x3F6D860 Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x3F6D9F4 Offset: 0x3F6D9F4 VA: 0x3F6D9F4 Slot: 61
	public void HideView() { }

	// RVA: 0x3F6DBB4 Offset: 0x3F6DBB4 VA: 0x3F6DBB4 Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x3F6DD8C Offset: 0x3F6DD8C VA: 0x3F6DD8C Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x3F6DF68 Offset: 0x3F6DF68 VA: 0x3F6DF68 Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	// RVA: 0x3F6E13C Offset: 0x3F6E13C VA: 0x3F6E13C
	public void .ctor() { }

	// RVA: 0x3F6E1C4 Offset: 0x3F6E1C4 VA: 0x3F6E1C4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayedAction>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23411
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action action; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F6D4E8 Offset: 0x3F6D4E8 VA: 0x3F6D4E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F6E1CC Offset: 0x3F6E1CC VA: 0x3F6E1CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F6E1D0 Offset: 0x3F6E1D0 VA: 0x3F6E1D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F6E254 Offset: 0x3F6E254 VA: 0x3F6E254 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F6E25C Offset: 0x3F6E25C VA: 0x3F6E25C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F6E29C Offset: 0x3F6E29C VA: 0x3F6E29C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
