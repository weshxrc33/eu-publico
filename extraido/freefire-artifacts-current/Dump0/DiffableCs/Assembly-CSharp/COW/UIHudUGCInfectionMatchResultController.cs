// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCInfectionMatchResultController : UIHudSingleFightMatchResultController // TypeDefIndex: 17911
{

	// Fields
	private uint m_DelayID; // 0x4AC
	private UIHudUGCInfectionMatchResultItemController m_SelfUIItem; // 0x4B0

	// Methods

	// RVA: 0x24DF6E8 Offset: 0x24DF6E8 VA: 0x24DF6E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24DF794 Offset: 0x24DF794 VA: 0x24DF794 Slot: 134
	protected override bool IsNeedShowAvatar() { }

	// RVA: 0x24DF7F0 Offset: 0x24DF7F0 VA: 0x24DF7F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x24DFAA4 Offset: 0x24DFAA4 VA: 0x24DFAA4 Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x24DFB04 Offset: 0x24DFB04 VA: 0x24DFB04 Slot: 99
	protected override bool IsShowDetailBtn() { }

	// RVA: 0x24DFB60 Offset: 0x24DFB60 VA: 0x24DFB60
	protected void OnScrollViewMoving() { }

	// RVA: 0x24DFD40 Offset: 0x24DFD40 VA: 0x24DFD40 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24E0194 Offset: 0x24E0194 VA: 0x24E0194 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24E0274 Offset: 0x24E0274 VA: 0x24E0274
	private void SetMatch(UGCMatchStats matchStats) { }

	// RVA: 0x24E0984 Offset: 0x24E0984 VA: 0x24E0984 Slot: 142
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24E0C10 Offset: 0x24E0C10 VA: 0x24E0C10
	public void .ctor() { }

	// RVA: 0x24E0C18 Offset: 0x24E0C18 VA: 0x24E0C18
	public bool <>iFixBaseProxy_IsNeedShowAvatar() { }

	// RVA: 0x24E0C20 Offset: 0x24E0C20 VA: 0x24E0C20
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x24E0C28 Offset: 0x24E0C28 VA: 0x24E0C28
	public bool <>iFixBaseProxy_NeedCountDown() { }

	// RVA: 0x24E0C30 Offset: 0x24E0C30 VA: 0x24E0C30
	public bool <>iFixBaseProxy_IsShowDetailBtn() { }

	// RVA: 0x24E0C38 Offset: 0x24E0C38 VA: 0x24E0C38
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x24E0C40 Offset: 0x24E0C40 VA: 0x24E0C40
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24E0C48 Offset: 0x24E0C48 VA: 0x24E0C48
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17909
{

	// Fields
	public static readonly UIHudUGCInfectionMatchResultController.<>c <>9; // 0x0
	public static Action <>9__8_0; // 0x8
	public static Action <>9__8_1; // 0x10

	// Methods

	// RVA: 0x24E0C50 Offset: 0x24E0C50 VA: 0x24E0C50
	private static void .cctor() { }

	// RVA: 0x24E0CB4 Offset: 0x24E0CB4 VA: 0x24E0CB4
	public void .ctor() { }

	// RVA: 0x24E0CBC Offset: 0x24E0CBC VA: 0x24E0CBC
	internal void <OnShowDetailUI>b__8_0() { }

	// RVA: 0x24E0D58 Offset: 0x24E0D58 VA: 0x24E0D58
	internal void <OnShowDetailUI>b__8_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 17910
{

	// Fields
	public UGCMatchStats matchStats; // 0x10

	// Methods

	// RVA: 0x24E08FC Offset: 0x24E08FC VA: 0x24E08FC
	public void .ctor() { }

	// RVA: 0x24E0DF4 Offset: 0x24E0DF4 VA: 0x24E0DF4
	internal bool <SetMatch>b__0(UGCPlayerStats x) { }
}
