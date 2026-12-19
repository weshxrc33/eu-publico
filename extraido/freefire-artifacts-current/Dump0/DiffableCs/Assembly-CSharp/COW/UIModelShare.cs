// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelShare : UIBaseModel // TypeDefIndex: 27155
{

	// Fields
	private const string FALLBACK_INVITE_STR = "http://www.freefiremobile.com/mobile/ff/deeplink";
	private const string SQUAD_TREASURE_SHARE_CONTENT_KEY = "T_55_LC_SQUARDTREASURE_SHARE";
	private List<ShareSettingDesc> m_ShareSettingList; // 0x20

	// Methods

	// RVA: 0x4D0D6C4 Offset: 0x4D0D6C4 VA: 0x4D0D6C4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D0D724 Offset: 0x4D0D724 VA: 0x4D0D724
	private string ModifyTitleKey(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D0DAD0 Offset: 0x4D0DAD0 VA: 0x4D0DAD0
	private string ModifyCaptionKey(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D0DCCC Offset: 0x4D0DCCC VA: 0x4D0DCCC
	internal string ModifyContentKey(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D0E42C Offset: 0x4D0E42C VA: 0x4D0E42C
	private string ModifySystemKey(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	[IDTag(0)]
	// RVA: 0x4D0E6B8 Offset: 0x4D0E6B8 VA: 0x4D0E6B8
	private static string MakeInviteUrl(UIUtils.ShareUrlType shareUrlType, string url, object[] data) { }

	// RVA: 0x4D0F984 Offset: 0x4D0F984 VA: 0x4D0F984
	private static bool CheckIsValidToShare(UIUtils.ShareUrlType shareUrlType) { }

	// RVA: 0x4D0FAF0 Offset: 0x4D0FAF0 VA: 0x4D0FAF0
	internal bool ShareLine(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D0FF24 Offset: 0x4D0FF24 VA: 0x4D0FF24
	internal bool ShareWhatsApp(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D10358 Offset: 0x4D10358 VA: 0x4D10358
	internal bool ShareInstagram(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D1078C Offset: 0x4D1078C VA: 0x4D1078C
	internal bool ShareLoginPlatform(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D10D94 Offset: 0x4D10D94 VA: 0x4D10D94
	internal bool ShareOther(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D11120 Offset: 0x4D11120 VA: 0x4D11120
	internal bool ShareCopyLink(UIUtils.ShareUrlType shareUrlType, object[] data) { }

	// RVA: 0x4D114E0 Offset: 0x4D114E0 VA: 0x4D114E0
	public void ProcessShareSetting(CSShareSettingDescRes res) { }

	// RVA: 0x4D0D920 Offset: 0x4D0D920 VA: 0x4D0D920
	public ShareSettingDesc GetShareSetting(uint shareID) { }

	// RVA: 0x4D1159C Offset: 0x4D1159C VA: 0x4D1159C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D0E65C Offset: 0x4D0E65C VA: 0x4D0E65C
	public static string GetSystemTextKey(ShareSettingDesc data) { }

	[IDTag(1)]
	// RVA: 0x4D1161C Offset: 0x4D1161C VA: 0x4D1161C
	public static string MakeInviteUrl(uint shareType, string url, object[] data) { }

	// RVA: 0x4D11698 Offset: 0x4D11698 VA: 0x4D11698
	public void ShareActivity(EActivity.Event shareEvent) { }

	// RVA: 0x4D118B4 Offset: 0x4D118B4 VA: 0x4D118B4
	public void ShareCommon(EActivity.ShareType shareType) { }

	// RVA: 0x4D11A98 Offset: 0x4D11A98 VA: 0x4D11A98
	public void .ctor() { }

	// RVA: 0x4D11AA0 Offset: 0x4D11AA0 VA: 0x4D11AA0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
