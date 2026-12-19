// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSkinData : CSVBaseData, IEventContext // TypeDefIndex: 11340
{

	// Fields
	private const byte UmpBooyahDay21WeaponSetId = 16;
	private ResourceID[] m_KatanaSoundResIDs; // 0x10
	public int CollectionWeaponExtIndex; // 0x18
	public Vector3 MaxPosition; // 0x1C
	public Vector3 MaxRotatiton; // 0x28
	public Vector3 MaxScale; // 0x34
	public string FistPreviewSound; // 0x40
	public ResourceID FireSoundMuffler; // 0x48
	public ResourceID previewRes; // 0x4C
	public ResourceID PreviewGrenadeGun; // 0x50
	public ResourceID PreviewShootEffect; // 0x54
	public ResourceID m_PreviewHitEffect; // 0x58
	public ResourceID KnockDownUIFXRes; // 0x5C
	public ResourceID m_IngameHitEffect; // 0x60
	public uint WeaponID; // 0x64
	public ResourceID PrivilegeReloadWeaponMale; // 0x68
	public ResourceID PrivilegeReloadWeaponFemale; // 0x6C
	public ResourceID PrivilegeChangeWeaponMale; // 0x70
	public ResourceID PrivilegeChangeWeaponFemale; // 0x74
	public ResourceID HDIngameReloadFemale; // 0x78
	public ResourceID IngameReloadFemale; // 0x7C
	public ResourceID HDIngameReloadMale; // 0x80
	public ResourceID IngameReloadMale; // 0x84
	public ResourceID HDIngameSwitchGunFemale; // 0x88
	public ResourceID IngameSwitchGunFemale; // 0x8C
	public ResourceID HDIngameSwitchGunMale; // 0x90
	public ResourceID m_PreviewKillEffect; // 0x94
	public uint iID; // 0x98
	public ResourceID SecondFireEffect; // 0x9C
	public ResourceID m_IngameKillEffect; // 0xA0
	public ResourceID inGameRes3P; // 0xA4
	public ResourceID HUDHitEffect; // 0xA8
	public ResourceID inGameRes1P; // 0xAC
	public ResourceID BackRes; // 0xB0
	public ResourceID previewEffectRes; // 0xB4
	public ResourceID IngameSwitchGunMale; // 0xB8
	public ResourceID ParticleRes; // 0xBC
	public ResourceID FireEffect; // 0xC0
	public ResourceID HudKillNotiEmoteRes; // 0xC4
	public ResourceID AnnouncementType; // 0xC8
	public ResourceID PreviewBackRes; // 0xCC
	public ResourceID AceTeamUIFXRes; // 0xD0
	public ResourceID CampIcon; // 0xD4
	public ResourceID SecondFireSound; // 0xD8
	public bool FireSoundOptional; // 0xDC
	public bool IsAnimation; // 0xDD
	public byte FireSoundDistance; // 0xDE
	public byte Announcement; // 0xDF
	public bool IsFireSoundCombo; // 0xE0
	public bool MaxShow; // 0xE1
	public bool IsMeleeFireMultiSound; // 0xE2
	public byte AnimationID; // 0xE3
	public byte LabelID; // 0xE4
	public bool IsSpecialAnim; // 0xE5
	public byte SkinLevel; // 0xE6
	public byte WeaponSet; // 0xE7
	public bool WeaponExecutionAlwaysPlay; // 0xE8
	public bool InGameHitCameraEffectActiveForAllTarget; // 0xE9

	// Properties
	public ResourceID PreviewHitEffect { get; }
	public ResourceID IngameHitEffect { get; }
	public ResourceID PreviewKillEffect { get; }
	public ResourceID IngameKillEffect { get; }
	public bool IsShow { get; }
	public MOANDLNFJLM PreviewHitCameraShake { get; }
	public MOANDLNFJLM InGameHitCameraShake { get; }
	public MOANDLNFJLM InGameHitHeadCameraShake { get; }
	public ResourceID[] KillNotificationSoundArray { get; }
	public ResourceID[] KatanaSoundResIDs { get; }
	public ResourceID KillNotificationUIFXRes { get; }
	public ResourceID SwitchGunResource { get; }
	public ResourceID CrawlSwitchGunResource { get; }
	public ResourceID CrouchSwitchGunResource { get; }
	public ResourceID IngameClipOutSound { get; }
	public ResourceID IngameClipInSound { get; }
	public ResourceID IngameChangeWeaponSound { get; }
	public int WeaponExecutionID { get; }
	public int PrivilegeRight { get; }
	public uint NewMatType { get; }
	public ResourceID FireEffect2 { get; }
	public ResourceID AnnouncementBG { get; }
	public ResourceID IngameReloadEffect { get; }
	public ResourceID PreviewReloadEffectFemale { get; }
	public ResourceID PreviewReloadEffectMale { get; }
	public ResourceID PreviewSpecialSound { get; }
	public ResourceID PreviewNormalSound { get; }
	public ResourceID PreviewFireSound { get; }
	public int KillCountDisplayed { get; }
	public ResourceID PreviewMeleeRunEffect { get; }
	public ResourceID InGameWeaponEffect { get; }
	public ResourceID PreviewGunTraceEffect { get; }
	public ResourceID IngameGunTraceEffect { get; }
	public ResourceID inGameRes3PSecond { get; }
	public ResourceID AceSound { get; }
	public ResourceID PreviewFemaleMeleeRunAnim { get; }
	public ResourceID PreviewMaleMeleeRunAnim { get; }
	public ResourceID PreviewSwitchGunFemale { get; }
	public ResourceID FistPreviewSoundResID { get; }
	public ResourceID FireSound { get; }
	public ResourceID inGameRes1PSecond { get; }
	public ResourceID BackResSecond { get; }
	public ResourceID FireEffect3 { get; }
	public ResourceID ParticleResSecond { get; }
	public ResourceID PreviewSwitchGunMale { get; }
	public bool ShowFullAnim { get; }
	public bool IsNamed { get; }
	public bool IsPVE_WeaponSkin { get; }
	public bool PowerSwitch { get; set; }
	public bool BuffSwitch { get; set; }
	public bool FistRightZScaleInverse { get; }
	public bool FistUseForeArm { get; }
	public bool IsDoubleWeapon { get; }
	public bool IsDoubleFISTWeapon { get; }
	public bool HideGunWhenReload { get; }
	public bool IceWallRandomVFX { get; }

	// Methods

	// RVA: 0x4520134 Offset: 0x4520134 VA: 0x4520134
	public ResourceID get_PreviewHitEffect() { }

	// RVA: 0x452033C Offset: 0x452033C VA: 0x452033C
	public ResourceID get_IngameHitEffect() { }

	// RVA: 0x45203F4 Offset: 0x45203F4 VA: 0x45203F4
	public ResourceID get_PreviewKillEffect() { }

	// RVA: 0x45204AC Offset: 0x45204AC VA: 0x45204AC
	public ResourceID get_IngameKillEffect() { }

	// RVA: 0x45201EC Offset: 0x45201EC VA: 0x45201EC
	private ResourceID ResolveIndiaNoBloodEffect(ResourceID resourceId, ResourceID normalResourceId, ResourceID indiaResourceId) { }

	// RVA: 0x4520564 Offset: 0x4520564 VA: 0x4520564
	public bool get_IsShow() { }

	// RVA: 0x4520644 Offset: 0x4520644 VA: 0x4520644
	public MOANDLNFJLM get_PreviewHitCameraShake() { }

	// RVA: 0x4520754 Offset: 0x4520754 VA: 0x4520754
	public MOANDLNFJLM get_InGameHitCameraShake() { }

	// RVA: 0x4520864 Offset: 0x4520864 VA: 0x4520864
	public MOANDLNFJLM get_InGameHitHeadCameraShake() { }

	// RVA: 0x4520974 Offset: 0x4520974 VA: 0x4520974
	public ResourceID[] get_KillNotificationSoundArray() { }

	// RVA: 0x4520A34 Offset: 0x4520A34 VA: 0x4520A34
	public ResourceID[] get_KatanaSoundResIDs() { }

	// RVA: 0x4520CD0 Offset: 0x4520CD0 VA: 0x4520CD0
	public ResourceID get_KillNotificationUIFXRes() { }

	// RVA: 0x4520DE0 Offset: 0x4520DE0 VA: 0x4520DE0
	public ResourceID get_SwitchGunResource() { }

	// RVA: 0x4520EF0 Offset: 0x4520EF0 VA: 0x4520EF0
	public ResourceID get_CrawlSwitchGunResource() { }

	// RVA: 0x4521000 Offset: 0x4521000 VA: 0x4521000
	public ResourceID get_CrouchSwitchGunResource() { }

	// RVA: 0x4521110 Offset: 0x4521110 VA: 0x4521110
	public ResourceID get_IngameClipOutSound() { }

	// RVA: 0x4521220 Offset: 0x4521220 VA: 0x4521220
	public ResourceID get_IngameClipInSound() { }

	// RVA: 0x4521330 Offset: 0x4521330 VA: 0x4521330
	public ResourceID get_IngameChangeWeaponSound() { }

	// RVA: 0x4521440 Offset: 0x4521440 VA: 0x4521440
	public int get_WeaponExecutionID() { }

	// RVA: 0x45214F8 Offset: 0x45214F8 VA: 0x45214F8
	public int get_PrivilegeRight() { }

	// RVA: 0x45215B0 Offset: 0x45215B0 VA: 0x45215B0
	public uint get_NewMatType() { }

	// RVA: 0x4521668 Offset: 0x4521668 VA: 0x4521668
	public ResourceID get_FireEffect2() { }

	// RVA: 0x4521778 Offset: 0x4521778 VA: 0x4521778
	public ResourceID get_AnnouncementBG() { }

	// RVA: 0x4521888 Offset: 0x4521888 VA: 0x4521888
	public ResourceID get_IngameReloadEffect() { }

	// RVA: 0x4521998 Offset: 0x4521998 VA: 0x4521998
	public ResourceID get_PreviewReloadEffectFemale() { }

	// RVA: 0x4521AA8 Offset: 0x4521AA8 VA: 0x4521AA8
	public ResourceID get_PreviewReloadEffectMale() { }

	// RVA: 0x4521BB8 Offset: 0x4521BB8 VA: 0x4521BB8
	public ResourceID get_PreviewSpecialSound() { }

	// RVA: 0x4521CC8 Offset: 0x4521CC8 VA: 0x4521CC8
	public ResourceID get_PreviewNormalSound() { }

	// RVA: 0x4521DD8 Offset: 0x4521DD8 VA: 0x4521DD8
	public ResourceID get_PreviewFireSound() { }

	// RVA: 0x4521EE8 Offset: 0x4521EE8 VA: 0x4521EE8
	public int get_KillCountDisplayed() { }

	// RVA: 0x4521FA0 Offset: 0x4521FA0 VA: 0x4521FA0
	public ResourceID get_PreviewMeleeRunEffect() { }

	// RVA: 0x45220B0 Offset: 0x45220B0 VA: 0x45220B0
	public ResourceID get_InGameWeaponEffect() { }

	// RVA: 0x45221C0 Offset: 0x45221C0 VA: 0x45221C0
	public ResourceID get_PreviewGunTraceEffect() { }

	// RVA: 0x45222D0 Offset: 0x45222D0 VA: 0x45222D0
	public ResourceID get_IngameGunTraceEffect() { }

	// RVA: 0x45223E0 Offset: 0x45223E0 VA: 0x45223E0
	public ResourceID get_inGameRes3PSecond() { }

	// RVA: 0x45224F0 Offset: 0x45224F0 VA: 0x45224F0
	public ResourceID get_AceSound() { }

	// RVA: 0x4522600 Offset: 0x4522600 VA: 0x4522600
	public ResourceID get_PreviewFemaleMeleeRunAnim() { }

	// RVA: 0x4522710 Offset: 0x4522710 VA: 0x4522710
	public ResourceID get_PreviewMaleMeleeRunAnim() { }

	// RVA: 0x4522820 Offset: 0x4522820 VA: 0x4522820
	public ResourceID get_PreviewSwitchGunFemale() { }

	// RVA: 0x4522930 Offset: 0x4522930 VA: 0x4522930
	public ResourceID get_FistPreviewSoundResID() { }

	// RVA: 0x4522A90 Offset: 0x4522A90 VA: 0x4522A90
	public ResourceID get_FireSound() { }

	// RVA: 0x4522BA0 Offset: 0x4522BA0 VA: 0x4522BA0
	public ResourceID get_inGameRes1PSecond() { }

	// RVA: 0x4522CB0 Offset: 0x4522CB0 VA: 0x4522CB0
	public ResourceID get_BackResSecond() { }

	// RVA: 0x4522DC0 Offset: 0x4522DC0 VA: 0x4522DC0
	public ResourceID get_FireEffect3() { }

	// RVA: 0x4522ED0 Offset: 0x4522ED0 VA: 0x4522ED0
	public ResourceID get_ParticleResSecond() { }

	// RVA: 0x4522FE0 Offset: 0x4522FE0 VA: 0x4522FE0
	public ResourceID get_PreviewSwitchGunMale() { }

	// RVA: 0x45230F0 Offset: 0x45230F0 VA: 0x45230F0
	public bool get_ShowFullAnim() { }

	// RVA: 0x45231C4 Offset: 0x45231C4 VA: 0x45231C4
	public bool get_IsNamed() { }

	// RVA: 0x4523298 Offset: 0x4523298 VA: 0x4523298
	public bool get_IsPVE_WeaponSkin() { }

	// RVA: 0x452336C Offset: 0x452336C VA: 0x452336C
	public bool get_PowerSwitch() { }

	// RVA: 0x4523440 Offset: 0x4523440 VA: 0x4523440
	public void set_PowerSwitch(bool value) { }

	// RVA: 0x452350C Offset: 0x452350C VA: 0x452350C
	public bool get_BuffSwitch() { }

	// RVA: 0x45235E0 Offset: 0x45235E0 VA: 0x45235E0
	public void set_BuffSwitch(bool value) { }

	// RVA: 0x45236AC Offset: 0x45236AC VA: 0x45236AC
	public bool get_FistRightZScaleInverse() { }

	// RVA: 0x4523780 Offset: 0x4523780 VA: 0x4523780
	public bool get_FistUseForeArm() { }

	// RVA: 0x4523854 Offset: 0x4523854 VA: 0x4523854
	public bool get_IsDoubleWeapon() { }

	// RVA: 0x4523928 Offset: 0x4523928 VA: 0x4523928
	public bool get_IsDoubleFISTWeapon() { }

	// RVA: 0x45239FC Offset: 0x45239FC VA: 0x45239FC
	public bool get_HideGunWhenReload() { }

	// RVA: 0x4523AD0 Offset: 0x4523AD0 VA: 0x4523AD0
	public bool get_IceWallRandomVFX() { }

	// RVA: 0x4523BA4 Offset: 0x4523BA4 VA: 0x4523BA4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4523C00 Offset: 0x4523C00 VA: 0x4523C00
	public bool IsEvoGunAnnounceBgAvailable() { }

	// RVA: 0x4523D00 Offset: 0x4523D00 VA: 0x4523D00 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4524488 Offset: 0x4524488 VA: 0x4524488
	public void .ctor() { }

	// RVA: 0x4524520 Offset: 0x4524520 VA: 0x4524520
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x452456C Offset: 0x452456C VA: 0x452456C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
