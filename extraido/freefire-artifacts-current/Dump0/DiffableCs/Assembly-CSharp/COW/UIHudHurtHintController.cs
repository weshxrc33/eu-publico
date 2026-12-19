// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHurtHintController : UIBaseController // TypeDefIndex: 21492
{

	// Fields
	private const float m_HurtHintDisplayDuration = 0.4;
	private const float m_IgnoreShotgunHitInterval = 0.1;
	private UIHudHurtHintView m_View; // 0xB0
	private Dictionary<ResourceID, Queue<UIHudSelfHurtHint>> m_HurtHintsMap; // 0xB8
	private Dictionary<UIHudSelfHurtHint, AttackableEntity> m_HintsDict; // 0xC0
	private Dictionary<UIHudSelfHurtHint, Vector3> m_HintsSourcePosDict; // 0xC8
	public static Nullable<Vector3> BeHitSourcePos; // 0x0
	private List<UIHud3DHint> m_3DHintsList; // 0xD0
	private Dictionary<HMGPJFPFGNN, float> m_ChargeShotGunInfo; // 0xD8
	private List<UIEnemyChargeHintObjectController> m_ChargeShotGunControllers; // 0xE0
	private Dictionary<HMGPJFPFGNN, float> m_ChargeShotGun3DInfo; // 0xE8
	private List<UIHud3DHint> m_ChargeShotGun3DList; // 0xF0
	private List<UIHudWarningHint> m_PriorityHintsList; // 0xF8
	private List<UIHud3DHint> m_PriorityFireHints3DList; // 0x100
	private List<UIHudWarningHint> m_ForceFieldHintsList; // 0x108
	private int m_CurrentPriority; // 0x110
	private Dictionary<int, ResourceID> m_PriorityHintResDict; // 0x118
	private bool hasRegisterFootStepAndFireHint; // 0x120
	private bool m_IsEnemyFireHintEnabled; // 0x121
	public static readonly Color HINT_HURT_COLOR_NOBLOOD; // 0x10
	private float m_CheckElectricZoneHintTime; // 0x124
	private float m_CheckHealRobotHintTime; // 0x128
	private bool m_CacheIsInElectricZoneHintArea; // 0x12C
	private WarningHintData m_ElectricZoneHintData; // 0x130
	private uint m_FullScreenVfxId; // 0x138
	private uint m_nDelayCallHideEffect; // 0x13C
	private const int MAXCHARGESHOTINFO = 2;
	private float m_ChargeShotHintSqrDistance; // 0x140
	private float m_CheckStropAndSlideHintTime; // 0x144
	private float m_CheckGBFootballHintTime; // 0x148
	private float m_CheckSnowOwlHintTime; // 0x14C
	private float m_NextSnowOwlVoiceTime; // 0x150
	private float m_CheckNetherWorldHintTime; // 0x154
	private float m_CheckSnowSlideHintTime; // 0x158
	private float m_CheckKentaTornadoHintTime; // 0x15C
	private const float KENTA_TORNADO_HINT_CHECK_CD = 0.2;
	private Dictionary<HMGPJFPFGNN, float> m_SnowSlideVibrateTimeMap; // 0x160
	private Dictionary<HMGPJFPFGNN, float> m_ShotGunHitPlayers; // 0x168
	private float m_NextCheckStealthTime; // 0x170
	private float CHECK_STEALTH_INTERVAL; // 0x174

	// Methods

	// RVA: 0x35C9624 Offset: 0x35C9624 VA: 0x35C9624
	public static ResourceID GetResourceID() { }

	// RVA: 0x35C96D0 Offset: 0x35C96D0 VA: 0x35C96D0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x35C9730 Offset: 0x35C9730 VA: 0x35C9730
	public static bool DontDestroy() { }

	// RVA: 0x35C977C Offset: 0x35C977C VA: 0x35C977C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35C98F8 Offset: 0x35C98F8 VA: 0x35C98F8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x35CA208 Offset: 0x35CA208 VA: 0x35CA208
	private void UpdateFootStepAndFireHint(bool register) { }

	// RVA: 0x35C9D64 Offset: 0x35C9D64 VA: 0x35C9D64
	private void RegisterFootStepAndFireHint() { }

	// RVA: 0x35CA2F8 Offset: 0x35CA2F8 VA: 0x35CA2F8
	private void UnRegisterFootStepAndFireHint() { }

	// RVA: 0x35CA374 Offset: 0x35CA374 VA: 0x35CA374
	private void UnRegisterFootStepAndFireHintEvents() { }

	// RVA: 0x35CA798 Offset: 0x35CA798 VA: 0x35CA798
	private void OnUIChangeFromWaitingToBattle() { }

	// RVA: 0x35CA7F8 Offset: 0x35CA7F8 VA: 0x35CA7F8
	private void OnSomeOneTriggerGrenade(SomeoneTriggerGrenadeIndicatorHintContext ctx) { }

	// RVA: 0x35CB4CC Offset: 0x35CB4CC VA: 0x35CB4CC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35CB7C4 Offset: 0x35CB7C4 VA: 0x35CB7C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35CBC08 Offset: 0x35CBC08 VA: 0x35CBC08
	private void LateUpdate() { }

	// RVA: 0x35CE19C Offset: 0x35CE19C VA: 0x35CE19C
	private void UpdateCheckElectricZone() { }

	// RVA: 0x35CE5A8 Offset: 0x35CE5A8 VA: 0x35CE5A8
	private void UpdateCheckPlayerOnStropAndSlide() { }

	// RVA: 0x35CEB38 Offset: 0x35CEB38 VA: 0x35CEB38
	private void UpdateCheckPlayerInSnowSlide() { }

	// RVA: 0x35D231C Offset: 0x35D231C VA: 0x35D231C
	private bool CanHandleSnowSlideWarningTarget(Player localPlayer, Player target, float maxSqrDistance) { }

	// RVA: 0x35CD7E0 Offset: 0x35CD7E0 VA: 0x35CD7E0
	private bool CanKeepSnowSlideWarningTarget(Player localPlayer, Player target) { }

	// RVA: 0x35D241C Offset: 0x35D241C VA: 0x35D241C
	private void TryPlaySnowSlideVibrate(Player target) { }

	// RVA: 0x35CFBF8 Offset: 0x35CFBF8 VA: 0x35CFBF8
	private void UpdateCheckNearGBFootball() { }

	// RVA: 0x35D0184 Offset: 0x35D0184 VA: 0x35D0184
	private void UpdateCheckNearSnowOwl() { }

	// RVA: 0x35D2718 Offset: 0x35D2718 VA: 0x35D2718
	private void ShowSnowOwlWarningQuickChat() { }

	// RVA: 0x35CDA30 Offset: 0x35CDA30 VA: 0x35CDA30
	private bool CanKeepSnowOwlWarningTarget(Player localPlayer, Player target) { }

	// RVA: 0x35CE07C Offset: 0x35CE07C VA: 0x35CE07C
	private float GetWarningHintDistance(Vector3 localPosition, Vector3 targetPosition, int hintType) { }

	// RVA: 0x35D08E4 Offset: 0x35D08E4 VA: 0x35D08E4
	private void UpdateCheckNearNetherWorld() { }

	// RVA: 0x35D0E70 Offset: 0x35D0E70 VA: 0x35D0E70
	private void UpdateCheckNearKentaTornado() { }

	// RVA: 0x35CD3D8 Offset: 0x35CD3D8 VA: 0x35CD3D8
	private LevelKentaTornado GetEnemyKentaTornado(HMGPJFPFGNN ownerID, Player localPlayer) { }

	// RVA: 0x35CF130 Offset: 0x35CF130 VA: 0x35CF130
	private void UpdateStealthDetect() { }

	// RVA: 0x35CF64C Offset: 0x35CF64C VA: 0x35CF64C
	private void UpdateHealRobotHint() { }

	// RVA: 0x35D29B8 Offset: 0x35D29B8 VA: 0x35D29B8
	private bool CheckNeedToUseSameHint(int hintType, HMGPJFPFGNN pid, UIHudWarningHint hudHint) { }

	// RVA: 0x35D145C Offset: 0x35D145C VA: 0x35D145C
	private bool CheckIsInElectricZoneHintArea(Vector3 pos) { }

	// RVA: 0x35CDDB8 Offset: 0x35CDDB8 VA: 0x35CDDB8
	private Quaternion CalcHintRotaion(Vector3 targetPos) { }

	// RVA: 0x35CB564 Offset: 0x35CB564 VA: 0x35CB564
	public void Clear() { }

	// RVA: 0x35D33E0 Offset: 0x35D33E0 VA: 0x35D33E0
	private void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x35D3448 Offset: 0x35D3448 VA: 0x35D3448
	private void OnEnemyFootStep(uint data) { }

	// RVA: 0x35D36A0 Offset: 0x35D36A0 VA: 0x35D36A0
	private bool CheckShowFootStepLikeWarning(Player localPlayer) { }

	// RVA: 0x35D378C Offset: 0x35D378C VA: 0x35D378C
	private bool CheckSkillShowFootStepWarning(Player localPlayer) { }

	// RVA: 0x35CA97C Offset: 0x35CA97C VA: 0x35CA97C
	private void OnEnemyFire(GEvent data) { }

	// RVA: 0x35CADC0 Offset: 0x35CADC0 VA: 0x35CADC0
	private void OnSomeoneStopFiring(uint param) { }

	// RVA: 0x35D4114 Offset: 0x35D4114 VA: 0x35D4114
	private void OnSomeObjectFiring(SomeobjectFireContext param) { }

	// RVA: 0x35D1628 Offset: 0x35D1628 VA: 0x35D1628
	private void OnRecievingWarning(HMGPJFPFGNN pID, UIHudHurtHintController.PriorityWaringType hintType, bool longLast, bool postionFixed, Vector3 fixedPos, bool iconFixRotation = false) { }

	// RVA: 0x35D443C Offset: 0x35D443C VA: 0x35D443C
	private void OnForceFieldWarningHint(uint param0, int param1) { }

	// RVA: 0x35D4B78 Offset: 0x35D4B78 VA: 0x35D4B78
	private LevelForceField GetForceFieldByID(uint forceFieldID) { }

	// RVA: 0x35D0534 Offset: 0x35D0534 VA: 0x35D0534
	private void UpdateForceFieldWarningHint() { }

	// RVA: 0x35D4C94 Offset: 0x35D4C94 VA: 0x35D4C94
	private void RemoveForceFieldHintAt(int index) { }

	// RVA: 0x35D44C0 Offset: 0x35D44C0 VA: 0x35D44C0
	private void OnRecievingForceFieldWarning(uint forceFieldID, int warningHintType) { }

	// RVA: 0x35CD17C Offset: 0x35CD17C VA: 0x35CD17C
	private void RemovePriorityHintsAt(int index) { }

	// RVA: 0x35D3830 Offset: 0x35D3830 VA: 0x35D3830
	private void OnRecievingFireWarningShow3DHint(HMGPJFPFGNN enemyID, uint hintType, bool longLast, bool postionFixed, Vector3 fixedPos) { }

	// RVA: 0x35CCF7C Offset: 0x35CCF7C VA: 0x35CCF7C
	private void RemovePriorityHints3DAt(int index) { }

	// RVA: 0x35D4FB0 Offset: 0x35D4FB0 VA: 0x35D4FB0
	private static Vector3 GetHurtHintLocalScaleWithDamage(int damageValue) { }

	// RVA: 0x35D51C8 Offset: 0x35D51C8 VA: 0x35D51C8
	private void OnLocalPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x35CCC88 Offset: 0x35CCC88 VA: 0x35CCC88
	private bool TryGetHintSourcePos(UIHudSelfHurtHint hint, AttackableEntity enemy, out Vector3 sourcePos) { }

	// RVA: 0x35D5D44 Offset: 0x35D5D44 VA: 0x35D5D44
	private void ShowBeHitHint(short specialHitType, HMGPJFPFGNN damagerID, uint weaponDataID, int damageValue, Nullable<Vector3> sourcePos, bool hasDotBuff = false) { }

	// RVA: 0x35D5934 Offset: 0x35D5934 VA: 0x35D5934
	private void ShowBeHit3DHint(short specialHitType, HMGPJFPFGNN damagerID, Nullable<Vector3> sourcePos) { }

	// RVA: 0x35D64A8 Offset: 0x35D64A8 VA: 0x35D64A8 Slot: 40
	public override void Hide() { }

	// RVA: 0x35D657C Offset: 0x35D657C VA: 0x35D657C
	private void HideHurtFullEffect() { }

	// RVA: 0x35D6630 Offset: 0x35D6630 VA: 0x35D6630 Slot: 33
	protected override void OnUIDestroy() { }

	[IteratorStateMachine]
	// RVA: 0x35D6704 Offset: 0x35D6704 VA: 0x35D6704
	private IEnumerator RemoveHurtHint(float delayTime, ResourceID resourceID) { }

	// RVA: 0x35D6810 Offset: 0x35D6810 VA: 0x35D6810
	private void DequeueHurtHints(ResourceID resourceID) { }

	// RVA: 0x35CCB18 Offset: 0x35CCB18 VA: 0x35CCB18
	private void RemoveHurt3DHint() { }

	// RVA: 0x35D2E50 Offset: 0x35D2E50 VA: 0x35D2E50
	private void ClearAllPriorityHints() { }

	// RVA: 0x35D4F10 Offset: 0x35D4F10 VA: 0x35D4F10
	private void ClearAllPriorityHints2D() { }

	// RVA: 0x35D2EB8 Offset: 0x35D2EB8 VA: 0x35D2EB8
	private void ClearAllForceFieldHints() { }

	// RVA: 0x35D439C Offset: 0x35D439C VA: 0x35D439C
	private void ClearAllPriorityHints3D() { }

	// RVA: 0x35D2B28 Offset: 0x35D2B28 VA: 0x35D2B28
	private void ClearAllHurtHints() { }

	// RVA: 0x35D56C0 Offset: 0x35D56C0 VA: 0x35D56C0
	private void PlayBurningEffect() { }

	// RVA: 0x35D5834 Offset: 0x35D5834 VA: 0x35D5834
	private bool IsPenetrateHit(short specialHitType) { }

	// RVA: 0x35CCDD4 Offset: 0x35CCDD4 VA: 0x35CCDD4
	private Vector3 CalCameraForward(Player localPlayer) { }

	// RVA: 0x35D6AA8 Offset: 0x35D6AA8 VA: 0x35D6AA8
	private void OnChargeShotGunStartCharge(uint playerID) { }

	// RVA: 0x35D6E10 Offset: 0x35D6E10 VA: 0x35D6E10
	private void OnChargeShotGunStopUse(uint playerID) { }

	// RVA: 0x35CE3D0 Offset: 0x35CE3D0 VA: 0x35CE3D0
	private void UpdateChargeShotGunInfo(uint removePlayerID = 0) { }

	// RVA: 0x35D837C Offset: 0x35D837C VA: 0x35D837C
	private void Update2DChargeShotGunInfo(uint removePlayerID) { }

	// RVA: 0x35D2F58 Offset: 0x35D2F58 VA: 0x35D2F58
	private void ClearChargeShotGun() { }

	// RVA: 0x35D9C18 Offset: 0x35D9C18 VA: 0x35D9C18
	private void RemoveUnusedChargeShotGunUI(List<int> indexs) { }

	// RVA: 0x35D996C Offset: 0x35D996C VA: 0x35D996C
	private bool CanShowChargeShotGunUI(HMGPJFPFGNN playerID, ref float distance, ref Vector3 enemyPosition) { }

	// RVA: 0x35D96C8 Offset: 0x35D96C8 VA: 0x35D96C8
	private float GetPlayerSqrDistance(HMGPJFPFGNN playerID) { }

	// RVA: 0x35D6FE0 Offset: 0x35D6FE0 VA: 0x35D6FE0
	private void Update3DChargeShotGunInfo(uint removePlayerID) { }

	// RVA: 0x35D9FA0 Offset: 0x35D9FA0 VA: 0x35D9FA0
	private void RemoveUnusedChargeShotGun3DUI(List<int> indexs) { }

	// RVA: 0x35DA3C8 Offset: 0x35DA3C8 VA: 0x35DA3C8
	public void .ctor() { }

	// RVA: 0x35DA6D8 Offset: 0x35DA6D8 VA: 0x35DA6D8
	private static void .cctor() { }

	// RVA: 0x35DA744 Offset: 0x35DA744 VA: 0x35DA744
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x35DA74C Offset: 0x35DA74C VA: 0x35DA74C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35DA754 Offset: 0x35DA754 VA: 0x35DA754
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x35DA75C Offset: 0x35DA75C VA: 0x35DA75C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35DA764 Offset: 0x35DA764 VA: 0x35DA764
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35DA76C Offset: 0x35DA76C VA: 0x35DA76C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x35DA774 Offset: 0x35DA774 VA: 0x35DA774
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PriorityWaringType // TypeDefIndex: 21488
{

	// Fields
	public int value__; // 0x0
	public const UIHudHurtHintController.PriorityWaringType EWaringType_Invalid = 0;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_FootStep = 1;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_Fire = 2;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_ElectricZone = 3;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_StropAndSlide = 4;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_StealthDetect = 5;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_HealRobot = 6;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_GBFootball = 7;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_SnowSlide = 8;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_Kenta = 9;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_NetherWorld = 10;
	public const UIHudHurtHintController.PriorityWaringType EWaringType_SnowOwl = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 21489
{

	// Fields
	public UIHudHurtHintController <>4__this; // 0x10
	public ResourceID hitRes; // 0x18
	public int damageValue; // 0x1C
	public Nullable<Vector3> sourcePos; // 0x20
	public AttackableEntity enemy; // 0x30

	// Methods

	// RVA: 0x35D6498 Offset: 0x35D6498 VA: 0x35D6498
	public void .ctor() { }

	// RVA: 0x35DA77C Offset: 0x35DA77C VA: 0x35DA77C
	internal void <ShowBeHitHint>b__0(uint ticket, bool succees, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 21490
{

	// Fields
	public UIHudHurtHintController <>4__this; // 0x10
	public ResourceID hitRes; // 0x18
	public Nullable<Vector3> sourcePos; // 0x1C
	public HMGPJFPFGNN damagerID; // 0x30
	public InGameHint3DManager.EHint3DType hint3DType; // 0x48
	public Player enemy; // 0x50
	public Player localPlayer; // 0x58

	// Methods

	// RVA: 0x35D64A0 Offset: 0x35D64A0 VA: 0x35D64A0
	public void .ctor() { }

	// RVA: 0x35DAE90 Offset: 0x35DAE90 VA: 0x35DAE90
	internal void <ShowBeHit3DHint>b__0(uint ticket, bool succees, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RemoveHurtHint>d__99 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21491
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UIHudHurtHintController <>4__this; // 0x28
	public ResourceID resourceID; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35D67E4 Offset: 0x35D67E4 VA: 0x35D67E4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35DB204 Offset: 0x35DB204 VA: 0x35DB204 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35DB208 Offset: 0x35DB208 VA: 0x35DB208 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35DB2D0 Offset: 0x35DB2D0 VA: 0x35DB2D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35DB2D8 Offset: 0x35DB2D8 VA: 0x35DB2D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35DB318 Offset: 0x35DB318 VA: 0x35DB318 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
