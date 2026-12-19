// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudAuroraBoySkillController : UIBaseController // TypeDefIndex: 32180
{

	// Fields
	private Transform CachedTransform; // 0xB0
	private AOMHHOAGAPF m_EnemyQueue; // 0xB8
	private JNHPMNJDKEN m_HitInfo; // 0xC0
	private readonly uint m_TraceFlag; // 0xC8
	private Dictionary<uint, uint> m_EnemyIconMap; // 0xD0
	private Dictionary<uint, Vector2> m_EnemyIconOldPos; // 0xD8
	private Dictionary<uint, Vector2> m_EnemyIconDampVelocity; // 0xE0
	private HashSet<uint> m_EnemyIconLastResult; // 0xE8
	private HashSet<uint> m_EnemyIconChecking; // 0xF0
	private List<uint> m_PlayerIdCache; // 0xF8
	private readonly ResourceID m_SkydivingHudVfx; // 0x100
	private uint m_SkydivingHudFullScreenId; // 0x104
	private uint m_SkydivingHudVfxId; // 0x108
	private Animation m_SkydivingHudVfxAnim; // 0x110
	private string m_AnimIn; // 0x118
	private string m_AnimOut; // 0x120
	private uint m_SkydivingHudVfxAnimDelayCall; // 0x128
	private ResourceID m_EnemyIconRes; // 0x12C
	private bool m_SkillSkydiving; // 0x130
	private CNPGLICMHCN m_AuroraboySkill; // 0x138

	// Methods

	// RVA: 0x5548978 Offset: 0x5548978 VA: 0x5548978
	public static ResourceID GetResourceID() { }

	// RVA: 0x5548A24 Offset: 0x5548A24 VA: 0x5548A24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5548AF4 Offset: 0x5548AF4 VA: 0x5548AF4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x5548CD0 Offset: 0x5548CD0 VA: 0x5548CD0
	public void SetData(CNPGLICMHCN skill) { }

	// RVA: 0x5548D38 Offset: 0x5548D38 VA: 0x5548D38 Slot: 40
	public override void Hide() { }

	// RVA: 0x5548BC8 Offset: 0x5548BC8 VA: 0x5548BC8
	private void ReleaseVfx() { }

	// RVA: 0x5548FCC Offset: 0x5548FCC VA: 0x5548FCC
	private void LateUpdate() { }

	// RVA: 0x5549064 Offset: 0x5549064 VA: 0x5549064
	private void Check1PSkydiving() { }

	// RVA: 0x55492A4 Offset: 0x55492A4 VA: 0x55492A4
	private void SkydivingProduceEnemyQueue() { }

	// RVA: 0x55497BC Offset: 0x55497BC VA: 0x55497BC
	private void SkydivingConsumEnemyQueue() { }

	// RVA: 0x5549EF0 Offset: 0x5549EF0 VA: 0x5549EF0
	private bool CheckShowOrHideIcon(HMGPJFPFGNN playerId) { }

	// RVA: 0x5549960 Offset: 0x5549960 VA: 0x5549960
	private void SkydivingUpdateEnemyIconPos() { }

	// RVA: 0x554A310 Offset: 0x554A310 VA: 0x554A310
	private void ShowEnemyIcon(HMGPJFPFGNN playerId, Vector2 iconPos) { }

	// RVA: 0x554A8D4 Offset: 0x554A8D4 VA: 0x554A8D4
	private void HideEnemyIcon(HMGPJFPFGNN playerId) { }

	// RVA: 0x5548DB4 Offset: 0x5548DB4 VA: 0x5548DB4
	private void RemoveAllEnemyIcon() { }

	// RVA: 0x554AB4C Offset: 0x554AB4C VA: 0x554AB4C
	private void SkydivingFullScreenVfxVisibilityChange(bool show) { }

	// RVA: 0x554AF38 Offset: 0x554AF38 VA: 0x554AF38
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x554B234 Offset: 0x554B234 VA: 0x554B234
	private void <SkydivingFullScreenVfxVisibilityChange>b__35_0(uint _id, ResourceID _resId, GameObject _instance) { }

	[CompilerGenerated]
	// RVA: 0x554B46C Offset: 0x554B46C VA: 0x554B46C
	private void <SkydivingFullScreenVfxVisibilityChange>b__35_1() { }

	// RVA: 0x554B4FC Offset: 0x554B4FC VA: 0x554B4FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x554B504 Offset: 0x554B504 VA: 0x554B504
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x554B50C Offset: 0x554B50C VA: 0x554B50C
	public void <>iFixBaseProxy_Hide() { }
}
