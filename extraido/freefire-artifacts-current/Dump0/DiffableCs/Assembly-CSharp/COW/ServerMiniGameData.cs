// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ServerMiniGameData : IJsonGameData // TypeDefIndex: 11947
{

	// Fields
	public uint GameType; // 0x10
	public ResourceID MarkIconRes; // 0x14
	public string GameTitleKey; // 0x18
	public uint RewardActivitId; // 0x20
	public uint RewardItemId; // 0x24
	public uint RewardItemNum; // 0x28
	public ResourceID RewardIconRes; // 0x2C
	public List<ResourceID> EffectResList; // 0x30
	public uint BigEventId; // 0x38

	// Methods

	// RVA: 0x50D56EC Offset: 0x50D56EC VA: 0x50D56EC Slot: 4
	public void LoadDataFromJsonData(JSONNode jObject) { }

	// RVA: 0x50D5CBC Offset: 0x50D5CBC VA: 0x50D5CBC
	public void .ctor() { }
}
