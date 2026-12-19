// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileBaseMatchResultController : UIPopupWindowController // TypeDefIndex: 23071
{

	// Fields
	protected bool HideGradeInfo; // 0xF0
	protected EMatchResultPageType m_PageType; // 0xF4
	private List<int> m_InfoTypeList; // 0xF8
	private List<int> m_InfoTypeListData; // 0x100

	// Properties
	protected List<int> InfoTypeList { get; }
	protected List<int> InfoTypeListData { get; }

	// Methods

	// RVA: 0x3DF3568 Offset: 0x3DF3568 VA: 0x3DF3568
	protected List<int> get_InfoTypeList() { }

	// RVA: 0x3DF363C Offset: 0x3DF363C VA: 0x3DF363C
	protected List<int> get_InfoTypeListData() { }

	// RVA: 0x3DF3710 Offset: 0x3DF3710 VA: 0x3DF3710
	public List<int> GetCurrentInfoTypeList() { }

	// RVA: 0x3DF3788 Offset: 0x3DF3788 VA: 0x3DF3788 Slot: 78
	protected virtual int[] GetInfoTypes() { }

	// RVA: 0x3DF3840 Offset: 0x3DF3840 VA: 0x3DF3840 Slot: 79
	protected virtual int[] GetInfoTypesData() { }

	// RVA: 0x3DF38F8 Offset: 0x3DF38F8 VA: 0x3DF38F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3DF3A6C Offset: 0x3DF3A6C VA: 0x3DF3A6C Slot: 80
	protected virtual void OnChangePageType() { }

	// RVA: 0x3DF3AC8 Offset: 0x3DF3AC8 VA: 0x3DF3AC8 Slot: 81
	protected virtual void UpdateInfoTitles() { }

	[IDTag(0)]
	// RVA: 0x3DF3B24 Offset: 0x3DF3B24 VA: 0x3DF3B24
	protected void UpdateInfoTitle(UILabel infoTxt, int index) { }

	[IDTag(1)]
	// RVA: 0x3DF4304 Offset: 0x3DF4304 VA: 0x3DF4304
	protected void UpdateInfoTitle(UISprite infoSprite, int index) { }

	[IDTag(1)]
	// RVA: 0x3DF447C Offset: 0x3DF447C VA: 0x3DF447C
	public static string SetMatchResultPlayerInfoString(UISprite sprite, EMatchResultPlayerInfoType type) { }

	[IDTag(0)]
	// RVA: 0x3DF3C64 Offset: 0x3DF3C64 VA: 0x3DF3C64
	public static string SetMatchResultPlayerInfoString(UILabel label, EMatchResultPlayerInfoType type) { }

	// RVA: 0x3DF4730 Offset: 0x3DF4730 VA: 0x3DF4730
	public void .ctor() { }

	// RVA: 0x3DF4740 Offset: 0x3DF4740 VA: 0x3DF4740
	public void <>iFixBaseProxy_OnUIInit() { }
}
