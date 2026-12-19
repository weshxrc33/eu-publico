// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyLoadoutController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22545
{

	// Fields
	private UIModelLoadout m_ModelLoadout; // 0xB0
	private UIModelCustomRoom m_ModelCustomRoom; // 0xB8
	private UILoadoutV2GuideController m_GuideController; // 0xC0
	private UILobbyLoadoutView m_View; // 0xC8
	private UITipsNormalController m_Tips; // 0xD0
	private List<string> iconList; // 0xD8
	private UILobbyLoadoutBubbleController m_BubbleController; // 0xE0
	private Func<bool> m_HasGuideInLobby; // 0xE8
	private const string RestrictedSkillTipInAnim = "UIFX_UILobbyLoadout_qipao_In";
	private const string RestrictedSkillTipLoopAnim = "UIFX_UILobbyLoadout_qipao_Loop";
	private const string RestrictedSkillTipOutAnim = "UIFX_UILobbyLoadout_qipao_Out";
	private Animation m_RestrictedSkillTipAnimation; // 0xF0
	private GameObject m_RestrictedSkillTipEffect; // 0xF8
	private Coroutine m_RestrictedSkillTipOutCoroutine; // 0x100
	private bool m_RestrictedSkillTipVisible; // 0x108

	// Methods

	// RVA: 0x3B52F60 Offset: 0x3B52F60 VA: 0x3B52F60
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B5300C Offset: 0x3B5300C VA: 0x3B5300C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B53BA0 Offset: 0x3B53BA0 VA: 0x3B53BA0
	private void OnEnable() { }

	// RVA: 0x3B53C00 Offset: 0x3B53C00 VA: 0x3B53C00
	private void OnDisable() { }

	// RVA: 0x3B53A30 Offset: 0x3B53A30 VA: 0x3B53A30
	private void InitTips() { }

	// RVA: 0x3B53DBC Offset: 0x3B53DBC VA: 0x3B53DBC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B53ED8 Offset: 0x3B53ED8 VA: 0x3B53ED8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B54290 Offset: 0x3B54290 VA: 0x3B54290
	public UIWidget GetGuideWidget() { }

	// RVA: 0x3B542F8 Offset: 0x3B542F8 VA: 0x3B542F8
	public UIButton GetGuideButton() { }

	// RVA: 0x3B54360 Offset: 0x3B54360 VA: 0x3B54360
	private void OnCheckLoadoutV2Guide(uint step) { }

	// RVA: 0x3B54508 Offset: 0x3B54508 VA: 0x3B54508
	private void OnLoadOutBtnClickCallback() { }

	// RVA: 0x3B5456C Offset: 0x3B5456C VA: 0x3B5456C
	private void OnLoadOutBtnClick(bool enableEmptySlotGuide = false) { }

	// RVA: 0x3B53560 Offset: 0x3B53560 VA: 0x3B53560
	public void RefreshIcon(bool needShowVFX = true) { }

	// RVA: 0x3B537A8 Offset: 0x3B537A8 VA: 0x3B537A8
	private void RefreshRestrictedSkillTip() { }

	[IteratorStateMachine]
	// RVA: 0x3B54A64 Offset: 0x3B54A64 VA: 0x3B54A64
	private IEnumerator HideRestrictedSkillTipAfterAnimation() { }

	// RVA: 0x3B53D30 Offset: 0x3B53D30 VA: 0x3B53D30
	private void StopRestrictedSkillTipAnimation() { }

	// RVA: 0x3B54B40 Offset: 0x3B54B40 VA: 0x3B54B40
	public void ShowLoadoutEmptyBox(Action onContinuePlay, Action onLater) { }

	// RVA: 0x3B54178 Offset: 0x3B54178 VA: 0x3B54178
	public void RefreshLoadoutBubble(bool isFirstPresetPlan = false) { }

	// RVA: 0x3B54EC4 Offset: 0x3B54EC4 VA: 0x3B54EC4
	private bool HasNoGuideInLobby() { }

	// RVA: 0x3B54F4C Offset: 0x3B54F4C VA: 0x3B54F4C
	public void SetGuideFunc(Func<bool> guideFunc) { }

	// RVA: 0x3B54FB4 Offset: 0x3B54FB4 VA: 0x3B54FB4
	private void Update() { }

	// RVA: 0x3B55124 Offset: 0x3B55124 VA: 0x3B55124
	public void .ctor() { }

	// RVA: 0x3B5548C Offset: 0x3B5548C VA: 0x3B5548C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 22542
{

	// Fields
	public UILobbyLoadoutController <>4__this; // 0x10
	public Action onContinuePlay; // 0x18
	public Action onLater; // 0x20

	// Methods

	// RVA: 0x3B54EB4 Offset: 0x3B54EB4 VA: 0x3B54EB4
	public void .ctor() { }

	// RVA: 0x3B55494 Offset: 0x3B55494 VA: 0x3B55494
	internal void <ShowLoadoutEmptyBox>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_1 // TypeDefIndex: 22543
{

	// Fields
	public UICommonCountDownBoxController ctrl; // 0x10
	public UILobbyLoadoutController.<>c__DisplayClass31_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x3B54EBC Offset: 0x3B54EBC VA: 0x3B54EBC
	public void .ctor() { }

	// RVA: 0x3B55574 Offset: 0x3B55574 VA: 0x3B55574
	internal void <ShowLoadoutEmptyBox>b__0() { }

	// RVA: 0x3B55674 Offset: 0x3B55674 VA: 0x3B55674
	internal void <ShowLoadoutEmptyBox>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideRestrictedSkillTipAfterAnimation>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22544
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyLoadoutController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B54B14 Offset: 0x3B54B14 VA: 0x3B54B14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B5576C Offset: 0x3B5576C VA: 0x3B5576C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B55770 Offset: 0x3B55770 VA: 0x3B55770 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B55840 Offset: 0x3B55840 VA: 0x3B55840 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B55848 Offset: 0x3B55848 VA: 0x3B55848 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B55888 Offset: 0x3B55888 VA: 0x3B55888 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
