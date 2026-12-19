// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudNameEnemyController : UIHudNameDamageController, IHudNameController // TypeDefIndex: 32222
{

	// Fields
	private UIHudNameEnemyView m_View; // 0x178
	private HMGPJFPFGNN m_BindPlayer; // 0x180
	private uint m_BindObjectAttackableID; // 0x198
	private Vector3 m_PositionBind; // 0x19C
	private BindType m_BindType; // 0x1A8
	private FollowCamera m_FollowCamera; // 0x1B0
	private Camera m_FollowCameraComponent; // 0x1B8
	private readonly Queue<GameObject> m_BuffECAContentLabels; // 0x1C0
	private float m_RemoveHitDamageDelay; // 0x1C8
	private bool m_ExecuteKillEffectActive; // 0x1CC
	private Vector3 m_LastNamePos; // 0x1D0
	private string MissStr; // 0x1E0
	private Queue m_QueueOldDamageStates; // 0x1E8
	private Queue<UIHudNameEnemyController.DamageLabelRequest> m_PendingDamageLabels; // 0x1F0
	private bool m_IsGodDamage; // 0x1F8

	// Methods

	// RVA: 0x5591F20 Offset: 0x5591F20 VA: 0x5591F20
	public static ResourceID GetResourceID() { }

	// RVA: 0x5591FCC Offset: 0x5591FCC VA: 0x5591FCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55922B4 Offset: 0x55922B4 VA: 0x55922B4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x55924E8 Offset: 0x55924E8 VA: 0x55924E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x5592584 Offset: 0x5592584 VA: 0x5592584 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x5592604 Offset: 0x5592604 VA: 0x5592604 Slot: 62
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x5593020 Offset: 0x5593020 VA: 0x5593020 Slot: 63
	public void UnbindPlayer() { }

	// RVA: 0x5593180 Offset: 0x5593180 VA: 0x5593180
	public void BindObject(uint unique_id) { }

	// RVA: 0x559325C Offset: 0x559325C VA: 0x559325C
	public void BindPosition(Vector3 position) { }

	// RVA: 0x5593360 Offset: 0x5593360 VA: 0x5593360
	private void LateUpdate() { }

	// RVA: 0x55937A8 Offset: 0x55937A8 VA: 0x55937A8
	private void InitCam() { }

	// RVA: 0x559276C Offset: 0x559276C VA: 0x559276C
	private void UpdateNamePosition() { }

	// RVA: 0x5592204 Offset: 0x5592204 VA: 0x5592204
	private void InitModeSpecialInfo() { }

	// RVA: 0x55938EC Offset: 0x55938EC VA: 0x55938EC
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x5593ABC Offset: 0x5593ABC VA: 0x5593ABC
	private Vector3 GetAIRefPos(NetworkAIPawn ai) { }

	// RVA: 0x5593B7C Offset: 0x5593B7C VA: 0x5593B7C
	internal void OnGotHit(GEvent data) { }

	// RVA: 0x5593564 Offset: 0x5593564 VA: 0x5593564
	private void ProcessPendingDamageLabels() { }

	// RVA: 0x5595524 Offset: 0x5595524 VA: 0x5595524
	private void ShowDamageLabel(UIHudNameEnemyController.DamageLabelRequest request) { }

	// RVA: 0x55957AC Offset: 0x55957AC VA: 0x55957AC
	private void ClearPendingDamageLabels() { }

	// RVA: 0x5595848 Offset: 0x5595848 VA: 0x5595848
	internal void OnGetHitObject(object[] data) { }

	// RVA: 0x55960B4 Offset: 0x55960B4 VA: 0x55960B4
	private static bool IsHeadShotCollider(FIDHDOHBNGM colliderT) { }

	// RVA: 0x55951B4 Offset: 0x55951B4 VA: 0x55951B4
	private void PlayPVPHit(Player targetPlayer, bool isGod, int damage, int shieldDamage, FIDHDOHBNGM colliderT, float delay, MAHEPLMGPFC specialDamageType, bool isHealing, bool isDecreaseByPetSkill, bool isGSDamage, bool isShowMissDamage, int weaponID, string damageIconName, Color damageIconColor) { }

	// RVA: 0x5596124 Offset: 0x5596124 VA: 0x5596124
	private GameObject CreatePVPHitGameObject(Player targetPlayer, bool isGSDamage) { }

	// RVA: 0x5594AF8 Offset: 0x5594AF8 VA: 0x5594AF8
	private bool CanShowPVPDamageLabel(Player targetPlayer, bool isGSDamage) { }

	// RVA: 0x5596358 Offset: 0x5596358 VA: 0x5596358
	private void SetPVPHitLabel(GameObject cloneLabelGO, bool isGod, int damage, int shieldDamage, FIDHDOHBNGM colliderT, MAHEPLMGPFC specialDamageType, bool isHealing, bool isDecreaseByPetSkill, bool isShowMissDamage, bool isGSDamage, int weaponID, string damageIconName, Color damageIconColor, ref int xOff, ref int yOff) { }

	// RVA: 0x5596D9C Offset: 0x5596D9C VA: 0x5596D9C
	private string GetDamageTxtBySpecialDamageType(int damage, MAHEPLMGPFC specialDamageType, bool isDecreaseByPetSkill) { }

	// RVA: 0x5596F0C Offset: 0x5596F0C VA: 0x5596F0C
	private GameObject CreatePVEHitGameObject() { }

	// RVA: 0x55970D0 Offset: 0x55970D0 VA: 0x55970D0
	private void SetPVEHitLabel(GameObject cloneLabelGO, AttackableEntity targetP, bool isGod, int damage, int shieldDamage, FIDHDOHBNGM colliderT, MAHEPLMGPFC specialDamageType, bool isHealing, bool isDecreaseByPetSkill, bool isShowMissingDamage, int weaponID, string damageIconName, Color damageIconColor) { }

	// RVA: 0x5594F20 Offset: 0x5594F20 VA: 0x5594F20
	private void PlayPVEHit(AttackableEntity targetP, bool isGod, int damage, int shieldDamage, FIDHDOHBNGM colliderT, float delay, MAHEPLMGPFC specialDamageType, bool isHealing, bool isDecreaseByPetSkill, bool isShowMissingDamage, int weaponID, string damageIconName, Color damageIconColor) { }

	// RVA: 0x5595C08 Offset: 0x5595C08 VA: 0x5595C08
	private void PlayObjectHit(int damage, FIDHDOHBNGM collider_type, float delay, JLKLCBKGBAO weaponData) { }

	// RVA: 0x5597560 Offset: 0x5597560 VA: 0x5597560
	public void ShowBuffECACustomContentLabel(FOICBADACML eventContext) { }

	[IteratorStateMachine]
	// RVA: 0x55979DC Offset: 0x55979DC VA: 0x55979DC
	private IEnumerator DelayHideBuffECACustomContentLabel() { }

	[IteratorStateMachine]
	// RVA: 0x5597470 Offset: 0x5597470 VA: 0x5597470
	private IEnumerator ShowOldDamageEffect(GameObject effectGO, float delay, ResourceID id) { }

	[IteratorStateMachine]
	// RVA: 0x5596CA0 Offset: 0x5596CA0 VA: 0x5596CA0
	private IEnumerator ShowDamageEffect(GameObject effectGO, float delay, uint UniqueID = 0, float removeDelay = -1) { }

	// RVA: 0x5597B08 Offset: 0x5597B08 VA: 0x5597B08
	private void OnDamageShowTypeChange(int newtype, int oldType) { }

	// RVA: 0x5597E84 Offset: 0x5597E84 VA: 0x5597E84
	private void OnDamageLabelTotalChange(int newTotal, int oldTotal) { }

	// RVA: 0x5597F80 Offset: 0x5597F80 VA: 0x5597F80 Slot: 61
	protected override void ClearQueueDamage() { }

	// RVA: 0x5594D34 Offset: 0x5594D34 VA: 0x5594D34
	private void HandleAccumulatedDamage(AttackableEntity targetPlayer, Player player, bool isGod, int damage, int shieldDamage, FIDHDOHBNGM colliderT, float delay, MAHEPLMGPFC specialDamageType, bool isHealing, bool isDecreaseByPetSkill, bool isGSDamage, bool isShowMissingDamage, int weaponID, string damageIconName, Color damageIconColor, float accumSpan) { }

	// RVA: 0x5598288 Offset: 0x5598288 VA: 0x5598288 Slot: 56
	protected override GameObject GetDamageGameObject(Player player, bool IsGSDamage = false) { }

	// RVA: 0x55983E4 Offset: 0x55983E4 VA: 0x55983E4 Slot: 57
	protected override void SetupHitLabel(GameObject cloneLabelGO, AttackableEntity attackTarget, AccumulatedDamageInfo info, bool isDamageLabelType1, ref int xOff, ref int yOff) { }

	// RVA: 0x5598530 Offset: 0x5598530 VA: 0x5598530 Slot: 58
	protected override void StartDamageCoroutine(GameObject cloneLabelGO, float delay, uint uniqueID) { }

	// RVA: 0x55985E0 Offset: 0x55985E0 VA: 0x55985E0 Slot: 59
	protected override Coroutine RemoveDamageEffectCoroutine(float delay, uint uniqueID) { }

	// RVA: 0x55987A0 Offset: 0x55987A0 VA: 0x55987A0
	public void .ctor() { }

	// RVA: 0x559897C Offset: 0x559897C VA: 0x559897C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5598984 Offset: 0x5598984 VA: 0x5598984
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x5598988 Offset: 0x5598988 VA: 0x5598988
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x5598990 Offset: 0x5598990 VA: 0x5598990
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x5598998 Offset: 0x5598998 VA: 0x5598998
	public void <>iFixBaseProxy_ClearQueueDamage() { }

	// RVA: 0x559899C Offset: 0x559899C VA: 0x559899C
	public GameObject <>iFixBaseProxy_GetDamageGameObject(Player P0, bool P1) { }

	// RVA: 0x5598A10 Offset: 0x5598A10 VA: 0x5598A10
	public void <>iFixBaseProxy_SetupHitLabel(GameObject P0, AttackableEntity P1, AccumulatedDamageInfo P2, bool P3, ref int P4, ref int P5) { }

	// RVA: 0x5598AAC Offset: 0x5598AAC VA: 0x5598AAC
	public void <>iFixBaseProxy_StartDamageCoroutine(GameObject P0, float P1, uint P2) { }

	// RVA: 0x5598B30 Offset: 0x5598B30 VA: 0x5598B30
	public Coroutine <>iFixBaseProxy_RemoveDamageEffectCoroutine(float P0, uint P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DamageLabelRequest // TypeDefIndex: 32218
{

	// Fields
	public int EnqueueFrame; // 0x0
	public HMGPJFPFGNN BindPlayerID; // 0x8
	public AttackableEntity AttackTarget; // 0x20
	public Player TargetPlayer; // 0x28
	public bool HadTargetPlayer; // 0x30
	public bool IsGod; // 0x31
	public bool UsePVELabel; // 0x32
	public int Damage; // 0x34
	public int ShieldDamage; // 0x38
	public FIDHDOHBNGM ColliderType; // 0x3C
	public float Delay; // 0x40
	public MAHEPLMGPFC SpecialDamageType; // 0x44
	public bool IsHealing; // 0x48
	public bool IsDecreaseByPetSkill; // 0x49
	public bool IsGSDamage; // 0x4A
	public bool IsShowMissingDamage; // 0x4B
	public int WeaponID; // 0x4C
	public string DamageIconName; // 0x50
	public Color DamageIconColor; // 0x58
	public float AccumSpan; // 0x68
	public bool ShowAccumulated; // 0x6C
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideBuffECACustomContentLabel>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32219
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudNameEnemyController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5597A84 Offset: 0x5597A84 VA: 0x5597A84
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5598BE0 Offset: 0x5598BE0 VA: 0x5598BE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5598BE4 Offset: 0x5598BE4 VA: 0x5598BE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5598E90 Offset: 0x5598E90 VA: 0x5598E90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5598E98 Offset: 0x5598E98 VA: 0x5598E98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5598ED8 Offset: 0x5598ED8 VA: 0x5598ED8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDamageEffect>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32220
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public GameObject effectGO; // 0x28
	public float removeDelay; // 0x30
	public UIHudNameEnemyController <>4__this; // 0x38
	public uint UniqueID; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5597ADC Offset: 0x5597ADC VA: 0x5597ADC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5598EE0 Offset: 0x5598EE0 VA: 0x5598EE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5598EE4 Offset: 0x5598EE4 VA: 0x5598EE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x559909C Offset: 0x559909C VA: 0x559909C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55990A4 Offset: 0x55990A4 VA: 0x55990A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55990E4 Offset: 0x55990E4 VA: 0x55990E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowOldDamageEffect>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32221
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public GameObject effectGO; // 0x28
	public UIHudNameEnemyController <>4__this; // 0x30
	public ResourceID id; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5597AB0 Offset: 0x5597AB0 VA: 0x5597AB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55990EC Offset: 0x55990EC VA: 0x55990EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55990F0 Offset: 0x55990F0 VA: 0x55990F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5599340 Offset: 0x5599340 VA: 0x5599340 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5599348 Offset: 0x5599348 VA: 0x5599348 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5599388 Offset: 0x5599388 VA: 0x5599388 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
