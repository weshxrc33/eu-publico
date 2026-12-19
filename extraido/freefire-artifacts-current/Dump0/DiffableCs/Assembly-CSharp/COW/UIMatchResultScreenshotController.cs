// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMatchResultScreenshotController : UIBaseController // TypeDefIndex: 22737
{

	// Fields
	private UIMatchResultScreenshotView m_View; // 0xB0
	private UIMatchResultScreenshotController.MatchResultScreenshotData m_Data; // 0xB8
	private RenderTexture m_PlayerAvatarRenderTexture; // 0xC0
	private RenderTexture m_ScreenShotRenderTexture; // 0xC8
	private AvatarManager m_AvatarManager; // 0xD0
	private List<GameObject> m_ViewTeammates; // 0xD8
	private List<UILabel> m_ViewTeammateNames; // 0xE0
	private List<UILabel> m_ViewTeammateKills; // 0xE8
	private UIMatchResultShare3D m_Share3D; // 0xF0
	private bool m_originalShadowEnabled; // 0xF8

	// Methods

	// RVA: 0x3C378BC Offset: 0x3C378BC VA: 0x3C378BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C37968 Offset: 0x3C37968 VA: 0x3C37968 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C38800 Offset: 0x3C38800 VA: 0x3C38800 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C38864 Offset: 0x3C38864 VA: 0x3C38864
	public void MakeScreenshot(UIMatchResultScreenshotController.MatchResultScreenshotData data) { }

	// RVA: 0x3C3A420 Offset: 0x3C3A420 VA: 0x3C3A420
	private string MakeEndgameDescription(uint rank) { }

	// RVA: 0x3C38B80 Offset: 0x3C38B80 VA: 0x3C38B80
	private void UpdatePlayerData() { }

	[IDTag(2)]
	// RVA: 0x3C3A5A4 Offset: 0x3C3A5A4 VA: 0x3C3A5A4
	private void UpdateHeadshot() { }

	[IDTag(1)]
	// RVA: 0x3C3A7E0 Offset: 0x3C3A7E0 VA: 0x3C3A7E0
	private void UpdateHeadshot(uint iid, ulong accountId, string externalIcon, EAccount.ExternalIconStatus externalIconStatus, EAccount.ExternalIconShowType externalIconShowType) { }

	[IDTag(0)]
	// RVA: 0x3C3A918 Offset: 0x3C3A918 VA: 0x3C3A918
	private void UpdateHeadshot(HeadPicData data) { }

	// RVA: 0x3C38FB4 Offset: 0x3C38FB4 VA: 0x3C38FB4
	private void UpdateCsSeasonRank() { }

	// RVA: 0x3C3AA38 Offset: 0x3C3AA38 VA: 0x3C3AA38
	private void UpdateRankInfo(int rank) { }

	// RVA: 0x3C39288 Offset: 0x3C39288 VA: 0x3C39288
	private void UpdateSeasonRank() { }

	// RVA: 0x3C39628 Offset: 0x3C39628 VA: 0x3C39628
	private void UpdateHighlightRank() { }

	// RVA: 0x3C39768 Offset: 0x3C39768 VA: 0x3C39768
	private void UpdateDetailData() { }

	// RVA: 0x3C39AB4 Offset: 0x3C39AB4 VA: 0x3C39AB4
	private void UpdateGameInfo() { }

	// RVA: 0x3C39C6C Offset: 0x3C39C6C VA: 0x3C39C6C
	private void StartRenderPlayerAvatar() { }

	// RVA: 0x3C3AB44 Offset: 0x3C3AB44 VA: 0x3C3AB44
	private void RerenderAfterUMAChanged(UMAData data) { }

	// RVA: 0x3C3AC64 Offset: 0x3C3AC64 VA: 0x3C3AC64
	private void TakeScreenshot() { }

	// RVA: 0x3C3AE80 Offset: 0x3C3AE80 VA: 0x3C3AE80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C3AF08 Offset: 0x3C3AF08 VA: 0x3C3AF08
	private void <TakeScreenshot>b__28_0() { }

	// RVA: 0x3C3B56C Offset: 0x3C3B56C VA: 0x3C3B56C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C3B574 Offset: 0x3C3B574 VA: 0x3C3B574
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MatchResultScreenshotData : IEventContext // TypeDefIndex: 22735
{

	// Fields
	public string Defeater; // 0x10
	public string WeaponDefeatedWith; // 0x18
	public bool DefeaterIsZombie; // 0x20
	public bool IsShowCsRanking; // 0x21
	public uint CsRank; // 0x24
	public uint CsRankPoint; // 0x28
	public uint Kills; // 0x2C
	public uint Damages; // 0x30
	public uint SurvivedTime_s; // 0x34
	public uint Rank; // 0x38
	public uint TotalPlayersCount; // 0x3C
	public UIMatchResultScreenshotController.MatchResultScreenshotData.TeammateData[] Teammates; // 0x40
	public uint MatchMode; // 0x48
	public uint GameMode; // 0x4C
	public uint MapID; // 0x50
	public MatchStats MatchStats; // 0x58

	// Methods

	// RVA: 0x3C3B57C Offset: 0x3C3B57C VA: 0x3C3B57C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeammateData // TypeDefIndex: 22734
{

	// Fields
	public string Nickname; // 0x10
	public uint Kills; // 0x18

	// Methods

	// RVA: 0x3C3B584 Offset: 0x3C3B584 VA: 0x3C3B584
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22736
{

	// Fields
	public static readonly UIMatchResultScreenshotController.<>c <>9; // 0x0
	public static Converter<TeammateStats, UIMatchResultScreenshotController.MatchResultScreenshotData.TeammateData> <>9__14_0; // 0x8
	public static Func<UIMatchResultScreenshotController.MatchResultScreenshotData.TeammateData, bool> <>9__14_1; // 0x10

	// Methods

	// RVA: 0x3C3B58C Offset: 0x3C3B58C VA: 0x3C3B58C
	private static void .cctor() { }

	// RVA: 0x3C3B5F0 Offset: 0x3C3B5F0 VA: 0x3C3B5F0
	public void .ctor() { }

	// RVA: 0x3C3B5F8 Offset: 0x3C3B5F8 VA: 0x3C3B5F8
	internal UIMatchResultScreenshotController.MatchResultScreenshotData.TeammateData <MakeScreenshot>b__14_0(TeammateStats datum) { }

	// RVA: 0x3C3B680 Offset: 0x3C3B680 VA: 0x3C3B680
	internal bool <MakeScreenshot>b__14_1(UIMatchResultScreenshotController.MatchResultScreenshotData.TeammateData val) { }
}
