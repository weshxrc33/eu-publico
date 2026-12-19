// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMatchResultZombieScreenshotController : UIBaseController // TypeDefIndex: 22746
{

	// Fields
	private UIMatchResultZombieScreenshotView m_View; // 0xB0
	private UIMatchResultZombieScreenshotController.MatchResultScreenshotData m_Data; // 0xB8
	private RenderTexture m_BackgroundRenderTexture; // 0xC0
	private RenderTexture m_ScreenShotRenderTexture; // 0xC8
	private int m_ScreenShotStepCount; // 0xD0

	// Methods

	// RVA: 0x3C3FA94 Offset: 0x3C3FA94 VA: 0x3C3FA94
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C3FB40 Offset: 0x3C3FB40 VA: 0x3C3FB40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C3FD20 Offset: 0x3C3FD20 VA: 0x3C3FD20 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C3FD84 Offset: 0x3C3FD84 VA: 0x3C3FD84
	public void MakeScreenshot(UIMatchResultZombieScreenshotController.MatchResultScreenshotData data) { }

	// RVA: 0x3C3FF78 Offset: 0x3C3FF78 VA: 0x3C3FF78
	private void UpdatePlayerData() { }

	[IDTag(2)]
	// RVA: 0x3C40D70 Offset: 0x3C40D70 VA: 0x3C40D70
	private void UpdateHeadshot() { }

	[IDTag(1)]
	// RVA: 0x3C40F70 Offset: 0x3C40F70 VA: 0x3C40F70
	private void UpdateHeadshot(uint iid, ulong accountId, string externalIcon, EAccount.ExternalIconStatus externalIconStatus, EAccount.ExternalIconShowType externalIconShowType) { }

	[IDTag(0)]
	// RVA: 0x3C410B0 Offset: 0x3C410B0 VA: 0x3C410B0
	private void UpdateHeadshot(HeadPicData data) { }

	// RVA: 0x3C40528 Offset: 0x3C40528 VA: 0x3C40528
	private void UpdateHighlightRank() { }

	// RVA: 0x3C406E0 Offset: 0x3C406E0 VA: 0x3C406E0
	private void UpdateDetailData() { }

	// RVA: 0x3C4023C Offset: 0x3C4023C VA: 0x3C4023C
	private void UpdatePlayerCharacterImage() { }

	// RVA: 0x3C408F0 Offset: 0x3C408F0 VA: 0x3C408F0
	private void UpdateGameInfo() { }

	// RVA: 0x3C40AB0 Offset: 0x3C40AB0 VA: 0x3C40AB0
	private void StartRenderBackground() { }

	// RVA: 0x3C41B30 Offset: 0x3C41B30 VA: 0x3C41B30
	private void LateUpdate() { }

	// RVA: 0x3C41C60 Offset: 0x3C41C60 VA: 0x3C41C60
	private void FinishRenderBackground() { }

	// RVA: 0x3C42040 Offset: 0x3C42040 VA: 0x3C42040
	private void TakeScreenshot() { }

	// RVA: 0x3C42264 Offset: 0x3C42264 VA: 0x3C42264
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C422EC Offset: 0x3C422EC VA: 0x3C422EC
	private void <TakeScreenshot>b__21_0() { }

	// RVA: 0x3C42640 Offset: 0x3C42640 VA: 0x3C42640
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C42648 Offset: 0x3C42648 VA: 0x3C42648
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MatchResultScreenshotData // TypeDefIndex: 22744
{

	// Fields
	public uint All_Damages; // 0x10
	public string Defeater; // 0x18
	public string WeaponDefeatedWith; // 0x20
	public bool DefeaterIsZombie; // 0x28
	public ulong mvp_id; // 0x30
	public uint Kills; // 0x38
	public uint Damages; // 0x3C
	public uint SurvivedTime_s; // 0x40
	public uint Rank; // 0x44
	public uint TotalPlayersCount; // 0x48
	public UIMatchResultZombieScreenshotController.MatchResultScreenshotData.TeammateData[] Teammates; // 0x50
	public uint MatchMode; // 0x58
	public uint GameMode; // 0x5C
	public uint MapID; // 0x60
	public MatchStats MatchStats; // 0x68

	// Methods

	// RVA: 0x3C42650 Offset: 0x3C42650 VA: 0x3C42650
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeammateData // TypeDefIndex: 22743
{

	// Fields
	public string Nickname; // 0x10
	public uint Kills; // 0x18
	public uint Damages; // 0x1C
	public uint Weapon_id; // 0x20
	public ulong account_id; // 0x28

	// Methods

	// RVA: 0x3C42658 Offset: 0x3C42658 VA: 0x3C42658
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22745
{

	// Fields
	public static readonly UIMatchResultZombieScreenshotController.<>c <>9; // 0x0
	public static Converter<TeammateStats, UIMatchResultZombieScreenshotController.MatchResultScreenshotData.TeammateData> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x3C42660 Offset: 0x3C42660 VA: 0x3C42660
	private static void .cctor() { }

	// RVA: 0x3C426C4 Offset: 0x3C426C4 VA: 0x3C426C4
	public void .ctor() { }

	// RVA: 0x3C426CC Offset: 0x3C426CC VA: 0x3C426CC
	internal UIMatchResultZombieScreenshotController.MatchResultScreenshotData.TeammateData <MakeScreenshot>b__9_0(TeammateStats datum) { }
}
