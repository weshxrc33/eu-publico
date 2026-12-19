// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPresence : UIBaseModel // TypeDefIndex: 26776
{

	// Fields
	private Dictionary<int, ulong> m_LastSendTime; // 0x20
	private Dictionary<ulong, PresenceInfo> m_PresenceCache; // 0x28
	private List<Action> m_OnTCPFriendPresnceListNtfCallBack; // 0x30
	public ulong AutoRefreshFriendsTime; // 0x38

	// Methods

	// RVA: 0x4BD7C88 Offset: 0x4BD7C88 VA: 0x4BD7C88 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BD7CE8 Offset: 0x4BD7CE8 VA: 0x4BD7CE8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BD7E00 Offset: 0x4BD7E00 VA: 0x4BD7E00
	public bool IsInRefreshPlayerPresenceCD(EPresenceListType presenceType) { }

	// RVA: 0x4BD7F28 Offset: 0x4BD7F28 VA: 0x4BD7F28
	public void RequestPresence(EPresenceListType presenceType, ulong[] ids, bool force = false, int cpuKey = 0) { }

	// RVA: 0x4BD8B9C Offset: 0x4BD8B9C VA: 0x4BD8B9C
	public void AddTCPFriendPresnceListNtfCallBack(Action callBack) { }

	// RVA: 0x4BD839C Offset: 0x4BD839C VA: 0x4BD839C
	public void OnTCPPresnceListNtf(PresenceListRes resData, bool cachedData = false) { }

	// RVA: 0x4BD8CF8 Offset: 0x4BD8CF8 VA: 0x4BD8CF8
	private void OnTcpNotify_Friend() { }

	// RVA: 0x4BD8F80 Offset: 0x4BD8F80 VA: 0x4BD8F80
	public void .ctor() { }

	// RVA: 0x4BD90B4 Offset: 0x4BD90B4 VA: 0x4BD90B4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
