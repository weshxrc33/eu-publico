// Dll : Assembly-CSharp.dll
// Namespace: 
public class PVECopywriting : ScriptableObject // TypeDefIndex: 466
{

	// Fields
	[Header("每个回合开场提示")]
	public List<RoundTargetInfo> RoundTargetContent; // 0x18
	[Header("Boss随机吐槽")]
	public List<SubtitleInfo> BossRandomSubtitle; // 0x20
	[Header("Boss嘲讽玩家单人死亡")]
	public List<SubtitleInfo> PlayerDeadSubtitle; // 0x28
	[Header("Boss嘲讽玩家团灭")]
	public List<SubtitleInfo> TeamDeadSubtitle; // 0x30
	[Header("Boss放技能吐槽")]
	public List<SkillSubtitleInfo> BossSkillTalkContent; // 0x38
	[Header("PVE游戏机制提示")]
	public List<RuleInfo> GameRuleInfo; // 0x40

	// Methods

	// RVA: 0x3540750 Offset: 0x3540750 VA: 0x3540750
	public void .ctor() { }
}
