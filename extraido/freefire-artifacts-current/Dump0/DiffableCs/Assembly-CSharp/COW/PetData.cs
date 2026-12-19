// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetData : CSVBaseData // TypeDefIndex: 11767
{

	// Fields
	public string DefaultName; // 0x10
	public string IdleAction; // 0x18
	public string FeedAction; // 0x20
	public string LobbyAction; // 0x28
	public string HDLobbyWalkAction; // 0x30
	public int ID; // 0x38
	public int Tag; // 0x3C
	public int OrderSource; // 0x40
	public int RareType; // 0x44
	public float NameHeight; // 0x48
	public uint MaxLevel; // 0x4C
	public float WanderAnimBaseSpeed; // 0x50
	public float WalkAnimBaseSpeed; // 0x54
	public float RunAnimBaseSpeed; // 0x58
	public float LobbyScale; // 0x5C
	public float IngameHeightMode; // 0x60
	public float IngameScaleMode; // 0x64
	public ResourceID IngameModel; // 0x68
	public ResourceID IngameModel3P; // 0x6C
	public ResourceID IngameSkinPrefabMode; // 0x70
	public ResourceID IngameSkinPrefab3PMode; // 0x74
	public ResourceID PreviewModel; // 0x78
	public ResourceID FeedSfx; // 0x7C
	public ResourceID LobbySfx; // 0x80
	public ResourceID LobbyVfx; // 0x84
	public ResourceID MultiFeedVFX; // 0x88
	public ResourceID FeedVFX; // 0x8C
	public ResourceID InGameBasicActionRes; // 0x90
	public ResourceID LobbyBasicActionRes; // 0x94
	public ResourceID ExtraActionRes; // 0x98
	public ResourceID WalkSfx; // 0x9C
	public float WalkSpeed; // 0xA0
	public ResourceID IdleVoice; // 0xA4
	public ResourceID CheerVoice; // 0xA8
	public ResourceID ShowVoice; // 0xAC
	public bool MirrorIcon; // 0xB0
	public float GameAssistantLobbyEntranceOffsetY; // 0xB4
	public float GameAssistantBubbleOffsetY; // 0xB8
	public float LobbyHeightMode; // 0xBC

	// Methods

	// RVA: 0x4F25548 Offset: 0x4F25548 VA: 0x4F25548 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F255A4 Offset: 0x4F255A4 VA: 0x4F255A4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F25F34 Offset: 0x4F25F34 VA: 0x4F25F34
	public void .ctor() { }

	// RVA: 0x4F25FBC Offset: 0x4F25FBC VA: 0x4F25FBC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F26008 Offset: 0x4F26008 VA: 0x4F26008
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
