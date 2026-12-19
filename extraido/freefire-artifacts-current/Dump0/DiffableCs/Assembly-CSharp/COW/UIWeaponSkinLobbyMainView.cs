// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWeaponSkinLobbyMainView : UIBaseView // TypeDefIndex: 31854
{

	// Fields
	public GameObject ThirdPanelAnchor; // 0x88
	public UIScrollView ThirdScrollView; // 0x90
	public UIEasyList ThirdGrid; // 0x98
	public GameObject ShareUI; // 0xA0
	public UIWidget LeftUI; // 0xA8
	public UIEasyList FirstGrid; // 0xB0
	public UIScrollView SecondScrollView; // 0xB8
	public UIEasyList SecondGrid; // 0xC0
	public GameObject ItemDesc; // 0xC8
	public GameObject DescLevelObj; // 0xD0
	public UIWidget WidgetDescLevelObj; // 0xD8
	public UISprite DescLevelIcon; // 0xE0
	public GameObject ItemName; // 0xE8
	public UILabel itemNameLabel; // 0xF0
	public UITable IconTable; // 0xF8
	public UIWidget WidgetIconTable; // 0x100
	public UIButton weaponskillbtn; // 0x108
	public UIButton IpTagBtn; // 0x110
	public UIButton ShareBtn; // 0x118
	public GameObject propertyContainer; // 0x120
	public GameObject pvpPropertyContainer; // 0x128
	public GameObject pvePropertyContainer; // 0x130
	public UIWidget RightUI; // 0x138
	public UIButton switchbtn; // 0x140
	public GameObject SwitchToGunSpr; // 0x148
	public GameObject SwitchToPersonSpr; // 0x150
	public UIButton zoomBtn; // 0x158
	public UIButton ShowBtn; // 0x160
	public UIButton LevelUpBtn; // 0x168
	public GameObject LevelUpVfx; // 0x170
	public UIWidget PreviewUI; // 0x178
	public Transform notificationContainer; // 0x180
	public GameObject EventTrigger; // 0x188
	public Transform HotFixDownloadPos; // 0x190
	public UILabel NotReadyLabel; // 0x198
	public GameObject MultiSelectNode; // 0x1A0
	public UICheckboxButton MultiCheckButton; // 0x1A8
	public UIButton TipsBtn; // 0x1B0
	public UIWidget MultiSelectGuideNode; // 0x1B8
	public UIButton PokedexBtn; // 0x1C0
	public Transform WeaponProgressBarPos; // 0x1C8
	public GameObject LateSpr1; // 0x1D0
	public GameObject LateSpr2; // 0x1D8
	public UISprite TipsBtnUISprite; // 0x1E0
	public UISprite QualityLine; // 0x1E8
	public UIColor QualitySpot; // 0x1F0
	public UIButton BtnJmpToProficiency; // 0x1F8
	public UISprite SpriteProficiency; // 0x200
	public UIButton BtnJmpToLadderLeaderboard; // 0x208
	public Transform EvoGunKillCount; // 0x210
	public UICheckboxButton SwitchSoundBtn; // 0x218
	public UILabel SwitchSoundBtnLabel; // 0x220
	public UILabel ShowBtnCheckLabel; // 0x228
	public GameObject CheckIcon; // 0x230
	public GameObject UnCheckIcon; // 0x238
	public GameObject Show; // 0x240
	public UIHorizontalBox ChooseBtnGroup; // 0x248
	public GameObject CommonZoomSprite; // 0x250
	public GameObject PrivilegeZoomSprite; // 0x258
	public UITable DescTable; // 0x260
	public Transform ChangeWeaponStatTrans; // 0x268
	public UIButton ChangeWeaponStatIconBtn; // 0x270
	public UISprite ChangeWeaponStatIconSprite; // 0x278
	public UITable PrivilegeIconTable; // 0x280
	public GameObject PrivilegeIconTemp; // 0x288
	public UIButton PveSkinIconBtn; // 0x290
	public UIButton EquipAsPveSkinBtn; // 0x298
	public UILabel PveSkinBtnCheckLabel; // 0x2A0
	public GameObject EquipAsPveSkinBtnSelect; // 0x2A8
	public GameObject EquipAsPveSkinBtnUnSelect; // 0x2B0
	public UILabel DescLevelLabel; // 0x2B8
	public UITable TableTag; // 0x2C0
	public GameObject PropertyChange; // 0x2C8
	public UIButton ButtonPropertyChange; // 0x2D0
	public UIToggleButton FinalShotBtn; // 0x2D8
	public UIToggleButton WeaponSkinBtn; // 0x2E0
	public UIButton WeaponDetailBtn; // 0x2E8
	public UIButton MultiEquipBtn; // 0x2F0
	public UIButton MultiUnequipBtn; // 0x2F8
	public GameObject MultiEquipedBtn; // 0x300
	public GameObject Equip; // 0x308
	public UILabel btnName; // 0x310
	public UIButton equipBtn; // 0x318
	public GameObject CustomBtn; // 0x320
	public UIButton customBtn; // 0x328
	public UISprite customWidget; // 0x330
	public UIGrid btnGroupGrid; // 0x338
	public UIEasyList FinalShotEasyList; // 0x340
	public GameObject FinalShotEquipGo; // 0x348
	public UIButton FinalShotEquipBtn; // 0x350
	public GameObject FinalShotUnEquip; // 0x358
	public GameObject FinalShotEquip; // 0x360
	public UIScrollView FinalShotScrollView; // 0x368
	public UIButton TimeLimitTipBtn; // 0x370
	public UILabel DetailDescription; // 0x378
	public UIToggleButtonGroup ToggleButtonGroup; // 0x380
	public GameObject FinalShotGoto; // 0x388
	public UIButton FinalShotGotoBtn; // 0x390
	public TweenPosition ThirdGridTweenAnim; // 0x398
	public UILabel CustomWeaponName; // 0x3A0
	public GameObject CustomWeapon; // 0x3A8
	public Transform HintGuidePos; // 0x3B0
	public UITable LevelTable; // 0x3B8
	public GameObject LevelUpContainer; // 0x3C0
	public GameObject SingleWeaponSkinBtn; // 0x3C8
	public Transform WishListBtnPos; // 0x3D0
	public GameObject BeforeGuideMask; // 0x3D8
	public UISprite IPTag; // 0x3E0
	public Transform killNotifyContainer; // 0x3E8
	public UISprite LinePlus; // 0x3F0
	public GameObject KillNotifybg; // 0x3F8
	public UIWidget EquipGuideWidget; // 0x400
	public UIWidget WeaponDetaiGuideWidget; // 0x408
	public GameObject WeaponDetaiGuideGameObject; // 0x410
	public UILabel MultiSelectLabel; // 0x418
	public GameObject FinalshotRedTips; // 0x420
	public GameObject FinalShotState; // 0x428
	public UISprite FinalshotStateIcon; // 0x430
	public UIButton FinalshotStateBtn; // 0x438
	public VFXCreateHelper FinalshotHasButUnEquipVFX; // 0x440
	public VFXCreateHelper FinalshotEquipVFX; // 0x448
	public VFXCreateHelper FinalshotChangeTabVFX; // 0x450
	public GameObject FinalShotBtnEnable; // 0x458
	public GameObject FinalShotBtnEnableDisable; // 0x460
	public GameObject FinalShotUnEquipState; // 0x468
	public UILabel FinalShotBtnName; // 0x470
	public UIButton ReplayBtn; // 0x478
	public UIButton SkipAnimMaskBtn; // 0x480
	public UICheckboxButton SickleZoomBtn; // 0x488
	public UILabel SickleZoomLabel; // 0x490
	public UIGrid btnGroup; // 0x498
	public UICheckboxButton SwitchSightBtn; // 0x4A0
	public UILabel SwitchSightBtnLabel; // 0x4A8
	public GameObject SwitchSoundSelectIcon; // 0x4B0
	public GameObject SwitchSoundMeleeSelectIcon; // 0x4B8
	public GameObject SwitchSoundUnSelectIcon; // 0x4C0
	public GameObject SwitchSoundMeleeUnSelectIcon; // 0x4C8

	// Methods

	// RVA: 0x54719A0 Offset: 0x54719A0 VA: 0x54719A0 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x54737A4 Offset: 0x54737A4 VA: 0x54737A4
	public void .ctor() { }

	// RVA: 0x54737AC Offset: 0x54737AC VA: 0x54737AC
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
