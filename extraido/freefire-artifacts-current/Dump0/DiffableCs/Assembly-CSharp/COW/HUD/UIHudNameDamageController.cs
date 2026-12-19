// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
internal abstract class UIHudNameDamageController : UIBaseController // TypeDefIndex: 32214
{

	// Fields
	protected readonly Color CRITICAL_DAMAGE; // 0xAC
	protected readonly Color NORMAL_DAMAGE; // 0xBC
	protected readonly Color HEALING; // 0xCC
	protected readonly Color VEHICLE_SHIELD_DAMAGE; // 0xDC
	protected readonly Color SHIELD_DAMAGE; // 0xEC
	protected readonly Color CRITICAL_DAMAGE_NOBLOOD; // 0xFC
	protected readonly Color NORMAL_DAMAGE_NOBLOOD; // 0x10C
	protected readonly Color FRIEND_COLOR; // 0x11C
	protected readonly Color HEADSHOT_DAMAGE; // 0x12C
	protected Queue m_QueueDamageStates; // 0x140
	protected UIInGameScene m_InGameScene; // 0x148
	private AccumulatedDamageInfo m_AccumulatedDamageInfo; // 0x150
	protected Dictionary<uint, Coroutine> m_ID2Coroutine; // 0x158
	private GameObject m_LastObj; // 0x160
	private uint m_DamageUniqueID; // 0x168
	private float m_AccumulatedDamageDelay; // 0x16C
	private bool m_AccumulatedDamageDelaySpecified; // 0x170

	// Methods

	// RVA: 0x558ED8C Offset: 0x558ED8C VA: 0x558ED8C
	protected bool HasAccumulateDamage() { }

	// RVA: 0x558EE0C Offset: 0x558EE0C VA: 0x558EE0C
	protected bool HandleAccumulatedDamageBase(int damage, FIDHDOHBNGM colliderT, int shieldDamage, int weaponID, float delay, float accumSpan) { }

	// RVA: 0x558F040 Offset: 0x558F040 VA: 0x558F040
	protected void SetEnemeySpecialInfo(MAHEPLMGPFC specialDamageType, bool isHealing, bool isDecreaseByPetSkill, bool isGSDamage, bool isShowMissingDamage, string damageIconName, Color damageIconColor) { }

	// RVA: 0x558F148 Offset: 0x558F148 VA: 0x558F148
	protected AccumulatedDamageInfo GetAccumylateInfo() { }

	// RVA: 0x558F1A0 Offset: 0x558F1A0 VA: 0x558F1A0
	protected void ResetAccumulatedDamageInfo(uint UniqueID) { }

	// RVA: 0x558F220 Offset: 0x558F220 VA: 0x558F220
	protected void ShowAccumulatedDamageLabel(AttackableEntity attackTarget, Player player, AccumulatedDamageInfo info, bool merge, float delay) { }

	// RVA: 0x558F84C Offset: 0x558F84C VA: 0x558F84C Slot: 56
	protected virtual GameObject GetDamageGameObject(Player player, bool IsGSDamage = false) { }

	// RVA: 0x558F8C0 Offset: 0x558F8C0 VA: 0x558F8C0 Slot: 57
	protected virtual void SetupHitLabel(GameObject cloneLabelGO, AttackableEntity attackTarget, AccumulatedDamageInfo info, bool isDamageLabelType1, ref int xOff, ref int yOff) { }

	// RVA: 0x558F95C Offset: 0x558F95C VA: 0x558F95C Slot: 58
	protected virtual void StartDamageCoroutine(GameObject cloneLabelGO, float delay, uint uniqueID) { }

	// RVA: 0x558F9E0 Offset: 0x558F9E0 VA: 0x558F9E0 Slot: 59
	protected virtual Coroutine RemoveDamageEffectCoroutine(float delay, uint uniqueID) { }

	// RVA: 0x558FA54 Offset: 0x558FA54 VA: 0x558FA54 Slot: 60
	protected virtual void AfterShowDamage() { }

	// RVA: 0x558F62C Offset: 0x558F62C VA: 0x558F62C
	private void ShowCrossHairInfo() { }

	// RVA: 0x558FAA8 Offset: 0x558FAA8 VA: 0x558FAA8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x558FB64 Offset: 0x558FB64 VA: 0x558FB64
	protected void ReturnDamageLabel(GameObject obj) { }

	// RVA: 0x558FC58 Offset: 0x558FC58 VA: 0x558FC58 Slot: 61
	protected virtual void ClearQueueDamage() { }

	[IteratorStateMachine]
	// RVA: 0x558EB00 Offset: 0x558EB00 VA: 0x558EB00
	protected IEnumerator RemoveDamageEffect(float delayTime, uint UniqueID) { }

	// RVA: 0x558FD90 Offset: 0x558FD90 VA: 0x558FD90
	protected void ClearDamageLabelCor() { }

	// RVA: 0x558FFB4 Offset: 0x558FFB4 VA: 0x558FFB4
	protected void .ctor() { }

	// RVA: 0x55901C8 Offset: 0x55901C8 VA: 0x55901C8
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RemoveDamageEffect>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32213
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public uint UniqueID; // 0x24
	public UIHudNameDamageController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x558FF48 Offset: 0x558FF48 VA: 0x558FF48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55901D0 Offset: 0x55901D0 VA: 0x55901D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55901D4 Offset: 0x55901D4 VA: 0x55901D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5590408 Offset: 0x5590408 VA: 0x5590408 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5590410 Offset: 0x5590410 VA: 0x5590410 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5590450 Offset: 0x5590450 VA: 0x5590450 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
