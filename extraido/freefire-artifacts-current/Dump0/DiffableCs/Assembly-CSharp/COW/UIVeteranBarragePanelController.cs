// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVeteranBarragePanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23962
{

	// Fields
	private UIVeteranBarragePanelView m_View; // 0xB0
	private bool m_HasSetDynamicUI; // 0xB8
	private UIModelBarrage m_ModelBarrage; // 0xC0
	private UIModelVeteran m_ModelVeteran; // 0xC8
	private HashSet<int> m_BarrageTypes; // 0xD0
	private UIBarragePanelComponent m_BarragePanelComponent; // 0xD8
	private bool m_HasAddFriendData; // 0xE0
	private const int LENTH_Y_OFFSET = 200;

	// Methods

	// RVA: 0x4205F74 Offset: 0x4205F74 VA: 0x4205F74
	public static ResourceID GetResourceID() { }

	// RVA: 0x4206020 Offset: 0x4206020 VA: 0x4206020 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4206314 Offset: 0x4206314 VA: 0x4206314 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4206404 Offset: 0x4206404 VA: 0x4206404
	private void LoadDynamicUIConfig() { }

	// RVA: 0x4206B0C Offset: 0x4206B0C VA: 0x4206B0C
	public void StartSend() { }

	[IteratorStateMachine]
	// RVA: 0x4206C4C Offset: 0x4206C4C VA: 0x4206C4C
	private IEnumerator RefreshTransformAndStart() { }

	// RVA: 0x4206D28 Offset: 0x4206D28 VA: 0x4206D28
	private void StartDelayCall() { }

	// RVA: 0x4206B88 Offset: 0x4206B88 VA: 0x4206B88
	private void OnDataReady() { }

	// RVA: 0x4206380 Offset: 0x4206380 VA: 0x4206380
	public void CancelSend() { }

	// RVA: 0x4206D90 Offset: 0x4206D90 VA: 0x4206D90 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4206E10 Offset: 0x4206E10 VA: 0x4206E10 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4206E74 Offset: 0x4206E74 VA: 0x4206E74
	public BarrageData GetBarrageData(uint rowId) { }

	// RVA: 0x4206F78 Offset: 0x4206F78 VA: 0x4206F78
	public void .ctor() { }

	// RVA: 0x4207000 Offset: 0x4207000 VA: 0x4207000
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4207008 Offset: 0x4207008 VA: 0x4207008
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTransformAndStart>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23961
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVeteranBarragePanelController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4206CFC Offset: 0x4206CFC VA: 0x4206CFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4207010 Offset: 0x4207010 VA: 0x4207010 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4207014 Offset: 0x4207014 VA: 0x4207014 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x42070F4 Offset: 0x42070F4 VA: 0x42070F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x42070FC Offset: 0x42070FC VA: 0x42070FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x420713C Offset: 0x420713C VA: 0x420713C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
