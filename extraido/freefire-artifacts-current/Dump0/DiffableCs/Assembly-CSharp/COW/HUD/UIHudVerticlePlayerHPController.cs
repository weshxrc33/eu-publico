// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudVerticlePlayerHPController : UIHudNameBaseController // TypeDefIndex: 32263
{

	// Fields
	private UIHudVerticlePlayerHPView m_View; // 0x108
	public VerticleViewPlayer VPlayer; // 0x110
	private Color m_TeammateLabelColor; // 0x118
	private Color m_EnemyLabelColor; // 0x128
	private string m_TeammateHpIcon; // 0x138
	private string m_EnemyHpIcon; // 0x140
	private int m_MaxDamageLabelCount; // 0x148
	private List<UIHudVerticlePlayerHPDamageLabelParam> m_DamageLabelList; // 0x150
	private List<float> m_DamageLabelLifeTimeList; // 0x158
	private int m_CurLabelIndex; // 0x160
	private float m_DamageLabelLifeTime; // 0x164
	private Coroutine m_HpChangedCor; // 0x168
	private float m_HpChangeAnimTime; // 0x170
	private float m_HpYellowShineThreshold; // 0x174
	private float m_HpRedShineThreshold; // 0x178
	private List<UISprite> m_BulletLifeList; // 0x180
	private float m_PerBulletLife; // 0x188
	private ResourceID m_DamageSoundId; // 0x18C

	// Methods

	// RVA: 0x55B4070 Offset: 0x55B4070 VA: 0x55B4070
	public static ResourceID GetResourceID() { }

	// RVA: 0x55B4124 Offset: 0x55B4124 VA: 0x55B4124 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55B46E4 Offset: 0x55B46E4 VA: 0x55B46E4 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x55B4744 Offset: 0x55B4744 VA: 0x55B4744 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x55B48FC Offset: 0x55B48FC VA: 0x55B48FC Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x55B4384 Offset: 0x55B4384 VA: 0x55B4384
	private void CreateDamageLabel() { }

	// RVA: 0x55B4958 Offset: 0x55B4958 VA: 0x55B4958
	public void ShowDamageLabel(int damage) { }

	// RVA: 0x55B4B44 Offset: 0x55B4B44 VA: 0x55B4B44
	private void OnMaxHpChange(LocalPlayerMaxhpChangedContext ctx) { }

	// RVA: 0x55B4C60 Offset: 0x55B4C60 VA: 0x55B4C60
	public void PlayerBulletEmptyAnim() { }

	// RVA: 0x55B4CE8 Offset: 0x55B4CE8 VA: 0x55B4CE8
	public void SetData(VerticleViewPlayer player, int bulletNum, ResourceID resId, float perBulletLife = 100) { }

	[IteratorStateMachine]
	// RVA: 0x55B52C8 Offset: 0x55B52C8 VA: 0x55B52C8
	private IEnumerator HideArrow() { }

	[IteratorStateMachine]
	// RVA: 0x55B539C Offset: 0x55B539C VA: 0x55B539C
	private IEnumerator PlayHpChangedAnim(int curHp, int maxHp) { }

	// RVA: 0x55B5498 Offset: 0x55B5498 VA: 0x55B5498
	public void OnHpChanged(int preHp, int curHP, int maxHP) { }

	// RVA: 0x55B5A4C Offset: 0x55B5A4C VA: 0x55B5A4C
	private void FixedUpdate() { }

	// RVA: 0x55B5C0C Offset: 0x55B5C0C VA: 0x55B5C0C
	public void UpdateBulletLife(float bulletLife) { }

	// RVA: 0x55B5D9C Offset: 0x55B5D9C VA: 0x55B5D9C
	public void .ctor() { }

	// RVA: 0x55B5FB8 Offset: 0x55B5FB8 VA: 0x55B5FB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55B5FC0 Offset: 0x55B5FC0 VA: 0x55B5FC0
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x55B5FC8 Offset: 0x55B5FC8 VA: 0x55B5FC8
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x55B5FD0 Offset: 0x55B5FD0 VA: 0x55B5FD0
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideArrow>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32261
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVerticlePlayerHPController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55B5370 Offset: 0x55B5370 VA: 0x55B5370
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55B5FD8 Offset: 0x55B5FD8 VA: 0x55B5FD8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55B5FDC Offset: 0x55B5FDC VA: 0x55B5FDC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55B60C0 Offset: 0x55B60C0 VA: 0x55B60C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55B60C8 Offset: 0x55B60C8 VA: 0x55B60C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55B6108 Offset: 0x55B6108 VA: 0x55B6108 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayHpChangedAnim>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32262
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVerticlePlayerHPController <>4__this; // 0x20
	public int curHp; // 0x28
	public int maxHp; // 0x2C
	private float <lerpValue>5__2; // 0x30
	private float <preFillAmount>5__3; // 0x34
	private float <targetFillAmount>5__4; // 0x38
	private float <speed>5__5; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55B546C Offset: 0x55B546C VA: 0x55B546C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55B6110 Offset: 0x55B6110 VA: 0x55B6110 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55B6114 Offset: 0x55B6114 VA: 0x55B6114 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55B62BC Offset: 0x55B62BC VA: 0x55B62BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55B62C4 Offset: 0x55B62C4 VA: 0x55B62C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55B6304 Offset: 0x55B6304 VA: 0x55B6304 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
