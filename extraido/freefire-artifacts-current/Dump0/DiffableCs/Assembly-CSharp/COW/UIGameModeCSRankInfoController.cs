// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeCSRankInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20975
{

	// Fields
	private UIGameModeCSRankInfoView m_View; // 0xB0
	private List<MapModeData> m_Data; // 0xB8
	private UIModelMapOpeningInfo m_ModelMap; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private UIModelLadderMatch m_LadderModel; // 0xD0
	private UIModelInventory m_ModelInventory; // 0xD8
	private UIModelGroup m_ModelGroup; // 0xE0
	private MapModeData m_SelectedMapModeData; // 0xE8
	public UIGameModeBaseItemController m_ParentController; // 0xF0
	private UIGameModeCSRankSpecialPlayController m_UIGameModeCSRankSpecialPlayController; // 0xF8
	private UIGameModeNewPlayerUnlockFeatureController m_NewPlayerUnlockFeatureCtrl; // 0x100
	private UICSRankIconController m_CSRankIconController; // 0x108
	private UILadderMatchSeasonCertificationMedalController m_SeasonCertificationMedalCtrl; // 0x110
	private bool m_MapProtection; // 0x118
	private bool m_IfConfigMapProtection; // 0x119
	private bool m_IsCsSeasonCountDown; // 0x11A
	private IEnumerator m_NewSeaonCoroutine; // 0x120
	private IEnumerator m_SeasonEndCoroutine; // 0x128
	private bool m_VFXLoadFinish; // 0x130
	private uint m_AsyncTicket; // 0x134
	private Coroutine m_LoadVFXCoroutine; // 0x138
	private string m_MapProtectTipsStr; // 0x140
	private List<ResourceID> m_MapProtectResIDs; // 0x148
	private ResourceID m_ProtectPointsBonusResIDs; // 0x150
	private const string CSSpecialMatchTutorialUrl = "CSSpecialTutorial";

	// Methods

	// RVA: 0x3345E34 Offset: 0x3345E34 VA: 0x3345E34
	public static ResourceID GetResourceID() { }

	// RVA: 0x3345EE0 Offset: 0x3345EE0 VA: 0x3345EE0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3346030 Offset: 0x3346030 VA: 0x3346030 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x33470B0 Offset: 0x33470B0 VA: 0x33470B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x334797C Offset: 0x334797C VA: 0x334797C
	private void OnAsyncLoadEffectFinish(uint ticket, bool success, Object obj) { }

	// RVA: 0x3347AA4 Offset: 0x3347AA4 VA: 0x3347AA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3347BE0 Offset: 0x3347BE0 VA: 0x3347BE0
	private void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x3347CAC Offset: 0x3347CAC VA: 0x3347CAC
	private IEnumerator LoadVFX() { }

	// RVA: 0x3348654 Offset: 0x3348654 VA: 0x3348654
	public void AdjustPanelDepthWithBase(int dropdownBaseDepth) { }

	// RVA: 0x3348884 Offset: 0x3348884 VA: 0x3348884
	public void SetUIData(List<MapModeData> data, bool showRankContainer) { }

	// RVA: 0x33464DC Offset: 0x33464DC VA: 0x33464DC
	public void RefreshView() { }

	// RVA: 0x3348C44 Offset: 0x3348C44 VA: 0x3348C44
	private void UpdateGamePatternUI() { }

	// RVA: 0x3348DE8 Offset: 0x3348DE8 VA: 0x3348DE8
	public void CollapseCSRankSpecialPlayDropdown() { }

	// RVA: 0x3348F50 Offset: 0x3348F50 VA: 0x3348F50
	private void PrepareCSRankSpecialMatchUI() { }

	// RVA: 0x3348BDC Offset: 0x3348BDC VA: 0x3348BDC
	public void UpdateCSRankSpecialUI() { }

	// RVA: 0x3349128 Offset: 0x3349128 VA: 0x3349128
	public void UpdateNewPlayerUnlockFeatureUI() { }

	// RVA: 0x3349460 Offset: 0x3349460 VA: 0x3349460
	public void UpdateCSRankSpecialMatchUI() { }

	// RVA: 0x3349858 Offset: 0x3349858 VA: 0x3349858
	private bool CheckLockMaskIsShow() { }

	// RVA: 0x3348B0C Offset: 0x3348B0C VA: 0x3348B0C
	private void UpdateCSDataInfo() { }

	// RVA: 0x3346600 Offset: 0x3346600 VA: 0x3346600
	private void RefreshRankProtection() { }

	// RVA: 0x33489C0 Offset: 0x33489C0 VA: 0x33489C0
	private void SetSelectedMapUIData(MapModeData data) { }

	// RVA: 0x3349E0C Offset: 0x3349E0C VA: 0x3349E0C
	public bool IsTagActive() { }

	// RVA: 0x3349E88 Offset: 0x3349E88 VA: 0x3349E88
	public int GetHelpButtonPanelDepth() { }

	// RVA: 0x3349EF8 Offset: 0x3349EF8 VA: 0x3349EF8
	public void SetHelperButtonDepth(int depth) { }

	// RVA: 0x3349C1C Offset: 0x3349C1C VA: 0x3349C1C
	private void ShowHelpBtn(MapModeData data) { }

	// RVA: 0x3349A6C Offset: 0x3349A6C VA: 0x3349A6C
	private void RefreshCSLadderInfo() { }

	// RVA: 0x3346E58 Offset: 0x3346E58 VA: 0x3346E58
	private void RefreshSeasonCertificationBadge() { }

	// RVA: 0x3349B40 Offset: 0x3349B40 VA: 0x3349B40
	private void HideSeasonCertificationBadge() { }

	// RVA: 0x334A018 Offset: 0x334A018 VA: 0x334A018
	private void OnSeasonCertificationBadgeClick() { }

	// RVA: 0x3346D24 Offset: 0x3346D24 VA: 0x3346D24
	private void TryRefreshCSCrossModeView() { }

	// RVA: 0x334A1FC Offset: 0x334A1FC VA: 0x334A1FC
	private void OnHelpBtnCLick() { }

	// RVA: 0x3349F74 Offset: 0x3349F74 VA: 0x3349F74
	private bool IsShowCSSpecialMatchTutorialUrl() { }

	// RVA: 0x334A4A4 Offset: 0x334A4A4 VA: 0x334A4A4
	private void OnMapChangeBtnClick() { }

	// RVA: 0x334A838 Offset: 0x334A838 VA: 0x334A838
	private void OnBonusBtnClick() { }

	// RVA: 0x334A9CC Offset: 0x334A9CC VA: 0x334A9CC
	private void OnSeasonBtnClick() { }

	// RVA: 0x33466C8 Offset: 0x33466C8 VA: 0x33466C8
	private void RefreshMapInfo() { }

	// RVA: 0x334AB60 Offset: 0x334AB60 VA: 0x334AB60
	private void RefreshNewMapProtection() { }

	// RVA: 0x3346410 Offset: 0x3346410 VA: 0x3346410
	private void RefreshLeftTipsView() { }

	// RVA: 0x3347D5C Offset: 0x3347D5C VA: 0x3347D5C
	private void RefreshSeasonStartView() { }

	[IteratorStateMachine]
	// RVA: 0x334B38C Offset: 0x334B38C VA: 0x334B38C
	private IEnumerator ShowNewSeasonAnim() { }

	// RVA: 0x334829C Offset: 0x334829C VA: 0x334829C
	private void RefreshSeasonEndView() { }

	[IteratorStateMachine]
	// RVA: 0x334B468 Offset: 0x334B468 VA: 0x334B468
	private IEnumerator ShowSeasonEndAnim() { }

	// RVA: 0x334AF90 Offset: 0x334AF90 VA: 0x334AF90
	private void RefreshSeasonInfo() { }

	// RVA: 0x334B544 Offset: 0x334B544 VA: 0x334B544
	private void RefreshSeasonEndCountDownView() { }

	// RVA: 0x3346550 Offset: 0x3346550 VA: 0x3346550
	public void RefreshSeasonSwitchView(bool isShow) { }

	// RVA: 0x334B104 Offset: 0x334B104 VA: 0x334B104
	private void RefreshBonus() { }

	// RVA: 0x334B7EC Offset: 0x334B7EC VA: 0x334B7EC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x334B874 Offset: 0x334B874 VA: 0x334B874
	private void <RefreshSeasonEndCountDownView>b__68_0() { }

	// RVA: 0x334B980 Offset: 0x334B980 VA: 0x334B980
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x334B988 Offset: 0x334B988 VA: 0x334B988
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadVFX>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20972
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeCSRankInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3348628 Offset: 0x3348628 VA: 0x3348628
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x334B990 Offset: 0x334B990 VA: 0x334B990 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x334B994 Offset: 0x334B994 VA: 0x334B994 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x334BC10 Offset: 0x334BC10 VA: 0x334BC10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x334BC18 Offset: 0x334BC18 VA: 0x334BC18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x334BC58 Offset: 0x334BC58 VA: 0x334BC58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNewSeasonAnim>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20973
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeCSRankInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x334B43C Offset: 0x334B43C VA: 0x334B43C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x334BC60 Offset: 0x334BC60 VA: 0x334BC60 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x334BC64 Offset: 0x334BC64 VA: 0x334BC64 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x334BE38 Offset: 0x334BE38 VA: 0x334BE38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x334BE40 Offset: 0x334BE40 VA: 0x334BE40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x334BE80 Offset: 0x334BE80 VA: 0x334BE80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSeasonEndAnim>d__66 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20974
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGameModeCSRankInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x334B518 Offset: 0x334B518 VA: 0x334B518
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x334BE88 Offset: 0x334BE88 VA: 0x334BE88 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x334BE8C Offset: 0x334BE8C VA: 0x334BE8C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x334C060 Offset: 0x334C060 VA: 0x334C060 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x334C068 Offset: 0x334C068 VA: 0x334C068 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x334C0A8 Offset: 0x334C0A8 VA: 0x334C0A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
