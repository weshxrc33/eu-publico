// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinPokedexItemController : UIBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 23878
{

	// Fields
	private const string ON_START_ANIM_NAME = "UIWeaponSkinPokedexItem_In";
	private UIWeaponSkinPokedexItemView m_View; // 0xB0
	private WeaponPokedexDesc m_PokedexData; // 0xB8
	private WeaponSkinBaseInfo m_Data; // 0xC0
	private int m_Index; // 0xC8
	private Item m_ItemInfo; // 0xD0
	private float m_gapTime; // 0xD8
	private const int delayFrameCount = 3;
	private ResourceID m_LastSetSprite; // 0xDC
	private bool m_IsIconReady; // 0xE0

	// Methods

	// RVA: 0x4179204 Offset: 0x4179204 VA: 0x4179204 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41794C0 Offset: 0x41794C0 VA: 0x41794C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x417956C Offset: 0x417956C VA: 0x417956C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4179630 Offset: 0x4179630 VA: 0x4179630
	public void OnItemBtnSelect() { }

	// RVA: 0x41797E8 Offset: 0x41797E8 VA: 0x41797E8
	public void SetViewData(object data, bool needPlayAnim = true) { }

	// RVA: 0x417A0C8 Offset: 0x417A0C8 VA: 0x417A0C8
	private void SetWeaponSprite() { }

	// RVA: 0x417AA30 Offset: 0x417AA30 VA: 0x417AA30
	private void OnWeaponSkinUpgrade(uint newSkinId) { }

	// RVA: 0x417AC10 Offset: 0x417AC10 VA: 0x417AC10 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x417ACA8 Offset: 0x417ACA8 VA: 0x417ACA8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x417AD40 Offset: 0x417AD40 VA: 0x417AD40 Slot: 58
	public void SetTable2Visible(bool visible) { }

	[IteratorStateMachine]
	// RVA: 0x417A964 Offset: 0x417A964 VA: 0x417A964
	private IEnumerator DelayPlayOnStartAnim(int delayFrameCount) { }

	// RVA: 0x417ADD8 Offset: 0x417ADD8 VA: 0x417ADD8
	private void PlayOnStartAnim() { }

	// RVA: 0x417AF14 Offset: 0x417AF14 VA: 0x417AF14
	private void SetAlphaForSomeGo(int alpha) { }

	// RVA: 0x417AFF8 Offset: 0x417AFF8 VA: 0x417AFF8 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x417B258 Offset: 0x417B258 VA: 0x417B258 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x417B314 Offset: 0x417B314 VA: 0x417B314
	public void .ctor() { }

	// RVA: 0x417B3A4 Offset: 0x417B3A4 VA: 0x417B3A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x417B3AC Offset: 0x417B3AC VA: 0x417B3AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayPlayOnStartAnim>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23877
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponSkinPokedexItemController <>4__this; // 0x20
	public int delayFrameCount; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x417B3B4 Offset: 0x417B3B4 VA: 0x417B3B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x417B3E0 Offset: 0x417B3E0 VA: 0x417B3E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x417B3E4 Offset: 0x417B3E4 VA: 0x417B3E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x417B4DC Offset: 0x417B4DC VA: 0x417B4DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x417B4E4 Offset: 0x417B4E4 VA: 0x417B4E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x417B524 Offset: 0x417B524 VA: 0x417B524 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
