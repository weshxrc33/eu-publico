// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomBlockManager : SingletonModule<RoomBlockManager> // TypeDefIndex: 24992
{

	// Fields
	private const string BLOCKED_ROOM_ID = "BLOCKED_ROOM_ID";
	private const string BLOCKED_ROOM_TIME = "BLOCKED_ROOM_TIME";
	private Dictionary<ulong, Dictionary<ulong, ulong>> m_AccountIdToRoomId; // 0x18

	// Methods

	// RVA: 0x457BA6C Offset: 0x457BA6C VA: 0x457BA6C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x457BAC8 Offset: 0x457BAC8 VA: 0x457BAC8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x457BB24 Offset: 0x457BB24 VA: 0x457BB24
	public void OnTicked(ulong roomid) { }

	// RVA: 0x457BD9C Offset: 0x457BD9C VA: 0x457BD9C
	public bool CheckIsBlocked(ulong roomid) { }

	// RVA: 0x457C158 Offset: 0x457C158 VA: 0x457C158
	public void .ctor() { }
}
