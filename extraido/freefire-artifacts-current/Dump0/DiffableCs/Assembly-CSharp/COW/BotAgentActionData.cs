// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BotAgentActionData // TypeDefIndex: 13725
{

	// Fields
	public uint ID; // 0x10
	public string Action; // 0x18
	public EBotAgentTriggerType TriggerType; // 0x20
	public List<uint> MatchModes; // 0x28
	public List<uint> GameModes; // 0x30
	public List<uint> GroupModes; // 0x38
	public bool TriggerOnce; // 0x40
	public bool TriggerInBattle; // 0x41
	public uint TriggerAboveMemoryLevel; // 0x44
	public string CD; // 0x48
	public uint Type; // 0x50
	public uint Priority; // 0x54
	public EBotAgentActionSource Source; // 0x58
	public BGFENGKFIAD UI; // 0x5C
	public EBotAgentConfigSource ConfigSource; // 0x60
	public List<string> Params; // 0x68
	public List<BotAgentActionSourceData> Sources; // 0x70
	public BotAgentActionSourceData RollSource; // 0x78

	// Methods

	// RVA: 0x68EBEF4 Offset: 0x68EBEF4 VA: 0x68EBEF4
	public bool HasRandomSourceData() { }

	// RVA: 0x68EBFC0 Offset: 0x68EBFC0 VA: 0x68EBFC0
	public bool IsSourceEmpty() { }

	// RVA: 0x68EC094 Offset: 0x68EC094 VA: 0x68EC094
	public bool IsValidForGameInfo(uint matchMode, uint gameMode, uint groupMode) { }

	// RVA: 0x68EC198 Offset: 0x68EC198 VA: 0x68EC198
	public static BotAgentActionData op_Implicit(BotAgentECADesc desc) { }

	// RVA: 0x68EC6E8 Offset: 0x68EC6E8 VA: 0x68EC6E8
	public int IsUserLevelCDValid() { }

	// RVA: 0x68EC938 Offset: 0x68EC938 VA: 0x68EC938 Slot: 3
	public override string ToString() { }

	// RVA: 0x68EC56C Offset: 0x68EC56C VA: 0x68EC56C
	public void .ctor() { }

	// RVA: 0x68ECA48 Offset: 0x68ECA48 VA: 0x68ECA48
	public string <>iFixBaseProxy_ToString() { }
}
