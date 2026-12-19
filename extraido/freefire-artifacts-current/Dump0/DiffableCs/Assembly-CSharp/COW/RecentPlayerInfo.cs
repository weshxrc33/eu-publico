// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RecentPlayerInfo : IComparable<RecentPlayerInfo> // TypeDefIndex: 25909
{

	// Fields
	public ulong m_Time; // 0x10
	public ERecentPlayerType m_Type; // 0x18
	public FriendAccountInfo m_Info; // 0x20

	// Methods

	// RVA: 0x483F020 Offset: 0x483F020 VA: 0x483F020 Slot: 4
	public int CompareTo(RecentPlayerInfo other) { }

	// RVA: 0x483F0E8 Offset: 0x483F0E8 VA: 0x483F0E8
	public int ComparePresence(EPresence.AccountPresence presence) { }

	// RVA: 0x483F1B8 Offset: 0x483F1B8 VA: 0x483F1B8
	public void .ctor() { }
}
