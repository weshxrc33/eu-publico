// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCrosshairsView : UIBaseView // TypeDefIndex: 29244
{

	// Fields
	public GameObject AimSprite; // 0x88
	public UISprite NoSightingChargeProgressSprite; // 0x90
	public TweenAlpha NoSightingChargeProgressTween; // 0x98
	public GameObject ChargingVfx; // 0xA0
	public GameObject ChargeMaxVfx; // 0xA8
	public GameObject MedicalAimSprite; // 0xB0
	public UISprite AimClosePosSprite; // 0xB8
	public GameObject HitEnhanced; // 0xC0
	public GameObject IngameHudEnhancedHit; // 0xC8
	public Animation IngameHudEnhancedHitAnimation; // 0xD0
	public GameObject IngameHudEnhancedKill; // 0xD8
	public Animation IngameHudEnhancedKillAnimation; // 0xE0
	public GameObject Hit; // 0xE8
	public GameObject SpriteGunSight; // 0xF0
	public UILabel ChargeRateTxt; // 0xF8
	public UISprite ChargeRate1; // 0x100
	public UISprite ChargeRate2; // 0x108
	public UISprite ChargeRate3; // 0x110
	public GameObject ChargeVFX; // 0x118
	public ParticleSystemRenderer ChargePS; // 0x120
	public GameObject ChargeBurst; // 0x128
	public ParticleSystem ChargeFire; // 0x130
	public UISprite SpriteGunSightCenter; // 0x138
	public UISprite SightCenterLight; // 0x140
	public UISprite SpriteHealingGunSightCenter; // 0x148
	public UISprite HealingGunSightCenterLight; // 0x150
	public UITexture ThermalView; // 0x158
	public UITexture PenetrableView; // 0x160
	public UISprite Sight; // 0x168
	public GameObject GunShield; // 0x170
	public UISprite GunShieldLeft; // 0x178
	public UISprite GunShieldRight; // 0x180
	public ParticleSystem SightFireEffect01; // 0x188
	public ParticleSystem SightFireEffect02; // 0x190
	public TweenAlpha AimBanSprite; // 0x198
	public GameObject FlashHit; // 0x1A0
	public UISprite GrenadeHitProtection; // 0x1A8
	public UISprite Rifle; // 0x1B0
	public UISprite PrecisionRifle; // 0x1B8
	public GameObject Shotgun; // 0x1C0
	public UISprite shotgun01; // 0x1C8
	public UISprite shotgun02; // 0x1D0
	public UISprite shotgun03; // 0x1D8
	public UISprite shotgun04; // 0x1E0
	public UISprite GrenadeGun; // 0x1E8
	public UISprite GrenadeGun01; // 0x1F0
	public UISprite GrenadeGun02; // 0x1F8
	public GameObject MedicalNormal; // 0x200
	public GameObject ChangeBullets; // 0x208
	public UISprite Progressbar; // 0x210
	public UISprite Hand; // 0x218
	public GameObject MedicalNormalScale; // 0x220
	public GameObject MedicalAimingScale; // 0x228
	public UISprite ShotgunPoint; // 0x230
	public UISprite PrecisionRiflePoint; // 0x238
	public UISprite RiflePoint; // 0x240
	public UISprite AimHookUnable; // 0x248
	public UISprite ReloadAimIcon; // 0x250
	public UISprite AimOld; // 0x258
	public UISprite MedicalAimOld; // 0x260
	public GameObject MedicalAimTarget; // 0x268
	public GameObject IngameHudEnhancedKeepingHit; // 0x270
	public Animation IngameHudEnhancedKeepingHitAnimation; // 0x278
	public Transform HighShootArrow; // 0x280
	public UISprite Helmet; // 0x288
	public UISprite H_Level_01; // 0x290
	public UISprite H_Level_02; // 0x298
	public UISprite H_Level_03; // 0x2A0
	public UISprite H_Level_04; // 0x2A8
	public UISprite Vest; // 0x2B0
	public UISprite V_Level_01; // 0x2B8
	public UISprite V_Level_02; // 0x2C0
	public UISprite V_Level_03; // 0x2C8
	public UISprite V_Level_04; // 0x2D0
	public UISprite ShieldIcon; // 0x2D8
	public Transform WeaponBar; // 0x2E0
	public VFXCreateHelper UIFXShieldBreak; // 0x2E8
	public VFXCreateHelper UIFXHelmetBreak; // 0x2F0
	public VFXCreateHelper UIFXVestBreak; // 0x2F8
	public UISprite AirBurstPoint; // 0x300
	public UILabel ReloadTime; // 0x308
	public UITexture TechAttachmentView; // 0x310
	public UISprite TechCrossHair; // 0x318
	public UITexture TechRoundHotscanView; // 0x320
	public Transform SkinSightVFX; // 0x328
	public Transform SkinOpeningSightVFX; // 0x330
	public TweenAlpha HitmarkerTotal; // 0x338
	public GameObject Pellet; // 0x340
	public NewSightHelper NewSightCenterHelper; // 0x348
	public UISprite NewSightCenter; // 0x350
	public GameObject Light; // 0x358
	public GameObject IngameHudEnhancedHeadshot; // 0x360
	public Animation IngameHudEnhancedHeadshotAnimation; // 0x368
	public GameObject IngameHudEnhancedKnockDownHeadShot; // 0x370
	public Animation IngameHudEnhancedKnockDownHeadShotAnimation; // 0x378
	public GameObject IngameHudEnhancedKnockDown; // 0x380
	public Animation IngameHudEnhancedKnockDownAnimation; // 0x388
	public UISprite LockFireProgress; // 0x390
	public UIWidget LockFire; // 0x398
	public UISprite LockFireIcon; // 0x3A0
	public GameObject IcewallPenetrate; // 0x3A8
	public GameObject AimTraceCloseMark; // 0x3B0
	public GameObject LaserSight; // 0x3B8
	public GameObject Recoil; // 0x3C0
	public GameObject RecoilCenter; // 0x3C8
	public Transform RecoilBottom; // 0x3D0
	public Transform RecoilRight; // 0x3D8
	public Transform RecoilUp; // 0x3E0
	public Transform RecoilLeft; // 0x3E8
	public GameObject NewRecoil; // 0x3F0
	public UISprite NewRecoilBottom; // 0x3F8
	public UISprite NewRecoilRight; // 0x400
	public UISprite NewRecoilUp; // 0x408
	public UISprite NewRecoilLeft; // 0x410
	public Transform NewRecoilRoot; // 0x418

	// Methods

	// RVA: 0x51584F4 Offset: 0x51584F4 VA: 0x51584F4 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x5159DF4 Offset: 0x5159DF4 VA: 0x5159DF4
	public void .ctor() { }

	// RVA: 0x5159DFC Offset: 0x5159DFC VA: 0x5159DFC
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
