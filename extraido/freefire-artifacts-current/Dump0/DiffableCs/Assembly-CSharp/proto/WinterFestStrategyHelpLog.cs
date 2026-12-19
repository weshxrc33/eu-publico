// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFestStrategyHelpLog // TypeDefIndex: 8694
{

	// Fields
	[ProtoMember(1)]
	public WinterFestStrategyHelpLog.HelpType type; // 0x10
	[ProtoMember(2)]
	public ulong helper; // 0x18
	[ProtoMember(3)]
	public ulong helpee; // 0x20
	[ProtoMember(4)]
	public MiniGameItem helper_reward_minigame; // 0x28
	[ProtoMember(5)]
	public MiniGameItem helpee_reward_minigame; // 0x30
	[ProtoMember(6)]
	public Item helpee_reward; // 0x38
	[ProtoMember(7)]
	public uint devote_points; // 0x40

	// Methods

	// RVA: 0x3CA008C Offset: 0x3CA008C VA: 0x3CA008C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HelpType // TypeDefIndex: 8693
{

	// Fields
	public int value__; // 0x0
	public const WinterFestStrategyHelpLog.HelpType None = 0;
	public const WinterFestStrategyHelpLog.HelpType Collect = 1;
	public const WinterFestStrategyHelpLog.HelpType Order = 2;
}
