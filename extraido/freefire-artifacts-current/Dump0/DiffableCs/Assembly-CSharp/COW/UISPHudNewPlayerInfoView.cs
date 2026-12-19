// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISPHudNewPlayerInfoView : UIBaseView // TypeDefIndex: 31499
{

	// Fields
	public GameObject EPNode; // 0x88
	public UISprite EPBarFG; // 0x90
	public UILabel LabelHP; // 0x98
	public UISprite HPBarFG; // 0xA0
	public UILabel Name; // 0xA8
	public UISprite SpriteHelmet; // 0xB0
	public UISprite FilledHelmet; // 0xB8
	public UISprite FilledHelmetEnhanced; // 0xC0
	public UISprite SpriteHelmetLevel; // 0xC8
	public UISprite SpriteArmor; // 0xD0
	public UISprite Filled; // 0xD8
	public UISprite FilledEnhanced; // 0xE0
	public UISprite SpriteArmorLevel; // 0xE8
	public UILabel MedkitCount; // 0xF0
	public UILabel IceWallCount; // 0xF8
	public UISprite ItemIcon; // 0x100
	public UILabel ItemCount; // 0x108
	public UILabel Kill; // 0x110
	public UISprite WeaponIcon1; // 0x118
	public TweenAlpha WeaponIconTweenEffect; // 0x120
	public Transform LeftAnchor; // 0x128
	public UIGrid Skills; // 0x130
	public UISPHudSkillItemView SkillTemplate; // 0x138
	public UILabel Nation; // 0x140
	public UISprite NationBg; // 0x148
	public UISPHudCustomHud CustomNationBg; // 0x150
	public UILabel TokenNum; // 0x158
	public GameObject ActiveSkill; // 0x160
	public UISprite SkillIcon; // 0x168
	public UISprite CDProgress; // 0x170
	public GameObject Token; // 0x178
	public GameObject CDMask; // 0x180
	public UISprite TakeEffectProgress; // 0x188
	public UISprite DisableProgress; // 0x190
	public UISprite highLightSprite; // 0x198
	public Transform FsHypeNode; // 0x1A0
	public Transform GoldEffect1; // 0x1A8
	public Transform Weapon1SpriteGoldPlus; // 0x1B0
	public Transform Weapon1SpriteRedPlus; // 0x1B8
	public GameObject Weapon1GoGradeLv1; // 0x1C0
	public GameObject Weapon1GoGradeLv2; // 0x1C8
	public GameObject Weapon1GoGradeLv3; // 0x1D0
	public GameObject Weapon1x; // 0x1D8
	public GameObject Weapon1y; // 0x1E0
	public GameObject Weapon1z; // 0x1E8
	public UISprite CharacterIcon; // 0x1F0
	public UISPHudSkillItemView CharacterTemplate; // 0x1F8
	public VFXCreateHelper VFXPlayerSkillPersonaEPUp; // 0x200
	public VFXCreateHelper VFXPlayerSkillPersonaEPDown; // 0x208
	public GameObject SPNode; // 0x210
	public GameObject SPItemList; // 0x218
	public UIHudPlayerSPItem SPItem; // 0x220
	public UISprite MiddleContainerBG; // 0x228
	public GameObject Top; // 0x230
	public UISprite iceWallIcon; // 0x238
	public UISprite spriteMedkit; // 0x240
	public GameObject ActiveSkill2; // 0x248
	public UISprite CharacterIcon2; // 0x250
	public UISprite SkillIcon2; // 0x258
	public GameObject CDMask2; // 0x260
	public UISprite TakeEffectProgress2; // 0x268
	public UISprite DisableProgress2; // 0x270
	public UISprite highLightSprite2; // 0x278
	public UISprite CDProgress2; // 0x280
	public GameObject TechDeviceSlot; // 0x288
	public UISprite TechDeviceSlotIcon; // 0x290
	public UIGrid ActiveSkillGrid; // 0x298
	public GameObject HelmetArmorBG; // 0x2A0
	public UITexture CustomHelmetArmorBG; // 0x2A8
	public GameObject Weapon1BG; // 0x2B0
	public UITexture CustomWeapon1BG; // 0x2B8
	public UILabel killtitle; // 0x2C0
	public UISprite NameBG; // 0x2C8
	public GameObject RoleNode; // 0x2D0
	public UISprite RoleIcon; // 0x2D8
	public UILabel RoleName; // 0x2E0
	public UISprite RoleBG; // 0x2E8
	public UISPHudCustomHud CustomRoleBG; // 0x2F0
	public GameObject MiddleContainer; // 0x2F8
	public GameObject RightContainer; // 0x300
	public UISprite Weapon1ReinfrocedBG; // 0x308
	public GameObject Weapon1AwakenIcon; // 0x310
	public Transform Weapon1SpriteAwaken; // 0x318
	public Transform Weapon1SpriteGold; // 0x320
	public Transform Weapon1SpriteRed; // 0x328
	public UISPHudSkillItemView LoadoutTemplate; // 0x330
	public UIGrid BuffGrid; // 0x338
	public UISPHudBuffItemView BuffTemplate; // 0x340
	public Transform UpgradeGemGetPos; // 0x348
	public GameObject Crystal; // 0x350
	public UISprite SpriteCrystalLevel; // 0x358
	public UIGrid DeBuffGrid; // 0x360
	public UILabel ActiveSkillAvailableLabel; // 0x368
	public UILabel ActiveSkillAvailableLabel2; // 0x370
	public GameObject Unusable; // 0x378
	public GameObject Unusable2; // 0x380
	public UISprite HPDamage; // 0x388
	public InGameHPDamageEffect HPDamageEffect; // 0x390
	public GameObject HUDEffectAnimator; // 0x398
	public GameObject NewDamageEffect; // 0x3A0
	public GameObject NewHealthEffect; // 0x3A8
	public UISprite MedKitBar; // 0x3B0
	public UILabel CurBulletCount1; // 0x3B8
	public UILabel LeftCount1; // 0x3C0
	public UISprite Weapon2ReinfrocedBG; // 0x3C8
	public UISprite WeaponIcon2; // 0x3D0
	public Transform GoldEffect2; // 0x3D8
	public Transform Weapon2SpriteGoldPlus; // 0x3E0
	public Transform Weapon2SpriteRedPlus; // 0x3E8
	public Transform Weapon2SpriteAwaken; // 0x3F0
	public Transform Weapon2SpriteGold; // 0x3F8
	public Transform Weapon2SpriteRed; // 0x400
	public GameObject Weapon2GoGradeLv1; // 0x408
	public GameObject Weapon2GoGradeLv2; // 0x410
	public GameObject Weapon2GoGradeLv3; // 0x418
	public GameObject Weapon2x; // 0x420
	public GameObject Weapon2y; // 0x428
	public GameObject Weapon2z; // 0x430
	public GameObject Weapon2AwakenIcon; // 0x438
	public GameObject Weapon2BG; // 0x440
	public UITexture CustomWeapon2BG; // 0x448
	public UISprite dragonItemIcon; // 0x450
	public UILabel dragonItemCount; // 0x458
	public UISprite corrodeItemIcon; // 0x460
	public UILabel corrodeItemCount; // 0x468
	public UISprite spriteSuperMedkit; // 0x470
	public UILabel SuperMedkitCount; // 0x478
	public UISprite spriteInhaler; // 0x480
	public UILabel inHalerCount; // 0x488
	public UISprite spritePed; // 0x490
	public UILabel PedCount; // 0x498
	public GameObject DisableIcon2; // 0x4A0
	public GameObject DisableIcon; // 0x4A8
	public GameObject ItemBG01; // 0x4B0
	public GameObject ItemBG02; // 0x4B8
	public UITexture CustomBG01; // 0x4C0
	public UITexture CustomBG02; // 0x4C8
	public UILabel CurBulletCount1ForPercent; // 0x4D0

	// Methods

	// RVA: 0x5417678 Offset: 0x5417678 VA: 0x5417678 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x54193D8 Offset: 0x54193D8 VA: 0x54193D8
	public void .ctor() { }

	// RVA: 0x54193E0 Offset: 0x54193E0 VA: 0x54193E0
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
