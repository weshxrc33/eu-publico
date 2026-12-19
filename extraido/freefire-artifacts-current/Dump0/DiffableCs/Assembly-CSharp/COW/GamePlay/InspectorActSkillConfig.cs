// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class InspectorActSkillConfig : ScriptableObject // TypeDefIndex: 36895
{

	// Fields
	public NLLCNBMIGEC m_SkillType; // 0x18
	[Header("IsComboInputSkill true means skill support combo input to  exec extra Phase")]
	public bool m_IsComboInputSkill; // 0x1C
	[Header("m_IsForceCastSkill : true means this skill force stop other skill to cast itself")]
	public bool m_IsForceCastSkill; // 0x1D
	public float m_CoolDown; // 0x20
	public bool m_IsLockPlayerMove; // 0x24
	public bool m_IsLockPlayerJump; // 0x25
	public bool IsLockAimRotationUpdate; // 0x26
	public bool IsForwardFollowAimRot; // 0x27
	public bool IsFowardFollowMoveDirection; // 0x28
	[Header("PhasesConfig----------------------------------------------------------")]
	public List<ActSkillPhaseConfig> m_PhaseConfig; // 0x30

	// Methods

	// RVA: 0x6A06854 Offset: 0x6A06854 VA: 0x6A06854
	public void .ctor() { }
}
