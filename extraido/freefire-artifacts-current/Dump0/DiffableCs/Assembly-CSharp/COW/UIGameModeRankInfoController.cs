// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeRankInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21011
{

	// Fields
	private UIGameModeRankInfoView m_View; // 0xB0
	private List<MapModeData> m_Data; // 0xB8
	private UIModelLadderMatch m_ladderModel; // 0xC0
	private UIModelMapOpeningInfo m_ModelMap; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private float m_BrRp; // 0xD8
	private bool m_MapProtection; // 0xDC
	private bool m_IfConfigMapProtection; // 0xDD
	private bool m_VFXLoadFinish; // 0xDE
	private uint m_AsyncTicket; // 0xE0
	private Coroutine m_LoadVFXCoroutine; // 0xE8
	private IEnumerator m_NewSeaonCoroutine; // 0xF0
	private IEnumerator m_SeasonEndCoroutine; // 0xF8
	private MapModeData m_SelectedMapModeData; // 0x100
	private bool m_IsSeasonCountDown; // 0x108
	private const string SHOW_SEASON_TIPS = "Season_Restart_tips";

	// Methods

	// RVA: 0x336DF14 Offset: 0x336DF14 VA: 0x336DF14
	public static ResourceID GetResourceID() { }

	// RVA: 0x336DFC0 Offset: 0x336DFC0 VA: 0x336DFC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x336E710 Offset: 0x336E710 VA: 0x336E710
	private void OnAsyncLoadEffectFinish(uint ticket, bool success, Object obj) { }

	// RVA: 0x336E838 Offset: 0x336E838 VA: 0x336E838 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x336E918 Offset: 0x336E918 VA: 0x336E918
	private void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x336EA04 Offset: 0x336EA04 VA: 0x336EA04
	private IEnumerator LoadVFX() { }

	// RVA: 0x336E62C Offset: 0x336E62C VA: 0x336E62C
	private void RefreshRankProtection() { }

	// RVA: 0x336EB18 Offset: 0x336EB18 VA: 0x336EB18
	public void SetUIData(List<MapModeData> data, bool showRankContainer) { }

	// RVA: 0x336EBF0 Offset: 0x336EBF0 VA: 0x336EBF0
	private void SetSelectedMapUIData(MapModeData data) { }

	// RVA: 0x336EEA0 Offset: 0x336EEA0 VA: 0x336EEA0
	public bool IsTagActive() { }

	// RVA: 0x336EF1C Offset: 0x336EF1C VA: 0x336EF1C
	public int GetHelpButtonPanelDepth() { }

	// RVA: 0x336EF8C Offset: 0x336EF8C VA: 0x336EF8C
	public void SetHelperButtonDepth(int depth) { }

	// RVA: 0x336F008 Offset: 0x336F008 VA: 0x336F008
	private void OnMapChangeButtonClicked() { }

	// RVA: 0x336F38C Offset: 0x336F38C VA: 0x336F38C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x336F4A8 Offset: 0x336F4A8 VA: 0x336F4A8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x336EAB8 Offset: 0x336EAB8 VA: 0x336EAB8
	private void RefreshView() { }

	// RVA: 0x336FDCC Offset: 0x336FDCC VA: 0x336FDCC
	private void OnBonusBtnClick() { }

	// RVA: 0x336FF60 Offset: 0x336FF60 VA: 0x336FF60
	private void OnSeasonBtnClick() { }

	// RVA: 0x33700F4 Offset: 0x33700F4 VA: 0x33700F4
	private void RefreshNewMapProtection() { }

	// RVA: 0x336F850 Offset: 0x336F850 VA: 0x336F850
	private void RefreshMapInfo() { }

	// RVA: 0x33704F0 Offset: 0x33704F0 VA: 0x33704F0
	private void UpdateGamePatternUI() { }

	// RVA: 0x336F7D8 Offset: 0x336F7D8 VA: 0x336F7D8
	private void RefreshLeftTipsView() { }

	// RVA: 0x3370BE0 Offset: 0x3370BE0 VA: 0x3370BE0
	public void RefreshSeasonStartView() { }

	[IteratorStateMachine]
	// RVA: 0x3371038 Offset: 0x3371038 VA: 0x3371038
	private IEnumerator ShowNewSeasonAnim() { }

	// RVA: 0x33710EC Offset: 0x33710EC VA: 0x33710EC
	public void RefreshSeasonEndView() { }

	[IteratorStateMachine]
	// RVA: 0x33713D4 Offset: 0x33713D4 VA: 0x33713D4
	private IEnumerator ShowSeasonEndAnim() { }

	// RVA: 0x3371488 Offset: 0x3371488 VA: 0x3371488
	public void SetNewSeasonTipsState(bool show) { }

	// RVA: 0x3371510 Offset: 0x3371510 VA: 0x3371510
	public void SetSeasonEndTipsState(bool show) { }

	// RVA: 0x3371598 Offset: 0x3371598 VA: 0x3371598
	private void RefreshSeasonEndCountDownView() { }

	// RVA: 0x336ED3C Offset: 0x336ED3C VA: 0x336ED3C
	public void RefreshSeasonSwitchView(bool isShow) { }

	// RVA: 0x3370618 Offset: 0x3370618 VA: 0x3370618
	private void RefreshSeasonInfo() { }

	// RVA: 0x3370A20 Offset: 0x3370A20 VA: 0x3370A20
	private void RefreshBRRadioLabel() { }

	// RVA: 0x3370780 Offset: 0x3370780 VA: 0x3370780
	private void RefreshBonus() { }

	// RVA: 0x3371840 Offset: 0x3371840 VA: 0x3371840
	private void OnHelpBtnCLick() { }

	// RVA: 0x336EDD4 Offset: 0x336EDD4 VA: 0x336EDD4
	private void ShowHelpBtn(MapModeData data) { }

	// RVA: 0x337194C Offset: 0x337194C VA: 0x337194C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33719D4 Offset: 0x33719D4 VA: 0x33719D4
	private void <RefreshSeasonEndCountDownView>b__44_0() { }

	// RVA: 0x3371AE0 Offset: 0x3371AE0 VA: 0x3371AE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3371AE8 Offset: 0x3371AE8 VA: 0x3371AE8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadVFX>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21008
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeRankInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3371AF0 Offset: 0x3371AF0 VA: 0x3371AF0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3371B1C Offset: 0x3371B1C VA: 0x3371B1C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3371B20 Offset: 0x3371B20 VA: 0x3371B20 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3371D9C Offset: 0x3371D9C VA: 0x3371D9C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3371DA4 Offset: 0x3371DA4 VA: 0x3371DA4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3371DE4 Offset: 0x3371DE4 VA: 0x3371DE4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNewSeasonAnim>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21009
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeRankInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3371DEC Offset: 0x3371DEC VA: 0x3371DEC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3371E18 Offset: 0x3371E18 VA: 0x3371E18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3371E1C Offset: 0x3371E1C VA: 0x3371E1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3372058 Offset: 0x3372058 VA: 0x3372058 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3372060 Offset: 0x3372060 VA: 0x3372060 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x33720A0 Offset: 0x33720A0 VA: 0x33720A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSeasonEndAnim>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21010
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeRankInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x33720A8 Offset: 0x33720A8 VA: 0x33720A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x33720D4 Offset: 0x33720D4 VA: 0x33720D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x33720D8 Offset: 0x33720D8 VA: 0x33720D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3372314 Offset: 0x3372314 VA: 0x3372314 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x337231C Offset: 0x337231C VA: 0x337231C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x337235C Offset: 0x337235C VA: 0x337235C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
