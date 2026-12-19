// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMailItemController : UIEasyListItemController // TypeDefIndex: 22682
{

	// Fields
	private UIMailItemView m_View; // 0xC8
	private MailInfo m_Data; // 0xD0
	private ReportMailInfo m_ReportData; // 0xD8
	private int m_Index; // 0xE0
	private SpecialMailData m_SpecialData; // 0xE8
	private UIMailItemController.MailType m_MailType; // 0xF0
	private static Color m_ColorLight; // 0x0
	private static Color m_ColorLightGrey; // 0x10
	private static Color m_ColorDark; // 0x20
	private static Color m_ColorSpriteDark; // 0x30
	private static Color m_ColorSpriteLight; // 0x40

	// Methods

	// RVA: 0x3C13CBC Offset: 0x3C13CBC VA: 0x3C13CBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C13D68 Offset: 0x3C13D68 VA: 0x3C13D68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C13F9C Offset: 0x3C13F9C VA: 0x3C13F9C
	private void OnClickMailItem() { }

	// RVA: 0x3C140E0 Offset: 0x3C140E0 VA: 0x3C140E0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3C14664 Offset: 0x3C14664 VA: 0x3C14664 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3C14808 Offset: 0x3C14808 VA: 0x3C14808 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3C15760 Offset: 0x3C15760 VA: 0x3C15760
	private void ShowSpecialMail() { }

	// RVA: 0x3C142F4 Offset: 0x3C142F4 VA: 0x3C142F4
	private void RefreshMailBackground() { }

	// RVA: 0x3C16010 Offset: 0x3C16010 VA: 0x3C16010
	private void SetSpecialMailImage(UINetworkTexture image, string url, Action onLoaded) { }

	// RVA: 0x3C16224 Offset: 0x3C16224 VA: 0x3C16224
	private void OnSenderAvatarLoaded() { }

	// RVA: 0x3C162BC Offset: 0x3C162BC VA: 0x3C162BC
	private void OnSelectedHeaderBgLoaded() { }

	// RVA: 0x3C16340 Offset: 0x3C16340 VA: 0x3C16340
	private void OnUnSelectedHeaderBgLoaded() { }

	// RVA: 0x3C163C4 Offset: 0x3C163C4 VA: 0x3C163C4
	private void OnSpecialMailIconLoaded() { }

	// RVA: 0x3C15640 Offset: 0x3C15640 VA: 0x3C15640
	private void ResetMailAppearance() { }

	// RVA: 0x3C16110 Offset: 0x3C16110 VA: 0x3C16110
	private void ResetNetworkTexture(UINetworkTexture image) { }

	// RVA: 0x3C14488 Offset: 0x3C14488 VA: 0x3C14488
	private void RefreshMailReadIcon(bool read) { }

	// RVA: 0x3C16440 Offset: 0x3C16440 VA: 0x3C16440
	public bool IsUnRead() { }

	// RVA: 0x3C15B18 Offset: 0x3C15B18 VA: 0x3C15B18
	private string RemainigTime(uint time, long expireTime = 0) { }

	// RVA: 0x3C15E14 Offset: 0x3C15E14 VA: 0x3C15E14
	private string RemainigEndTime(uint endTime) { }

	// RVA: 0x3C164B4 Offset: 0x3C164B4 VA: 0x3C164B4
	public void .ctor() { }

	// RVA: 0x3C164BC Offset: 0x3C164BC VA: 0x3C164BC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3C16534 Offset: 0x3C16534 VA: 0x3C16534
	private void <SetViewData>b__17_0() { }

	// RVA: 0x3C165F4 Offset: 0x3C165F4 VA: 0x3C165F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C165FC Offset: 0x3C165FC VA: 0x3C165FC
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3C16604 Offset: 0x3C16604 VA: 0x3C16604
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MailType // TypeDefIndex: 22681
{

	// Fields
	public int value__; // 0x0
	public const UIMailItemController.MailType NOTICE = 0;
	public const UIMailItemController.MailType SYSTEM = 1;
	public const UIMailItemController.MailType REPORT = 2;
	public const UIMailItemController.MailType SPECIAL = 3;
}
