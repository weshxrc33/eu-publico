// Dll : Assembly-CSharp.dll
// Namespace: 
internal class BountyWaitingUAV : AttackableEntity // TypeDefIndex: 353
{

	// Fields
	public Action<BountyWaitingUAV> _OnPostDead; // 0x88
	public AnimationCurve MoveCurve; // 0x90
	public int MAXHP; // 0x98
	public float MAXFlyTime; // 0x9C
	public float SelfTakeDamageRat; // 0xA0
	public int m_HP; // 0xA4
	public Transform FireEffect; // 0xA8
	public int Damage; // 0xB0
	public float DamageDuration; // 0xB4
	public float ImpactEffectSpawnDuration; // 0xB8
	public float ChangeDamageTargetDuration; // 0xBC
	public bool NoRespawn; // 0xC0
	private float m_LastDamageTime; // 0xC4
	private float m_LastChooseDamageTargetTime; // 0xC8
	private bool m_IsDamageToLocalPlayer; // 0xCC
	private bool m_IsUpdateMove; // 0xCD
	private float m_ActiveTime; // 0xD0
	private Coroutine m_RandomDamgeCor; // 0xD8
	private Vector3 m_StartPos; // 0xE0
	private Vector3 m_EndPos; // 0xEC
	private float m_LastHitEffectSpawnTime; // 0xF8

	// Methods

	// RVA: 0x2AACFF4 Offset: 0x2AACFF4 VA: 0x2AACFF4 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x2AACFFC Offset: 0x2AACFFC VA: 0x2AACFFC Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x2AAD040 Offset: 0x2AAD040 VA: 0x2AAD040 Slot: 68
	public override void TakeDamage(AIKKFGIADLN damageInfo, EMCCNFPLHJJ damagerWeaponDynamicInfo, List<float> checkParams, uint vehicleDataID = 0) { }

	// RVA: 0x2AAD060 Offset: 0x2AAD060 VA: 0x2AAD060
	public void SimpleTakeDamage(int damage, int weaponDataID = -1) { }

	// RVA: 0x2AAD1F0 Offset: 0x2AAD1F0 VA: 0x2AAD1F0 Slot: 72
	protected override void OnDead() { }

	// RVA: 0x2AAD5F8 Offset: 0x2AAD5F8 VA: 0x2AAD5F8
	private void Update() { }

	[IteratorStateMachine]
	// RVA: 0x2AADD94 Offset: 0x2AADD94 VA: 0x2AADD94
	private IEnumerator RandomTakeDamageSelf() { }

	// RVA: 0x2AADE38 Offset: 0x2AADE38 VA: 0x2AADE38
	private bool IsDamageSelf() { }

	// RVA: 0x2AAD644 Offset: 0x2AAD644 VA: 0x2AAD644
	private void UpdateMove() { }

	// RVA: 0x2AAD6E4 Offset: 0x2AAD6E4 VA: 0x2AAD6E4
	private void UpdateRandomFire() { }

	// RVA: 0x2AADEA8 Offset: 0x2AADEA8 VA: 0x2AADEA8
	private void ChooseDamageTarget() { }

	// RVA: 0x2AAE098 Offset: 0x2AAE098 VA: 0x2AAE098
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 351
{

	// Fields
	public Object ob; // 0x10

	// Methods

	// RVA: 0x2AAD5F0 Offset: 0x2AAD5F0 VA: 0x2AAD5F0
	public void .ctor() { }

	// RVA: 0x2AAE0C0 Offset: 0x2AAE0C0 VA: 0x2AAE0C0
	internal void <OnDead>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RandomTakeDamageSelf>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 352
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BountyWaitingUAV <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2AADE0C Offset: 0x2AADE0C VA: 0x2AADE0C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2AAE1D8 Offset: 0x2AAE1D8 VA: 0x2AAE1D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2AAE1DC Offset: 0x2AAE1DC VA: 0x2AAE1DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2AAE330 Offset: 0x2AAE330 VA: 0x2AAE330 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2AAE338 Offset: 0x2AAE338 VA: 0x2AAE338 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2AAE378 Offset: 0x2AAE378 VA: 0x2AAE378 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
