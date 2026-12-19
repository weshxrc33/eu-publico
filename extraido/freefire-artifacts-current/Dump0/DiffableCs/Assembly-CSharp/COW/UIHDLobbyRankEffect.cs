// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDLobbyRankEffect : MonoBehaviour // TypeDefIndex: 16864
{

	// Fields
	public GameObject m_MeshRoot; // 0x20
	public ParticleSystem m_ChangeVFX; // 0x28
	public UISprite m_BRRank; // 0x30
	public UISprite m_CSRank; // 0x38
	public UILabel m_GrandMasterRankLabel; // 0x40
	public Transform BRRankIconRoot; // 0x48
	public Transform CSRankIconRoot; // 0x50
	private int m_fingerIndex; // 0x58
	private bool m_HasBRRank; // 0x5C
	private bool m_HasCSRank; // 0x5D
	private UICSRankIconController m_CSRankIconController; // 0x60
	private UIBRRankIconController m_BRRankIconController; // 0x68
	public const string HDSHOWRANKTYPE = "HDSHOWRANKTYPE_";
	private UIHDLobbyRankEffect.EHDShowRank m_CurrentType; // 0x70
	private Vector3 m_deltaPosition; // 0x74
	private UIModelGroup m_ModelGroup; // 0x80
	private ulong m_captainId; // 0x88
	private bool showCaptainLobby; // 0x90

	// Methods

	// RVA: 0x1F726B4 Offset: 0x1F726B4 VA: 0x1F726B4
	private void Awake() { }

	// RVA: 0x1F73584 Offset: 0x1F73584 VA: 0x1F73584
	private void Start() { }

	// RVA: 0x1F736D4 Offset: 0x1F736D4 VA: 0x1F736D4
	private void OnDestroy() { }

	// RVA: 0x1F72FD4 Offset: 0x1F72FD4 VA: 0x1F72FD4
	private void OnLadderRankChange() { }

	// RVA: 0x1F732AC Offset: 0x1F732AC VA: 0x1F732AC
	private void OnCSRankChange() { }

	// RVA: 0x1F73D04 Offset: 0x1F73D04 VA: 0x1F73D04
	private void TryRefreshCSCrossModeView() { }

	// RVA: 0x1F73BC0 Offset: 0x1F73BC0 VA: 0x1F73BC0
	private void TryRefreshBRCrossModeView() { }

	// RVA: 0x1F7393C Offset: 0x1F7393C VA: 0x1F7393C
	private void TryCreateBRRankIconController() { }

	// RVA: 0x1F74064 Offset: 0x1F74064 VA: 0x1F74064
	private void TryCreateCSRankIconController() { }

	// RVA: 0x1F742E8 Offset: 0x1F742E8 VA: 0x1F742E8
	public void OnEnable() { }

	// RVA: 0x1F744AC Offset: 0x1F744AC VA: 0x1F744AC
	public void OnRankIconClick() { }

	// RVA: 0x1F73E48 Offset: 0x1F73E48 VA: 0x1F73E48
	private void OnInitShowRank() { }

	// RVA: 0x1F74414 Offset: 0x1F74414 VA: 0x1F74414
	private void RefreshRankIconView() { }

	// RVA: 0x1F746D8 Offset: 0x1F746D8 VA: 0x1F746D8
	private void ShowRankIcon(bool isBR) { }

	// RVA: 0x1F72A48 Offset: 0x1F72A48 VA: 0x1F72A48
	private bool InCaptainLobbyGroupState() { }

	// RVA: 0x1F74608 Offset: 0x1F74608 VA: 0x1F74608
	private bool InGroupState() { }

	// RVA: 0x1F74778 Offset: 0x1F74778 VA: 0x1F74778
	private void ShowCaptainHighLadder(ulong value) { }

	// RVA: 0x1F72B28 Offset: 0x1F72B28 VA: 0x1F72B28
	private void RecordCaptainInfo(ulong captainId) { }

	// RVA: 0x1F74804 Offset: 0x1F74804 VA: 0x1F74804
	private void LeaveGroup() { }

	// RVA: 0x1F74940 Offset: 0x1F74940 VA: 0x1F74940
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHDShowRank // TypeDefIndex: 16860
{

	// Fields
	public int value__; // 0x0
	public const UIHDLobbyRankEffect.EHDShowRank BR = 1;
	public const UIHDLobbyRankEffect.EHDShowRank CS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 16861
{

	// Fields
	public GroupInfo groupInfo; // 0x10

	// Methods

	// RVA: 0x1F73934 Offset: 0x1F73934 VA: 0x1F73934
	public void .ctor() { }

	// RVA: 0x1F74968 Offset: 0x1F74968 VA: 0x1F74968
	internal bool <OnLadderRankChange>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 16862
{

	// Fields
	public GroupInfo groupInfo; // 0x10

	// Methods

	// RVA: 0x1F7405C Offset: 0x1F7405C VA: 0x1F7405C
	public void .ctor() { }

	// RVA: 0x1F74998 Offset: 0x1F74998 VA: 0x1F74998
	internal bool <OnCSRankChange>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 16863
{

	// Fields
	public ulong captainId; // 0x10

	// Methods

	// RVA: 0x1F747FC Offset: 0x1F747FC VA: 0x1F747FC
	public void .ctor() { }

	// RVA: 0x1F749C8 Offset: 0x1F749C8 VA: 0x1F749C8
	internal bool <RecordCaptainInfo>b__0(GroupMemberInfo x) { }
}
