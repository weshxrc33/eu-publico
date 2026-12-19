// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[Serializable]
public class ActSkillPhaseConfig // TypeDefIndex: 36894
{

	// Fields
	public MIPPIPNCBIH PhaseType; // 0x10
	[Header("this is the last phase")]
	public bool m_IsFinishingPhase; // 0x14
	[Header("m_MoveSpeedScale player manual move speed")]
	public float m_MoveSpeedScale; // 0x18
	public float m_PhaseDuration; // 0x1C
	public string m_AnimName; // 0x20
	[TextArea(1, 5)]
	public string m_CustomParams; // 0x28
	[Header("m_IsSetAutoNextPhaseManually true means autonextphase is m_AutoNextPhaseIndex, false nextphase = cur + 1")]
	[Header("-----------------------------------------------------")]
	public bool m_IsSetAutoNextPhaseManually; // 0x30
	public int m_AutoNextPhaseIndex; // 0x34
	[Header("-----------------------------------------------------")]
	[Header("m_IsSupportCombo true means use m_ComboNextPhaseIndex to combo phase, false no combo phase")]
	public bool m_IsSupportCombo; // 0x38
	public int m_ComboNextPhaseIndex; // 0x3C
	public float m_ComboTriggerStartTime; // 0x40
	public float m_comboTriggerEndTime; // 0x44
	[Header("AutoMoveSpeed player move by skill")]
	public bool IsUseSkillAutoMove; // 0x48
	public float AutoMoveMAXSpeed; // 0x4C
	public AnimationCurve AutoMoveSpeedCurve; // 0x50
	[Header("AutoMoveSpeed player move by skill")]
	public float AutoMoveMAXSpeedY; // 0x58
	public AnimationCurve AutoMoveSpeedYCurve; // 0x60

	// Methods

	// RVA: 0x6A06844 Offset: 0x6A06844 VA: 0x6A06844
	public void .ctor() { }
}
