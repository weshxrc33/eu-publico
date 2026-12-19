// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeGameplayAffixPreviewController : UIBaseController // TypeDefIndex: 16774
{

	// Fields
	private int m_PreviewSequenceIdx; // 0xAC
	protected UIGameModeGameplayAffixPreviewView m_View; // 0xB0
	protected UIGameModeGameplayAffixPreviewParameters m_Parameters; // 0xB8
	private UIGameModeGameplayAffixPreviewItemViewData[] m_ViewDataArray; // 0xC0
	private Coroutine m_SequenceCoroutine; // 0xC8

	// Properties
	public bool IsAvailable { get; }

	// Methods

	// RVA: 0x1F2BD7C Offset: 0x1F2BD7C VA: 0x1F2BD7C
	public bool get_IsAvailable() { }

	// RVA: 0x1F2BE5C Offset: 0x1F2BE5C VA: 0x1F2BE5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F2BF08 Offset: 0x1F2BF08 VA: 0x1F2BF08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F2C100 Offset: 0x1F2C100 VA: 0x1F2C100
	private void SetupDefaultState() { }

	// RVA: 0x1F2C2F0 Offset: 0x1F2C2F0 VA: 0x1F2C2F0
	private void PopulateEntry1(UIGameModeGameplayAffixPreviewItemViewData viewData) { }

	// RVA: 0x1F2C3FC Offset: 0x1F2C3FC VA: 0x1F2C3FC
	private void PopulateSingleEntry() { }

	// RVA: 0x1F2C4E0 Offset: 0x1F2C4E0 VA: 0x1F2C4E0
	private void TryStopSequenceCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x1F2C56C Offset: 0x1F2C56C VA: 0x1F2C56C
	private IEnumerator PlaySequence() { }

	[IteratorStateMachine]
	// RVA: 0x1F2C648 Offset: 0x1F2C648 VA: 0x1F2C648 Slot: 56
	protected virtual IEnumerator ClosePreviewAfterAnimation() { }

	// RVA: 0x1F2C724 Offset: 0x1F2C724 VA: 0x1F2C724
	private void OnSkipBtnClick() { }

	// RVA: 0x1F2C1EC Offset: 0x1F2C1EC VA: 0x1F2C1EC
	private void AddEventDelegates() { }

	// RVA: 0x1F2C808 Offset: 0x1F2C808 VA: 0x1F2C808
	public void SetViewData(UIGameModeGameplayAffixPreviewItemViewData[] viewDataArray) { }

	// RVA: 0x1F2C904 Offset: 0x1F2C904 VA: 0x1F2C904
	public bool Play() { }

	// RVA: 0x1F2CA60 Offset: 0x1F2CA60 VA: 0x1F2CA60
	public void AdjustPanelDepthWithBase(int dropdownBaseDepth) { }

	// RVA: 0x1F2CADC Offset: 0x1F2CADC VA: 0x1F2CADC
	public void .ctor() { }

	// RVA: 0x1F2CB64 Offset: 0x1F2CB64 VA: 0x1F2CB64
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ClosePreviewAfterAnimation>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16772
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeGameplayAffixPreviewController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F2C6F8 Offset: 0x1F2C6F8 VA: 0x1F2C6F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F2CB6C Offset: 0x1F2CB6C VA: 0x1F2CB6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F2CB70 Offset: 0x1F2CB70 VA: 0x1F2CB70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F2CD4C Offset: 0x1F2CD4C VA: 0x1F2CD4C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F2CD54 Offset: 0x1F2CD54 VA: 0x1F2CD54 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F2CD94 Offset: 0x1F2CD94 VA: 0x1F2CD94 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlaySequence>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16773
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeGameplayAffixPreviewController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F2C61C Offset: 0x1F2C61C VA: 0x1F2C61C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F2CD9C Offset: 0x1F2CD9C VA: 0x1F2CD9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F2CDA0 Offset: 0x1F2CDA0 VA: 0x1F2CDA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F2D04C Offset: 0x1F2D04C VA: 0x1F2D04C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F2D054 Offset: 0x1F2D054 VA: 0x1F2D054 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F2D094 Offset: 0x1F2D094 VA: 0x1F2D094 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
