// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCUserBirthYearSettingsController : UIPopupWindowController // TypeDefIndex: 18945
{

	// Fields
	private const int MinBirthYear = 1900;
	public static int AdultAge; // 0x0
	private const int DefaultBottomYearAge = 26;
	private const float BirthYearDropdownMaxShowCount = 6;
	private const int BirthYearDropdownScrollBarPanelDepthOffset = 1;
	private UIUGCUserBirthYearSettingsView m_View; // 0xF0
	private List<PopMenuData> m_BirthYearDataList; // 0xF8
	private UIPopMenuSmallControler m_BirthYearPopMenuCtrl; // 0x100
	private int m_SelectedBirthYear; // 0x108
	private int m_BirthYearDataMaxYear; // 0x10C
	private Coroutine m_ScrollBirthYearDropdownCoroutine; // 0x110
	public Action ContinueCallback; // 0x118

	// Methods

	// RVA: 0x296B49C Offset: 0x296B49C VA: 0x296B49C
	public static ResourceID GetResourceID() { }

	// RVA: 0x296B550 Offset: 0x296B550 VA: 0x296B550 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x296BDB8 Offset: 0x296BDB8 VA: 0x296BDB8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x296BFBC Offset: 0x296BFBC VA: 0x296BFBC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x296C144 Offset: 0x296C144 VA: 0x296C144
	private void OnBtnCloseClick() { }

	// RVA: 0x296C1A8 Offset: 0x296C1A8 VA: 0x296C1A8
	private void OnBtnContinueClick() { }

	// RVA: 0x296B834 Offset: 0x296B834 VA: 0x296B834
	private void InitBirthYearPopMenu() { }

	// RVA: 0x296BE24 Offset: 0x296BE24 VA: 0x296BE24
	private void ResetBirthYearSelection() { }

	// RVA: 0x296C7E0 Offset: 0x296C7E0 VA: 0x296C7E0
	private void InjectBirthYearData() { }

	// RVA: 0x296C420 Offset: 0x296C420 VA: 0x296C420
	private void InitBirthYearData() { }

	// RVA: 0x296C984 Offset: 0x296C984 VA: 0x296C984
	private void OnBirthYearSelected(object data) { }

	// RVA: 0x296C840 Offset: 0x296C840 VA: 0x296C840
	private void RefreshBirthYearDataSelection() { }

	// RVA: 0x296BC48 Offset: 0x296BC48 VA: 0x296BC48
	private void RefreshContinueButtonState() { }

	// RVA: 0x296C29C Offset: 0x296C29C VA: 0x296C29C
	private bool CanContinue() { }

	// RVA: 0x296CA70 Offset: 0x296CA70 VA: 0x296CA70
	private void OnBirthYearPopMenuOpen() { }

	// RVA: 0x296CBB4 Offset: 0x296CBB4 VA: 0x296CBB4
	private void OnBirthYearPopMenuClose() { }

	[IteratorStateMachine]
	// RVA: 0x296CB04 Offset: 0x296CB04 VA: 0x296CB04
	private IEnumerator ScrollBirthYearDropdownToDefaultPosition() { }

	// RVA: 0x296CC40 Offset: 0x296CC40 VA: 0x296CC40
	private UIScrollView GetActiveBirthYearScrollView() { }

	// RVA: 0x296CDCC Offset: 0x296CDCC VA: 0x296CDCC
	private List<UIPopMenuItemSmallController> GetBirthYearDropdownItemControllers() { }

	// RVA: 0x296CF94 Offset: 0x296CF94 VA: 0x296CF94
	private void RefreshBirthYearDropdownScrollBar(UIScrollView scrollView) { }

	// RVA: 0x296D200 Offset: 0x296D200 VA: 0x296D200
	private void RefreshBirthYearDropdownScrollBarDepth(UIScrollView scrollView, UIScrollBar scrollBar) { }

	// RVA: 0x296C04C Offset: 0x296C04C VA: 0x296C04C
	private void HideBirthYearDropdownScrollBar() { }

	// RVA: 0x296D400 Offset: 0x296D400 VA: 0x296D400
	public void .ctor() { }

	// RVA: 0x296D48C Offset: 0x296D48C VA: 0x296D48C
	private static void .cctor() { }

	// RVA: 0x296D4DC Offset: 0x296D4DC VA: 0x296D4DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x296D4E4 Offset: 0x296D4E4 VA: 0x296D4E4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x296D4EC Offset: 0x296D4EC VA: 0x296D4EC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18943
{

	// Fields
	public static readonly UIUGCUserBirthYearSettingsController.<>c <>9; // 0x0
	public static Comparison<UIPopMenuItemSmallController> <>9__30_0; // 0x8

	// Methods

	// RVA: 0x296D4F4 Offset: 0x296D4F4 VA: 0x296D4F4
	private static void .cctor() { }

	// RVA: 0x296D558 Offset: 0x296D558 VA: 0x296D558
	public void .ctor() { }

	// RVA: 0x296D560 Offset: 0x296D560 VA: 0x296D560
	internal int <GetBirthYearDropdownItemControllers>b__30_0(UIPopMenuItemSmallController left, UIPopMenuItemSmallController right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollBirthYearDropdownToDefaultPosition>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18944
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCUserBirthYearSettingsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x296CC14 Offset: 0x296CC14 VA: 0x296CC14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x296D5DC Offset: 0x296D5DC VA: 0x296D5DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x296D5E0 Offset: 0x296D5E0 VA: 0x296D5E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x296D948 Offset: 0x296D948 VA: 0x296D948 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x296D950 Offset: 0x296D950 VA: 0x296D950 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x296D990 Offset: 0x296D990 VA: 0x296D990 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
