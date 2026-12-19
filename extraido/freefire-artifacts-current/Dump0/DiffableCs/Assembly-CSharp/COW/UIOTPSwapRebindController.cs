// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPSwapRebindController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18150
{

	// Fields
	private UIOTPSwapRebindView m_View; // 0xB0
	private UIModelLogin m_ModelLogin; // 0xB8
	private UIModelOTP m_ModelOTP; // 0xC0
	private bool IsSendOTPChangeBindLog; // 0xC8
	private Dictionary<int, bool> m_PlatformSupportSignin; // 0xD0
	public static List<int> SpriteList; // 0x0

	// Methods

	// RVA: 0x265A1AC Offset: 0x265A1AC VA: 0x265A1AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x265A258 Offset: 0x265A258 VA: 0x265A258 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x265A4D8 Offset: 0x265A4D8 VA: 0x265A4D8
	private void RefreshData(ulong accountid, string nickname, uint head_pic = 0, uint banner_id = 0, uint level = 0) { }

	[IDTag(1)]
	// RVA: 0x265A728 Offset: 0x265A728 VA: 0x265A728
	private void UpdateBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x265AA08 Offset: 0x265AA08 VA: 0x265AA08
	private void UpdateBanner(BannerData bannerData) { }

	// RVA: 0x265A88C Offset: 0x265A88C VA: 0x265A88C
	private void UpdateHeadPic(uint headpic) { }

	// RVA: 0x265AC60 Offset: 0x265AC60 VA: 0x265AC60
	private void InitBindPlatformDict(string swappingRegion) { }

	// RVA: 0x265AD30 Offset: 0x265AD30 VA: 0x265AD30
	private void CheckPlatformBtnState(string swappingRegion, PlatformType platformType) { }

	// RVA: 0x265AE64 Offset: 0x265AE64 VA: 0x265AE64
	private bool CheckPlatformBindBtnCanShow(PlatformType platformType) { }

	// RVA: 0x265AF48 Offset: 0x265AF48 VA: 0x265AF48
	private void RefreshChannel() { }

	// RVA: 0x265B41C Offset: 0x265B41C VA: 0x265B41C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x265B480 Offset: 0x265B480 VA: 0x265B480 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x265B53C Offset: 0x265B53C VA: 0x265B53C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x265BA38 Offset: 0x265BA38 VA: 0x265BA38
	public void .ctor() { }

	// RVA: 0x265BAC0 Offset: 0x265BAC0 VA: 0x265BAC0
	private static void .cctor() { }

	// RVA: 0x265BF04 Offset: 0x265BF04 VA: 0x265BF04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x265BF0C Offset: 0x265BF0C VA: 0x265BF0C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
