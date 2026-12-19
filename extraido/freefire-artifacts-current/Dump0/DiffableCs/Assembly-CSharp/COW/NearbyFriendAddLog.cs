// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NearbyFriendAddLog // TypeDefIndex: 25912
{

	// Fields
	private int m_TotalNearbyPlayersSeen; // 0x10
	private int m_FriendRequestsSent; // 0x14
	private int m_FriendRequestsSuccess; // 0x18
	private int m_GroupInviteOrJoinSent; // 0x1C
	private int m_GroupTeamUpSuccess; // 0x20
	private int m_GroupMatchStarted; // 0x24

	// Properties
	public int TotalNearbyPlayersSeen { get; }
	public int FriendRequestsSent { get; }
	public int FriendRequestsSuccess { get; }
	public int GroupInviteOrJoinSent { get; }
	public int GroupTeamUpSuccess { get; }
	public int GroupMatchStarted { get; }

	// Methods

	// RVA: 0x483F1D0 Offset: 0x483F1D0 VA: 0x483F1D0
	public int get_TotalNearbyPlayersSeen() { }

	// RVA: 0x483F230 Offset: 0x483F230 VA: 0x483F230
	public int get_FriendRequestsSent() { }

	// RVA: 0x483F290 Offset: 0x483F290 VA: 0x483F290
	public int get_FriendRequestsSuccess() { }

	// RVA: 0x483F2F0 Offset: 0x483F2F0 VA: 0x483F2F0
	public int get_GroupInviteOrJoinSent() { }

	// RVA: 0x483F350 Offset: 0x483F350 VA: 0x483F350
	public int get_GroupTeamUpSuccess() { }

	// RVA: 0x483F3B0 Offset: 0x483F3B0 VA: 0x483F3B0
	public int get_GroupMatchStarted() { }

	// RVA: 0x483F410 Offset: 0x483F410 VA: 0x483F410
	public void AddNearbyPlayersCount(int count) { }

	// RVA: 0x483FB5C Offset: 0x483FB5C VA: 0x483FB5C
	public void IncrementRequestSent() { }

	// RVA: 0x483FBEC Offset: 0x483FBEC VA: 0x483FBEC
	public void IncrementRequestSuccess() { }

	// RVA: 0x483F4BC Offset: 0x483F4BC VA: 0x483F4BC
	private void LogCurrentStats(string action) { }

	// RVA: 0x483FC7C Offset: 0x483FC7C VA: 0x483FC7C
	public void Reset() { }

	// RVA: 0x483FCE0 Offset: 0x483FCE0 VA: 0x483FCE0
	public void .ctor() { }
}
