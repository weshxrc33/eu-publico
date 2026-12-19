// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopNumberController : UIBaseController // TypeDefIndex: 18093
{

	// Fields
	private const string BestDiscountBgSprite = "FF_UI_MysteryShop_Label_orange";
	private const string NormalDiscountBgSprite = "FF_UI_MysteryShop_Label_purple";
	private const string OldNormalDiscountBgSprite = "FF_UI_MysteryShop_Label_purple_old";
	private static readonly Color DimmedColor; // 0x0
	private UIMysteryShopNumberView m_View; // 0xB0
	private Color m_CurrentLabelLuckBitTipOriginalColor; // 0xB8
	private Color m_CurrentLabelLuckBitTip1OriginalColor; // 0xC8
	private Color m_CurrentLabelLuckNumLBitOriginalColor; // 0xD8
	private Color m_CurrentLabelLuckNumRBitOriginalColor; // 0xE8
	private Color m_Sprite1OriginalColor; // 0xF8
	private Color m_Sprite2OriginalColor; // 0x108
	private Color m_Sprite3OriginalColor; // 0x118
	private Color m_CurrentBgOriginalColor; // 0x128
	private Vector3 m_CurrentBgOriginalScale; // 0x138
	private Vector3 m_CurrentBgOriginalPosition; // 0x144
	private float m_CurrentBgOriginalAlpha; // 0x150
	private AnimatedAlpha m_CurrentBgAnimatedAlpha; // 0x158

	// Methods

	// RVA: 0x262BBDC Offset: 0x262BBDC VA: 0x262BBDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x262BC90 Offset: 0x262BC90 VA: 0x262BC90 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(1)]
	// RVA: 0x262BFB8 Offset: 0x262BFB8 VA: 0x262BFB8
	public void SetDiscount(uint discount, bool isBestDiscount) { }

	[IDTag(0)]
	// RVA: 0x262C054 Offset: 0x262C054 VA: 0x262C054
	public void SetDiscount(uint discount, UIMysteryShopNumberController.EDiscountBackground background) { }

	// RVA: 0x262C328 Offset: 0x262C328 VA: 0x262C328
	private string GetBackgroundSprite(UIMysteryShopNumberController.EDiscountBackground background) { }

	// RVA: 0x262C604 Offset: 0x262C604 VA: 0x262C604
	public void ShowInitState() { }

	// RVA: 0x262C760 Offset: 0x262C760 VA: 0x262C760
	public void ShowDrawingState() { }

	// RVA: 0x262C9B0 Offset: 0x262C9B0 VA: 0x262C9B0
	public void ShowStopAnimationState(bool showBestDiscountBackground = false) { }

	// RVA: 0x262CAEC Offset: 0x262CAEC VA: 0x262CAEC
	public void ShowResultWithoutStopAnimation() { }

	// RVA: 0x262CBD8 Offset: 0x262CBD8 VA: 0x262CBD8
	public void SetResultDimmed(bool dimmed) { }

	// RVA: 0x262D024 Offset: 0x262D024 VA: 0x262D024
	public void SetBackgroundFXVisible(bool visible) { }

	// RVA: 0x262C264 Offset: 0x262C264 VA: 0x262C264
	public void SetDiscountFXVisible(bool visible) { }

	// RVA: 0x262C504 Offset: 0x262C504 VA: 0x262C504
	private void SetNumberVisible(bool visible) { }

	// RVA: 0x262C424 Offset: 0x262C424 VA: 0x262C424
	private void RefreshUIFXVisibility() { }

	// RVA: 0x262C8C4 Offset: 0x262C8C4 VA: 0x262C8C4
	private void RestoreCurrentBgVisualState() { }

	// RVA: 0x262D0E8 Offset: 0x262D0E8 VA: 0x262D0E8
	public void .ctor() { }

	// RVA: 0x262D170 Offset: 0x262D170 VA: 0x262D170
	private static void .cctor() { }

	// RVA: 0x262D1C4 Offset: 0x262D1C4 VA: 0x262D1C4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDiscountBackground // TypeDefIndex: 18092
{

	// Fields
	public int value__; // 0x0
	public const UIMysteryShopNumberController.EDiscountBackground Normal = 0;
	public const UIMysteryShopNumberController.EDiscountBackground OldNormal = 1;
	public const UIMysteryShopNumberController.EDiscountBackground Best = 2;
}
