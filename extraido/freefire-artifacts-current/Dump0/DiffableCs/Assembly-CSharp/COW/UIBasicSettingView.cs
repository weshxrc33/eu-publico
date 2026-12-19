// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBasicSettingView : UIBaseView // TypeDefIndex: 28053
{

	// Fields
	public UIButton Resotre; // 0x88
	public UIButton BtnDeleteAccount; // 0x90
	public UIButton ServiceLinkBtn; // 0x98
	public UIButton BtnPrivacyPolicy; // 0xA0
	public UIButton BtnTermsOfService; // 0xA8
	public UIScrollView SettingScrollView; // 0xB0
	public UITable Table; // 0xB8
	public GameObject Account; // 0xC0
	public UILabel BindLabel; // 0xC8
	public UISprite BindIcon; // 0xD0
	public GameObject NotBindLabel; // 0xD8
	public GameObject SecondaryContainer; // 0xE0
	public UIButton AccountTipBtn; // 0xE8
	public UIGrid AccountBtnCenter; // 0xF0
	public UIButton LanPopMenuBtn; // 0xF8
	public UISprite LanMenuWidget; // 0x100
	public UISprite SelectedLan; // 0x108
	public GameObject CanClickHL; // 0x110
	public UIButton SyncSettingTip; // 0x118
	public UIButton BtnUpload; // 0x120
	public UIButton BtnDownload; // 0x128
	public GameObject WebViewWidget; // 0x130
	public UIButton BtnWebViewClearCache; // 0x138
	public GameObject NetworkReportWidget; // 0x140
	public UIButton BtnSendReport; // 0x148
	public GameObject ReportingWidget; // 0x150
	public UILabel ReportLabel; // 0x158
	public GameObject ReportCircle; // 0x160
	public UIButton NetworkReportTip; // 0x168
	public GameObject AntiAddictSettingWidget; // 0x170
	public UIToggleButton ToggleChild1; // 0x178
	public UILabel ToggleChild1SelectLabel; // 0x180
	public UILabel ToggleChild1UnselectLabel; // 0x188
	public UIToggleButton ToggleAdult1; // 0x190
	public UILabel ToggleAdult1SelectLabel; // 0x198
	public UILabel ToggleAdult1UnselectLabel; // 0x1A0
	public Transform AccountRestoreContainer; // 0x1A8
	public GameObject BugReportWidget; // 0x1B0
	public UIButton BtnBugReport; // 0x1B8
	public UIButton BtnGooglePlaySync; // 0x1C0
	public UILabel BtnGooglePlaySyncLabel; // 0x1C8
	public GameObject DebugUploadWidget; // 0x1D0
	public UIButton BtnDebugUpload; // 0x1D8
	public GameObject AntiAddictSecond; // 0x1E0
	public UILabel BindPhoneNumber; // 0x1E8
	public UIButton BtnRebindPhone; // 0x1F0
	public UIButton BtnAgeGroupCannotChange; // 0x1F8
	public UIButton BtnCannotRebindPhone; // 0x200
	public UIButton BtnAgeGroupChildWithVerify; // 0x208
	public UIButton BtnAgeGroupAdultWithVerify; // 0x210
	public UILabel BindPhoneCDText; // 0x218
	public UICountDownLabel BindPhoneCD; // 0x220
	public UIToggleButtonGroup AgeGroup; // 0x228
	public Transform GiftTips; // 0x230
	public UIButton BindAccountBtn; // 0x238
	public UIButton LoginHistoryBtn; // 0x240
	public UIButton AccountManagementBtn; // 0x248
	public UIButton SecurityCenterBtn; // 0x250
	public GameObject ThirdContainer; // 0x258
	public GameObject NotBindState; // 0x260
	public GameObject BindState; // 0x268
	public GameObject BindCoolDownState; // 0x270
	public UISprite PhoneOrMailSprite; // 0x278
	public UILabel PhoneOrMailLabel; // 0x280
	public UILabel CoolDownLabel; // 0x288
	public UICountDownLabel CoolDownLabelComp; // 0x290
	public UIButton CoolDownTip; // 0x298
	public GameObject NotBindRightState; // 0x2A0
	public UIButton AccountBindBtn; // 0x2A8
	public GameObject BindwithCoolDownRightState; // 0x2B0
	public GameObject BindWithNDayRightState; // 0x2B8
	public GameObject BindRightState; // 0x2C0
	public UIButton AccountCancelBindBtn; // 0x2C8
	public UILabel NDayChangeLabel; // 0x2D0
	public UIButton AccountReBindBtn; // 0x2D8
	public UIButton AccountUnBindBtn; // 0x2E0
	public GameObject SecurityLevelContainer; // 0x2E8
	public UISprite SecurityLevelFirstSprite; // 0x2F0
	public UISprite SecurityLevelSecondSprite; // 0x2F8
	public UISprite SecurityLevelThirdSprite; // 0x300
	public UIButton SecurityLevelTip; // 0x308
	public UILabel SyncFailedLabel; // 0x310
	public UIButton BtnDMAPolicy; // 0x318
	public UILabel BtnDMAPolicyLabel; // 0x320
	public UILabel ThirdStateLabel; // 0x328
	public Transform PrivateSetting; // 0x330
	public Transform NetWork; // 0x338
	public Transform AutoUploadSwitch; // 0x340
	public UIGrid Grid; // 0x348
	public UILabel LocalSettingPendingSyncLabel; // 0x350
	public GameObject AutoUploadSwitchPos; // 0x358
	public GameObject SyncSuccessLabel; // 0x360
	public UILabel OTPNotBindLabel; // 0x368
	public Animation recommendIcon; // 0x370
	public UILabel BRAgeVerifyLabel; // 0x378
	public UIButton BRAgeVerifyBtn; // 0x380
	public UISprite BRAgeVerifyBtnSprite; // 0x388
	public GameObject FourthContainer; // 0x390
	public UILabel BRAgeVerifyStateLabel; // 0x398
	public UICountDownLabel BRAgeVerifyCDLabel; // 0x3A0
	public UIButton BRAgeVerifyCDTipsBtn; // 0x3A8
	public GameObject BRAgeVerifyCDContainer; // 0x3B0
	public UIButton MinorBindBtn; // 0x3B8
	public UIButton MinorCancelBindBtn; // 0x3C0
	public GameObject AntiAddictionBRAdultContainer; // 0x3C8
	public UIButton MinorBindRequestBtn; // 0x3D0
	public UIButton AdultManagementBtn; // 0x3D8
	public GameObject AntiAddictionBRMinorContainer; // 0x3E0
	public UILabel AccountIdLabel; // 0x3E8
	public GameObject headbtn; // 0x3F0
	public UILabel NameLabel; // 0x3F8
	public UIEffectSprite HeadSprite; // 0x400
	public GameObject HeadContainer; // 0x408
	public GameObject EmptyContainer; // 0x410
	public UILabel EmptyNoticeLabel; // 0x418
	public UIButton MinorUnBindBtn; // 0x420
	public UIButton MinorCancelUnBindBtn; // 0x428
	public UILabel UnbindCoolDownLabel; // 0x430
	public UILabel LeftTimeLabel; // 0x438
	public Transform MinorBindRequestRedTipsContainer; // 0x440
	public GameObject SyncSettingRedTipContainer; // 0x448
	public GameObject BrowserCacheRedTipContainer; // 0x450
	public UIButton SyncSettingBtn; // 0x458
	public UIButton BrowserCacheSettingBtn; // 0x460
	public UIEffectSprite BannerBg; // 0x468
	public Transform BRAgeVerifyRedTipsContainer; // 0x470
	public GameObject AdultManagementContainer; // 0x478
	public UIButton BRChangeBindBtn; // 0x480
	public GameObject AntiAddictionTRContainer; // 0x488
	public GameObject TRMinorLeftTimeContainer; // 0x490
	public UILabel TRLeftTimeLabel; // 0x498
	public UILabel ParentEmailLabel; // 0x4A0
	public GameObject NotBoundLabel; // 0x4A8
	public UIButton TRMinorUnBindBtn; // 0x4B0
	public UIButton TRMinorCancelUnBindBtn; // 0x4B8
	public UIButton TRMinorrWebLinkBtn; // 0x4C0
	public UIButton TRMinorBindLinkBtn; // 0x4C8
	public UILabel TRUnboundCoolDownCDLable; // 0x4D0
	public UITable AntiAddictionTRContainerTable; // 0x4D8
	public GameObject TRMinorBindContainer; // 0x4E0
	public UITable AccountTable; // 0x4E8
	public UITable AntiAddictionBRContainerTable; // 0x4F0
	public GameObject MinorBindContainer; // 0x4F8
	public GameObject MinorLeftTimeContainer; // 0x500

	// Methods

	// RVA: 0x4FEEE24 Offset: 0x4FEEE24 VA: 0x4FEEE24 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x4FF0D3C Offset: 0x4FF0D3C VA: 0x4FF0D3C
	public void .ctor() { }

	// RVA: 0x4FF0D44 Offset: 0x4FF0D44 VA: 0x4FF0D44
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
