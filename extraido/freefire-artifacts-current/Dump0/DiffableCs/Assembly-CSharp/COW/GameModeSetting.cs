// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class GameModeSetting : ICloneable // TypeDefIndex: 12832
{

	// Fields
	public readonly int PlayerMaxHP; // 0x10
	public readonly int VehicleMaxHP; // 0x14
	public readonly bool RandomAirLineEndJump; // 0x18
	public readonly bool EnableInventory; // 0x19
	public readonly bool EnableVehicleChangeSeat; // 0x1A
	public readonly bool EnableVehicleBoost; // 0x1B
	public readonly bool EnableVehicleJump; // 0x1C
	public readonly bool LimitCsPickItem; // 0x1D
	public readonly bool EnableVehicleRepairKit; // 0x1E
	public readonly bool EnableVehicleFire; // 0x1F
	public readonly bool EnableVehicleFireLeave; // 0x20
	public readonly bool EnableVehicleAimAssist; // 0x21
	public readonly bool EnableVehiclePassengerFire; // 0x22
	public readonly bool EnableVehicleDriverWeaponFire; // 0x23
	public readonly bool EnableHorseAimAssist; // 0x24
	public readonly bool EnableHorsePassengerAimAssist; // 0x25
	public readonly float HorseFireOnVehicleFixBaseSpeed; // 0x28
	public readonly bool DisableMishaForHorse; // 0x2C
	public readonly float VehicleDriverCameraLerp; // 0x30
	public readonly bool EnableInGameQuit; // 0x34
	public readonly bool HuntingGroundAttackAI; // 0x35
	public readonly bool EnableReplaceEPWithVehicleHp; // 0x36
	public readonly bool EnableSkySurfing; // 0x37
	public readonly bool DriverFreeCamera; // 0x38
	public readonly bool EnableStrop; // 0x39
	public readonly bool EnableRailStrop; // 0x3A
	public readonly bool EnableCatapult; // 0x3B
	public readonly bool IsNPCatapultOpen; // 0x3C
	public readonly bool IsCatapult360; // 0x3D
	public readonly float NIPCatapultMountHeightOffset; // 0x40
	public readonly float NIPCatapultMinPitch; // 0x44
	public readonly float NIPCatapultMaxPitch; // 0x48
	public readonly float NIPCatapultHorizTurretYOffset; // 0x4C
	public readonly float NIPCatapultVerticalRailYOffset; // 0x50
	public readonly float AirSteeringSensitivity; // 0x54
	public readonly float DiveGravityScale; // 0x58
	public readonly float AirMaxTurnAngle; // 0x5C
	public readonly bool BlackHoleOpen; // 0x60
	public readonly float BlackHoleCameraPullbackDistance; // 0x64
	public readonly float BlackHoleAbsorbHorizontalRange; // 0x68
	public readonly float BlackHoleAbsorbCooldownSec; // 0x6C
	public readonly float BlackHoleRadius; // 0x70
	public readonly float MinimapBlackHoleHalfWidth; // 0x74
	public readonly float AbsorbCatapultDurationSec; // 0x78
	public readonly float AbsorbCatapultVerticalMinAngle; // 0x7C
	public readonly float AbsorbCatapultVerticalMaxAngle; // 0x80
	public readonly float AbsorbCatapultSpeed; // 0x84
	public readonly float RiftPassageDeployEnergy; // 0x88
	public readonly float RiftPassageEnergyCostPerSec; // 0x8C
	public readonly float RiftPassageEnergyCostPerMeter; // 0x90
	public readonly float RiftPassageMapIconVisibleRange; // 0x94
	public readonly float RiftPassageWarningRange; // 0x98
	public readonly float RiftPassageWarningDuration; // 0x9C
	public readonly float RiftPassageAboutToDisappearDuration; // 0xA0
	public readonly int AbsorbStruggleClickCount; // 0xA4
	public readonly float AbsorbStruggleShakeDuration; // 0xA8
	public readonly float AbsorbStruggleShakeFactorX; // 0xAC
	public readonly float AbsorbStruggleShakeFactorY; // 0xB0
	public readonly uint AbsorbByBlackHoleBuffId; // 0xB4
	public readonly bool EnableCannon; // 0xB8
	public readonly bool EnableOilDrum; // 0xB9
	public readonly float SkyDivingForceToOpenParachuteHeight; // 0xBC
	public readonly bool SkyDivingInVehilceCanFire; // 0xC0
	public readonly bool ShowAutoSlidingBtn; // 0xC1
	public readonly bool EnableVehicleInvincible; // 0xC2
	public readonly bool UnlimitedAmmo; // 0xC3
	public readonly bool AffixOnlyReplaceUpgradeWeaponDrop; // 0xC4
	public readonly bool BREventMishaVehicleVfxOpen; // 0xC5
	public readonly bool BREventOldFFOpen; // 0xC6
	public readonly bool UnlimitBagCapacity; // 0xC7
	public readonly bool BanAimAssist; // 0xC8
	public readonly bool EnableGunFeelSystem; // 0xC9
	public readonly bool EnableWeaponLeftHandIK; // 0xCA
	public readonly bool CheckGunFeelEnable; // 0xCB
	public readonly bool CheckGunFeelSpread; // 0xCC
	public readonly bool CheckGunFeelSoftAssist; // 0xCD
	public readonly bool EnableGunTraceSmokeConfig; // 0xCE
	public readonly bool AutoFireAvailable; // 0xCF
	public readonly bool NoLoadOut; // 0xD0
	public readonly bool EnableBigHead; // 0xD1
	public readonly float BigHeadCameraBackTriggerScale; // 0xD4
	public readonly float BigHeadCameraBackOffset; // 0xD8
	public readonly bool EnableAdminAbuseShape; // 0xDC
	public readonly float AdminAbuseShapeCameraArmRightOffset; // 0xE0
	public readonly float AdminAbuseShapeCameraBackFactor; // 0xE4
	public readonly float AdminAbuseShapeCameraLegWeight; // 0xE8
	public readonly float AdminAbuseShapeLegMulMin; // 0xEC
	public readonly float AdminAbuseShapeLegMulMax; // 0xF0
	public readonly float AdminAbuseShapeRadiusMulMin; // 0xF4
	public readonly float AdminAbuseShapeRadiusMulMax; // 0xF8
	public readonly bool EnableFireColliderScale; // 0xFC
	public readonly float FireColliderRadiusScale; // 0x100
	public readonly float FireColliderHeightScale; // 0x104
	public readonly int ScoreToWin; // 0x108
	public readonly int ScoreToWinEndTime; // 0x10C
	public readonly float MatchStartPrepareTime; // 0x110
	public readonly int DoubleScoreStartTime; // 0x114
	public readonly int ResultShowEmoteId; // 0x118
	public readonly int ResultShowEmoteId_SnowManWin; // 0x11C
	public readonly int ResultShowEmoteId_SnowManLose; // 0x120
	public readonly bool NeedResultShowData; // 0x124
	public readonly bool BanAvatarSkill; // 0x125
	public readonly bool BanPetSkill; // 0x126
	public readonly bool EnableShowBag; // 0x127
	public readonly float MatchExpireTime; // 0x128
	public readonly bool EnableInventoryPreload; // 0x12C
	public readonly bool CreateVehicleHudOnSceneLoaded; // 0x12D
	public readonly bool CreateObserverHudOnSceneLoaded; // 0x12E
	public readonly bool GrenadePickupSwitch; // 0x12F
	public readonly bool EnableAssistantTips; // 0x130
	public readonly bool EnableAssistantTriggerTips; // 0x131
	public readonly bool EnableAssistantMarkItemTips; // 0x132
	public readonly int MaxPumpkinOnHead; // 0x134
	public readonly int GameIntroDelayTime; // 0x138
	public readonly int GameIntroTime; // 0x13C
	public readonly bool SafeZoneIgnoreFirstOne; // 0x140
	public readonly int SafeZoneInfoV2PreShrinkDamageThreshold; // 0x144
	public readonly int SafeZoneDamageWarningPlayerLevelThreshold; // 0x148
	public readonly bool SafeZoneInfoV2Open; // 0x14C
	public readonly int TutorialBRMinimapSafeZoneStageOffset; // 0x150
	public readonly float MinimapScale; // 0x154
	public readonly float LevelLockAirDropMapEdgeArrowMaxDistance; // 0x158
	public readonly bool HideBRMinimapAreaNames; // 0x15C
	public readonly float BRMinimapEnergyDeviceEdgeDistance; // 0x160
	public readonly bool EnableBRMinimapShopIconFade; // 0x164
	public readonly float BRMinimapShopIconFadeDistance; // 0x168
	public readonly float BRMinimapShopIconFadeAlpha; // 0x16C
	public readonly bool MinimapEnableDynamicScaling; // 0x170
	public readonly bool MinimapEnableFirstScale; // 0x171
	public readonly bool MinimapEnableSafezoneScale; // 0x172
	public readonly bool MinimapNeverScale; // 0x173
	public readonly bool MinimapEnableVehicleScale; // 0x174
	public readonly float MinimapFirstScaleStableDuration; // 0x178
	public readonly float JammerCounterInfoShowDuration; // 0x17C
	public readonly float MinimapFirstScaleDuration; // 0x180
	public readonly float MinimapSafezoneMaxHalfWidth; // 0x184
	public readonly float MinimapSafezoneMinHalfWidth; // 0x188
	public readonly float MinimapVehicleHalfWidth; // 0x18C
	public readonly float MinimapCatapultHalfWidth; // 0x190
	public readonly float MinimapCatapultWithDetectionHalfWidth; // 0x194
	public readonly float MinimapStropeHalfWidth; // 0x198
	public readonly float MinimapCanonHalfWidth; // 0x19C
	public readonly float MinimapSlideHalfWidth; // 0x1A0
	public readonly float MinimapHomerUAVHalfWidth; // 0x1A4
	public readonly float MinimapHomerUAVScaleCSMode; // 0x1A8
	public readonly bool CenterOuterSafeZoneOnBigMap; // 0x1AC
	public readonly float BigMapMaxCenterSafeZoneScale; // 0x1B0
	public readonly bool BuffIconOpen; // 0x1B4
	public readonly bool DisableJumpOnIceWall; // 0x1B5
	public readonly bool HighPointPushAllowDash; // 0x1B6
	public readonly bool HighPointPushAllowIceWall; // 0x1B7
	public readonly bool HighPointPushAllowJump; // 0x1B8
	public readonly bool HighPointPushAllowSkill; // 0x1B9
	public readonly bool HighPointPushAllowThrowable; // 0x1BA
	public readonly bool HighPointPushAllowItem; // 0x1BB
	public readonly bool HighPointPushAllowCrouch; // 0x1BC
	public readonly bool HighPointPushAllowProne; // 0x1BD
	public readonly bool HighPointPushAllowFire; // 0x1BE
	public readonly float RoundBuffPickTimeMS; // 0x1C0
	public readonly uint TeamParachuteMarkPOIDistanceSqr; // 0x1C4
	public readonly bool EnableJumpSuggest; // 0x1C8
	public readonly bool JumpSuggestInCabin; // 0x1C9
	public readonly bool EnableTrainingChat; // 0x1CA
	public readonly float ChatBoxCloseDelay; // 0x1CC
	public readonly float VoiceBoxShowDelay; // 0x1D0
	public readonly float AddFriendCloseDelay; // 0x1D4
	public readonly float AddFriendTeamFlightCloseDelay; // 0x1D8
	public readonly int ChatMsgLengthLimit; // 0x1DC
	public readonly float ChatMsgCD; // 0x1E0
	public readonly float TextChatCD; // 0x1E4
	public readonly float AddFriendInfoCloseDelay; // 0x1E8
	public readonly float InviteDisagreeDelay; // 0x1EC
	public readonly float HangeUpExpireTime; // 0x1F0
	public readonly float HangeUpNotifyQuitTime; // 0x1F4
	public readonly bool CameraModeHangeUpNewCheck; // 0x1F8
	public readonly bool EnableHandUpStartBotAgent; // 0x1F9
	public readonly float HandUpBotAgentWarningTime; // 0x1FC
	public readonly float LobbySocialAreaReconnectGSIntervalTime; // 0x200
	public readonly int LobbySocialAreaAutoJoinQueueDelay; // 0x204
	public readonly string LobbySocialAreaStorePosHeightRange; // 0x208
	public readonly uint SubGameLobbyLWMaxRound; // 0x210
	public readonly bool FollowEmoteOpen; // 0x214
	public readonly float SubGameLobbyLWBlockSignUpAfterStateReleaseSec; // 0x218
	public readonly float SubGameLobbyLWFightEndDamageTimeSec; // 0x21C
	public readonly float SubGameLobbyLWBleedingTipsAheadSec; // 0x220
	public readonly int SubGameLobbyLWPrepareCountdownShowSec; // 0x224
	public readonly float SubGameLobbyLWBooyahShowDelay; // 0x228
	public readonly uint SubGameLobbyLWChampionEmotionID; // 0x22C
	public readonly float SubGameLobbyLWScoreboardScaleFactorDeltaPerMetre; // 0x230
	public readonly string SubGameLobbyLWScoreboardWorldPosition; // 0x238
	public readonly string LWHonorChallengeWinnerMainLightEulerAngles; // 0x240
	public readonly string LWHonorChallengeWinnerMainLight1EulerAngles; // 0x248
	public readonly string LWHonorChallengeLoserMainLightEulerAngles; // 0x250
	public readonly string LWHonorChallengeLoserMainLight1EulerAngles; // 0x258
	public readonly bool LWHonorChallengeMainLight1Visible; // 0x260
	public readonly float LWHonorChallengeWinnerMainLight1Intensity; // 0x264
	public readonly float LWHonorChallengeLoserMainLight1Intensity; // 0x268
	public readonly bool NoPowerGun; // 0x26C
	public readonly int KillNotificationTeamColor; // 0x270
	public readonly bool KillNotificationTeamSound; // 0x274
	public readonly float PVE_LightTowerPrepareTime; // 0x278
	public readonly bool IsEventZomibieFootballLanucher; // 0x27C
	public readonly int SafeZoneIndexToObsoleteExtraLife; // 0x280
	public readonly int ArmsInfoListDelayTime; // 0x284
	public readonly bool IsStackedKillOnlyLocalShow; // 0x288
	public readonly bool ShowAdditionalKillNotifyIfDead; // 0x289
	public readonly bool IsKillOnlyLocalShow; // 0x28A
	public readonly bool BigMapShowIconToggleBtn; // 0x28B
	public readonly bool IsNeedGoldenAttachmentsShow; // 0x28C
	public readonly float MinimapScaleToGameZone; // 0x290
	public readonly int GameShowLoserAudioRank; // 0x294
	public readonly float EscortMatchBoss_MaxHP; // 0x298
	public readonly float EscortMatchBoss_HPReviveRate; // 0x29C
	public readonly float EscortMatchBoss_PlayerAddHPRate; // 0x2A0
	public readonly bool NeedIntroCutscene; // 0x2A4
	public readonly float TransformPawnCameraOffset; // 0x2A8
	public readonly bool HumanTireOpen; // 0x2AC
	public readonly bool HumanTireTeammateOpen; // 0x2AD
	public readonly bool HumanTireOppomentOpen; // 0x2AE
	public readonly bool IsShowEquipNotificationTip; // 0x2AF
	public readonly bool IsShowAttachmentNotificationTip; // 0x2B0
	public readonly float TrainingWaitingPortalTime; // 0x2B4
	public readonly int WeatherNightStart; // 0x2B8
	public readonly int WeatherNightEnd; // 0x2BC
	public readonly int weatherTwilightStart; // 0x2C0
	public readonly int weatherTwilightEnd; // 0x2C4
	public readonly int MeteorDuration; // 0x2C8
	public readonly string MeteorSpecificTime; // 0x2D0
	public readonly int EnableMVPShow; // 0x2D8
	public readonly bool EnableNewMatchEndProcess; // 0x2DC
	public readonly string NewMatchEndPoseMaleAnims; // 0x2E0
	public readonly string NewMatchEndPoseFemaleAnims; // 0x2E8
	public readonly string NewMatchEndPoseMapPositions; // 0x2F0
	public readonly bool EnableMatchResultAvatarForLowMemory; // 0x2F8
	public readonly bool EnableMatchResultAvatarForLowSetting; // 0x2F9
	public readonly bool EnableMatchResultMultiAvatarForLowMemory; // 0x2FA
	public readonly uint CSSAPBooyahEmoteID; // 0x2FC
	public readonly string CSSAPGiftBoxModelRes; // 0x300
	public readonly float AimProtectAreaXOffset; // 0x308
	public readonly float AimProtectAreaYOffset; // 0x30C
	public readonly float AimKnockDownXOffsetDivide; // 0x310
	public readonly float AimKnockDownYOffsetDivide; // 0x314
	public readonly float AimAssistKnockDownParam; // 0x318
	public readonly float HorseAimAssistWeight; // 0x31C
	public readonly bool DisableAimAssistReviveParachutingTarget; // 0x320
	public readonly bool HumanTireRankModeOpen; // 0x321
	public readonly bool PlayerReadyNeedDelay; // 0x322
	public readonly bool NeedPreloadPlayerAnimators; // 0x323
	public readonly bool NeedPreloadVestHelmetBackpack; // 0x324
	public readonly bool ShowBulletHole; // 0x325
	public readonly float GuildWarWarehouseStoreTime; // 0x328
	public readonly float GuilWar_NormalTime; // 0x32C
	public readonly bool EnableModeChat; // 0x330
	public readonly int ModeChatMaxMsgCnt; // 0x334
	public readonly float CSBotAgentTimeoutReconHintDelay; // 0x338
	public readonly float CSBotAgentTimeoutReconHintDuration; // 0x33C
	public readonly bool EnableReviveBox; // 0x340
	public readonly uint ReviveBoxCost; // 0x344
	public readonly float ReviveBoxEndTimeGlobal; // 0x348
	public readonly float ReviveBoxPosMarkShowDistance; // 0x34C
	public readonly string ReviveBoxModelResID; // 0x350
	public readonly string UIFXReviveBoxPosMarkResID; // 0x358
	public readonly string UIFXReviveBoxMapIconResID; // 0x360
	public readonly string UIFXReviveBoxRulerIconResID; // 0x368
	public readonly string UIFXReviveBoxTeammateItemResID; // 0x370
	public readonly string UIFXReviveBoxTeammateItemWaitingResID; // 0x378
	public readonly string UIFXReviveBoxIconHighlightResID; // 0x380
	public readonly string SFXReviveBoxInteracting; // 0x388
	public readonly string VFXPOIMissionFinishLootFlyResID; // 0x390
	public readonly string FragmentCollectorModelResID; // 0x398
	public readonly string FragmentCollectorColResID; // 0x3A0
	public readonly string FragmentModelResID; // 0x3A8
	public readonly string FragmentColResID; // 0x3B0
	public readonly float FragmentCollectorFloatHeight; // 0x3B8
	public readonly string VFXFragmentFlyResID; // 0x3C0
	public readonly string SFXFragmentCollectorStartBreak; // 0x3C8
	public readonly string SFXFragmentBreak; // 0x3D0
	public readonly string WL26_GPPOIPos; // 0x3D8
	public readonly string WL26_GPPOIVfxRes; // 0x3E0
	public readonly string WL26_GPWeatherSystemRes; // 0x3E8
	public readonly string WL26_GPFireworkPos; // 0x3F0
	public readonly string WL26_GPFireworkRes; // 0x3F8
	public readonly string WL26_GPFogZoneConfig; // 0x400
	public readonly bool WL26_GPTreasuryLandCollapseOpen; // 0x408
	public readonly string OccupyPointModelResID; // 0x410
	public readonly string OccupyPointColResID; // 0x418
	public readonly string OccupyPointScaleByPOI; // 0x420
	public readonly uint WL26_GPOccupyDanceEmoteID; // 0x428
	public readonly float WL26_GPOccupyDanceDuration; // 0x42C
	public readonly float WL26_GPOccupyYetiEntryProgress; // 0x430
	public readonly string WL26_GPOccupyRewardBuffID; // 0x438
	public readonly float WL26_GPOccupyUnlockTime; // 0x440
	public readonly string TreasuryLandCollapseVFX; // 0x448
	public readonly string SFXOccupyPointActive; // 0x450
	public readonly string SFXOccupyPointFinish; // 0x458
	public readonly string SFXOccupyPointOccupy; // 0x460
	public readonly float FlightBubbleAttractStartDistance; // 0x468
	public readonly float FlightBubbleAttractSpeed; // 0x46C
	public readonly int FlightBubbleAttractMaxDurationMs; // 0x470
	public readonly float FlightBubbleMinSpawnDistance; // 0x474
	public readonly int FlightBubbleSpawnRetryMaxCount; // 0x478
	public readonly float BRWaggorPickupInteractionRange; // 0x47C
	public readonly float BRWaggorPickupPositionLootFlySpeed; // 0x480
	public readonly bool BRWaggorPickupOpen; // 0x484
	public readonly string WaggorNewSource; // 0x488
	public readonly float ADS1v1PrepareCountdownDuration; // 0x490
	public readonly float ADS1v1PrepareTransportDuration; // 0x494
	public readonly float ADS1v1TransportAnimDuration; // 0x498
	public readonly float ADS1v1EndCountdownDuration; // 0x49C
	public readonly float ADSNormalDuration; // 0x4A0
	public readonly float ADSNormalBonusDuration; // 0x4A4
	public readonly float ADS1v1Duration; // 0x4A8
	public readonly bool CenterSafeZoneOnBigMap; // 0x4AC
	public readonly bool CenterSafeZoneOnMiniMap; // 0x4AD
	public readonly bool CenterSafeZoneOnSideMap; // 0x4AE
	public readonly bool OBCenterSafeZoneOnBigMap; // 0x4AF
	public readonly bool OBCenterSafeZoneOnSideMap; // 0x4B0
	public readonly int OBCenterSafeZoneStartStage; // 0x4B4
	public readonly int OBCenterSafeZoneEndStage; // 0x4B8
	public readonly int OBCenterSafeZoneEndBaseRadius; // 0x4BC
	public readonly bool UseNewDeathCamera; // 0x4C0
	public readonly bool EnableShowMapMarkInHud; // 0x4C1
	public readonly bool UseFullAttachment; // 0x4C2
	public readonly bool TeamBarStrikeDownIconShowMode; // 0x4C3
	public readonly bool EnableCameraShakeInCabin; // 0x4C4
	public readonly float BluetearsAirdropScaleInit; // 0x4C8
	public readonly float BluetearsAirdropScaleFinal; // 0x4CC
	public readonly float BluetearsAirdropInteractTime; // 0x4D0
	public readonly float BluetearsBubblesAccelerateCDTime; // 0x4D4
	public readonly float BluetearsBubblesInteractValidMinHeight; // 0x4D8
	public readonly float BluetearsBubblesInteractValidMaxHeight; // 0x4DC
	public readonly bool BluetearsAirdropEnable; // 0x4E0
	public readonly string BluetearsAirdropItemDisplay; // 0x4E8
	public readonly float BluetearsAirdropHoldRadius; // 0x4F0
	public readonly float BluetearsWhalePortalScale; // 0x4F4
	public readonly float BluetearsWhaleCSPortalScale; // 0x4F8
	public readonly float BluetearsWhaleSpawnOffset; // 0x4FC
	public readonly float BluetearsWhaleCSPawnOffset; // 0x500
	public readonly float BluetearsWhaleSpawnEndPortalLeftTime; // 0x504
	public readonly float BluetearsWhaleCSEndPortalLeftTime; // 0x508
	public readonly bool MarkPointUseOriginalPosWhenDontHit; // 0x50C
	public readonly float SwimmingSurfDashBasicSpeed; // 0x510
	public readonly bool EnableSwimmingSurfChangemMove; // 0x514
	public readonly bool EnableDefaultWakeBoard; // 0x515
	public readonly bool EnableWakeBoardToSwim; // 0x516
	public readonly bool EnableSwimmingSurfKeepDash; // 0x517
	public readonly bool EnableSwimmingSurfKeepDashForMeleeWeapon; // 0x518
	public readonly int SA_GP_FlagCount; // 0x51C
	public readonly float SA_GP_FlagCreatInterval; // 0x520
	public readonly string SA_GP_EnvWeatherRes; // 0x528
	public readonly float SA_GP_RootOffsetY; // 0x530
	public readonly float Pregame_Duration; // 0x534
	public readonly float Preset_Duration; // 0x538
	public readonly int RP_GameObjective; // 0x53C
	public readonly int RP_SoulPerPhase; // 0x540
	public readonly int RP_SoulDrainRadius; // 0x544
	public readonly float RP_GameTime; // 0x548
	public readonly int RP_HP; // 0x54C
	public readonly float Control_ControlPointActivatingTime; // 0x550
	public readonly float Control_ChangeActivateControlPointInterval; // 0x554
	public readonly float Control_StartActivateControlPointInterval; // 0x558
	public readonly float Control_ZoneCloseTips; // 0x55C
	public readonly float Control_ZoneActivateTips; // 0x560
	public readonly float Control_TryingControlDelay; // 0x564
	public readonly int ForceTutorial_BotWeapon1; // 0x568
	public readonly int ForceTutorial_BotWeapon2; // 0x56C
	public readonly int ForceTutorial_BotWeapon3; // 0x570
	public readonly int ForceTutorial_BotWeapon4; // 0x574
	public readonly int ForceTutorial_BotWeapon5; // 0x578
	public readonly int ForceTutorial_BotWeapon6; // 0x57C
	public readonly int ForceTutorial_BotWeapon7; // 0x580
	public readonly int ForceTutorial_BotWeapon8; // 0x584
	public readonly string ForceTutorial_MedicalKit; // 0x588
	public readonly string ForceTutorial_LootBoxItem; // 0x590
	public readonly string ForceTutorial_FPSLootBoxItem; // 0x598
	public readonly float ForceTutorial_BotShootTime; // 0x5A0
	public readonly float ForceTutorial_BotShootGap; // 0x5A4
	public readonly int ForceTutorial_BotDamageToTeammate; // 0x5A8
	public readonly int ForceTutorial_BotDamageToTeammate2; // 0x5AC
	public readonly int ForceTutorial_BotDamageToPlayer; // 0x5B0
	public readonly int ForceTutorial_BotDamageToPlayerLOW; // 0x5B4
	public readonly int ForceTutorial_BotEnemyModel; // 0x5B8
	public readonly int ForceTutorial_BotTeammateModel; // 0x5BC
	public readonly string ForceTutorial_KellyClothes; // 0x5C0
	public readonly string ForceTutorial_MaximClothes; // 0x5C8
	public readonly string ForceTutorial_BotEnemyClothes; // 0x5D0
	public readonly string ForceTutorial_BotTeammateClothes; // 0x5D8
	public readonly uint ForceTutorial_IceWallItemID; // 0x5E0
	public readonly uint ForceTutorial_GrenadeItemID; // 0x5E4
	public readonly uint ForceTutorial_SkillCardItemID; // 0x5E8
	public readonly uint ForceTutorial_IceWallNum; // 0x5EC
	public readonly uint ForceTutorial_IceWallNumNewBie; // 0x5F0
	public readonly int ForceTutorial_IceWallMaxNum; // 0x5F4
	public readonly int ForceTutorial_IceWallHP; // 0x5F8
	public readonly uint ForceTutorial_IceLifeTime; // 0x5FC
	public readonly float ForceTutorial_IceCrackHPThreshold; // 0x600
	public readonly int ForceTutorial_GrenadeNum; // 0x604
	public readonly float ForceTutorial_KillBotIntervalTime; // 0x608
	public readonly float ForceTutorial_ProtectGuideTime; // 0x60C
	public readonly float ForceTutorial_CameraOutSizeTime; // 0x610
	public readonly float ForceTutorial_CameraOutSizeX; // 0x614
	public readonly float ForceTutorial_VeteranEndTime; // 0x618
	public readonly float ForceTutorial_TeammateCureSelfTime; // 0x61C
	public readonly uint ForceTutorial_TeammateNewBieQuickChatID; // 0x620
	public readonly uint ForceTutorial_TeammateHelpQuickChatID; // 0x624
	public readonly uint ForceTutorial_TeammateFpsThankQuickChatID; // 0x628
	public readonly uint ForceTutorial_SupplyQuickChatID; // 0x62C
	public readonly float ForceTutorial_ProcessSupplyInterval; // 0x630
	public readonly int ForceTutorial_SkillCardUseLimit; // 0x634
	public readonly uint ForceTutorial_SkillID; // 0x638
	public readonly float ForceTutorial_TeammateDamageIncreaseTime; // 0x63C
	public readonly int ForceTutorial_TeammateDamageToIceWall; // 0x640
	public readonly int ForceTutorial_TeammateDamageToEnemy; // 0x644
	public readonly uint ForceTutorial_BIRTH_WEAPON_ID; // 0x648
	public readonly int ForceTutorial_Bot_SkillBlowUp_MaxDis; // 0x64C
	public readonly float ForceTutorial_TeammateCrawlTime; // 0x650
	public readonly int ForceTutorial_PlayerLowestHP; // 0x654
	public readonly int ForceTutorial_PlayerHealToHitHP; // 0x658
	public readonly float ForceTutorial_NewBieEnemyMoveTime; // 0x65C
	public readonly float Banknote_ScoreChangeDelay; // 0x660
	public readonly float SPPlayLastSafeZoneBGMRadius; // 0x664
	public readonly float BountyRepairPoint; // 0x668
	public readonly float AstrolGateTeleportInterval; // 0x66C
	public readonly uint AstrolGateTeleportCountMax; // 0x670
	public readonly float AtrolGateTeleportMaxRadius; // 0x674
	public readonly int TrapCatchDurationMS; // 0x678
	public readonly int TrapDelayActiveTimeMS; // 0x67C
	public readonly int TrapRescureTimeMS; // 0x680
	public readonly bool EnableQuickChat; // 0x684
	public readonly bool BR_CanRevive; // 0x685
	public readonly bool EnableAskPurchaseCSItem; // 0x686
	public readonly bool EnableRequestHelpPurchaseQuickChat; // 0x687
	public readonly bool EnableResponseHelpPurchaseQuickChat; // 0x688
	public readonly bool IsDoubleClickBuy; // 0x689
	public readonly float DoubleClickBuyInterval; // 0x68C
	public readonly bool LastRoundMatchPointTransition; // 0x690
	public readonly bool ShowMusicBeatCombo; // 0x691
	public readonly bool EnableAceShow; // 0x692
	public readonly int GroupMode3AceKillStreak; // 0x694
	public readonly int GroupMode4AceKillStreak; // 0x698
	public readonly int GroupMode5AceKillStreak; // 0x69C
	public readonly bool ShowDeadPopMsg; // 0x6A0
	public readonly bool NeedCheckIsSmallSafeZone; // 0x6A1
	public readonly float Football_Radius; // 0x6A4
	public readonly float Football_PendingTime; // 0x6A8
	public readonly float Football_ShootSpeedMax; // 0x6AC
	public readonly float Football_HighShootYMultiple; // 0x6B0
	public readonly float Football_ShootAngleMin; // 0x6B4
	public readonly float Football_HighShootAngleMin; // 0x6B8
	public readonly float Football_ShootAngleMax; // 0x6BC
	public readonly float Football_HighShootOffsetRatio; // 0x6C0
	public readonly bool InGameTokenShow; // 0x6C4
	public readonly int ScoreToShowEffect; // 0x6C8
	public readonly float EnergyStoneBoxActiveTime; // 0x6CC
	public readonly float AllEnergyStoneScoreBonus; // 0x6D0
	public readonly int ChokePointBuffDuration; // 0x6D4
	public readonly float ChokePointBuffScourBonus; // 0x6D8
	public readonly bool OpenFootStepAndFireUIHint; // 0x6DC
	public readonly bool IsCollectionTransformDisable; // 0x6DD
	public readonly bool TDMLikeShopEnablePurchaseDuringDeath; // 0x6DE
	public readonly bool TDMLikeShopEnableEndSelectionManuallyAfterRevival; // 0x6DF
	public readonly float LowBloodLine; // 0x6E0
	public readonly string LowBloodLineEffect; // 0x6E8
	public readonly uint LuckyDrawBoxRerollCost; // 0x6F0
	public readonly uint LuckyDrawBoxFirstDropCost; // 0x6F4
	public readonly uint LuckyDrawBoxDropCost; // 0x6F8
	public readonly bool UseNewLuckyDrawBox; // 0x6FC
	public readonly uint UnlimitedLuckyDrawBoxCount; // 0x700
	public readonly uint GameTimeRedLabelSeconds; // 0x704
	public readonly uint GameTimeRedLabelTwoBossSeconds; // 0x708
	public readonly uint DeathMatchTargetRestCnt; // 0x70C
	public readonly bool IsBrScoreboardOpen; // 0x710
	public readonly bool ShowEnemySkill; // 0x711
	public readonly float AIAimAssistWeight; // 0x714
	public readonly bool AbandomLifeEnable; // 0x718
	public readonly float AIHPShowTime; // 0x71C
	public readonly float AIWolfHPShowTime; // 0x720
	public readonly int MaxEnemyHpCount; // 0x724
	public readonly bool ShowEnemyHPHud; // 0x728
	public readonly float BossHalloweenHPShowTime; // 0x72C
	public readonly bool IsNeedDirectionRuler; // 0x730
	public readonly bool IsNeedRemainingInfo; // 0x731
	public readonly bool BigMapAirLineDefaultShow; // 0x732
	public readonly float BigMapAirLineDefaultShowTimer; // 0x734
	public readonly int PlayerCountPerTeam; // 0x738
	public readonly int InGameTokenUnitCount; // 0x73C
	public readonly uint HG_Recommand_ItemID; // 0x740
	public readonly float Football_MatchStartPendingTime; // 0x744
	public readonly float FootballGame_WaitingTime; // 0x748
	public readonly float FootballGame_PrepareTime; // 0x74C
	public readonly float FootballGame_MatchTime; // 0x750
	public readonly float FootballGame_OverTime; // 0x754
	public readonly string DefaultSceneAudioResource; // 0x758
	public readonly float WeaponFireRestrictInWaitingPhase; // 0x760
	public readonly float SceneAudioFadeTime; // 0x764
	public readonly float SteffieCircleLoopMuteDistance; // 0x768
	public readonly bool NoPlayerDamage; // 0x76C
	public readonly bool NoDamage; // 0x76D
	public readonly bool PropertyChangeSwitch; // 0x76E
	public readonly bool EnableTeammateNameHud; // 0x76F
	public readonly float CS_1stphaseShopAddTime; // 0x770
	public readonly float CS_1stphaseShopAddRange; // 0x774
	public readonly float CS_PhasePrepareTimeFirstRound; // 0x778
	public readonly float CS_WaitingTimeBeforeGame; // 0x77C
	public readonly bool CS_1stphaseShopDelayCloseSwitch; // 0x780
	public readonly int CS_PhasePrepareTime; // 0x784
	public readonly float CS_PhaseCutsceneDelayTime; // 0x788
	public readonly float CS_PhaseCutsceneStableTime; // 0x78C
	public static readonly bool EnableLoadImageImmediately; // 0x0
	public readonly string EnablePlayerMoveNetDelayRegion; // 0x790
	public readonly string NetDelayLegalTimeSRegion; // 0x798
	public readonly string NetDelayLegalMoveSpeedRegion; // 0x7A0
	public readonly string NetDelayLegalMaxMoveDistanceRegion; // 0x7A8
	public readonly string EnableNetDelaySyncSelfDamageRegion; // 0x7B0
	public readonly string SyncSelfDamagePingRegion; // 0x7B8
	public readonly string PingUpdateIntervalRegion; // 0x7C0
	public readonly string PingAverageCountRegion; // 0x7C8
	public bool EnableServerAuthorizedPhysXStateSwitch; // 0x7D0
	public bool EnablePlayerMoveNetDelay; // 0x7D1
	public float NetDelayLegalMoveSpeed; // 0x7D4
	public float NetDelayLegalTimeS; // 0x7D8
	public float PosSyncMinTimeS; // 0x7DC
	public bool EnableNetDelaySyncSelfDamage; // 0x7E0
	public uint SyncSelfDamagePing; // 0x7E4
	public float AceVFXHTeamMatesInfoAndScoreBoardContinueTime; // 0x7E8
	public float AceVFXPlayerContinueTime; // 0x7EC
	public float PingUpdateInterval; // 0x7F0
	public uint PingAverageCount; // 0x7F4
	public float HighPunishmentVisibleRange; // 0x7F8
	public float MoveCircleMinimapScale; // 0x7FC
	public readonly float IceWallMakerKillerCollectRange; // 0x800
	public readonly float IceWallMakerNotKillerCollectRange; // 0x804
	public readonly float UIPDMRankNextPlayTime; // 0x808
	public readonly float UIPDMRankEdgeToCenterTime; // 0x80C
	public readonly float UIPDMRankAnimTime; // 0x810
	public readonly float UIPDMRankStartTime; // 0x814
	public readonly float UIPDMRankStopTime; // 0x818
	public readonly bool IsHeadShotOnly; // 0x81C
	public readonly bool IsWeaponCombineDefault; // 0x81D
	public readonly bool ShowTrail; // 0x81E
	public readonly string ShowTrailResourceID; // 0x820
	public readonly string VVBuffGeneratorResourceID; // 0x828
	public readonly string VVBuffGeneratorCountDownResourceID; // 0x830
	public readonly float ShowTreasuryCountDownTime; // 0x838
	public readonly float TreasuryOpenable; // 0x83C
	public readonly float BigEventOpenTime; // 0x840
	public readonly string BigEventIcon; // 0x848
	public readonly string BigEventTitleKey; // 0x850
	public readonly string BigEventContextKey; // 0x858
	public readonly bool EnableUIHudBigmapEventTimeNodeInfo; // 0x860
	public readonly float UIHudBigmapEventMaxTime; // 0x864
	public readonly bool EnableTreasuryMapIcon; // 0x868
	public readonly bool EnableReviveCard; // 0x869
	public readonly bool EnableEnergyDeviceRevive; // 0x86A
	public readonly bool EnableEnergyDeviceReviveBoxRevive; // 0x86B
	public readonly float UltraAirdropInvincibleTime; // 0x86C
	public readonly string SoloReviveOpenMatchMode; // 0x870
	public readonly int SoloReviveRedHintTime; // 0x878
	public readonly int SoloReviveMaxTime; // 0x87C
	public readonly string SoloReviveCoinsList; // 0x880
	public readonly int SoloReviveTimes; // 0x888
	public readonly int SoloReviveWaitTime; // 0x88C
	public readonly int SoloRPReviveMaxTime; // 0x890
	public readonly int HEXBRAreaReviveCountdownShowSec; // 0x894
	public readonly bool IsAimAssistKnockdownLevelDown; // 0x898
	public readonly bool SkipKnockdownAimAssistNeedMoveTowardsStandMan; // 0x899
	public bool IsRadarOpen; // 0x89A
	public readonly int TargetRefreshTime; // 0x89C
	public readonly float TrainDummyMaxHP; // 0x8A0
	public readonly float TrainDummyDefaultHP; // 0x8A4
	public readonly int TrainDummyReviveTime; // 0x8A8
	public readonly float SkylerBombAreaCareDistanceDelta; // 0x8AC
	public readonly bool ShowToxicWarningWnd; // 0x8B0
	public readonly bool ShowToxicWarningWnd_EscFromBattle; // 0x8B1
	public readonly bool ShowToxicWarningWnd_Dead; // 0x8B2
	public readonly bool ShowToxicWarningWnd_VoiceReportRelated; // 0x8B3
	public readonly uint MaxTechPoint; // 0x8B4
	public readonly float TechInteractValidUpPos; // 0x8B8
	public readonly float TechInteractValidDownPos; // 0x8BC
	public readonly bool DisableUGCChangePlayerChothes; // 0x8C0
	public readonly bool EnableUGCWardrobeNonWhitelistResources; // 0x8C1
	public readonly float VoiceBoxCloseDelay; // 0x8C4
	public static string UGCResCheckFlag; // 0x8
	public readonly bool TechAirdropOpen; // 0x8C8
	public readonly bool WL26_GPIsOpen; // 0x8C9
	public readonly bool EnableAirVortexGlidingBoost; // 0x8CA
	public readonly float AirVortexGlidingBoostDuration; // 0x8CC
	public readonly float AirVortexGlidingBoostCooldown; // 0x8D0
	public readonly float AirVortexGlidingBoostScale; // 0x8D4
	public readonly float AirVortexGlidingBoostLiftSpeed; // 0x8D8
	public readonly bool AirVortexDisableBase; // 0x8DC
	public readonly float AirVortexVehicleLiftSpeed; // 0x8E0
	public readonly float AirVortexVehicleLiftMaxHeight; // 0x8E4
	public readonly float AirVortexVehicleLiftRelaxTime; // 0x8E8
	public readonly int MonsterTruckVehicleID; // 0x8EC
	public readonly float AirVortexMonsterTruckPivotOffset; // 0x8F0
	public readonly float AirVortexVehicleLiftCooldown; // 0x8F4
	public readonly float LandCollapsePreDanger3CameraShakeTime; // 0x8F8
	public readonly float LandCollapsePreDanger4CameraShakeTime; // 0x8FC
	public readonly float LandCollapseCameraShakeFactor; // 0x900
	public readonly float LandCollapseCameraShakeNoiseSpeed; // 0x904
	public readonly bool EnableSnowOwlLevelContainerRangeScale; // 0x908
	public readonly float SnowOwlLevelContainerStreamerRangeScale; // 0x90C
	public readonly float SnowOwlLowEnergyProgressThreshold; // 0x910
	public readonly float SnowOwlRollCooldownTipsCD; // 0x914
	public readonly bool EnableSnowOwlAirVortexClientEnter; // 0x918
	public readonly float AirVortexFollowJoinPendingTime; // 0x91C
	public readonly float SnowOwlHudOffsetX; // 0x920
	public readonly float SnowOwlHudOffsetY; // 0x924
	public readonly float SnowOwlWarningHintCheckInterval; // 0x928
	public readonly float SnowOwlWarningVoiceCD; // 0x92C
	public readonly string YellowPingThresholdRegion; // 0x930
	public readonly string RedPingThresholdRegion; // 0x938
	public int YellowPingThreshold; // 0x940
	public int RedPingThreshold; // 0x944
	public readonly bool EnableOptimizeParachuteProcess; // 0x948
	public readonly bool EnableOptimizeParachuteProcessV2; // 0x949
	public readonly float SkyDivingMinVSpeed; // 0x94C
	public readonly float SkyDivingMaxVSpeed; // 0x950
	public readonly float SkyDivingMinHSpeed; // 0x954
	public readonly float SkyDivingMaxHSpeedRatio; // 0x958
	public readonly float SkyDivingMaxHSpeed; // 0x95C
	public readonly float SkySurfingMinVSpeed; // 0x960
	public readonly float SkySurfingMaxVSpeed; // 0x964
	public readonly float SkySurfingMinHSpeed; // 0x968
	public readonly float SkySurfingMaxHSpeed; // 0x96C
	public readonly float ParachutingMinHSpeed; // 0x970
	public readonly float ParachutingMaxHSpeed; // 0x974
	public readonly float ParachutingMinVSpeed; // 0x978
	public readonly float ParachutingMaxVSpeed; // 0x97C
	public readonly float CatapultLaunchUseTime; // 0x980
	public readonly float LevelLockAirdropInteractTimeFromZeroToOne; // 0x984
	public readonly float LevelLockAirdropInteractTimeFromOneToTwo; // 0x988
	public readonly float LevelLockAirdropInteractTimeFromTwoToThree; // 0x98C
	public readonly float LockAirdropMapIconDeleteTime; // 0x990
	public readonly bool EnableStableVehicleBounceProjectile; // 0x994
	public readonly float AutoPickupTemporaryCloseTime; // 0x998
	public readonly float DiwaliLotusLampTimeFromZeroToOne; // 0x99C
	public readonly float DiwaliLotusLampTimeFromOneToTwo; // 0x9A0
	public readonly float DiwaliLotusLampTimeFromTwoToThree; // 0x9A4
	public readonly int DiwaliLotusLampEnterGuideTimes; // 0x9A8
	public readonly bool EnableQTEUnFreeze; // 0x9AC
	public readonly uint QTEUnFreezeClickCnt; // 0x9B0
	public readonly int WLGP25WishPoolCoinCost; // 0x9B4
	public readonly bool IsCabinWaitingInteractionOpen; // 0x9B8
	public readonly bool IsWaitingPhaseThumbUpOpen; // 0x9B9
	public readonly string SurvivorRemainBoard; // 0x9C0
	public readonly bool StepVibratingSwitch; // 0x9C8
	public readonly bool EnablePlayerFakeHeight; // 0x9C9
	public readonly float PlayerFakeHeightYDelta; // 0x9CC
	public readonly float PlayerHeightFakeRatio; // 0x9D0
	public readonly float CSRoundDragonScale; // 0x9D4
	public readonly float CSRoundDragonPopupShowTime; // 0x9D8
	public readonly bool AffixPopupOpen; // 0x9DC
	public readonly float AffixPopupTime; // 0x9E0
	public readonly string AffixPopupTitleKey; // 0x9E8
	public readonly string AffixPopupCandidates; // 0x9F0
	public readonly bool DisableChargeShotGunHoldFire; // 0x9F8
	public bool FPPGameModeEnable; // 0x9F9
	public bool FPPEnablePlayerCamera; // 0x9FA
	public float FPPPlayerCameraFarClip; // 0x9FC
	public bool FPPEnableMatchIntro; // 0xA00
	public float FPPModelStandYOffset; // 0xA04
	public float FPPModelCrouchYOffset; // 0xA08
	public float FPPModelCreepYOffset; // 0xA0C
	public float FPPModelStandZOffset; // 0xA10
	public float FPPModelCrouchZOffset; // 0xA14
	public float FPPModelCreepZOffset; // 0xA18
	public readonly float FPPModeForwardSpeedRatio; // 0xA1C
	public readonly float FPPModeBackupSpeedRatio; // 0xA20
	public readonly float FPPModeLateralSpeedRatio; // 0xA24
	public readonly float FPPModeJumpHeightRatio; // 0xA28
	public readonly float FPPModeDashSpeedRatio; // 0xA2C
	public readonly float FPPModeSpeedAngleTangent; // 0xA30
	public bool FPPModeHitEffect; // 0xA34
	public bool FPPModeFireEffect; // 0xA35
	public bool FPPModeSightUI; // 0xA36
	public bool FPPEnableDamageEffect; // 0xA37
	public int FPPBeDamageEffectHPThreshold; // 0xA38
	public float FPPAccurateFireTime; // 0xA3C
	public bool FPPRecoil; // 0xA40
	public bool FPPVibrateRotate; // 0xA41
	public float FPPVibrateRotateSpeed; // 0xA44
	public float FPPWeaponRotationXAngle; // 0xA48
	public float FPPWeaponRotationZAngle; // 0xA4C
	public float FPPRecoilYCycleTime; // 0xA50
	public float FPPRecoilZCycleTime; // 0xA54
	public float FPPRecoilYFactor; // 0xA58
	public float FPPRecoilZFactor; // 0xA5C
	public float FPPRecoilBackwardX; // 0xA60
	public float FPPRecoilBackwardZ; // 0xA64
	public float FPPRecoilBackwardSpeed; // 0xA68
	public bool FPPBulletEffect; // 0xA6C
	public float FPPSubMachineGunBulletLifeTime; // 0xA70
	public float FPPShotGunBulletLifeTime; // 0xA74
	public float FPPRifleBulletLifeTime; // 0xA78
	public bool FPPFootStep; // 0xA7C
	public bool FPPElectricZoneHint; // 0xA7D
	public bool FPPEnableFastRunEffect; // 0xA7E
	public float FPPHeadKillEffectScale; // 0xA80
	public float FPPCameraMaxfireRotateAngle; // 0xA84
	public float FPPCameraFireRotateTime; // 0xA88
	public float FPPCameraMaxfireZoomOffset; // 0xA8C
	public float FPPCameraFireZoomTime; // 0xA90
	public int FPPDebugWeaponBindType; // 0xA94
	public float FPPMoveJoyStickAngle; // 0xA98
	public float FPPPreMoveJoyStickAngle; // 0xA9C
	public float FPPTwoToOneScreenLength; // 0xAA0
	public float FPPFourToThreeScreenLength; // 0xAA4
	public float FPPSmallTwoToOneScreenLength; // 0xAA8
	public float FPPSmallFourToThreeScreenLength; // 0xAAC
	public bool FPPInspectionControl; // 0xAB0
	public bool FPPChangeGunTrace; // 0xAB1
	public float FPPChangeGunTraceLength; // 0xAB4
	public float FPPPlayRecoverSoundCd; // 0xAB8
	public float FPPDashAnimationSpeedScale; // 0xABC
	public float FPPIceWallDeltaDistanceRatio; // 0xAC0
	public float FPPPlayerFiringDampRadio; // 0xAC4
	public bool EnablePcCameraSimulate; // 0xAC8
	public bool ShieldDamageHintTxt; // 0xAC9
	public bool SocialMusicBox; // 0xACA
	public bool WeaponQTENoFail; // 0xACB
	public bool WeaponQTEByFireBtn; // 0xACC
	public bool UrnDieMergeCover; // 0xACD
	public float UrnDestroyRange; // 0xAD0
	public bool UseNewFeedbackStyle; // 0xAD4
	public bool UseNewVictoryStyle; // 0xAD5
	public bool UrnDieRandomGenerate; // 0xAD6
	public bool UrnDieEmptyModelGenerate; // 0xAD7
	public float VehicleAutoUseRouteTokenTime; // 0xAD8
	public readonly int HelicopterForcedDownTime; // 0xADC
	public readonly int HelicopterForcedDownHint; // 0xAE0
	public float UseActionGetOnSlideDis; // 0xAE4
	public float SlideMoveHintShowTime; // 0xAE8
	public bool ShowDebugSlideLine; // 0xAEC
	public float TriggerSlideCheckDis; // 0xAF0
	public float TriggerSlideCheckDisInMid; // 0xAF4
	public float SlideLerpStopThresholdSqr; // 0xAF8
	public float SlideNeedLerpCheckDis; // 0xAFC
	public float SlideLerpRunningTime; // 0xB00
	public float FinishSlideProtectTime; // 0xB04
	public float SlideGetOnSlideRunningSpeed; // 0xB08
	public float SlideInitRunningSpeed; // 0xB0C
	public float SlideRunningSpeedIncrease; // 0xB10
	public float SlideRunningSpeedReduce; // 0xB14
	public float SlideRunningSpeedMax; // 0xB18
	public float SlideCheckChangeDirTime; // 0xB1C
	public float SlideFowardAligmentCheckDelta; // 0xB20
	public float SlideFowardAligmentDegreesSpeed; // 0xB24
	public float SlideJumpOutAngleDegree; // 0xB28
	public float SlideJumpOutSpeed; // 0xB2C
	public float SlideJumpMaxHeight; // 0xB30
	public bool EnableSlideAndStropWarningHint; // 0xB34
	public bool IsFireCanJumpOnSlide; // 0xB35
	public bool CanJumpOnSlide; // 0xB36
	public float SlideForceDirDistance; // 0xB38
	public bool CanTriggerOnSlideInMid; // 0xB3C
	public bool CanTriggerOnSlideOff; // 0xB3D
	public bool EnableSlideScan; // 0xB3E
	public uint SFRoleplayMaxEnergy; // 0xB40
	public float SFRoleplayCSDelayShopTime; // 0xB44
	public bool SwordOfJusticeOpen; // 0xB48
	public int WeaponTermAssign; // 0xB4C
	public float VehicleChangeSpeedZoneMarkShowDistance; // 0xB50
	public float ItemGeneratorUnlockTime; // 0xB54
	public float VehicleDriverFireResetCameraFreeSpeed; // 0xB58
	public float CSAffixIntro_ExtraHoldTime; // 0xB5C
	public float IIV1v1GotoLandMaskShowTime; // 0xB60
	public float IIV1v1LeaveLandMaskShowTime; // 0xB64
	public float IIV1v1LandWaitingTime; // 0xB68
	public float EighthBRTrainAppearTime; // 0xB6C
	public float EighthBRTrainWaitTime; // 0xB70
	public float EighthBRTrainIconLightTime; // 0xB74
	public float EighthBRLandBattleShowLeftTime; // 0xB78
	public float EighthBRFloatingLandDelayShowResultTime; // 0xB7C
	public float EighthBRFloatingLandWaitingTime; // 0xB80
	public float EighthBRLeaveLandRewardHintTime; // 0xB84
	public float EighthBRBooyaTrainPosX; // 0xB88
	public float EighthBRBooyaTrainPosY; // 0xB8C
	public float EighthBRBooyaTrainPosZ; // 0xB90
	public float EighthBRBooyaTrainRotY; // 0xB94
	public float ReviveZoneUIWarningRate; // 0xB98
	public bool ForceUseNewHitHint; // 0xB9C
	public bool ItemGeneratorMarkShowInFightingPhase; // 0xB9D
	public bool LowGravityAreaDebug; // 0xB9E
	public bool ScopeDispersionDisplaySwitch; // 0xB9F
	public float ScopeDispersionDisplayFactor; // 0xBA0
	public readonly bool BooyahBountyOpening; // 0xBA4
	public readonly bool BountyKillVFXOpen; // 0xBA5
	public readonly string BooyahBountyGameplayAffixDetailIDs; // 0xBA8
	public readonly float BooyahBountyUavCoinTipsCooldownSecs; // 0xBB0
	public readonly uint TechAirdropSkinType; // 0xBB4
	public readonly bool TechAirdropCanFireThrough; // 0xBB8
	public readonly string SpecialCSMatchWinVFXOffset; // 0xBC0
	public readonly float TeamGatherPointAvailableDistanceClient; // 0xBC8
	public readonly uint TeamGatherPointSkinID; // 0xBCC
	public readonly bool EnableTeamGatherPointMapIcon; // 0xBD0
	public readonly bool IsShowCSTeamGoalPath; // 0xBD1
	public readonly string ShowCSTeamGoalPathRankSort; // 0xBD8
	public readonly string ShowCSTeamGoalPathType; // 0xBE0
	public readonly bool IsShowCSTeamGoalMVPUIFX; // 0xBE8
	public readonly float CSTeamGoalPathDelayHideTime; // 0xBEC
	public readonly float HelicopterClientRelativeMaxHeight; // 0xBF0
	public readonly int UnlockBountyValue; // 0xBF4
	public readonly int UnlockBountyVehicleValue; // 0xBF8
	public readonly bool EnableSyncHudOperate; // 0xBFC
	public readonly bool IsRoundMVPTipsOpen; // 0xBFD
	public readonly string RoundMVPVFX; // 0xC00
	public readonly string CSRoundGiantObject; // 0xC08
	public readonly uint CSShopSkinType; // 0xC10
	public readonly uint FightClubShopSkinType; // 0xC14
	public readonly float TechAirdropDelayShowCSShop; // 0xC18
	public readonly float TechBuildDelayShowCSShop; // 0xC1C
	public readonly float EighthTrainTipsShowTime; // 0xC20
	public readonly float EighthTrainDetialTipsShowTime; // 0xC24
	public readonly int EighthTrainDetailTipsDepth; // 0xC28
	public readonly bool IsInGameNewUIOpen; // 0xC2C
	public readonly bool EnableDynamicTeamID; // 0xC2D
	public readonly string OB47AuroraA; // 0xC30
	public readonly string OB47AuroraB; // 0xC38
	public readonly string OB47AuroraC; // 0xC40
	public readonly float OB47AuroraInteractProgressTime; // 0xC48
	public readonly float OB47AuroraInteractEndTime; // 0xC4C
	public readonly int OB47AuroraInteractTime; // 0xC50
	public readonly int OB47AuroraExtraCoin; // 0xC54
	public readonly string WeatherSystemRes; // 0xC58
	public readonly string Carni25WeatherSystemRes; // 0xC60
	public readonly string TreasureHuntWeatherSystemRes; // 0xC68
	public readonly bool TreasureHuntUnderTreasuryDontCheck; // 0xC70
	public readonly float IceBoxHudShowDistance; // 0xC74
	public readonly float IceBoxHudOffsetY; // 0xC78
	public readonly bool CameraGazeSwitch; // 0xC7C
	public readonly float FFWSFireZoneTrophyHeightRatio; // 0xC80
	public readonly float FFWSFireZoneTrophyMinHeight; // 0xC84
	public readonly int FFWSFireZoneNumber; // 0xC88
	public readonly float MinCameraGazePointDistance; // 0xC8C
	public readonly float MaxCameraGazePointDistance; // 0xC90
	public readonly float CameraGazePointChangeThreshold; // 0xC94
	public readonly float CameraGazePointChangeTime; // 0xC98
	public readonly bool IsNormalUseSniperShowCrosshair; // 0xC9C
	public readonly bool CanFullEPPurchase; // 0xC9D
	public readonly bool PlayerOnSlopeCheck; // 0xC9E
	public readonly bool DownhillGroundAttachEnable; // 0xC9F
	public readonly bool EnableBehaviorTreeOutOfControl; // 0xCA0
	public readonly bool AllowBuildingGunIfOutOfControl; // 0xCA1
	public readonly float SnowmanModeSpeedUpValue; // 0xCA4
	public readonly string SnowmanModeLevel0Des; // 0xCA8
	public readonly string SnowmanModeLevel1Des; // 0xCB0
	public readonly string SnowmanModeLevel2Des; // 0xCB8
	public readonly string SnowmanModeLevel3Des; // 0xCC0
	public uint CSShopEventFilterOpen; // 0xCC8
	public uint LootExtraItemId; // 0xCCC
	public readonly float XRay_ColorMinAlpha; // 0xCD0
	public readonly bool XRay_IgnoreCrouchingEnemy; // 0xCD4
	public readonly bool IsDeadBoxCanRevive; // 0xCD5
	public readonly bool IsDeadBoxNeedOpen; // 0xCD6
	public readonly bool IsDeadBoxTeammateCanPickup; // 0xCD7
	public readonly float DeadBoxOpenDuration; // 0xCD8
	public readonly float DeadBoxReviveDuration; // 0xCDC
	public readonly int HippoCrisisCountDownShowInternalSec; // 0xCE0
	public readonly int HippoCrisisSafeBoxDefaultCapacity; // 0xCE4
	public readonly int HippoCrisisBagDefaultCapacity; // 0xCE8
	public readonly int HippoCrisisDefaultMaxReviveCount; // 0xCEC
	public readonly string SafeBoxAutoPickUpType; // 0xCF0
	public readonly bool HippoCrisisKeepOpenBoxWhenPickUp; // 0xCF8
	public readonly float HippoCrisisRetreatTimeSec; // 0xCFC
	public readonly bool EnableGlobalActiveSkillCD; // 0xD00
	public readonly float GlobalActiveSkillCDTimeSec; // 0xD04
	public readonly bool EnableKentaTornadoClientTeleportCheck; // 0xD08
	public readonly string CanEquipAndCapacityFreeTypes; // 0xD10
	public readonly bool EnableSantinoDummyMovePerformance; // 0xD18
	public readonly float SantinoDummyColliderRadiusScale; // 0xD1C
	public readonly bool CheckIsOnMotionPlatform; // 0xD20
	public readonly bool EnableCheckExitMotionPlatformOnDead; // 0xD21
	public readonly bool EnableForceSyncReqWhenReconnect; // 0xD22
	public readonly bool EnableMotionPlatformTeleportPositionFix; // 0xD23
	public readonly bool SkipMotionPlatformOverlapCheck; // 0xD24
	public readonly float MotionPlatformTeleportRaycastHeight; // 0xD28
	public readonly float MotionPlatformTeleportSafeHeight; // 0xD2C
	public readonly bool IceWallCanPutOnTrain; // 0xD30
	public readonly bool IceWallCanPutOnWLGP25Island; // 0xD31
	public readonly string MotionPlatformCheckAreas; // 0xD38
	public readonly float BuildingGunOnSlideFireInterval; // 0xD40
	public readonly float NBGP2BloodMoonAirdropPosMarkAllowDistance2D; // 0xD44
	public readonly float NBGP2BloodMoonRoundSafeZoneAlphaScale; // 0xD48
	public readonly float EnvWeatherZoneBackToDefaultDurationSecs; // 0xD4C
	public readonly float TrainHitFlyTriggerStayCheckInterval; // 0xD50
	public readonly float WaitingLandTrainIntervalTime; // 0xD54
	public readonly float WaitingLandTrainSpeed; // 0xD58
	public readonly float WaitingLandTrainHitFlySpeedXZ; // 0xD5C
	public readonly float WaitingLandTrainHitFlySpeedY; // 0xD60
	public readonly float WaitingLandTrainHitFlyTime; // 0xD64
	public readonly float SmartIcewallAutoChangeWeaponWaitTime; // 0xD68
	public readonly bool EnableIceWallEquipmentAimPitchLimit; // 0xD6C
	public readonly float IceWallEquipmentAimPitchMin; // 0xD70
	public readonly float IceWallEquipmentAimPitchMax; // 0xD74
	public readonly float IceWallEquipmentAimPitchLerpStep; // 0xD78
	public readonly bool IceWallEquipmentAllowPlaceOutOfAimPitch; // 0xD7C
	public readonly bool IceWallEquipmentPenetrable; // 0xD7D
	public readonly bool IceWallEquipmentAffectedByVehicle; // 0xD7E
	public readonly string AirlineSpeedUpRatios; // 0xD80
	public readonly string AirlineSpeedUpVFXs; // 0xD88
	public readonly string AirlineSpeedUpUIFXs; // 0xD90
	public readonly float TechBuildPointSpawningVfxLifetimeSecs; // 0xD98
	public readonly bool HypercrateContainerPickOptimize; // 0xD9C
	public readonly bool EnableFerrisWheelInteraction; // 0xD9D
	public readonly bool EnableIceWallShieldOnSlide; // 0xD9E
	public readonly bool DropUselessAttachment; // 0xD9F
	public readonly bool EnableAutoPickUpFunc; // 0xDA0
	public readonly int HCMatchResultShowEffectMinLevel; // 0xDA4
	public readonly bool EnableShowZombieHurtHint; // 0xDA8
	public readonly bool EnableRelatedWeaponIDSwitch; // 0xDA9
	public readonly bool EnableCameraMode; // 0xDAA
	public readonly bool IsZombieMapShow; // 0xDAB
	public readonly float InfinityIceWallEndCD; // 0xDAC
	public readonly string MotionPlatformForbiddenDummyZones; // 0xDB0
	public readonly string MotionPlatformForbiddenPersonalAirdropZones; // 0xDB8
	public readonly bool EnableParachutingOnPlatform; // 0xDC0
	public readonly bool EnableCSPrepareClearMovePlatformProtect; // 0xDC1
	public readonly float CSPrepareClearMovePlatformProtectDelayTime; // 0xDC4
	public readonly float SFRoleplayGhostCircleLerpDistance; // 0xDC8
	public readonly string CSRoundFilterOpen; // 0xDD0
	public readonly bool MultiPickupTriggerOptimizeEnable; // 0xDD8
	public readonly bool RecyclePlayerExitPickupTriggersEnable; // 0xDD9
	public readonly float SnowSlideRunLowSpeedScale; // 0xDDC
	public readonly float SnowSlideDashLowSpeedScale; // 0xDE0
	public readonly float SnowSlideRunSpeedScale; // 0xDE4
	public readonly float SnowSlideDashSpeedScale; // 0xDE8
	public readonly float SnowSlideRunLowSpeedScale_HomerSkill; // 0xDEC
	public readonly float SnowSlideDashLowSpeedScale_HomerSkill; // 0xDF0
	public readonly float SnowSlideRunSpeedScale_HomerSkill; // 0xDF4
	public readonly float SnowSlideDashSpeedScale_HomerSkill; // 0xDF8
	public readonly float SnowSlideMaxJumpHeight; // 0xDFC
	public readonly int GetOnSnowSlideCDTime; // 0xE00
	public readonly bool EnableSnowSlideDashGradualChange; // 0xE04
	public readonly float SnowSlideDashStartSpeedLerpDuration; // 0xE08
	public readonly float SnowSlideDashExitSpeedLerpDuration; // 0xE0C
	public readonly float FreeMoveAngularSpeedSnowSlide; // 0xE10
	public readonly float BackOffSnowSlideNormal; // 0xE14
	public readonly float BackOffSnowSlideDash; // 0xE18
	public readonly float SnowSlideEstimateJumpDashSpeed; // 0xE1C
	public readonly float SnowSlideGrabSpeed; // 0xE20
	public readonly float SnowSlideDoubleJumpHeight; // 0xE24
	public readonly float SnowSlideSpeedEffectMinSpeed; // 0xE28
	public readonly bool EnableSingleShotContinueFireAfterReload; // 0xE2C
	public readonly bool EnableBattleBoardOpen; // 0xE2D
	public readonly string BattleBoardOpenMatchMode; // 0xE30
	public readonly string CSBatteleBoardPrefabRes; // 0xE38
	public readonly string CSBatteleBoardSingleBGCDN; // 0xE40
	public readonly string CSBatteleBoardDualBGCDN; // 0xE48
	public readonly float BattleBoardDisappearTime; // 0xE50
	public readonly int BattleBoardMVPShowLimit; // 0xE54
	public readonly string BattleBoardPKShowLimit; // 0xE58
	public readonly bool ShowBackpackAmmo; // 0xE60
	public readonly float BigitemsDisplayLastSecs; // 0xE64
	public readonly bool NBGP2BigItemIconDisplayAlways; // 0xE68
	public readonly bool CSPeakBoardVoiceOpen; // 0xE69
	public readonly bool CSPeakBeginVoiceOpen; // 0xE6A
	public readonly bool CSPeakBooyahVoiceOpen; // 0xE6B
	public readonly float WinchesterBoltAnimTime; // 0xE6C
	public readonly float WinchesterBoltPreRollAnimTime; // 0xE70
	public readonly bool EnableReloadWhenClipFull; // 0xE74
	public readonly float SegmentReloadStartActionTime; // 0xE78
	public readonly float SegmentReloadEndActionTime; // 0xE7C
	public readonly bool SeaGullKeepSightingAfterFire; // 0xE80
	public readonly float NBREOrangeFoxLookAtOffsetY; // 0xE84
	public readonly float NBRESplitBombCamDist; // 0xE88
	public readonly float NBRESplitBombCamHeight; // 0xE8C
	public readonly float NBRESplitBombCamDistOff; // 0xE90
	public readonly float NBRESplitBombBallDelay; // 0xE94
	public readonly string MapCenterPoint; // 0xE98
	public readonly string FFWSCenterPoint; // 0xEA0
	public readonly float FFWSAngle; // 0xEA8
	public readonly float FFWSFlameOffYAngle; // 0xEAC
	public readonly float FFWSCenterPointRadius; // 0xEB0
	public readonly bool SantinoCanUseOnMovePlatform; // 0xEB4
	public readonly uint CSLoadoutAttackKillCountBase; // 0xEB8
	public readonly uint CSLoadoutAttackKillCountIncrease; // 0xEBC
	public readonly uint CSLoadoutAttackKillGetTokenCount; // 0xEC0
	public readonly string TreasuryUpgradeCost; // 0xEC8
	public readonly uint[] TreasuryUpgradeCostArray; // 0xED0
	public readonly bool TreasuryCanUpgrade; // 0xED8
	public readonly float UIMarkStartY; // 0xEDC
	public readonly bool WLGP25IslandEnable; // 0xEE0
	public readonly bool WLGP25SkateboardEnable; // 0xEE1
	public readonly int DyingTimeout; // 0xEE4
	public readonly float EnergyDeviceBeforeLandingHintTime; // 0xEE8
	public readonly bool BREventUltraAirdropEventOpen; // 0xEEC
	public readonly bool Carni25Enable; // 0xEED
	public readonly bool Carni25CSEnable; // 0xEEE
	public readonly int NIP26TeamReviveMaxTime; // 0xEF0
	public readonly bool NIP26_GPIsOpen; // 0xEF4
	public readonly float NIP26_GPKongmingLanternLifetime; // 0xEF8
	public readonly float NIP26_GPKongmingLanternModelScale; // 0xEFC
	public readonly int NIP26_GPKongmingLanternMaxVisibleCount; // 0xF00
	public readonly float NIP26_GPKongmingLanternPlacementDistance; // 0xF04
	public readonly float NIP26_GPKongmingLanternPlacementRadius; // 0xF08
	public readonly float NIP26_GPKongmingLanternPlacementGroundProbeDepth; // 0xF0C
	public readonly float NIP26_GPKongmingLanternRegionLifetime; // 0xF10
	public readonly float NIP26_GPKongmingLanternRegionRadius; // 0xF14
	public readonly string NIP26_GPKongmingLanternRegionBuffIDs; // 0xF18
	public readonly string NIP26_GPWeatherSystemRes; // 0xF20
	public readonly string NIP26_GPSkyboxZoneConfig; // 0xF28
	public readonly string CameraSkyBoxZoneConfig; // 0xF30
	public readonly float NIPcatapultMapIconVisibleRange; // 0xF38
	public readonly float SpeedRunwayMapIconVisibleRange; // 0xF3C
	public readonly bool SpeedRunwayHideMapIcon; // 0xF40
	public readonly bool EnableSpecalPickupEffect; // 0xF41
	public readonly float FFWSFlagScale; // 0xF44
	public readonly string CustomSpawnAreaFences; // 0xF48
	public readonly float AirdropWeaponMarkOffsetY; // 0xF50
	public readonly float PocketReviveGroundAngleClientMax; // 0xF54
	public readonly float PropCatapultGroundAngleClientMax; // 0xF58
	public readonly bool EnableCubicMap; // 0xF5C
	public readonly bool EnableCSSkillBorrow; // 0xF5D
	public readonly string CSSkillBorrowExcludedSkillIDs; // 0xF60
	public readonly string CSSkillBorrowFallbackSkillIDs; // 0xF68
	public readonly bool EnableCSAbilityPoint; // 0xF70
	public readonly float SpawnGodTimeSec; // 0xF74
	public readonly bool EnableTrainingMatchQuitGodAfterControl; // 0xF78
	public readonly string StealthRestrictedSlots; // 0xF80
	public readonly bool EnableStealthCannotFireStrongNotice; // 0xF88
	public readonly bool EnableStealthWarningHint; // 0xF89
	public readonly bool EnableStealthStepVibrate; // 0xF8A
	public readonly bool EnableSnowSlideWarningHint; // 0xF8B
	public readonly bool EnableSnowSlideStepVibrate; // 0xF8C
	public readonly float SnowSlideWarningMinVelocitySqr; // 0xF90
	public readonly string PlayerFastFallingType; // 0xF98
	public readonly string MiniMapAffixProcessRes; // 0xFA0
	public readonly string MiniMapAffixProcessAnim; // 0xFA8
	public readonly bool EnableHitTagHackCheck; // 0xFB0
	public readonly float CoinMakerSharedScope; // 0xFB4
	public readonly bool EnableMultiSeatTeamFlight; // 0xFB8
	public readonly bool EnableUnfollowInCabin; // 0xFB9
	public readonly bool LeaveTeamUseSelfTeamFlight; // 0xFBA
	public readonly bool FixLeaveTeamFlightLeftoverParachute; // 0xFBB
	public readonly bool FixTeamFlightReviveWorldTransformAfterSkyDiving; // 0xFBC
	public readonly bool FixTeamFlightLandingExitRestorePersonalFlight; // 0xFBD
	public readonly bool FixFrameTeamFlightOnBoardAnim; // 0xFBE
	public readonly float TeamFlightOffBoardBindPosExpireDistSqr; // 0xFC0
	public readonly bool EnableCarni25GPDanceNoAimAssist; // 0xFC4
	public readonly string BotAgentIdleDetectionCycleTime; // 0xFC8
	public readonly float LandingFightProtectionEndTime; // 0xFD0
	public readonly float LandingFightProtectionDuration; // 0xFD4
	public readonly float LandingFightProtectionHintTime; // 0xFD8
	public readonly float LandingFightProtectionMinDistance; // 0xFDC
	public readonly bool TreasuryUpgradeOpenGateDirectly; // 0xFE0
	public readonly bool TreasuryUpgradeOpenGateNoNeedKey; // 0xFE1
	public readonly string HotZoneEffectResName; // 0xFE8
	public readonly string HotZoneEffectMapIcon; // 0xFF0
	public readonly float GB_GPKickValidClientDistance; // 0xFF8
	public readonly float GB_GPKickValidWeaponDistance; // 0xFFC
	public readonly float GB_GPKickMinYAngle; // 0x1000
	public readonly float GB_GPKickMaxYAngle; // 0x1004
	public readonly float GB_GPKickInterval; // 0x1008
	public readonly float GB_GPKickChargeRatioDefault; // 0x100C
	public readonly float GB_GPKickClickRatio; // 0x1010
	public readonly float GB_GPKickChargeFullTime; // 0x1014
	public readonly float GB_GP_KickPlayerSpeed; // 0x1018
	public readonly float GB_GP_CanKickAngleMax; // 0x101C
	public readonly float GB_GP_GulagEnableTimeLimit; // 0x1020
	public readonly float GB_GP_GulagPreEnterTime; // 0x1024
	public readonly float GB_GP_GulagWaitingTime; // 0x1028
	public readonly string GB_GPSoccerGoalLevelColor; // 0x1030
	public readonly bool GB_GPShowKickballUI; // 0x1038
	public readonly float GB_GPFootballCameraBackOffset; // 0x103C
	public readonly float GB_GPFootballJumpHeight; // 0x1040
	public readonly bool GB_GPCanKickBallOnMovePlatform; // 0x1044
	public readonly float SoftCloseNoticeThreshold; // 0x1048
	public readonly float SoftCloseCountdownThreshold; // 0x104C
	public readonly float LobbySocialAreaCarryPlayerDistanceRange; // 0x1050
	public readonly float LobbySocialAreaDancePoolJoinDistanceRange; // 0x1054
	public readonly float FollowMoveEmoteTriggerRange; // 0x1058
	public readonly float SunMoon_StartFallingSec; // 0x105C
	public readonly float SunMoon_StartFallingAbsHeight; // 0x1060
	public readonly float SunMoon_StopFallingRelativeHeight; // 0x1064
	public readonly float SunMoon_FallingSpeed; // 0x1068
	public readonly float SunMoon_SkyBoxRange; // 0x106C
	public readonly float SunMoon_AutoPickupRange; // 0x1070
	public static bool PlayerOnNarrowFlatCheck; // 0x10
	public static bool VendingMachineBreakOpen; // 0x11
	public static float VendingMachineBreakDamage; // 0x14
	public static float PickupProbeBreakDamage; // 0x18
	public static float PlayerOnNarrowFlatCheckInterval; // 0x1C
	public static float PlayerOnNarrowFlatCheckHeight; // 0x20
	public static float PlayerOnNarrowFlatCheckMaxValidRadius; // 0x24
	public static float PlayerOnNarrowFlatCheckDistance; // 0x28
	public static float PlayerOnNarrowFlatCheckPushSpeed; // 0x2C
	public static float PlayerOnNarrowFlatCheckInputLockDuration; // 0x30
	public readonly float BTFishingMinTIme; // 0x1074
	public readonly float BTFisingMaxTime; // 0x1078
	public readonly uint BluetearsFishingSelfMaxShow; // 0x107C
	public readonly float BTTelportUseTime; // 0x1080
	public readonly uint BluetearsFishingTeammateMaxShow; // 0x1084
	public readonly uint BluetearsFishingEnemyMaxShow; // 0x1088
	public readonly bool BluetearsFishTailShowBySpeed; // 0x108C
	public readonly float BluetearsFishTailShowSpeed; // 0x1090
	public readonly float BluetearsFishDropTime; // 0x1094
	public readonly float BluetearsFishDropStartHeight; // 0x1098
	public readonly float BluetearsFishDropEndHeight; // 0x109C
	public readonly float BluetearsFishDropForwardOffset; // 0x10A0
	public readonly uint BluetearsFishingLoopInteractCount; // 0x10A4
	public readonly bool IsPOIDisplayOn; // 0x10A8
	public readonly bool IsPOIDisplayAnimOn; // 0x10A9
	public readonly float POIDisplayAnimMaxStartDelay; // 0x10AC
	public readonly float POIDisplayAnimStartDelayIntervalMin; // 0x10B0
	public readonly float POIDisplayAnimStartDelayIntervalMax; // 0x10B4
	public readonly int MinimapInfoDuration; // 0x10B8
	public readonly bool IsMinimapInfoShowCoin; // 0x10BC
	public readonly bool IsPOIBlueCircle3DDisplayOn; // 0x10BD
	public readonly bool NinthWeaponAwakeSent; // 0x10BE
	public readonly bool PresetPickOpen; // 0x10BF
	public readonly bool CustomRoomPresetPickOpen; // 0x10C0
	public readonly float BloodmoonGPTotemRespawnVFXTimeSec; // 0x10C4
	public readonly float BloodmoonGPVFXVisibleRangeMeters; // 0x10C8
	public readonly int BloodmoonGPVFXVisibilityCheckTickInterval; // 0x10CC
	public readonly float BloodmoonGPTotemMissionTriggerRadiusMeters; // 0x10D0
	public readonly uint BloodmoonGPRewardBuffID; // 0x10D4
	public readonly int BloodmoonGPMaxWolfHpUiCount; // 0x10D8
	public readonly float HorseJumpHeight; // 0x10DC
	public readonly float ScoutCarCameraFOV; // 0x10E0
	public readonly float ScoutCarJumpHeight; // 0x10E4
	public readonly bool EnableRescueAssist; // 0x10E8
	public readonly float RescueAssistTimeRatio; // 0x10EC
	public readonly bool RescueAssistEnableSkillBonusRatio; // 0x10F0
	public readonly float CarryPositionOffsetYMale; // 0x10F4
	public readonly float CarryPositionOffsetYFemale; // 0x10F8
	public readonly float CarryMeleeFireAngle; // 0x10FC
	public readonly string DamageFontSizeConfig; // 0x1100
	public readonly string NonHeadDamageFontSizeConfig; // 0x1108
	public readonly float PickupProbeScanRadius; // 0x1110
	public readonly float PickupProbeInteractionDistance; // 0x1114
	public readonly float PickupProbePanelCloseDistance; // 0x1118
	public readonly float PickupProbeMapIconVisibleRange; // 0x111C
	public readonly float PickupProbePlacementOutOfPreviewRange; // 0x1120
	public readonly float PickupProbeDisappearVFXTargetYOffset; // 0x1124
	public readonly float PickupProbeDisappearVFXFlyDistance; // 0x1128
	public readonly float PickupProbeDisappearVFXFlyDuration; // 0x112C
	public readonly float PickupProbeDisappearVFXLifetime; // 0x1130
	public readonly float SupplementShopInteractionDistance; // 0x1134
	public readonly string SnowOwlHeightZones; // 0x1138
	public GameModeSetting.SnowOwlHeightZone[] SnowOwlHeightZoneList; // 0x1140

	// Methods

	// RVA: 0x5500890 Offset: 0x5500890 VA: 0x5500890
	public void ParseSnowOwlHeightZones() { }

	// RVA: 0x5500CF0 Offset: 0x5500CF0 VA: 0x5500CF0
	public bool TryGetSnowOwlHeightZoneHeight(float x, float z, out float height) { }

	// RVA: 0x5500DEC Offset: 0x5500DEC VA: 0x5500DEC Slot: 4
	public object Clone() { }

	// RVA: 0x5500E48 Offset: 0x5500E48 VA: 0x5500E48
	public void .ctor() { }

	// RVA: 0x5502B50 Offset: 0x5502B50 VA: 0x5502B50
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SnowOwlHeightZone // TypeDefIndex: 12831
{

	// Fields
	public float MinX; // 0x10
	public float MaxX; // 0x14
	public float MinZ; // 0x18
	public float MaxZ; // 0x1C
	public float Height; // 0x20

	// Methods

	// RVA: 0x59847B0 Offset: 0x59847B0 VA: 0x59847B0
	public void .ctor() { }
}
