// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class PreviewStoryCgShowUIComp : UIBaseController // TypeDefIndex: 13813
{

	// Fields
	private PreviewStoryCgComp m_StoryCgInstance; // 0xB0
	public UIButton m_Sharebtn; // 0xB8
	public UIButton m_Replaybtn; // 0xC0
	public UIButton m_Funcbtn; // 0xC8
	public UITexture m_BgTex; // 0xD0
	public UILabel m_FunTxt; // 0xD8
	private bool m_isLevelup; // 0xE0
	private bool m_ShowFuncBtn; // 0xE1
	public GameObject Eppanel; // 0xE8
	public GameObject MallPanel; // 0xF0
	public GameObject GachaPanel; // 0xF8
	public UILabel Subtitle; // 0x100
	public UILabel ContinueLabel; // 0x108

	// Methods

	// RVA: 0x6A2D0E0 Offset: 0x6A2D0E0 VA: 0x6A2D0E0
	public void SetStoryCGInstance(PreviewStoryCgComp ins) { }

	// RVA: 0x6A2D148 Offset: 0x6A2D148 VA: 0x6A2D148
	public void InitShowUI(bool isHas, bool showFuncBtn = true) { }

	// RVA: 0x6A2D6A0 Offset: 0x6A2D6A0 VA: 0x6A2D6A0
	public void PlaySubtitle(string subtitleStr) { }

	// RVA: 0x6A2D77C Offset: 0x6A2D77C VA: 0x6A2D77C
	public void StopSubtitle() { }

	// RVA: 0x6A2E04C Offset: 0x6A2E04C VA: 0x6A2E04C
	protected bool CheckItemIsBuy(uint itemid) { }

	// RVA: 0x6A2E16C Offset: 0x6A2E16C VA: 0x6A2E16C Slot: 14
	protected override void Awake() { }

	// RVA: 0x6A2E348 Offset: 0x6A2E348 VA: 0x6A2E348
	private void OnbtnShare() { }

	// RVA: 0x6A2E558 Offset: 0x6A2E558 VA: 0x6A2E558 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x6A2E698 Offset: 0x6A2E698 VA: 0x6A2E698 Slot: 47
	public override void AfterScreenshot() { }

	[IteratorStateMachine]
	// RVA: 0x6A2E4B0 Offset: 0x6A2E4B0 VA: 0x6A2E4B0
	private IEnumerator SetSharePreviewPos() { }

	// RVA: 0x6A2E804 Offset: 0x6A2E804 VA: 0x6A2E804
	private void OnbtnReplay() { }

	// RVA: 0x6A2E8D0 Offset: 0x6A2E8D0 VA: 0x6A2E8D0
	private void ClearStoryCG() { }

	// RVA: 0x6A2E99C Offset: 0x6A2E99C VA: 0x6A2E99C
	private void OnbtnFunc() { }

	// RVA: 0x6A2EB38 Offset: 0x6A2EB38 VA: 0x6A2EB38
	public void .ctor() { }

	// RVA: 0x6A2EBD0 Offset: 0x6A2EBD0 VA: 0x6A2EBD0
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x6A2EBD8 Offset: 0x6A2EBD8 VA: 0x6A2EBD8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x6A2EBE0 Offset: 0x6A2EBE0 VA: 0x6A2EBE0
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetSharePreviewPos>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13812
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PreviewStoryCgShowUIComp <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6A2E7D8 Offset: 0x6A2E7D8 VA: 0x6A2E7D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6A2EBE8 Offset: 0x6A2EBE8 VA: 0x6A2EBE8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6A2EBEC Offset: 0x6A2EBEC VA: 0x6A2EBEC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6A2EE48 Offset: 0x6A2EE48 VA: 0x6A2EE48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6A2EE50 Offset: 0x6A2EE50 VA: 0x6A2EE50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6A2EE90 Offset: 0x6A2EE90 VA: 0x6A2EE90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
