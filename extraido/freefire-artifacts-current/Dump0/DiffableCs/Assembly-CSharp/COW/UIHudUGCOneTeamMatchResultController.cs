// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCOneTeamMatchResultController : UIHudUGCSingleFightMatchResultController // TypeDefIndex: 17918
{

	// Fields
	private ulong m_SelfAccountID; // 0x4B0

	// Methods

	// RVA: 0x24E4C34 Offset: 0x24E4C34 VA: 0x24E4C34
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E4CE0 Offset: 0x24E4CE0 VA: 0x24E4CE0 Slot: 134
	protected override bool IsNeedShowAvatar() { }

	// RVA: 0x24E4D3C Offset: 0x24E4D3C VA: 0x24E4D3C Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x24E4D9C Offset: 0x24E4D9C VA: 0x24E4D9C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x24E4F30 Offset: 0x24E4F30 VA: 0x24E4F30 Slot: 99
	protected override bool IsShowDetailBtn() { }

	// RVA: 0x24E4F8C Offset: 0x24E4F8C VA: 0x24E4F8C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x24E50C4 Offset: 0x24E50C4 VA: 0x24E50C4
	protected void OnScrollViewMoved() { }

	// RVA: 0x24E5284 Offset: 0x24E5284 VA: 0x24E5284 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24E5364 Offset: 0x24E5364 VA: 0x24E5364
	private void SetMatch(UGCMatchStats matchStats) { }

	// RVA: 0x24E573C Offset: 0x24E573C VA: 0x24E573C Slot: 142
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24E590C Offset: 0x24E590C VA: 0x24E590C Slot: 98
	protected override void AdjustCountDownLabelPos() { }

	// RVA: 0x24E5A48 Offset: 0x24E5A48 VA: 0x24E5A48
	public void .ctor() { }

	// RVA: 0x24E5AB8 Offset: 0x24E5AB8 VA: 0x24E5AB8
	public bool <>iFixBaseProxy_IsNeedShowAvatar() { }

	// RVA: 0x24E5AC0 Offset: 0x24E5AC0 VA: 0x24E5AC0
	public bool <>iFixBaseProxy_NeedCountDown() { }

	// RVA: 0x24E5B80 Offset: 0x24E5B80 VA: 0x24E5B80
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x24E5B88 Offset: 0x24E5B88 VA: 0x24E5B88
	public bool <>iFixBaseProxy_IsShowDetailBtn() { }

	// RVA: 0x24E5B90 Offset: 0x24E5B90 VA: 0x24E5B90
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x24E5B98 Offset: 0x24E5B98 VA: 0x24E5B98
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24E5EF4 Offset: 0x24E5EF4 VA: 0x24E5EF4
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }

	// RVA: 0x24E60D4 Offset: 0x24E60D4 VA: 0x24E60D4
	public void <>iFixBaseProxy_AdjustCountDownLabelPos() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 17917
{

	// Fields
	public UGCMatchStats matchStats; // 0x10

	// Methods

	// RVA: 0x24E5734 Offset: 0x24E5734 VA: 0x24E5734
	public void .ctor() { }

	// RVA: 0x24E618C Offset: 0x24E618C VA: 0x24E618C
	internal bool <SetMatch>b__0(UGCPlayerStats x) { }
}
