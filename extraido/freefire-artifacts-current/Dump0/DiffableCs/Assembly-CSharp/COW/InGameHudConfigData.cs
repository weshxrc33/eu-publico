// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameHudConfigData : SingletonModule<InGameHudConfigData> // TypeDefIndex: 11564
{

	// Fields
	public const int MaxHudCount = 4;
	public const string HudVersionKey = "HudVersion";
	public const string JumpKey = "HudJump";
	public const string LeftFireKey = "HudAuxFire";
	public const string MovingJoystickKey = "HudMovingJoystick";
	public const string HudInteractKey = "HudInteract";
	public const string SightKey = "HudSight";
	public const string HudTeamRally = "HudTeamRally";
	public const string AcceleratorKey = "HudAccelerator";
	public const string BrakeKey = "HudBrake";
	public const string TurnLeftKey = "HudTurnLeft";
	public const string TurnRightKey = "HudTurnRight";
	public const string VehicleStatsKey = "HudVehicleStats";
	public const string VehicleMovingJoystickKey = "HudVehicleMovingJoystick";
	public const string LeaveVehicleKey = "HudLeaveVehicle";
	public const string VehicleHornKey = "HudVehicleHorn";
	public const string VehiclePlayerPrefsKey = "OB44_HUDConfigVehicle";
	public const string VehicleResetKey = "HudVehicleReset";
	public const string HudVehicleOverdriveKey = "HudVehicleOverdrive";
	public const string HudVehicleOverdriveSingleHandKey = "HudVehicleOverdriveSingleHand";
	public const string HudFourPlayerPrefsKey = "OB51_HUDConfigFour";
	public const string HudExchangeItemPanel = "HudExchangeItemPanel";
	public const string HudWeaponSwitch = "HudWeaponSwitch";
	public const string HudWeaponInfoUpgrade = "HudWeaponInfoUpgrade";
	public const string HudWeaponInfo = "HudWeaponInfo";
	public const string HudSwichWeaponSkin = "HudSwichWeaponSkin";
	public const string HudTriggerGrenade = "HudTriggerGrenade";
	public const string HudPlayerSkillBuff = "HudPlayerSkillBuff";
	public const string HudPlayerStats = "HudPlayerStats";
	public const string HudPlayerArmorStats = "HudPlayerArmorStats";
	public const string HudPlayerFollowEmote = "HudPlayerFollowEmote";
	public const string HudMinimapSafeZoneInfo = "HudMinimapSafeZoneInfo";
	public const string HudKillNotification = "HudKillNotification";
	public const string HudQuickChatV2Combo = "HudQuickChatV2Combo";
	public const string HudLoginAge18 = "HudLoginAge18";
	public const string FireKey = "HudFire";
	public const string CrouchKey = "HudCrouch";
	public const string CreepKey = "HudCreep";
	public const string ActionKey = "HudInteract";
	public const string HudWLSnowSlidePlayerStatsKey = "HudWLSnowSlidePlayerStats";
	public const string HudModeCommonEntranceKey = "HudModeCommonEntrance";
	public const string HudQuitButton = "HudQuitButton";
	public const string HudPresetPickEntrance = "HudPresetPickEntrance";
	public const string HudPassiveDevice = "HudPassiveDevice";
	public const string HudAdminAbuseEntry = "HudAdminAbuseEntry";
	public const float HudWeaponInfoWidth = 257;
	public const float HudWeaponInfoHeight = 85;
	private Dictionary<string, HudConfigItem> m_HudDefaultConfigDic; // 0x18
	private Dictionary<string, HudConfigItem> m_HudNewDefaultConfigDic; // 0x20
	private Dictionary<string, HudConfigItem> m_HudThreeDefaultConfigDic; // 0x28
	private Dictionary<string, HudConfigItem> m_HudFourDefaultConfigDic; // 0x30
	private Dictionary<string, HudConfigItem> m_HudCustomizeConfigDic; // 0x38
	private Dictionary<string, HudConfigItem> m_HudNewCustomizeConfigDic; // 0x40
	private Dictionary<string, HudConfigItem> m_HudThreeCustomizeConfigDic; // 0x48
	private Dictionary<string, HudConfigItem> m_HudFourCustomizeConfigDic; // 0x50
	public Dictionary<string, HudConfigItem> m_HudCurrentDefaultConfigDic; // 0x58
	public Dictionary<string, HudConfigItem> m_HudCurrentCustomizeConfigDic; // 0x60
	private Dictionary<string, HudConfigItem> m_HudVehicleDefaultConfigDic; // 0x68
	private Dictionary<string, HudConfigItem> m_HudVehicleCustomizeConfigDic; // 0x70
	private Dictionary<string, InGamePhotoVerticalHudData> m_InGamePhotoVerticalHudConfigDic; // 0x78
	private JsonData[] m_CachedHudJsonData; // 0x80
	public const float HudWeaponSwitchWidth = 261;
	public const float HudWeaponSwitchHeight = 86;
	public const float HudWeaponInfoUpgradeWidth = 53;
	public const float HudWeaponInfoUpgradeHeight = 37;

	// Properties
	public Dictionary<string, HudConfigItem> HudDefaultConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudNewDefaultConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudCustomizeConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudNewCustomizeConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudThreeDefaultConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudVehicleDefaultConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudThreeCustomizeConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudVehicleCustomizeConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudCurrentCustomizeConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudFourDefaultConfigDic { get; }
	public Dictionary<string, HudConfigItem> HudFourCustomizeConfigDic { get; }

	// Methods

	// RVA: 0x4B311DC Offset: 0x4B311DC VA: 0x4B311DC
	public Dictionary<string, HudConfigItem> get_HudDefaultConfigDic() { }

	// RVA: 0x4B31234 Offset: 0x4B31234 VA: 0x4B31234
	public Dictionary<string, HudConfigItem> get_HudNewDefaultConfigDic() { }

	// RVA: 0x4B3128C Offset: 0x4B3128C VA: 0x4B3128C
	public Dictionary<string, HudConfigItem> get_HudCustomizeConfigDic() { }

	// RVA: 0x4B312E4 Offset: 0x4B312E4 VA: 0x4B312E4
	public Dictionary<string, HudConfigItem> get_HudNewCustomizeConfigDic() { }

	// RVA: 0x4B3133C Offset: 0x4B3133C VA: 0x4B3133C
	public Dictionary<string, HudConfigItem> get_HudThreeDefaultConfigDic() { }

	// RVA: 0x4B31394 Offset: 0x4B31394 VA: 0x4B31394
	public Dictionary<string, HudConfigItem> get_HudVehicleDefaultConfigDic() { }

	// RVA: 0x4B313EC Offset: 0x4B313EC VA: 0x4B313EC
	public Dictionary<string, HudConfigItem> get_HudThreeCustomizeConfigDic() { }

	// RVA: 0x4B31444 Offset: 0x4B31444 VA: 0x4B31444
	public Dictionary<string, HudConfigItem> get_HudVehicleCustomizeConfigDic() { }

	// RVA: 0x4B3149C Offset: 0x4B3149C VA: 0x4B3149C
	public Dictionary<string, HudConfigItem> get_HudCurrentCustomizeConfigDic() { }

	// RVA: 0x4B314F4 Offset: 0x4B314F4 VA: 0x4B314F4
	public Dictionary<string, HudConfigItem> get_HudFourDefaultConfigDic() { }

	// RVA: 0x4B3154C Offset: 0x4B3154C VA: 0x4B3154C
	public Dictionary<string, HudConfigItem> get_HudFourCustomizeConfigDic() { }

	// RVA: 0x4B315A4 Offset: 0x4B315A4 VA: 0x4B315A4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4B316F0 Offset: 0x4B316F0 VA: 0x4B316F0
	private void LoadDefaultConfig() { }

	// RVA: 0x4B33644 Offset: 0x4B33644 VA: 0x4B33644
	public void DeepCopyConfigs(Dictionary<string, HudConfigItem> dic1, Dictionary<string, HudConfigItem> dic2) { }

	// RVA: 0x4B32F64 Offset: 0x4B32F64 VA: 0x4B32F64
	public void SetCurrent() { }

	// RVA: 0x4B338B0 Offset: 0x4B338B0 VA: 0x4B338B0
	private void CheckHudGrendeChange() { }

	// RVA: 0x4B33B9C Offset: 0x4B33B9C VA: 0x4B33B9C
	private void ChangeGrenadeToOldPosNoCustom() { }

	// RVA: 0x4B33CD0 Offset: 0x4B33CD0 VA: 0x4B33CD0
	private void AdjustPosIfNoCustom(string key, Dictionary<string, HudConfigItem> defaultDic, Dictionary<string, HudConfigItem> customDic) { }

	// RVA: 0x4B33A68 Offset: 0x4B33A68 VA: 0x4B33A68
	private void ChangeGrenadeToNewPos() { }

	// RVA: 0x4B33F68 Offset: 0x4B33F68 VA: 0x4B33F68
	private void AdjustPosIfOldPosition(string key, Dictionary<string, HudConfigItem> defaultDic, Dictionary<string, HudConfigItem> customDic) { }

	// RVA: 0x4B341C0 Offset: 0x4B341C0 VA: 0x4B341C0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4B33130 Offset: 0x4B33130 VA: 0x4B33130
	private void LoadDefaultDataFromJsonDataOfIndex(int index) { }

	// RVA: 0x4B33350 Offset: 0x4B33350 VA: 0x4B33350
	private void LoadVehicleDefaultDataFromJsonData() { }

	// RVA: 0x4B31994 Offset: 0x4B31994 VA: 0x4B31994
	private void LoadInGamePhotoVerticalHudConfig() { }

	// RVA: 0x4B35118 Offset: 0x4B35118 VA: 0x4B35118
	public InGamePhotoVerticalHudData GetInGamePhotoVerticalHudConfigByName(string hudName) { }

	// RVA: 0x4B351DC Offset: 0x4B351DC VA: 0x4B351DC
	private void LoadDataFromJsonData(JsonData JObjRoot, bool isResConfig) { }

	// RVA: 0x4B317FC Offset: 0x4B317FC VA: 0x4B317FC
	private void LoadNewDataFromConfig() { }

	// RVA: 0x4B31884 Offset: 0x4B31884 VA: 0x4B31884
	private void LoadThreeDataFromConfig() { }

	// RVA: 0x4B3190C Offset: 0x4B3190C VA: 0x4B3190C
	private void LoadFourDataFromConfig() { }

	// RVA: 0x4B31778 Offset: 0x4B31778 VA: 0x4B31778
	private void LoadDataFromConfig() { }

	// RVA: 0x4B31C5C Offset: 0x4B31C5C VA: 0x4B31C5C
	private void InitVehicleData() { }

	// RVA: 0x4B353A4 Offset: 0x4B353A4 VA: 0x4B353A4
	public void ModifyKolHudCustomizeData(Dictionary<string, HudConfigItem> KolHudCurrentCustomizeConfigDic) { }

	// RVA: 0x4B35FA8 Offset: 0x4B35FA8 VA: 0x4B35FA8
	private void LoadCustomizeDataFromJsonData(JsonData JHud, int setting) { }

	// RVA: 0x4B36C4C Offset: 0x4B36C4C VA: 0x4B36C4C
	public string GetSeparatedHudContentLog() { }

	// RVA: 0x4B3727C Offset: 0x4B3727C VA: 0x4B3727C
	private void LoadVehicleDataFromJsonData(JsonData JHud) { }

	// RVA: 0x4B327E8 Offset: 0x4B327E8 VA: 0x4B327E8
	private void LoadDataFromPlayerPref() { }

	// RVA: 0x4B3296C Offset: 0x4B3296C VA: 0x4B3296C
	private void LoadNewDataFromPlayerPref() { }

	// RVA: 0x4B32AF0 Offset: 0x4B32AF0 VA: 0x4B32AF0
	private void LoadThreeDataFromPlayerPref() { }

	// RVA: 0x4B32C74 Offset: 0x4B32C74 VA: 0x4B32C74
	private void LoadFourDataFromPlayerPref() { }

	// RVA: 0x4B32DF8 Offset: 0x4B32DF8 VA: 0x4B32DF8
	public void LoadVehicleDataFromPlayerPref() { }

	// RVA: 0x4B35788 Offset: 0x4B35788 VA: 0x4B35788
	public HudConfigItem TryBuildHudWeaponSwitchAfterSeparated(HudConfigItem configItem, Dictionary<string, HudConfigItem> targetHudDic) { }

	// RVA: 0x4B375DC Offset: 0x4B375DC VA: 0x4B375DC
	public HudConfigItem BuildHudWeaponSwitchAfterSeparated(HudConfigItem configWeaponInfoItem) { }

	// RVA: 0x4B376D8 Offset: 0x4B376D8 VA: 0x4B376D8
	public HudConfigItem BuildHudWeaponInfoAfterSeparated(HudConfigItem configWeaponSwitchItem) { }

	// RVA: 0x4B35940 Offset: 0x4B35940 VA: 0x4B35940
	public HudConfigItem TryBuildHudWeaponInfoUpgradeSwitchAfterSeparated(HudConfigItem configItem, Dictionary<string, HudConfigItem> targetHudDic) { }

	// RVA: 0x4B35B68 Offset: 0x4B35B68 VA: 0x4B35B68
	public HudConfigItem TryBuildHudPlayerArmorStatsAfterSeparated(HudConfigItem configItem, Dictionary<string, HudConfigItem> targetHudDic) { }

	// RVA: 0x4B35D88 Offset: 0x4B35D88 VA: 0x4B35D88
	public HudConfigItem TryBuildHudPlayerSkillBuffAfterSeparated(HudConfigItem configItem, Dictionary<string, HudConfigItem> targetHudDic) { }

	// RVA: 0x4B36F24 Offset: 0x4B36F24 VA: 0x4B36F24
	private void LogTryBuildFunc(string logContent) { }

	// RVA: 0x4B377D4 Offset: 0x4B377D4 VA: 0x4B377D4
	public bool IsKillNotiLeftAligned() { }

	// RVA: 0x4B31CB8 Offset: 0x4B31CB8 VA: 0x4B31CB8
	private void CheckOldVersion() { }

	// RVA: 0x4B378E8 Offset: 0x4B378E8 VA: 0x4B378E8
	public void RefreshDataFromPlayerPref() { }

	// RVA: 0x4B34438 Offset: 0x4B34438 VA: 0x4B34438
	public JsonData GetHudFromJsonIndex(int index) { }

	// RVA: 0x4B34FB8 Offset: 0x4B34FB8 VA: 0x4B34FB8
	public JsonData GetVehicleHudFromJson() { }

	// RVA: 0x4B37960 Offset: 0x4B37960 VA: 0x4B37960
	public void SetDefaultHudConfigByStyle(int index) { }

	// RVA: 0x4B37B18 Offset: 0x4B37B18 VA: 0x4B37B18
	public bool HasCustomized(string hudName) { }

	// RVA: 0x4B37C58 Offset: 0x4B37C58 VA: 0x4B37C58
	public HudConfigItem GetHudDefaultConfigByName(string HudName) { }

	// RVA: 0x4B36AD4 Offset: 0x4B36AD4 VA: 0x4B36AD4
	public HudConfigItem GetFirstDefaultConfigByName(string HudName) { }

	// RVA: 0x4B36B90 Offset: 0x4B36B90 VA: 0x4B36B90
	public HudConfigItem GetSecondDefaultConfigByName(string HudName) { }

	// RVA: 0x4B37DA8 Offset: 0x4B37DA8 VA: 0x4B37DA8
	public HudConfigItem GetHudCustomizeConfigByName(string HudName) { }

	// RVA: 0x4B38064 Offset: 0x4B38064 VA: 0x4B38064
	public HudConfigItem GetHudCustomizeConfigByNameAndIndex(string HudName, int index) { }

	// RVA: 0x4B38404 Offset: 0x4B38404 VA: 0x4B38404
	public void SetVehicleCustomizeConfig(string hudName, HudConfigItem configItem) { }

	// RVA: 0x4B384B0 Offset: 0x4B384B0 VA: 0x4B384B0
	public HudConfigItem GetVehicleCustomizeConfigByName(string hudName) { }

	// RVA: 0x4B3856C Offset: 0x4B3856C VA: 0x4B3856C
	public HudConfigItem GetVehicleDefaultConfigByName(string hudName) { }

	// RVA: 0x4B38628 Offset: 0x4B38628 VA: 0x4B38628
	public void ChangeCustomizedConfig(string HudName, HudConfigItem configItem) { }

	// RVA: 0x4B38700 Offset: 0x4B38700 VA: 0x4B38700
	public void ChangeVehicleCustomizedConfig(string HudName, HudConfigItem configItem) { }

	// RVA: 0x4B387D8 Offset: 0x4B387D8 VA: 0x4B387D8
	public void SaveDownloadedConfig(Dictionary<string, HudConfigItem> hud, int index, bool needTryBuild = false) { }

	// RVA: 0x4B37050 Offset: 0x4B37050 VA: 0x4B37050
	public void SaveCustomizedConfig(int settingIndex) { }

	// RVA: 0x4B38F1C Offset: 0x4B38F1C VA: 0x4B38F1C
	public string ConfigDicToJsonStr(Dictionary<string, HudConfigItem> configDict) { }

	// RVA: 0x4B39000 Offset: 0x4B39000 VA: 0x4B39000
	public Dictionary<string, HudConfigItem> ConfigJsonStrToDic(string configJson, bool isResConfig = false) { }

	// RVA: 0x4B34694 Offset: 0x4B34694 VA: 0x4B34694
	private HudConfigItem JsonDataToConfigItem(JsonData singleConf, bool isResConfig) { }

	// RVA: 0x4B3926C Offset: 0x4B3926C VA: 0x4B3926C
	public void SaveVehicleCustomizedConfig() { }

	// RVA: 0x4B37BD0 Offset: 0x4B37BD0 VA: 0x4B37BD0
	public bool EqualToDefaultConfig(string key, HudConfigItem CustomizeConfig) { }

	// RVA: 0x4B393A8 Offset: 0x4B393A8 VA: 0x4B393A8
	public void .ctor() { }
}
