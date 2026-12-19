// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIForceTutorialGameScene : UIInGameScene // TypeDefIndex: 27655
{

	// Fields
	private UIHudTutorialGamePopupWndController m_TutorialGamePopupWnd; // 0x1160
	private UIHudTutorialMainTaskGuideController m_TutorialMainTaskCtrl; // 0x1168
	private UIHudSightController m_HudSightCtrl; // 0x1170
	private UIHudQuickUseMedkitController m_HudQuickUseMedkitCtrl; // 0x1178
	private UIHudRescureController m_HudRescureCtrl; // 0x1180
	private Dictionary<HMGPJFPFGNN, UIBaseController> m_PlayerNames; // 0x1188
	private UIBaseController m_TargetHud; // 0x1190
	private UIHudGrenadeBtnController m_HudGrenadeBtnController; // 0x1198
	private UIHudGrenadeDefenceBtnController m_HudGrenadeDefenceBtnController; // 0x11A0
	private UIHudTutorialSniperScopeTypeController m_HudTutorialSniperScopeTypeController; // 0x11A8
	private UIHudTutorialChangeHudTypeController m_HudTutorialHudTypeController; // 0x11B0
	private UIHudActiveSkillController m_HudActiveSkillController; // 0x11B8
	private UIForceTutorialSkillIntroduceController m_ForceTutorialSkillIntroduceController; // 0x11C0
	private UIHudGrenadeCancelController m_HudGrenadeCancelController; // 0x11C8
	private UIHudAuxFireController m_HudAuxFireController; // 0x11D0
	private UIHudPortalMaskController m_HudPortalMaskController; // 0x11D8
	private bool m_IsSniperTypePopWndShow; // 0x11E0

	// Methods

	// RVA: 0x4EC5EF8 Offset: 0x4EC5EF8 VA: 0x4EC5EF8 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EC636C Offset: 0x4EC636C VA: 0x4EC636C Slot: 12
	protected override void OnInit() { }

	// RVA: 0x4EC6444 Offset: 0x4EC6444 VA: 0x4EC6444 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EC6A00 Offset: 0x4EC6A00 VA: 0x4EC6A00
	public void InitPortalMask() { }

	[IteratorStateMachine]
	// RVA: 0x4EC6C4C Offset: 0x4EC6C4C VA: 0x4EC6C4C Slot: 25
	public override IEnumerator OpenHud() { }

	// RVA: 0x4EC6D28 Offset: 0x4EC6D28 VA: 0x4EC6D28
	private void DelegateAsyncLoadFinish(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x4EC6F78 Offset: 0x4EC6F78 VA: 0x4EC6F78
	public void OnShowTutorialSniperScopeType(Action hideAction) { }

	// RVA: 0x4EC719C Offset: 0x4EC719C VA: 0x4EC719C
	public void OnSkillIntroduce(FKKLCDOFBID type, Action<bool, float> startCallBack, Action<uint> closeCallBack, bool isPause = false, float existTime = 2, float timeScale = 0) { }

	// RVA: 0x4EC7450 Offset: 0x4EC7450 VA: 0x4EC7450
	public void OnShowTutorialHudType(Action hideAction) { }

	// RVA: 0x4EC7674 Offset: 0x4EC7674 VA: 0x4EC7674
	private bool OnEscapeClick() { }

	// RVA: 0x4EC77E0 Offset: 0x4EC77E0 VA: 0x4EC77E0
	private void RequestQuitMatch() { }

	// RVA: 0x4EC7A54 Offset: 0x4EC7A54 VA: 0x4EC7A54
	private void OnShowTutorialMainTaskShow(UiHudTutorialTaskguideShowContext ctx) { }

	// RVA: 0x4EC7DA0 Offset: 0x4EC7DA0 VA: 0x4EC7DA0
	private void OnGameEnd() { }

	// RVA: 0x4EC7F40 Offset: 0x4EC7F40 VA: 0x4EC7F40
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x4EC8000 Offset: 0x4EC8000 VA: 0x4EC8000
	private void OnHudChange(int data0, bool data1) { }

	// RVA: 0x4EC8C40 Offset: 0x4EC8C40 VA: 0x4EC8C40
	private void OnNewItemOnHand(UiNewitemOnHandContext ctx) { }

	// RVA: 0x4EC8E00 Offset: 0x4EC8E00 VA: 0x4EC8E00
	protected void OnShowPortalMask(float dur) { }

	// RVA: 0x4EC9060 Offset: 0x4EC9060 VA: 0x4EC9060
	protected void OnTutorialShowPortalMask(UiHudTutorialShowportalmaskContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4EC9304 Offset: 0x4EC9304 VA: 0x4EC9304
	public void AddTargetGuideHud(HMGPJFPFGNN id, bool isEnemy = true) { }

	[IDTag(1)]
	// RVA: 0x4EC9548 Offset: 0x4EC9548 VA: 0x4EC9548
	public void RecycleTargetGuideHud(HMGPJFPFGNN id) { }

	[IDTag(1)]
	// RVA: 0x4EC97A0 Offset: 0x4EC97A0 VA: 0x4EC97A0
	public void AddTargetGuideHud(Vector3 pos) { }

	[IDTag(0)]
	// RVA: 0x4EC982C Offset: 0x4EC982C VA: 0x4EC982C
	public void RecycleTargetGuideHud() { }

	// RVA: 0x4EC99E0 Offset: 0x4EC99E0 VA: 0x4EC99E0
	public void .ctor() { }

	// RVA: 0x4EC9A9C Offset: 0x4EC9A9C VA: 0x4EC9A9C
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EC9AA4 Offset: 0x4EC9AA4 VA: 0x4EC9AA4
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4EC9AAC Offset: 0x4EC9AAC VA: 0x4EC9AAC
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EC9AB4 Offset: 0x4EC9AB4 VA: 0x4EC9AB4
	public IEnumerator <>iFixBaseProxy_OpenHud() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HudType // TypeDefIndex: 27653
{

	// Fields
	public int value__; // 0x0
	public const UIForceTutorialGameScene.HudType None = 0;
	public const UIForceTutorialGameScene.HudType FIRE = 1;
	public const UIForceTutorialGameScene.HudType SIGHT = 2;
	public const UIForceTutorialGameScene.HudType SPEEDUP = 3;
	public const UIForceTutorialGameScene.HudType WEAPON_INFO = 4;
	public const UIForceTutorialGameScene.HudType MINI_MAP = 5;
	public const UIForceTutorialGameScene.HudType QUICK_USE_MEDKIT = 6;
	public const UIForceTutorialGameScene.HudType RESCUE = 7;
	public const UIForceTutorialGameScene.HudType TEAMMATE_INFO = 8;
	public const UIForceTutorialGameScene.HudType MOVING_JOYSTICK = 9;
	public const UIForceTutorialGameScene.HudType QUICK_CHAT = 10;
	public const UIForceTutorialGameScene.HudType ICEWALL = 11;
	public const UIForceTutorialGameScene.HudType GRENADE = 12;
	public const UIForceTutorialGameScene.HudType SKILL = 13;
	public const UIForceTutorialGameScene.HudType QuickReload = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27654
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIForceTutorialGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EC6CFC Offset: 0x4EC6CFC VA: 0x4EC6CFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EC9ABC Offset: 0x4EC9ABC VA: 0x4EC9ABC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EC9AC0 Offset: 0x4EC9AC0 VA: 0x4EC9AC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4ECA784 Offset: 0x4ECA784 VA: 0x4ECA784 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4ECA78C Offset: 0x4ECA78C VA: 0x4ECA78C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4ECA7CC Offset: 0x4ECA7CC VA: 0x4ECA7CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
