// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class SingleplayerForceTutorialPhaseManager : SingletonModule<SingleplayerForceTutorialPhaseManager> // TypeDefIndex: 32737
{

	// Fields
	public static uint LocalPlayerAvatarID; // 0x0
	public static uint LocalNPCAvatarID; // 0x4
	public static uint HealWeaponID; // 0x8
	private GameObject m_OneShotObj; // 0x18
	private const float AudioDelayTime = 0.5;
	private uint m_SoundDelayCallID; // 0x20

	// Methods

	// RVA: 0x56F1024 Offset: 0x56F1024 VA: 0x56F1024 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x56F1080 Offset: 0x56F1080 VA: 0x56F1080 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x56F10DC Offset: 0x56F10DC VA: 0x56F10DC
	public void ShowTopGuide(bool isShow, uint phaseID = 0, bool force = false, int aliveEnemyNum = 0, int totalEnemyNum = 0) { }

	// RVA: 0x56F15C8 Offset: 0x56F15C8 VA: 0x56F15C8
	public void ShowTutorialGuide(TutorialEventEnum tutorialEvent, uint phaseID = 0, UIButton btn, UIWidget widget, int extraInfo = 0) { }

	// RVA: 0x56F2024 Offset: 0x56F2024 VA: 0x56F2024
	public void ShowNavigator(bool isShow, Vector3 groundPos) { }

	// RVA: 0x56F21CC Offset: 0x56F21CC VA: 0x56F21CC
	internal void HudChange(UIForceTutorialGameScene.HudType type, bool isShow = true) { }

	// RVA: 0x56F22B4 Offset: 0x56F22B4 VA: 0x56F22B4
	public void PlayTutorialSound(uint phaseID, int voiceIndex = 0) { }

	// RVA: 0x56F27C0 Offset: 0x56F27C0 VA: 0x56F27C0
	public void StopAndPlaySound(ResourceID resourceID) { }

	// RVA: 0x56F29F8 Offset: 0x56F29F8 VA: 0x56F29F8
	public float GetTutorialSoundLength(uint phaseID, int voiceIndex = 0) { }

	// RVA: 0x56F2B20 Offset: 0x56F2B20 VA: 0x56F2B20
	private void PlaySound(ResourceID resourceID) { }

	// RVA: 0x56F2C00 Offset: 0x56F2C00 VA: 0x56F2C00
	public uint GetContainerID(SingleplayerForceTutorialPhaseManager.EForceTutorialContainerType type) { }

	// RVA: 0x56F2D70 Offset: 0x56F2D70 VA: 0x56F2D70
	public int GetBotDamageByPlayerHP(uint currentPhase) { }

	// RVA: 0x56F307C Offset: 0x56F307C VA: 0x56F307C
	public void .ctor() { }

	// RVA: 0x56F30D4 Offset: 0x56F30D4 VA: 0x56F30D4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EForceTutorialContainerType // TypeDefIndex: 32734
{

	// Fields
	public int value__; // 0x0
	public const SingleplayerForceTutorialPhaseManager.EForceTutorialContainerType None = 0;
	public const SingleplayerForceTutorialPhaseManager.EForceTutorialContainerType Weapon = 1;
	public const SingleplayerForceTutorialPhaseManager.EForceTutorialContainerType Grenade = 2;
	public const SingleplayerForceTutorialPhaseManager.EForceTutorialContainerType SkillCard = 3;
	public const SingleplayerForceTutorialPhaseManager.EForceTutorialContainerType Medicate = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 32735
{

	// Fields
	public SingleplayerForceTutorialPhaseManager <>4__this; // 0x10
	public ResourceID resourceID; // 0x18

	// Methods

	// RVA: 0x56F27B8 Offset: 0x56F27B8 VA: 0x56F27B8
	public void .ctor() { }

	// RVA: 0x56F3130 Offset: 0x56F3130 VA: 0x56F3130
	internal void <PlayTutorialSound>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 32736
{

	// Fields
	public SingleplayerForceTutorialPhaseManager <>4__this; // 0x10
	public ResourceID resourceID; // 0x18

	// Methods

	// RVA: 0x56F29F0 Offset: 0x56F29F0 VA: 0x56F29F0
	public void .ctor() { }

	// RVA: 0x56F3150 Offset: 0x56F3150 VA: 0x56F3150
	internal void <StopAndPlaySound>b__0() { }
}
