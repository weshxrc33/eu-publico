// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudEighthCSLevelPlayerStatsController : UIHudLevelPlayerStatsController // TypeDefIndex: 16594
{

	// Fields
	private UIHudEighthCSInfiniteLevelView m_View; // 0xB0
	private BJEJIPHIAKJ m_BattleLevelModule; // 0xB8
	private AHFMKMNHNCC m_BindPlayerModule; // 0xC0
	private UIHudEighthCSLevelPlayerStatsController.ShowState m_CurrentState; // 0xC8
	private const float m_CircleExpBarOffsetDegrees = 36;
	private const float m_CircleExpBarFillAmountMin = 0.1;
	private const float m_CircleExpBarFillAmountMax = 0.9;
	private uint useActiveTime; // 0xCC
	private uint useEndTime; // 0xD0

	// Methods

	// RVA: 0x1E4D248 Offset: 0x1E4D248 VA: 0x1E4D248
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E4D2F4 Offset: 0x1E4D2F4 VA: 0x1E4D2F4
	private void Update() { }

	// RVA: 0x1E4D490 Offset: 0x1E4D490 VA: 0x1E4D490 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E4D9F8 Offset: 0x1E4D9F8 VA: 0x1E4D9F8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E4DA5C Offset: 0x1E4DA5C VA: 0x1E4DA5C Slot: 56
	public override void RefreshContent() { }

	// RVA: 0x1E4DCF4 Offset: 0x1E4DCF4 VA: 0x1E4DCF4
	private void RefreshShowState() { }

	// RVA: 0x1E4E2EC Offset: 0x1E4E2EC VA: 0x1E4E2EC Slot: 57
	public override void BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x1E4E490 Offset: 0x1E4E490 VA: 0x1E4E490
	private void OnBtnClick() { }

	// RVA: 0x1E4E6C0 Offset: 0x1E4E6C0 VA: 0x1E4E6C0
	private void OnPlayerExpChange(uint playerID) { }

	// RVA: 0x1E4E874 Offset: 0x1E4E874 VA: 0x1E4E874
	private void OnPlayerLevelChange(uint playerID) { }

	// RVA: 0x1E4DAD8 Offset: 0x1E4DAD8 VA: 0x1E4DAD8
	private void RefreshBuildIcon() { }

	// RVA: 0x1E4EA28 Offset: 0x1E4EA28 VA: 0x1E4EA28
	private void OnGotEighthEffect() { }

	// RVA: 0x1E4EB54 Offset: 0x1E4EB54 VA: 0x1E4EB54
	private void OnRemoveEightEffect() { }

	// RVA: 0x1E4D36C Offset: 0x1E4D36C VA: 0x1E4D36C
	private void UpdateUseProgress() { }

	// RVA: 0x1E4DBC0 Offset: 0x1E4DBC0 VA: 0x1E4DBC0
	private void ShowGotEffect() { }

	// RVA: 0x1E4E288 Offset: 0x1E4E288 VA: 0x1E4E288
	private void OnRechargeMax() { }

	// RVA: 0x1E4EBC8 Offset: 0x1E4EBC8 VA: 0x1E4EBC8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1E4ECC4 Offset: 0x1E4ECC4 VA: 0x1E4ECC4
	public void .ctor() { }

	// RVA: 0x1E4ECCC Offset: 0x1E4ECCC VA: 0x1E4ECCC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E4ECD4 Offset: 0x1E4ECD4 VA: 0x1E4ECD4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E4ECDC Offset: 0x1E4ECDC VA: 0x1E4ECDC
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x1E4ECE4 Offset: 0x1E4ECE4 VA: 0x1E4ECE4
	public void <>iFixBaseProxy_BindPlayer(HMGPJFPFGNN P0) { }

	// RVA: 0x1E4ED18 Offset: 0x1E4ED18 VA: 0x1E4ED18
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShowState // TypeDefIndex: 16593
{

	// Fields
	public int value__; // 0x0
	public const UIHudEighthCSLevelPlayerStatsController.ShowState Init = 0;
	public const UIHudEighthCSLevelPlayerStatsController.ShowState Charge = 1;
	public const UIHudEighthCSLevelPlayerStatsController.ShowState WaitActive = 2;
	public const UIHudEighthCSLevelPlayerStatsController.ShowState Active = 3;
}
