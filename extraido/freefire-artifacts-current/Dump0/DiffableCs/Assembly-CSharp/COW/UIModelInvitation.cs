// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelInvitation : UIBaseModel // TypeDefIndex: 26259
{

	// Fields
	private Dictionary<ulong, ulong> m_IgnorePlayerDict; // 0x20
	private Dictionary<ulong, ulong> m_HalfwayJoinIgnoreDict; // 0x28
	public Queue<object[]> InvitationDataQueue; // 0x30
	public Queue<ulong> InvitationTimeQueue; // 0x38
	public Queue<ulong> InvitationIDQueue; // 0x40
	private ulong m_InvitationID; // 0x48
	public ulong NowTopInvitationID; // 0x50
	private List<CachedInvitationData> m_CachedInvitations; // 0x58
	[CompilerGenerated]
	private bool <IsBlockAllInvitation>k__BackingField; // 0x60

	// Properties
	public bool IsBlockAllInvitation { get; set; }
	public bool HasCachedInvitations { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4965ED4 Offset: 0x4965ED4 VA: 0x4965ED4
	private void set_IsBlockAllInvitation(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4965EDC Offset: 0x4965EDC VA: 0x4965EDC
	public bool get_IsBlockAllInvitation() { }

	// RVA: 0x4965EE4 Offset: 0x4965EE4 VA: 0x4965EE4
	public bool get_HasCachedInvitations() { }

	// RVA: 0x4965F6C Offset: 0x4965F6C VA: 0x4965F6C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4965FCC Offset: 0x4965FCC VA: 0x4965FCC Slot: 4
	public override void Init() { }

	// RVA: 0x4966030 Offset: 0x4966030 VA: 0x4966030 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49660A8 Offset: 0x49660A8 VA: 0x49660A8
	public void ClearData() { }

	// RVA: 0x496617C Offset: 0x496617C VA: 0x496617C
	public void CacheInvitations(List<CachedInvitationData> displayingInvitations) { }

	// RVA: 0x4966AF4 Offset: 0x4966AF4 VA: 0x4966AF4
	public void RestoreCachedInvitations() { }

	// RVA: 0x4967180 Offset: 0x4967180 VA: 0x4967180
	public void AddInvitationData(object[] args) { }

	// RVA: 0x49672E0 Offset: 0x49672E0 VA: 0x49672E0
	public void AddIgnorePlayer(ulong accountId) { }

	// RVA: 0x4967440 Offset: 0x4967440 VA: 0x4967440
	public void RemoveIgnorePlayer(ulong accountId) { }

	// RVA: 0x496751C Offset: 0x496751C VA: 0x496751C
	public bool CheckIsInIgnoreList(ulong accountId) { }

	// RVA: 0x4967668 Offset: 0x4967668 VA: 0x4967668
	public void AddHalfwayJoinIgnorePlayer(ulong accountId) { }

	// RVA: 0x49677A8 Offset: 0x49677A8 VA: 0x49677A8
	public bool CheckIsInHalfwayJoinIgnoreList(ulong accountId) { }

	// RVA: 0x49678F4 Offset: 0x49678F4 VA: 0x49678F4
	public void StartBlockAll() { }

	// RVA: 0x4967950 Offset: 0x4967950 VA: 0x4967950
	public void CancelBlockAll() { }

	// RVA: 0x49679A8 Offset: 0x49679A8 VA: 0x49679A8
	public void .ctor() { }

	// RVA: 0x4967B80 Offset: 0x4967B80 VA: 0x4967B80
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4967B88 Offset: 0x4967B88 VA: 0x4967B88
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
