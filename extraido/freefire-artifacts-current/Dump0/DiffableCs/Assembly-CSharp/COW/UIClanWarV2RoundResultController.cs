// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanWarV2RoundResultController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20144
{

	// Fields
	private UIClanWarV2RoundResultView m_View; // 0xF0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xF8
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x100
	private UIModelClanWarV2 m_ModelClanWar; // 0x108
	private uint m_CachedBoardIDV2; // 0x110
	private ulong m_LeaderBoardID; // 0x118
	private GameObject m_BgVfx; // 0x120
	private ResourceID m_BgVfxRes; // 0x128
	private Coroutine m_Cor; // 0x130
	private const int EFFECT_WIDGET_DEPTH = 1;
	private Vector3 m_ScreenShotPos; // 0x138
	private Vector3 m_OriginalPos; // 0x144

	// Methods

	// RVA: 0x2F5F608 Offset: 0x2F5F608 VA: 0x2F5F608
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F5F6B4 Offset: 0x2F5F6B4 VA: 0x2F5F6B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F5FB68 Offset: 0x2F5FB68 VA: 0x2F5FB68 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2F5FC0C Offset: 0x2F5FC0C VA: 0x2F5FC0C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2F5FCB0 Offset: 0x2F5FCB0 VA: 0x2F5FCB0
	public void SetViewData(uint season, uint round) { }

	// RVA: 0x2F5FE34 Offset: 0x2F5FE34 VA: 0x2F5FE34
	private void RefreshLeaderBoardData(uint season, uint round) { }

	// RVA: 0x2F600C0 Offset: 0x2F600C0 VA: 0x2F600C0
	private void RefreshTitleIcon() { }

	// RVA: 0x2F60994 Offset: 0x2F60994 VA: 0x2F60994
	private void RefreshScoreAndPercentage() { }

	// RVA: 0x2F607F0 Offset: 0x2F607F0 VA: 0x2F607F0
	private void RefreshRankChange() { }

	[IteratorStateMachine]
	// RVA: 0x2F60018 Offset: 0x2F60018 VA: 0x2F60018
	private IEnumerator CreateBgVFX() { }

	// RVA: 0x2F60BC4 Offset: 0x2F60BC4 VA: 0x2F60BC4
	private void OnConfirmBtnClick() { }

	// RVA: 0x2F60C28 Offset: 0x2F60C28 VA: 0x2F60C28
	private void OnCloseBtnClick() { }

	// RVA: 0x2F60C8C Offset: 0x2F60C8C VA: 0x2F60C8C
	private void OnShareBtnClick() { }

	// RVA: 0x2F60DE8 Offset: 0x2F60DE8 VA: 0x2F60DE8
	private void OnEquipmentBtnClick() { }

	// RVA: 0x2F60F6C Offset: 0x2F60F6C VA: 0x2F60F6C
	private void UpdateShareBtnAnchor() { }

	// RVA: 0x2F60FD8 Offset: 0x2F60FD8 VA: 0x2F60FD8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F61138 Offset: 0x2F61138 VA: 0x2F61138 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F611C4 Offset: 0x2F611C4 VA: 0x2F611C4
	public void .ctor() { }

	// RVA: 0x2F6124C Offset: 0x2F6124C VA: 0x2F6124C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F61254 Offset: 0x2F61254 VA: 0x2F61254
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2F6125C Offset: 0x2F6125C VA: 0x2F6125C
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateBgVFX>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20143
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanWarV2RoundResultController <>4__this; // 0x20
	private GameObject <res>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F60B98 Offset: 0x2F60B98 VA: 0x2F60B98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F61264 Offset: 0x2F61264 VA: 0x2F61264 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F61268 Offset: 0x2F61268 VA: 0x2F61268 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F6154C Offset: 0x2F6154C VA: 0x2F6154C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F61554 Offset: 0x2F61554 VA: 0x2F61554 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F61594 Offset: 0x2F61594 VA: 0x2F61594 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
