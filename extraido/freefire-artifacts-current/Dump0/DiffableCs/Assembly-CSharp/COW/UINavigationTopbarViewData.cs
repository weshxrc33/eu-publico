// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINavigationTopbarViewData // TypeDefIndex: 22794
{

	// Fields
	private bool show; // 0x10
	public bool Binding; // 0x11
	public Action<UINavigationTopbarViewData.PropertyChangeName> PropertyChanged; // 0x18
	public Action NaviPageReposition; // 0x20
	public Action<ResourceID, ResourceID, string> UpdateGotoBtnShow; // 0x28
	internal Action<UINavigationTopbarViewData.GotoTokenDetailData> AddGotoTokenWithDetail; // 0x30
	internal UINavigationTopbarViewData.AddTopBarPageEntry AddGotoPageEntry; // 0x38
	internal Action<bool> CloseAllGotoToken; // 0x40
	internal Action<int, bool, bool> SetGotoTokenState; // 0x48
	internal Func<int, UITopButtonGotoTokenController> GetGotoTokenByIndex; // 0x50
	internal Func<UIWidget> GetGachaCouponGuideWidget; // 0x58
	internal Func<UIWidget> GetGachaCouponIconsWidget; // 0x60
	internal Func<UIButton> GetGachaCouponButton; // 0x68
	public UINavigationTopbarViewData.UpdateTokenByIndexDelegate UpdateTokenByIndex; // 0x70
	public UINavigationTopbarViewData.UpdateGachaCouponDelegate UpdateGachaCoupon; // 0x78
	public UINavigationTopbarViewData.UpdateDrawShopCouponDelegate UpdateDrawShopCoupon; // 0x80
	public Dictionary<int, UINavigationTopbarViewData.GotoTokenData> GotoTokenDataMap; // 0x88
	internal List<UINavigationTopbarViewData.GotoTokenDetailData> GotoTokenDetailDataList; // 0x90
	internal List<bool> GotoTokenStateList; // 0x98
	public Func<Type, UIBaseController> AddCustomControl; // 0xA0
	public Action<bool> OnlyShowRightBtnGroupVisible; // 0xA8
	private bool showChatBtn; // 0xB0
	private bool showNaviPage; // 0xB1
	private string title; // 0xB8
	private bool title_effect; // 0xC0
	private BadgeInfoLobby badgeInfo; // 0xC8
	private bool showProfile; // 0xD0
	private bool showCoins; // 0xD1
	private bool showOptionalDownload; // 0xD2
	private bool showClanTopBar; // 0xD3
	private bool showLobbySwitchBtn; // 0xD4
	private bool showButtonGroup; // 0xD5
	private bool profileHeadClick; // 0xD6
	private bool buttonGroupHelp; // 0xD7
	public bool ButtonGroupViewStateRoot; // 0xD8
	public bool ButtonGroupSetting; // 0xD9
	private bool buttonGroupToken1; // 0xDA
	private bool buttonGroupToken2; // 0xDB
	private bool buttonGroupGachaCoupons; // 0xDC
	private ulong changeProfile; // 0xE0
	public bool ButtonGroupGoto; // 0xE8
	public ResourceID ButtonGroupGotoSpriteId; // 0xEC
	public ResourceID ButtonGroupGotoTagId; // 0xF0
	public string ButtonGroupGotoLabel; // 0xF8
	public bool OnlyShowButtonGroup; // 0x100
	public EClanTopBarShowState ClanTopBarShowState; // 0x104
	private ResourceID m_CloseButtonSpriteID; // 0x108
	private string m_LeaveButtonSoundID; // 0x110
	private bool m_CloseButtonBGActive; // 0x118
	private bool m_CanShowPrimeTips; // 0x119

	// Properties
	public bool Show { get; set; }
	public bool ShowChatBtn { get; set; }
	public bool ShowNaviPage { get; set; }
	public string Title { get; set; }
	public bool TitleEffect { get; set; }
	public BadgeInfoLobby BadgeInfo { get; set; }
	public bool ShowProfile { get; set; }
	public bool ShowCoins { get; set; }
	public bool ShowOptionalDownload { get; set; }
	public bool ShowClanTopBar { get; set; }
	public bool ShowLobbySwitchBtn { get; set; }
	public bool ShowButtonGroup { get; set; }
	public bool ProfileHeadClick { get; set; }
	public bool ButtonGroupHelp { get; set; }
	public bool ButtonGroupToken1 { get; set; }
	public bool ButtonGroupToken2 { get; set; }
	public bool ButtonGroupGachaCoupons { get; set; }
	public ulong ChangeProfile { get; set; }
	public ResourceID CloseButtonSpriteID { get; set; }
	public string LeaveButtonSoundID { get; set; }
	public bool CloseButtonBGActive { get; set; }
	public bool CanShowPrimeTips { get; set; }

	// Methods

	// RVA: 0x3C5D26C Offset: 0x3C5D26C VA: 0x3C5D26C
	public bool get_Show() { }

	// RVA: 0x3C59788 Offset: 0x3C59788 VA: 0x3C59788
	public void set_Show(bool value) { }

	// RVA: 0x3C60D60 Offset: 0x3C60D60 VA: 0x3C60D60
	public bool get_ShowChatBtn() { }

	// RVA: 0x3C58B40 Offset: 0x3C58B40 VA: 0x3C58B40
	public void set_ShowChatBtn(bool value) { }

	// RVA: 0x3C61818 Offset: 0x3C61818 VA: 0x3C61818
	public bool get_ShowNaviPage() { }

	// RVA: 0x3C62524 Offset: 0x3C62524 VA: 0x3C62524
	public void set_ShowNaviPage(bool value) { }

	// RVA: 0x3C60520 Offset: 0x3C60520 VA: 0x3C60520
	public string get_Title() { }

	// RVA: 0x3C59890 Offset: 0x3C59890 VA: 0x3C59890
	public void set_Title(string value) { }

	// RVA: 0x3C60578 Offset: 0x3C60578 VA: 0x3C60578
	public bool get_TitleEffect() { }

	// RVA: 0x3C59988 Offset: 0x3C59988 VA: 0x3C59988
	public void set_TitleEffect(bool value) { }

	// RVA: 0x3C605D0 Offset: 0x3C605D0 VA: 0x3C605D0
	public BadgeInfoLobby get_BadgeInfo() { }

	// RVA: 0x3C59920 Offset: 0x3C59920 VA: 0x3C59920
	public void set_BadgeInfo(BadgeInfoLobby value) { }

	// RVA: 0x3C60B2C Offset: 0x3C60B2C VA: 0x3C60B2C
	public bool get_ShowProfile() { }

	// RVA: 0x3C625A8 Offset: 0x3C625A8 VA: 0x3C625A8
	public void set_ShowProfile(bool value) { }

	// RVA: 0x3C60CB0 Offset: 0x3C60CB0 VA: 0x3C60CB0
	public bool get_ShowCoins() { }

	// RVA: 0x3C6262C Offset: 0x3C6262C VA: 0x3C6262C
	public void set_ShowCoins(bool value) { }

	// RVA: 0x3C60DB8 Offset: 0x3C60DB8 VA: 0x3C60DB8
	public bool get_ShowOptionalDownload() { }

	// RVA: 0x3C5980C Offset: 0x3C5980C VA: 0x3C5980C
	public void set_ShowOptionalDownload(bool value) { }

	// RVA: 0x3C60E10 Offset: 0x3C60E10 VA: 0x3C60E10
	public bool get_ShowClanTopBar() { }

	// RVA: 0x3C59A0C Offset: 0x3C59A0C VA: 0x3C59A0C
	public void set_ShowClanTopBar(bool value) { }

	// RVA: 0x3C60E68 Offset: 0x3C60E68 VA: 0x3C60E68
	public bool get_ShowLobbySwitchBtn() { }

	// RVA: 0x3C59A90 Offset: 0x3C59A90 VA: 0x3C59A90
	public void set_ShowLobbySwitchBtn(bool value) { }

	// RVA: 0x3C60D08 Offset: 0x3C60D08 VA: 0x3C60D08
	public bool get_ShowButtonGroup() { }

	// RVA: 0x3C626B0 Offset: 0x3C626B0 VA: 0x3C626B0
	public void set_ShowButtonGroup(bool value) { }

	// RVA: 0x3C60680 Offset: 0x3C60680 VA: 0x3C60680
	public bool get_ProfileHeadClick() { }

	// RVA: 0x3C62734 Offset: 0x3C62734 VA: 0x3C62734
	public void set_ProfileHeadClick(bool value) { }

	// RVA: 0x3C606D8 Offset: 0x3C606D8 VA: 0x3C606D8
	public bool get_ButtonGroupHelp() { }

	// RVA: 0x3C59CD8 Offset: 0x3C59CD8 VA: 0x3C59CD8
	public void set_ButtonGroupHelp(bool value) { }

	// RVA: 0x3C60730 Offset: 0x3C60730 VA: 0x3C60730
	public bool get_ButtonGroupToken1() { }

	// RVA: 0x3C627C0 Offset: 0x3C627C0 VA: 0x3C627C0
	public void set_ButtonGroupToken1(bool value) { }

	// RVA: 0x3C60788 Offset: 0x3C60788 VA: 0x3C60788
	public bool get_ButtonGroupToken2() { }

	// RVA: 0x3C62844 Offset: 0x3C62844 VA: 0x3C62844
	public void set_ButtonGroupToken2(bool value) { }

	// RVA: 0x3C607E0 Offset: 0x3C607E0 VA: 0x3C607E0
	public bool get_ButtonGroupGachaCoupons() { }

	// RVA: 0x3C628C8 Offset: 0x3C628C8 VA: 0x3C628C8
	public void set_ButtonGroupGachaCoupons(bool value) { }

	// RVA: 0x3C60838 Offset: 0x3C60838 VA: 0x3C60838
	public ulong get_ChangeProfile() { }

	// RVA: 0x3C6294C Offset: 0x3C6294C VA: 0x3C6294C
	public void set_ChangeProfile(ulong value) { }

	// RVA: 0x3C61870 Offset: 0x3C61870 VA: 0x3C61870
	public ResourceID get_CloseButtonSpriteID() { }

	// RVA: 0x3C629D8 Offset: 0x3C629D8 VA: 0x3C629D8
	public void set_CloseButtonSpriteID(ResourceID value) { }

	// RVA: 0x3C60628 Offset: 0x3C60628 VA: 0x3C60628
	public string get_LeaveButtonSoundID() { }

	// RVA: 0x3C62A64 Offset: 0x3C62A64 VA: 0x3C62A64
	public void set_LeaveButtonSoundID(string value) { }

	// RVA: 0x3C618C8 Offset: 0x3C618C8 VA: 0x3C618C8
	public bool get_CloseButtonBGActive() { }

	// RVA: 0x3C62AFC Offset: 0x3C62AFC VA: 0x3C62AFC
	public void set_CloseButtonBGActive(bool value) { }

	// RVA: 0x3C59B14 Offset: 0x3C59B14 VA: 0x3C59B14
	public void OnlyShowTopRightBtnGroup() { }

	// RVA: 0x3C62B88 Offset: 0x3C62B88 VA: 0x3C62B88
	public void ShowProfileAndRightBtnGroup(ulong account) { }

	// RVA: 0x3C6097C Offset: 0x3C6097C VA: 0x3C6097C
	public bool get_CanShowPrimeTips() { }

	// RVA: 0x3C59D5C Offset: 0x3C59D5C VA: 0x3C59D5C
	public void set_CanShowPrimeTips(bool value) { }

	// RVA: 0x3C5D77C Offset: 0x3C5D77C VA: 0x3C5D77C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PropertyChangeName // TypeDefIndex: 22787
{

	// Fields
	public int value__; // 0x0
	public const UINavigationTopbarViewData.PropertyChangeName Show = 0;
	public const UINavigationTopbarViewData.PropertyChangeName ShowProfile = 1;
	public const UINavigationTopbarViewData.PropertyChangeName ShowCoin = 2;
	public const UINavigationTopbarViewData.PropertyChangeName ShowOptionalDownload = 3;
	public const UINavigationTopbarViewData.PropertyChangeName ShowButtonGroup = 4;
	public const UINavigationTopbarViewData.PropertyChangeName ShowChatBtn = 5;
	public const UINavigationTopbarViewData.PropertyChangeName ShowNaviPage = 6;
	public const UINavigationTopbarViewData.PropertyChangeName Title = 7;
	public const UINavigationTopbarViewData.PropertyChangeName Profile_HeadClick = 8;
	public const UINavigationTopbarViewData.PropertyChangeName ButtonGroup_Help = 9;
	public const UINavigationTopbarViewData.PropertyChangeName ButtonGroup_Token1 = 10;
	public const UINavigationTopbarViewData.PropertyChangeName ButtonGroup_Token2 = 11;
	public const UINavigationTopbarViewData.PropertyChangeName ButtonGroup_GachaCoupons = 12;
	public const UINavigationTopbarViewData.PropertyChangeName CloseButtonSprite = 13;
	public const UINavigationTopbarViewData.PropertyChangeName CloseButtonBGActive = 14;
	public const UINavigationTopbarViewData.PropertyChangeName ChangeProfile = 15;
	public const UINavigationTopbarViewData.PropertyChangeName ShowClan = 16;
	public const UINavigationTopbarViewData.PropertyChangeName ShowPrimeTips = 17;
	public const UINavigationTopbarViewData.PropertyChangeName ShowLobbySwitchBtn = 18;
	public const UINavigationTopbarViewData.PropertyChangeName LeaveButtonSound = 19;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GotoTokenData // TypeDefIndex: 22788
{

	// Fields
	public ResourceID id; // 0x10
	public int num; // 0x14
	public bool timeLimit; // 0x18
	public uint itemId; // 0x1C

	// Methods

	// RVA: 0x3C6240C Offset: 0x3C6240C VA: 0x3C6240C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal class GotoTokenDetailData // TypeDefIndex: 22789
{

	// Fields
	public EInventory.AwardType tokenType; // 0x10
	public uint tokenID; // 0x14
	public string locKey; // 0x18
	public bool hideAmount; // 0x20
	public bool hideAmountIfZero; // 0x21
	public EventDelegate.Callback onGotoBtnClick; // 0x28
	public EventDelegate.Callback onConvertBtnClick; // 0x30
	public string customizedSprite; // 0x38
	public UIUtils.SpriteScaleType scaleType; // 0x40
	public bool makePixelPerfect; // 0x44
	public UITopButtonGotoTokenController.GotoIconStyle gotoIconStyle; // 0x48
	public string tokenDescColorStr; // 0x50
	public string tokenGotoIconColorStr; // 0x58
	public bool hideTokenSprite; // 0x60
	public bool UseStandardTokenSize; // 0x61
	public bool primeGemsMixedAware; // 0x62

	// Methods

	// RVA: 0x3C61EF8 Offset: 0x3C61EF8 VA: 0x3C61EF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AddTopBarPageEntry : MulticastDelegate // TypeDefIndex: 22790
{

	// Methods

	// RVA: 0x3C5FD5C Offset: 0x3C5FD5C VA: 0x3C5FD5C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3C62EE0 Offset: 0x3C62EE0 VA: 0x3C62EE0 Slot: 13
	public virtual void Invoke(string pageIcon, string pageLocKey, Action onTopBarEntryClick);

	// RVA: 0x3C62EF4 Offset: 0x3C62EF4 VA: 0x3C62EF4 Slot: 14
	public virtual IAsyncResult BeginInvoke(string pageIcon, string pageLocKey, Action onTopBarEntryClick, AsyncCallback callback, object object);

	// RVA: 0x3C62F50 Offset: 0x3C62F50 VA: 0x3C62F50 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UpdateTokenByIndexDelegate : MulticastDelegate // TypeDefIndex: 22791
{

	// Methods

	// RVA: 0x3C5FE18 Offset: 0x3C5FE18 VA: 0x3C5FE18
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3C63024 Offset: 0x3C63024 VA: 0x3C63024 Slot: 13
	public virtual void Invoke(int index, ResourceID id, int num, bool timeLimit = false, uint itemID = 0);

	// RVA: 0x3C6303C Offset: 0x3C6303C VA: 0x3C6303C Slot: 14
	public virtual IAsyncResult BeginInvoke(int index, ResourceID id, int num, bool timeLimit, uint itemID, AsyncCallback callback, object object);

	// RVA: 0x3C63188 Offset: 0x3C63188 VA: 0x3C63188 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UpdateGachaCouponDelegate : MulticastDelegate // TypeDefIndex: 22792
{

	// Methods

	// RVA: 0x3C5FEBC Offset: 0x3C5FEBC VA: 0x3C5FEBC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3C63204 Offset: 0x3C63204 VA: 0x3C63204 Slot: 13
	public virtual void Invoke(uint chestID);

	// RVA: 0x3C63218 Offset: 0x3C63218 VA: 0x3C63218 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint chestID, AsyncCallback callback, object object);

	// RVA: 0x3C632D4 Offset: 0x3C632D4 VA: 0x3C632D4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UpdateDrawShopCouponDelegate : MulticastDelegate // TypeDefIndex: 22793
{

	// Methods

	// RVA: 0x3C5FF60 Offset: 0x3C5FF60 VA: 0x3C5FF60
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3C63350 Offset: 0x3C63350 VA: 0x3C63350 Slot: 13
	public virtual void Invoke(uint chestID);

	// RVA: 0x3C63364 Offset: 0x3C63364 VA: 0x3C63364 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint chestID, AsyncCallback callback, object object);

	// RVA: 0x3C63420 Offset: 0x3C63420 VA: 0x3C63420 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
