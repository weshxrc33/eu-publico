// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPresetPickMainController : UIBaseController // TypeDefIndex: 21838
{

	// Fields
	private UIHudPresetPickMainView m_View; // 0xB0
	private UIHudPresetPickSkillInfoController m_CurSkillInfoCtrl; // 0xB8
	private UIHudPresetPickLoadoutChooseItemController m_CurChooseLoadoutChooseItemCtrl; // 0xC0
	private Dictionary<uint, UIHudPresetPickTeammateInfoController> m_TeammateInfoCtrlDic; // 0xC8
	private List<UIHudPresetPickSkillChooseItemController> m_CanChooseSkillInfoCtrlList; // 0xD0
	private List<UIHudPresetPickLoadoutChooseItemController> m_CanChooseLoadoutChooseItemCtrlList; // 0xD8
	private bool m_LastSyncIsChangingSkill; // 0xE0
	private bool m_IsChangingSkill; // 0xE1
	private UIHudPresetPickMainController.EPresetPickChangeLoadoutState m_ChangeLoadoutState; // 0xE4
	private bool m_LastSyncIsChangingLoadout; // 0xE8
	private uint m_ChangingSkillSuccessVFXHolderID; // 0xEC
	private uint m_ChangingLoadoutSuccessVFXHolderID; // 0xF0
	private UIClickMask m_ClickMask; // 0xF8
	private Coroutine m_RefreshClickMaskCoroutine; // 0x100
	private UIDetailTipsInGameController m_DetailTips; // 0x108

	// Methods

	// RVA: 0x3802848 Offset: 0x3802848 VA: 0x3802848
	public static ResourceID GetResourceID() { }

	// RVA: 0x38028FC Offset: 0x38028FC VA: 0x38028FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x380311C Offset: 0x380311C VA: 0x380311C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3803674 Offset: 0x3803674 VA: 0x3803674 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38036E8 Offset: 0x38036E8 VA: 0x38036E8
	private void InitUIView() { }

	// RVA: 0x3803A5C Offset: 0x3803A5C VA: 0x3803A5C
	private void RefreshPlayerCurSkillInfo() { }

	// RVA: 0x380464C Offset: 0x380464C VA: 0x380464C
	private void RefreshPlayerCurLoadoutInfo() { }

	// RVA: 0x3804F6C Offset: 0x3804F6C VA: 0x3804F6C
	private void ShowEmptyLoadoutIcon(bool show) { }

	// RVA: 0x3803F14 Offset: 0x3803F14 VA: 0x3803F14
	private void RefreshTeammateInfo() { }

	// RVA: 0x38052E4 Offset: 0x38052E4 VA: 0x38052E4
	private void OnCloseBtnClick() { }

	// RVA: 0x38033FC Offset: 0x38033FC VA: 0x38033FC
	private void ClearUIFX() { }

	// RVA: 0x3803508 Offset: 0x3803508 VA: 0x3803508
	private void ClearClickMask() { }

	// RVA: 0x3803940 Offset: 0x3803940 VA: 0x3803940
	private void ShowTutorial() { }

	// RVA: 0x38053A8 Offset: 0x38053A8 VA: 0x38053A8
	private void ShowTeammateInfoTutorial() { }

	// RVA: 0x380332C Offset: 0x380332C VA: 0x380332C
	private void StopCurrentTutorial() { }

	// RVA: 0x38045BC Offset: 0x38045BC VA: 0x38045BC
	private void SetChangeSkillView() { }

	// RVA: 0x38054D0 Offset: 0x38054D0 VA: 0x38054D0
	private void RefreshChangeSkillClickMaskView() { }

	// RVA: 0x3805598 Offset: 0x3805598 VA: 0x3805598
	private void AddChangeSkillClickMask() { }

	// RVA: 0x3805718 Offset: 0x3805718 VA: 0x3805718
	private void OnChangeSkillBtnClick() { }

	// RVA: 0x3805C78 Offset: 0x3805C78 VA: 0x3805C78
	private void RefreshChangeSkillClickMaskCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x3805D1C Offset: 0x3805D1C VA: 0x3805D1C
	private IEnumerator RefreshChangeSkillClickMaskCoroutineInternal() { }

	// RVA: 0x38057BC Offset: 0x38057BC VA: 0x38057BC
	private void RefreshCanChooseSkillInfo() { }

	// RVA: 0x38061EC Offset: 0x38061EC VA: 0x38061EC
	private void OnCloseChangeSkillBtnClick() { }

	// RVA: 0x3806270 Offset: 0x3806270 VA: 0x3806270
	private void OnPresetChanged(bool needRefreshUIFX) { }

	// RVA: 0x3806364 Offset: 0x3806364 VA: 0x3806364
	private void PlayChangingSkillSuccessVFX() { }

	// RVA: 0x380650C Offset: 0x380650C VA: 0x380650C
	private void OnTeammateSkillChanged(uint id) { }

	// RVA: 0x38049B0 Offset: 0x38049B0 VA: 0x38049B0
	private void SetChangeLoadoutView() { }

	// RVA: 0x3806A0C Offset: 0x3806A0C VA: 0x3806A0C
	private void RefreshLoadoutClickMask() { }

	// RVA: 0x3806AD8 Offset: 0x3806AD8 VA: 0x3806AD8
	private void AddChangeLoadoutClickMask() { }

	// RVA: 0x3806C5C Offset: 0x3806C5C VA: 0x3806C5C
	private void BanChangeLoadout() { }

	// RVA: 0x3806CCC Offset: 0x3806CCC VA: 0x3806CCC
	private void RefreshCanChooseLoadoutInfo() { }

	// RVA: 0x3807228 Offset: 0x3807228 VA: 0x3807228
	private void OnChangeLoadoutBtnClick() { }

	// RVA: 0x38072D4 Offset: 0x38072D4 VA: 0x38072D4
	private void RefreshLoadoutClickMaskCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x3807378 Offset: 0x3807378 VA: 0x3807378
	private IEnumerator RefreshLoadoutClickMaskCoroutineInternal() { }

	// RVA: 0x3807454 Offset: 0x3807454 VA: 0x3807454
	private void OnCloseChangeLoadoutBtnClick() { }

	// RVA: 0x38074D8 Offset: 0x38074D8 VA: 0x38074D8
	private void OnBanChangeLoadoutBtnClick() { }

	// RVA: 0x3807610 Offset: 0x3807610 VA: 0x3807610
	private void OnLoadoutChanged(bool needRefreshUIFX) { }

	// RVA: 0x3807704 Offset: 0x3807704 VA: 0x3807704
	private void PlayChangingLoadoutSuccessVFX() { }

	// RVA: 0x3807894 Offset: 0x3807894 VA: 0x3807894
	private void OnTeammateLoadoutChanged(uint id) { }

	// RVA: 0x3807C6C Offset: 0x3807C6C VA: 0x3807C6C
	private void Update() { }

	// RVA: 0x3807DFC Offset: 0x3807DFC VA: 0x3807DFC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3807F94 Offset: 0x3807F94 VA: 0x3807F94
	private void RefreshTeammateInfoVisibility() { }

	// RVA: 0x3807CFC Offset: 0x3807CFC VA: 0x3807CFC
	private void SyncChangingState(bool forceSync) { }

	// RVA: 0x3808224 Offset: 0x3808224 VA: 0x3808224
	private void OnCanChangingLoadoutChanged(bool newValue) { }

	// RVA: 0x38082FC Offset: 0x38082FC VA: 0x38082FC
	private void OnIsChangingSkillChanged(uint playerId, bool newValue) { }

	// RVA: 0x380853C Offset: 0x380853C VA: 0x380853C
	private void OnIsChangingLoadoutChanged(uint playerId, bool newValue) { }

	// RVA: 0x3808794 Offset: 0x3808794 VA: 0x3808794
	private void ShowSkillInfoPop(GEvent data) { }

	// RVA: 0x380358C Offset: 0x380358C VA: 0x380358C
	private void CloseDetailTips() { }

	// RVA: 0x38089F8 Offset: 0x38089F8 VA: 0x38089F8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3808A80 Offset: 0x3808A80 VA: 0x3808A80
	private void <AddChangeSkillClickMask>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x3808B04 Offset: 0x3808B04 VA: 0x3808B04
	private void <AddChangeLoadoutClickMask>b__44_0() { }

	// RVA: 0x3808B88 Offset: 0x3808B88 VA: 0x3808B88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3808B90 Offset: 0x3808B90 VA: 0x3808B90
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3808B98 Offset: 0x3808B98 VA: 0x3808B98
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3808BA0 Offset: 0x3808BA0 VA: 0x3808BA0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPresetPickChangeLoadoutState // TypeDefIndex: 21835
{

	// Fields
	public int value__; // 0x0
	public const UIHudPresetPickMainController.EPresetPickChangeLoadoutState Normal = 0;
	public const UIHudPresetPickMainController.EPresetPickChangeLoadoutState BanChange = 1;
	public const UIHudPresetPickMainController.EPresetPickChangeLoadoutState Changing = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshChangeSkillClickMaskCoroutineInternal>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21836
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPresetPickMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3805DCC Offset: 0x3805DCC VA: 0x3805DCC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3808BA8 Offset: 0x3808BA8 VA: 0x3808BA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3808BAC Offset: 0x3808BAC VA: 0x3808BAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3808C74 Offset: 0x3808C74 VA: 0x3808C74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3808C7C Offset: 0x3808C7C VA: 0x3808C7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3808CBC Offset: 0x3808CBC VA: 0x3808CBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshLoadoutClickMaskCoroutineInternal>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21837
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPresetPickMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3807428 Offset: 0x3807428 VA: 0x3807428
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3808CC4 Offset: 0x3808CC4 VA: 0x3808CC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3808CC8 Offset: 0x3808CC8 VA: 0x3808CC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3808D90 Offset: 0x3808D90 VA: 0x3808D90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3808D98 Offset: 0x3808D98 VA: 0x3808D98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3808DD8 Offset: 0x3808DD8 VA: 0x3808DD8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
