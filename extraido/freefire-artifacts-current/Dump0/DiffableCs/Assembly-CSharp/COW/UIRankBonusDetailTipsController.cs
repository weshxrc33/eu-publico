// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRankBonusDetailTipsController : UIPopupWindowController // TypeDefIndex: 23214
{

	// Fields
	private UIRankBonusDetailTipsView m_View; // 0xF0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xF8
	private UIModelLadderMatch m_ModelBRLadderMatch; // 0x100
	private UIModelInventory m_ModelInventory; // 0x108
	private UIRoot m_UIRoot; // 0x110
	private const float m_HeightSpace = 40;
	private uint m_MatchMode; // 0x118
	private bool m_HasBonus; // 0x11C

	// Methods

	// RVA: 0x3E98470 Offset: 0x3E98470 VA: 0x3E98470
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E9851C Offset: 0x3E9851C VA: 0x3E9851C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E98870 Offset: 0x3E98870 VA: 0x3E98870 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3E988D0 Offset: 0x3E988D0 VA: 0x3E988D0
	public void SetViewData(uint matchMode, Vector3 itempos) { }

	[IteratorStateMachine]
	// RVA: 0x3E9ADD4 Offset: 0x3E9ADD4 VA: 0x3E9ADD4
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3E9A534 Offset: 0x3E9A534 VA: 0x3E9A534
	private void RefreshProtectContainer() { }

	// RVA: 0x3E9937C Offset: 0x3E9937C VA: 0x3E9937C
	private void RefreshDailyFirstWinContainer() { }

	// RVA: 0x3E98E40 Offset: 0x3E98E40 VA: 0x3E98E40
	private void RefreshCrossModeBonusContainer() { }

	// RVA: 0x3E98AA4 Offset: 0x3E98AA4 VA: 0x3E98AA4
	private void RefreshMapBonusContainer() { }

	// RVA: 0x3E9A2DC Offset: 0x3E9A2DC VA: 0x3E9A2DC
	private void RefreshDoubleWinContainer() { }

	// RVA: 0x3E9AEE8 Offset: 0x3E9AEE8 VA: 0x3E9AEE8
	public void .ctor() { }

	// RVA: 0x3E9AEF0 Offset: 0x3E9AEF0 VA: 0x3E9AEF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E9AEF8 Offset: 0x3E9AEF8 VA: 0x3E9AEF8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23212
{

	// Fields
	public static readonly UIRankBonusDetailTipsController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__14_0; // 0x8
	public static Converter<uint, object> <>9__14_1; // 0x10
	public static Predicate<uint> <>9__14_2; // 0x18
	public static Converter<uint, object> <>9__14_3; // 0x20

	// Methods

	// RVA: 0x3E9AF00 Offset: 0x3E9AF00 VA: 0x3E9AF00
	private static void .cctor() { }

	// RVA: 0x3E9AF64 Offset: 0x3E9AF64 VA: 0x3E9AF64
	public void .ctor() { }

	// RVA: 0x3E9AF6C Offset: 0x3E9AF6C VA: 0x3E9AF6C
	internal bool <RefreshDailyFirstWinContainer>b__14_0(uint i) { }

	// RVA: 0x3E9AF78 Offset: 0x3E9AF78 VA: 0x3E9AF78
	internal object <RefreshDailyFirstWinContainer>b__14_1(uint s) { }

	// RVA: 0x3E9AFDC Offset: 0x3E9AFDC VA: 0x3E9AFDC
	internal bool <RefreshDailyFirstWinContainer>b__14_2(uint i) { }

	// RVA: 0x3E9AFE8 Offset: 0x3E9AFE8 VA: 0x3E9AFE8
	internal object <RefreshDailyFirstWinContainer>b__14_3(uint s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23213
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRankBonusDetailTipsController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E9AEBC Offset: 0x3E9AEBC VA: 0x3E9AEBC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E9B04C Offset: 0x3E9B04C VA: 0x3E9B04C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E9B050 Offset: 0x3E9B050 VA: 0x3E9B050 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E9B264 Offset: 0x3E9B264 VA: 0x3E9B264 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E9B26C Offset: 0x3E9B26C VA: 0x3E9B26C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E9B2AC Offset: 0x3E9B2AC VA: 0x3E9B2AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
