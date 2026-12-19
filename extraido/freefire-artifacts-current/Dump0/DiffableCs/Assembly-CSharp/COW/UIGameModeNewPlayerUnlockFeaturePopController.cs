// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeNewPlayerUnlockFeaturePopController : UIPopupWindowController // TypeDefIndex: 21000
{

	// Fields
	private UIGameModeNewPlayerUnlockFeaturePopView m_View; // 0xF0
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0xF8
	private JAOINJHFCPM m_MatchMode; // 0x100
	private NDBAPALGBFN m_GameMode; // 0x104
	private uint m_UnlockEventID; // 0x108
	private uint m_ActivityID; // 0x10C
	private UIModelNewPlayerUnlockFeature m_ModelUnlockFeature; // 0x110
	private GameplayAffixEventData m_ActivityEventData; // 0x118
	public Vector2 NewPlayerTitleSize; // 0x120
	public Vector2 FeatureTitleSize; // 0x128
	public Vector2 FeatureItemSize; // 0x130
	public Vector2 AffixDetailSize; // 0x138
	public UITable2.Margin NewPlayerTitleMargin; // 0x140
	public UITable2.Margin FeatureTitleMargin; // 0x148
	public UITable2.Margin FeatureItemMargin; // 0x150
	public UITable2.Margin AffixDetailMargin; // 0x158

	// Methods

	// RVA: 0x3367448 Offset: 0x3367448 VA: 0x3367448
	public static ResourceID GetResourceID() { }

	// RVA: 0x33674F4 Offset: 0x33674F4 VA: 0x33674F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33677D0 Offset: 0x33677D0 VA: 0x33677D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3367834 Offset: 0x3367834 VA: 0x3367834 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3367894 Offset: 0x3367894 VA: 0x3367894
	public void SetViewData(JAOINJHFCPM matchMode, NDBAPALGBFN gameMode, Vector3 itempos) { }

	// RVA: 0x3367A14 Offset: 0x3367A14 VA: 0x3367A14
	private void InitTable2Template() { }

	// RVA: 0x3367B9C Offset: 0x3367B9C VA: 0x3367B9C
	private void InitDetailItem() { }

	[IteratorStateMachine]
	// RVA: 0x3368040 Offset: 0x3368040 VA: 0x3368040
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3368154 Offset: 0x3368154 VA: 0x3368154
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3368294 Offset: 0x3368294 VA: 0x3368294
	private UITable2.IUITable2Item <InitTable2Template>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x33683F0 Offset: 0x33683F0 VA: 0x33683F0
	private UITable2.IUITable2Item <InitTable2Template>b__22_1() { }

	[CompilerGenerated]
	// RVA: 0x336854C Offset: 0x336854C VA: 0x336854C
	private UITable2.IUITable2Item <InitTable2Template>b__22_2() { }

	// RVA: 0x33686A8 Offset: 0x33686A8 VA: 0x33686A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33686B0 Offset: 0x33686B0 VA: 0x33686B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33686B8 Offset: 0x33686B8 VA: 0x33686B8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20999
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeNewPlayerUnlockFeaturePopController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3368128 Offset: 0x3368128 VA: 0x3368128
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x33686C0 Offset: 0x33686C0 VA: 0x33686C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x33686C4 Offset: 0x33686C4 VA: 0x33686C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x33688C8 Offset: 0x33688C8 VA: 0x33688C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x33688D0 Offset: 0x33688D0 VA: 0x33688D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3368910 Offset: 0x3368910 VA: 0x3368910 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
