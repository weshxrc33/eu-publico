// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GamePlaySkillUsedInfo // TypeDefIndex: 7390
{

	// Fields
	[ProtoMember(1)]
	public uint used_skill_id; // 0x10
	[ProtoMember(2)]
	public GamePlaySkillUsedInfo.SkillType used_skill_type; // 0x14
	[ProtoMember(3)]
	public uint effect_value; // 0x18

	// Methods

	// RVA: 0x3A91F1C Offset: 0x3A91F1C VA: 0x3A91F1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SkillType // TypeDefIndex: 7389
{

	// Fields
	public int value__; // 0x0
	public const GamePlaySkillUsedInfo.SkillType None = 0;
	public const GamePlaySkillUsedInfo.SkillType UsedCount = 1;
	public const GamePlaySkillUsedInfo.SkillType InflictDamage = 2;
	public const GamePlaySkillUsedInfo.SkillType BlockDamage = 3;
	public const GamePlaySkillUsedInfo.SkillType KillCount = 4;
}
