// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class ReplayInfo // TypeDefIndex: 13831
{

	// Fields
	public ulong MatchID; // 0x10
	public int PlayerCount; // 0x18
	public string MatchDateTime; // 0x20
	public float GameTotalTime; // 0x28
	public uint MapID; // 0x2C
	public uint MatchMode; // 0x30
	public uint GameMode; // 0x34
	public uint RoomType; // 0x38
	public uint GroupMode; // 0x3C
	public uint LayerID; // 0x40
	public ulong RoomId; // 0x48
	public string RoomName; // 0x50
	public bool IsClientReplay; // 0x58
	public string FileName; // 0x60
	public List<ReplayEvent> Events; // 0x68
	public List<ReplayEvent> ReplayEvents; // 0x70
	public List<ulong> PlayerHighlightUserIDs; // 0x78
	public List<PlayerHighlightInfo> PlayerHighlightInfos; // 0x80
	public bool HasAnyHighlight; // 0x88

	// Methods

	// RVA: 0x6B483D0 Offset: 0x6B483D0 VA: 0x6B483D0
	public PlayerHighlightInfo GetPlayerHighlight(ulong userID) { }

	// RVA: 0x6B484B8 Offset: 0x6B484B8 VA: 0x6B484B8
	public void SetPlayerHighlight(ulong userID, PlayerHighlightInfo info) { }

	// RVA: 0x6B48780 Offset: 0x6B48780 VA: 0x6B48780
	public bool ContainsPlayerHighlight(ulong userID) { }

	// RVA: 0x6B48830 Offset: 0x6B48830 VA: 0x6B48830
	public bool RemovePlayerHighlight(ulong userID) { }

	// RVA: 0x6B4894C Offset: 0x6B4894C VA: 0x6B4894C
	public int GetPlayerHighlightCount() { }

	// RVA: 0x6B489DC Offset: 0x6B489DC VA: 0x6B489DC
	public List<ulong> GetAllPlayerHighlightUserIDs() { }

	// RVA: 0x6B48A98 Offset: 0x6B48A98 VA: 0x6B48A98
	public void .ctor() { }
}
