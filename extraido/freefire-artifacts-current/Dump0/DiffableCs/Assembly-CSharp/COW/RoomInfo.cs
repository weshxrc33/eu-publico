// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomInfo : IEquatable<RoomInfo> // TypeDefIndex: 14305
{

	// Fields
	public string RoomID; // 0x10
	public string UserID; // 0x18
	public string Tag; // 0x20
	public string ChannelID; // 0x28
	public bool IsForLoading; // 0x30
	public RoomInfo.EVoiceJoinScene JoinScene; // 0x34
	public RoomInfo.ERoomType RoomType; // 0x38

	// Methods

	// RVA: 0x1595880 Offset: 0x1595880 VA: 0x1595880
	public void .ctor() { }

	// RVA: 0x1595914 Offset: 0x1595914 VA: 0x1595914
	public void .ctor(string roomID, string userID, string tag = "", bool is_for_loading = false, RoomInfo.EVoiceJoinScene join_scene = 0, RoomInfo.ERoomType roomType = 0) { }

	// RVA: 0x1595BB4 Offset: 0x1595BB4 VA: 0x1595BB4 Slot: 4
	public bool Equals(RoomInfo other) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERoomType // TypeDefIndex: 14303
{

	// Fields
	public int value__; // 0x0
	public const RoomInfo.ERoomType None = 0;
	public const RoomInfo.ERoomType LobbySocial = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EVoiceJoinScene // TypeDefIndex: 14304
{

	// Fields
	public int value__; // 0x0
	public const RoomInfo.EVoiceJoinScene Other = 0;
	public const RoomInfo.EVoiceJoinScene CustomRoomMatch = 1;
}
