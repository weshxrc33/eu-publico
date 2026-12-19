// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadingConfigData : CSVBaseData // TypeDefIndex: 24899
{

	// Fields
	public int Id; // 0x10
	public uint LoadingType; // 0x14
	public int GameModeId; // 0x18
	public int[] MapId; // 0x20
	public int[] MatchMode; // 0x28
	public int MinLevel; // 0x30
	public int MaxLevel; // 0x34
	public string[] CDNArray; // 0x38
	public string[] TipsArray; // 0x40

	// Methods

	// RVA: 0x454DB9C Offset: 0x454DB9C VA: 0x454DB9C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x454DC00 Offset: 0x454DC00 VA: 0x454DC00 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x454DED8 Offset: 0x454DED8 VA: 0x454DED8
	public void .ctor() { }

	// RVA: 0x454DF60 Offset: 0x454DF60 VA: 0x454DF60
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x454DFAC Offset: 0x454DFAC VA: 0x454DFAC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LodingType // TypeDefIndex: 24898
{

	// Fields
	public int value__; // 0x0
	public const LoadingConfigData.LodingType FromLobbyToMatch = 1;
	public const LoadingConfigData.LodingType ToLobby = 2;
	public const LoadingConfigData.LodingType FromWattingRoomToMatch = 3;
}
