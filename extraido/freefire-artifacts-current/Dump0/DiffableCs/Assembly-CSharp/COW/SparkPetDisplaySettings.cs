// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "SparkPetDisplaySettings", menuName = "ScriptableObjects/SparkPet Display Settings", order = 1)]
public class SparkPetDisplaySettings : ScriptableObject // TypeDefIndex: 19158
{

	// Fields
	[Header("UI Size: Default Position")]
	[Tooltip("UI X coordinate, distance from left edge in UI pixels")]
	public float defaultUIPositionX; // 0x18
	[Tooltip("UI Y coordinate, distance from bottom edge in UI pixels")]
	public float defaultUIPositionY; // 0x1C
	[Tooltip("UI X coordinate for 3D social lobby, distance from left edge in UI pixels")]
	[Header("UI Size: Default Position (3D Lobby)")]
	public float defaultUIPosition3DLobbyX; // 0x20
	[Tooltip("UI Y coordinate for 3D social lobby, distance from bottom edge in UI pixels")]
	public float defaultUIPosition3DLobbyY; // 0x24
	[Tooltip("Padding X")]
	[Header("UI Size: Padding From X and Y")]
	public float paddingX; // 0x28
	[Tooltip("Padding Y")]
	public float paddingY; // 0x2C
	[Tooltip("Bubble Fly VFX speed (TweenPositionArc Slerp speed, higher = faster)")]
	[Header("Bubble Fly VFX setting")]
	public float bubbleFlyVfxSpeed; // 0x30
	[Tooltip("Bubble Fly VFX arc ratio (perpendicular offset relative to distance, 0 = straight line)")]
	public float bubbleFlyVfxArcRatio; // 0x34
	[Tooltip("Bubble Fly VFX extra linger time after reaching target (seconds)")]
	public float bubbleFlyVfxLingerDuration; // 0x38
	[Range(0, 1)]
	[Tooltip("Bubble Fly VFX start position ratio (1 = screen center, 0 = SparkPet position)")]
	public float bubbleFlyVfxStartRatio; // 0x3C
	[Header("Lucky Draw Animation Settings")]
	[Tooltip("Time to wait for WinningUIFX before continuing after draw response (seconds)")]
	public float luckyDrawWinningVfxDuration; // 0x40
	[Tooltip("Time to keep HighlightUIFX visible before reward popup (seconds)")]
	public float luckyDrawHighlightVfxDuration; // 0x44
	[Tooltip("Prize scroll spring strength, higher = faster")]
	public float luckyDrawPrizeScrollSpringStrength; // 0x48
	[Tooltip("Max wait time for prize scroll animation (seconds)")]
	public float luckyDrawPrizeScrollMaxDuration; // 0x4C
	[Tooltip("Z depth for UI camera")]
	[Header("Camera Settings")]
	public float cameraZDepth; // 0x50
	[Header("UI Size: Buddy SparkPet Spacing")]
	[Tooltip("UI Size: Gap distance")]
	public float buddySpacingUISizeX; // 0x54
	[Header("Tips UI Head Offset")]
	[Tooltip("Vertical offset from SparkPet head for bubble/dialogue/dialogue lobby tips UI (in local space, will be scaled by SparkPet's scale)")]
	public float tipsHeadOffset; // 0x58
	[Tooltip("Interval between animation transitions in seconds")]
	[Header("Animation Loop Settings")]
	public float animLoopInterval; // 0x5C
	[Header("Drag Settings")]
	public float pressAndHoldDelay; // 0x60
	[Tooltip("Position offset for Stage 1 SparkPet in share screenshot")]
	[Header("Share Screenshot Settings - Stage 1")]
	public Vector3 shareScreenshotPositionStage1; // 0x64
	[Tooltip("Rotation (euler angles) for Stage 1 SparkPet in share screenshot")]
	public Vector3 shareScreenshotRotationStage1; // 0x70
	[Tooltip("Scale for Stage 1 SparkPet in share screenshot")]
	public Vector3 shareScreenshotScaleStage1; // 0x7C
	[Tooltip("Position offset for Stage 2 SparkPet in share screenshot")]
	[Header("Share Screenshot Settings - Stage 2")]
	public Vector3 shareScreenshotPositionStage2; // 0x88
	[Tooltip("Rotation (euler angles) for Stage 2 SparkPet in share screenshot")]
	public Vector3 shareScreenshotRotationStage2; // 0x94
	[Tooltip("Scale for Stage 2 SparkPet in share screenshot")]
	public Vector3 shareScreenshotScaleStage2; // 0xA0
	[Tooltip("Position offset for Stage 3 SparkPet in share screenshot")]
	[Header("Share Screenshot Settings - Stage 3")]
	public Vector3 shareScreenshotPositionStage3; // 0xAC
	[Tooltip("Rotation (euler angles) for Stage 3 SparkPet in share screenshot")]
	public Vector3 shareScreenshotRotationStage3; // 0xB8
	[Tooltip("Scale for Stage 3 SparkPet in share screenshot")]
	public Vector3 shareScreenshotScaleStage3; // 0xC4
	public static readonly Vector3 DefaultDuoShareLeftPosition; // 0x0
	public static readonly Vector3 DefaultDuoShareRightPosition; // 0xC
	public static readonly Vector3 DefaultDuoShareScale; // 0x18
	[Header("Duo Share Screenshot Settings - L1R1")]
	public Vector3 duo_L1R1_L_pos; // 0xD0
	public Vector3 duo_L1R1_L_rot; // 0xDC
	public Vector3 duo_L1R1_L_scale; // 0xE8
	public Vector3 duo_L1R1_R_pos; // 0xF4
	public Vector3 duo_L1R1_R_rot; // 0x100
	public Vector3 duo_L1R1_R_scale; // 0x10C
	[Header("Duo Share Screenshot Settings - L1R2")]
	public Vector3 duo_L1R2_L_pos; // 0x118
	public Vector3 duo_L1R2_L_rot; // 0x124
	public Vector3 duo_L1R2_L_scale; // 0x130
	public Vector3 duo_L1R2_R_pos; // 0x13C
	public Vector3 duo_L1R2_R_rot; // 0x148
	public Vector3 duo_L1R2_R_scale; // 0x154
	[Header("Duo Share Screenshot Settings - L1R3")]
	public Vector3 duo_L1R3_L_pos; // 0x160
	public Vector3 duo_L1R3_L_rot; // 0x16C
	public Vector3 duo_L1R3_L_scale; // 0x178
	public Vector3 duo_L1R3_R_pos; // 0x184
	public Vector3 duo_L1R3_R_rot; // 0x190
	public Vector3 duo_L1R3_R_scale; // 0x19C
	[Header("Duo Share Screenshot Settings - L2R1")]
	public Vector3 duo_L2R1_L_pos; // 0x1A8
	public Vector3 duo_L2R1_L_rot; // 0x1B4
	public Vector3 duo_L2R1_L_scale; // 0x1C0
	public Vector3 duo_L2R1_R_pos; // 0x1CC
	public Vector3 duo_L2R1_R_rot; // 0x1D8
	public Vector3 duo_L2R1_R_scale; // 0x1E4
	[Header("Duo Share Screenshot Settings - L2R2")]
	public Vector3 duo_L2R2_L_pos; // 0x1F0
	public Vector3 duo_L2R2_L_rot; // 0x1FC
	public Vector3 duo_L2R2_L_scale; // 0x208
	public Vector3 duo_L2R2_R_pos; // 0x214
	public Vector3 duo_L2R2_R_rot; // 0x220
	public Vector3 duo_L2R2_R_scale; // 0x22C
	[Header("Duo Share Screenshot Settings - L2R3")]
	public Vector3 duo_L2R3_L_pos; // 0x238
	public Vector3 duo_L2R3_L_rot; // 0x244
	public Vector3 duo_L2R3_L_scale; // 0x250
	public Vector3 duo_L2R3_R_pos; // 0x25C
	public Vector3 duo_L2R3_R_rot; // 0x268
	public Vector3 duo_L2R3_R_scale; // 0x274
	[Header("Duo Share Screenshot Settings - L3R1")]
	public Vector3 duo_L3R1_L_pos; // 0x280
	public Vector3 duo_L3R1_L_rot; // 0x28C
	public Vector3 duo_L3R1_L_scale; // 0x298
	public Vector3 duo_L3R1_R_pos; // 0x2A4
	public Vector3 duo_L3R1_R_rot; // 0x2B0
	public Vector3 duo_L3R1_R_scale; // 0x2BC
	[Header("Duo Share Screenshot Settings - L3R2")]
	public Vector3 duo_L3R2_L_pos; // 0x2C8
	public Vector3 duo_L3R2_L_rot; // 0x2D4
	public Vector3 duo_L3R2_L_scale; // 0x2E0
	public Vector3 duo_L3R2_R_pos; // 0x2EC
	public Vector3 duo_L3R2_R_rot; // 0x2F8
	public Vector3 duo_L3R2_R_scale; // 0x304
	[Header("Duo Share Screenshot Settings - L3R3")]
	public Vector3 duo_L3R3_L_pos; // 0x310
	public Vector3 duo_L3R3_L_rot; // 0x31C
	public Vector3 duo_L3R3_L_scale; // 0x328
	public Vector3 duo_L3R3_R_pos; // 0x334
	public Vector3 duo_L3R3_R_rot; // 0x340
	public Vector3 duo_L3R3_R_scale; // 0x34C
	[Tooltip("Initial rotation (euler angles) for Stage 1 self SparkPet")]
	[Header("Self Initial Rotation Settings")]
	public Vector3 selfInitialRotationStage1; // 0x358
	[Tooltip("Initial rotation (euler angles) for Stage 2 self SparkPet")]
	public Vector3 selfInitialRotationStage2; // 0x364
	[Tooltip("Initial rotation (euler angles) for Stage 3 self SparkPet")]
	public Vector3 selfInitialRotationStage3; // 0x370
	[Tooltip("Initial rotation (euler angles) for Stage 1 buddy SparkPet")]
	[Header("Buddy Initial Rotation Settings")]
	public Vector3 buddyInitialRotationStage1; // 0x37C
	[Tooltip("Initial rotation (euler angles) for Stage 2 buddy SparkPet")]
	public Vector3 buddyInitialRotationStage2; // 0x388
	[Tooltip("Initial rotation (euler angles) for Stage 3 buddy SparkPet")]
	public Vector3 buddyInitialRotationStage3; // 0x394
	[Header("Self Initial Scale Settings")]
	[Tooltip("Initial scale for Stage 1 self SparkPet")]
	public Vector3 selfInitialScaleStage1; // 0x3A0
	[Tooltip("Initial scale for Stage 2 self SparkPet")]
	public Vector3 selfInitialScaleStage2; // 0x3AC
	[Tooltip("Initial scale for Stage 3 self SparkPet")]
	public Vector3 selfInitialScaleStage3; // 0x3B8
	[Tooltip("Initial scale for Stage 1 buddy SparkPet")]
	[Header("Buddy Initial Scale Settings")]
	public Vector3 buddyInitialScaleStage1; // 0x3C4
	[Tooltip("Initial scale for Stage 2 buddy SparkPet")]
	public Vector3 buddyInitialScaleStage2; // 0x3D0
	[Tooltip("Initial scale for Stage 3 buddy SparkPet")]
	public Vector3 buddyInitialScaleStage3; // 0x3DC
	[Header("Appearance Setting Popup Settings - Stage 1")]
	[Tooltip("Position offset for Stage 1 SparkPet in appearance setting popup")]
	public Vector3 appearanceSettingPositionStage1; // 0x3E8
	[Tooltip("Scale for Stage 1 SparkPet in appearance setting popup")]
	public Vector3 appearanceSettingScaleStage1; // 0x3F4
	[Header("Appearance Setting Popup Settings - Stage 2")]
	[Tooltip("Position offset for Stage 2 SparkPet in appearance setting popup")]
	public Vector3 appearanceSettingPositionStage2; // 0x400
	[Tooltip("Scale for Stage 2 SparkPet in appearance setting popup")]
	public Vector3 appearanceSettingScaleStage2; // 0x40C
	[Header("Appearance Setting Popup Settings - Stage 3")]
	[Tooltip("Position offset for Stage 3 SparkPet in appearance setting popup")]
	public Vector3 appearanceSettingPositionStage3; // 0x418
	[Tooltip("Scale for Stage 3 SparkPet in appearance setting popup")]
	public Vector3 appearanceSettingScaleStage3; // 0x424
	[Tooltip("BoxCollider settings for Stage 1 SparkPet (Active/Dormant/Extinguished states)")]
	[Header("BoxCollider Settings - Stage 1")]
	public SparkPetStageBoxColliderSettings boxColliderSettingsStage1; // 0x430
	[Tooltip("BoxCollider settings for Stage 2 SparkPet (Active/Dormant/Extinguished states)")]
	[Header("BoxCollider Settings - Stage 2")]
	public SparkPetStageBoxColliderSettings boxColliderSettingsStage2; // 0x438
	[Tooltip("BoxCollider settings for Stage 3 SparkPet (Active/Dormant/Extinguished states)")]
	[Header("BoxCollider Settings - Stage 3")]
	public SparkPetStageBoxColliderSettings boxColliderSettingsStage3; // 0x440
	[Header("Download Ctrl Settings")]
	[Tooltip("UI pixel offset X from anchor widget top-right corner")]
	public float downloadCtrlOffsetX; // 0x448
	[Tooltip("UI pixel offset Y from anchor widget top-right corner")]
	public float downloadCtrlOffsetY; // 0x44C
	[Tooltip("Scale for SparkPet avatar window download icon (Style1)")]
	public float downloadCtrlScale; // 0x450
	[Header("VFX Recover Offset Settings")]
	[Tooltip("X offset for recover progress VFX positioning")]
	public float vfxRecoverOffsetX; // 0x454
	[Tooltip("Y offset for recover progress VFX positioning")]
	public float vfxRecoverOffsetY; // 0x458
	[Tooltip("Right padding for profile panel bounds in UI pixels")]
	[Header("Profile Panel Padding Settings")]
	public float profilePanelRightPadding; // 0x45C
	[Tooltip("Left padding for profile panel bounds in UI pixels")]
	public float profilePanelLeftPadding; // 0x460
	[Tooltip("Top padding for profile panel bounds in UI pixels")]
	public float profilePanelTopPadding; // 0x464
	[Tooltip("Bottom padding for profile panel bounds in UI pixels")]
	public float profilePanelBottomPadding; // 0x468
	[Tooltip("Top edge padding in UI pixels")]
	[Header("Screen Edge Padding Settings")]
	public float screenEdgeTopPadding; // 0x46C
	[Tooltip("Bottom edge padding in UI pixels")]
	public float screenEdgeBottomPadding; // 0x470
	[Tooltip("Left edge padding in UI pixels")]
	public float screenEdgeLeftPadding; // 0x474
	[Tooltip("Right edge padding in UI pixels")]
	public float screenEdgeRightPadding; // 0x478

	// Methods

	// RVA: 0x2A619A0 Offset: 0x2A619A0 VA: 0x2A619A0
	public Vector2 GetDefaultUIPosition() { }

	// RVA: 0x2A619FC Offset: 0x2A619FC VA: 0x2A619FC
	public Vector2 GetDefaultUIPosition3DLobby() { }

	// RVA: 0x2A61A58 Offset: 0x2A61A58 VA: 0x2A61A58
	public Vector3 GetShareScreenshotPositionByStage(uint stage) { }

	// RVA: 0x2A61B04 Offset: 0x2A61B04 VA: 0x2A61B04
	public Vector3 GetShareScreenshotRotationByStage(uint stage) { }

	// RVA: 0x2A61BB0 Offset: 0x2A61BB0 VA: 0x2A61BB0
	public Vector3 GetShareScreenshotScaleByStage(uint stage) { }

	// RVA: 0x2A61C5C Offset: 0x2A61C5C VA: 0x2A61C5C
	public Vector3 GetDuoShareScreenshotPosition(uint playerStage, uint buddyStage, bool isLeft) { }

	// RVA: 0x2A61FE4 Offset: 0x2A61FE4 VA: 0x2A61FE4
	public Vector3 GetDuoShareScreenshotRotation(uint playerStage, uint buddyStage, bool isLeft) { }

	// RVA: 0x2A62094 Offset: 0x2A62094 VA: 0x2A62094
	public Vector3 GetDuoShareScreenshotScale(uint playerStage, uint buddyStage, bool isLeft) { }

	// RVA: 0x2A61D0C Offset: 0x2A61D0C VA: 0x2A61D0C
	private SparkPetDisplaySettings.DuoShareSideSettings GetDuoShareSideSettings(uint playerStage, uint buddyStage, bool isLeft) { }

	// RVA: 0x2A62164 Offset: 0x2A62164 VA: 0x2A62164
	public Vector3 GetSelfInitialRotationByStage(uint stage) { }

	// RVA: 0x2A62214 Offset: 0x2A62214 VA: 0x2A62214
	public Vector3 GetBuddyInitialRotationByStage(uint stage) { }

	// RVA: 0x2A622C4 Offset: 0x2A622C4 VA: 0x2A622C4
	public Vector3 GetSelfInitialScaleByStage(uint stage) { }

	// RVA: 0x2A62374 Offset: 0x2A62374 VA: 0x2A62374
	public Vector3 GetBuddyInitialScaleByStage(uint stage) { }

	// RVA: 0x2A62424 Offset: 0x2A62424 VA: 0x2A62424
	public Vector3 GetAppearanceSettingPositionByStage(uint stage) { }

	// RVA: 0x2A624DC Offset: 0x2A624DC VA: 0x2A624DC
	public Vector3 GetAppearanceSettingScaleByStage(uint stage) { }

	// RVA: 0x2A62594 Offset: 0x2A62594 VA: 0x2A62594
	public SparkPetStageBoxColliderSettings GetBoxColliderSettingsByStage(uint stage) { }

	// RVA: 0x2A62628 Offset: 0x2A62628 VA: 0x2A62628
	public Vector3 GetBoxColliderCenter(uint stage, EFriend.SparkState sparkState) { }

	// RVA: 0x2A627DC Offset: 0x2A627DC VA: 0x2A627DC
	public Vector3 GetBoxColliderSize(uint stage, EFriend.SparkState sparkState) { }

	// RVA: 0x2A62990 Offset: 0x2A62990 VA: 0x2A62990
	public void .ctor() { }

	// RVA: 0x2A631EC Offset: 0x2A631EC VA: 0x2A631EC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DuoShareSideSettings // TypeDefIndex: 19157
{

	// Fields
	public Vector3 position; // 0x0
	public Vector3 rotation; // 0xC
	public Vector3 scale; // 0x18

	// Methods

	// RVA: 0x2A62144 Offset: 0x2A62144 VA: 0x2A62144
	public void .ctor(Vector3 position, Vector3 rotation, Vector3 scale) { }
}
