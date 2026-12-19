// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelOnlineMatch : UIBaseModel // TypeDefIndex: 26684
{

	// Fields
	private OnlineMatch m_HighestPriorityOnlineMatch; // 0x20
	private bool m_SetHighestPriorityOnlineMatch; // 0x28
	private List<OnlineMatch> m_OnlineMatchList; // 0x30
	public const uint PropID_AllOnlineMatchInfoReady = 2;

	// Methods

	// RVA: 0x4B8110C Offset: 0x4B8110C VA: 0x4B8110C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B8116C Offset: 0x4B8116C VA: 0x4B8116C
	public void InitOnlineMatchList() { }

	// RVA: 0x4B813C0 Offset: 0x4B813C0 VA: 0x4B813C0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B814C8 Offset: 0x4B814C8 VA: 0x4B814C8
	public OnlineMatchEntranceState GetEntranceBtnState() { }

	// RVA: 0x4B817B8 Offset: 0x4B817B8 VA: 0x4B817B8
	public bool IsCupMatchEntranceActivated() { }

	// RVA: 0x4B815F0 Offset: 0x4B815F0 VA: 0x4B815F0
	public bool SetHighestPriorityMatchType() { }

	// RVA: 0x4B8191C Offset: 0x4B8191C VA: 0x4B8191C
	public void SetEntranceWarmUpState() { }

	// RVA: 0x4B81A3C Offset: 0x4B81A3C VA: 0x4B81A3C
	public bool AllProtocalReady() { }

	// RVA: 0x4B81C94 Offset: 0x4B81C94 VA: 0x4B81C94
	public void MatchProtocalReady() { }

	// RVA: 0x4B81D9C Offset: 0x4B81D9C VA: 0x4B81D9C
	public void SetLobbyEntranceWarmUpPlayerPrefs() { }

	// RVA: 0x4B81FAC Offset: 0x4B81FAC VA: 0x4B81FAC
	public void SetLobbyEntranceMatchOpenPlayerPrefs() { }

	// RVA: 0x4B821BC Offset: 0x4B821BC VA: 0x4B821BC
	public List<AdvertDesc> GetEntranceCdnDesc() { }

	// RVA: 0x4B82504 Offset: 0x4B82504 VA: 0x4B82504
	public void .ctor() { }

	// RVA: 0x4B82590 Offset: 0x4B82590 VA: 0x4B82590
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26683
{

	// Fields
	public static readonly UIModelOnlineMatch.<>c <>9; // 0x0
	public static Comparison<OnlineMatch> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x4B82598 Offset: 0x4B82598 VA: 0x4B82598
	private static void .cctor() { }

	// RVA: 0x4B825FC Offset: 0x4B825FC VA: 0x4B825FC
	public void .ctor() { }

	// RVA: 0x4B82604 Offset: 0x4B82604 VA: 0x4B82604
	internal int <SetHighestPriorityMatchType>b__9_0(OnlineMatch a, OnlineMatch b) { }
}
