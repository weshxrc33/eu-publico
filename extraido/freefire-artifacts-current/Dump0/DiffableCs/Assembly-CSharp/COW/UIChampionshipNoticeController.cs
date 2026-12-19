// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipNoticeController : UIPopupWindowController // TypeDefIndex: 16155
{

	// Fields
	private UIChampionshipNoticePopupView m_View; // 0xF0
	private ChampionshipSettingDesc m_SettingInfo; // 0xF8
	private List<string> m_CDNUrlList; // 0x100
	private List<uint> m_GoPosList; // 0x108
	private List<uint> m_SubGoPosList; // 0x110
	private int m_selectedIndex; // 0x118
	private List<UIChampionshipNoticeDotController> m_DotCtrls; // 0x120
	private List<UIChampionshipNoticeItemController> m_NetworkTextures; // 0x128

	// Methods

	// RVA: 0x1C64500 Offset: 0x1C64500 VA: 0x1C64500
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C645A4 Offset: 0x1C645A4 VA: 0x1C645A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C648E4 Offset: 0x1C648E4 VA: 0x1C648E4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C64940 Offset: 0x1C64940 VA: 0x1C64940 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C649A8 Offset: 0x1C649A8 VA: 0x1C649A8
	public void SetData(List<string> CDNUrlList, List<uint> goPosList, List<uint> subGoPosList) { }

	// RVA: 0x1C64A54 Offset: 0x1C64A54 VA: 0x1C64A54
	private void RefreshView() { }

	[IteratorStateMachine]
	// RVA: 0x1C64FDC Offset: 0x1C64FDC VA: 0x1C64FDC
	private IEnumerator AutoScrollItem() { }

	// RVA: 0x1C650B0 Offset: 0x1C650B0 VA: 0x1C650B0
	private void OnAutoScrollAdItem(int next = 1) { }

	// RVA: 0x1C65214 Offset: 0x1C65214 VA: 0x1C65214
	private void OnLeftBtnClick() { }

	// RVA: 0x1C65270 Offset: 0x1C65270 VA: 0x1C65270
	private void OnRightBtnClick() { }

	// RVA: 0x1C652CC Offset: 0x1C652CC VA: 0x1C652CC
	private void GetCenterItem(GameObject centeredObject) { }

	// RVA: 0x1C65478 Offset: 0x1C65478 VA: 0x1C65478
	public void .ctor() { }

	// RVA: 0x1C6562C Offset: 0x1C6562C VA: 0x1C6562C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C65634 Offset: 0x1C65634 VA: 0x1C65634
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C6563C Offset: 0x1C6563C VA: 0x1C6563C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollItem>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16154
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChampionshipNoticeController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C65084 Offset: 0x1C65084 VA: 0x1C65084
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C65644 Offset: 0x1C65644 VA: 0x1C65644 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C65648 Offset: 0x1C65648 VA: 0x1C65648 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C65704 Offset: 0x1C65704 VA: 0x1C65704 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C6570C Offset: 0x1C6570C VA: 0x1C6570C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C6574C Offset: 0x1C6574C VA: 0x1C6574C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
