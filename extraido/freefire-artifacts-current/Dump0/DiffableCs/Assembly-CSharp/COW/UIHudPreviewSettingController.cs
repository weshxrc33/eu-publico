// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudPreviewSettingController : UISettingContentBase, IUIModelDataChangeObserver // TypeDefIndex: 19084
{

	// Fields
	private UIHudPreviewSettingView m_View; // 0xC0
	private List<UIHudFastPreviewController> m_FastPreviewList; // 0xC8
	public float ToggleBGLength; // 0xD0
	private const int FastPreviewCount = 4;
	private Coroutine m_CreateFastPreviewCoroutine; // 0xD8
	private UIModelKolHud m_ModelKolHud; // 0xE0

	// Methods

	// RVA: 0x2A203EC Offset: 0x2A203EC VA: 0x2A203EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A204A0 Offset: 0x2A204A0 VA: 0x2A204A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A20ABC Offset: 0x2A20ABC VA: 0x2A20ABC
	private void OnMoreHudBtnClick() { }

	// RVA: 0x2A20C54 Offset: 0x2A20C54 VA: 0x2A20C54
	private void OnKOLUpLoadClick() { }

	// RVA: 0x2A20DB8 Offset: 0x2A20DB8 VA: 0x2A20DB8
	public void OnHudShareCodeUsed(int presetIndex, Dictionary<string, HudConfigItem> BackendShareCodeConfigs, int BackendGarenadeDir, int BackendGarenadeDir2) { }

	// RVA: 0x2A20F70 Offset: 0x2A20F70 VA: 0x2A20F70 Slot: 58
	public override void RefreshContent() { }

	[IteratorStateMachine]
	// RVA: 0x2A211EC Offset: 0x2A211EC VA: 0x2A211EC
	private IEnumerator RefreshScroll() { }

	// RVA: 0x2A212C8 Offset: 0x2A212C8 VA: 0x2A212C8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A2132C Offset: 0x2A2132C VA: 0x2A2132C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A21390 Offset: 0x2A21390 VA: 0x2A21390 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A1F9F8 Offset: 0x2A1F9F8 VA: 0x2A1F9F8
	public void RefreshFastPreviewsChosen() { }

	// RVA: 0x2A21588 Offset: 0x2A21588 VA: 0x2A21588
	public void CreateFastPreviewsAsync() { }

	// RVA: 0x2A213FC Offset: 0x2A213FC VA: 0x2A213FC
	private void ClearFastPreviews() { }

	[IteratorStateMachine]
	// RVA: 0x2A21608 Offset: 0x2A21608 VA: 0x2A21608
	private IEnumerator CreateFastPreviewsCoroutine() { }

	// RVA: 0x2A208F8 Offset: 0x2A208F8 VA: 0x2A208F8
	private void ModifyScrollViewSize() { }

	// RVA: 0x2A216DC Offset: 0x2A216DC VA: 0x2A216DC Slot: 61
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A217E0 Offset: 0x2A217E0 VA: 0x2A217E0 Slot: 62
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A2186C Offset: 0x2A2186C VA: 0x2A2186C
	public void .ctor() { }

	// RVA: 0x2A218F8 Offset: 0x2A218F8 VA: 0x2A218F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A21900 Offset: 0x2A21900 VA: 0x2A21900
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2A21908 Offset: 0x2A21908 VA: 0x2A21908
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A21910 Offset: 0x2A21910 VA: 0x2A21910
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A21918 Offset: 0x2A21918 VA: 0x2A21918
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateFastPreviewsCoroutine>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19082
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPreviewSettingController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A216B0 Offset: 0x2A216B0 VA: 0x2A216B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A21920 Offset: 0x2A21920 VA: 0x2A21920 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A21924 Offset: 0x2A21924 VA: 0x2A21924 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A21B58 Offset: 0x2A21B58 VA: 0x2A21B58 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A21B60 Offset: 0x2A21B60 VA: 0x2A21B60 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A21BA0 Offset: 0x2A21BA0 VA: 0x2A21BA0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19083
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPreviewSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A2129C Offset: 0x2A2129C VA: 0x2A2129C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A21BA8 Offset: 0x2A21BA8 VA: 0x2A21BA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A21BAC Offset: 0x2A21BAC VA: 0x2A21BAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A21C98 Offset: 0x2A21C98 VA: 0x2A21C98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A21CA0 Offset: 0x2A21CA0 VA: 0x2A21CA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A21CE0 Offset: 0x2A21CE0 VA: 0x2A21CE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
