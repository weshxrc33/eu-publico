// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2BarragePanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20125
{

	// Fields
	private const int LENTH_Y_OFFSET = 200;
	private UIClanWarV2BarragePanelView m_View; // 0xB0
	private bool m_HasSetDynamicUI; // 0xB8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xC0
	private UIModelRelationShip m_ModelRelation; // 0xC8
	private UIModelClan m_ModelClan; // 0xD0
	private UIModelBarrage m_ModelBarrage; // 0xD8
	private HashSet<int> m_BarrageTypes; // 0xE0
	private UIBarragePanelComponent m_BarragePanelComponent; // 0xE8

	// Methods

	// RVA: 0x2F4B2FC Offset: 0x2F4B2FC VA: 0x2F4B2FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F4B3A8 Offset: 0x2F4B3A8 VA: 0x2F4B3A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F4B788 Offset: 0x2F4B788 VA: 0x2F4B788 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2F4B870 Offset: 0x2F4B870 VA: 0x2F4B870
	private void LoadDynamicUIConfig() { }

	// RVA: 0x2F4BFF0 Offset: 0x2F4BFF0 VA: 0x2F4BFF0
	public void StartSend(bool isClanWarOpen) { }

	[IteratorStateMachine]
	// RVA: 0x2F4C0A8 Offset: 0x2F4C0A8 VA: 0x2F4C0A8
	private IEnumerator RefreshTransformAndStart() { }

	// RVA: 0x2F4C184 Offset: 0x2F4C184 VA: 0x2F4C184
	private void StartDelayCall() { }

	// RVA: 0x2F4C1EC Offset: 0x2F4C1EC VA: 0x2F4C1EC
	private void OnDataReady() { }

	// RVA: 0x2F4B7F4 Offset: 0x2F4B7F4 VA: 0x2F4B7F4
	public void CancelSend() { }

	// RVA: 0x2F4C2AC Offset: 0x2F4C2AC VA: 0x2F4C2AC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F4C36C Offset: 0x2F4C36C VA: 0x2F4C36C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F4C3F4 Offset: 0x2F4C3F4 VA: 0x2F4C3F4
	public BarrageData GetBarrageData(uint rowId) { }

	// RVA: 0x2F4C53C Offset: 0x2F4C53C VA: 0x2F4C53C
	public void .ctor() { }

	// RVA: 0x2F4C5C4 Offset: 0x2F4C5C4 VA: 0x2F4C5C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F4C5CC Offset: 0x2F4C5CC VA: 0x2F4C5CC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTransformAndStart>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20124
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanWarV2BarragePanelController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F4C158 Offset: 0x2F4C158 VA: 0x2F4C158
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F4C5D4 Offset: 0x2F4C5D4 VA: 0x2F4C5D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F4C5D8 Offset: 0x2F4C5D8 VA: 0x2F4C5D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F4C6B8 Offset: 0x2F4C6B8 VA: 0x2F4C6B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F4C6C0 Offset: 0x2F4C6C0 VA: 0x2F4C6C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F4C700 Offset: 0x2F4C700 VA: 0x2F4C700 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
