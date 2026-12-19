// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2ShoppingMallBannerCarouselItemController : UIStandardAdsItemController // TypeDefIndex: 17557
{

	// Fields
	private UILobbyV2ShoppingMallBannerCarouselItemView m_View; // 0xC0
	private UIModelVeteran m_ModelVeteran; // 0xC8

	// Methods

	// RVA: 0x2356060 Offset: 0x2356060 VA: 0x2356060
	public static ResourceID GetResourceID() { }

	// RVA: 0x235610C Offset: 0x235610C VA: 0x235610C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2356304 Offset: 0x2356304 VA: 0x2356304 Slot: 56
	public override void RefreshUIData(UIModelLobbyAds.AdInfo info) { }

	// RVA: 0x2356810 Offset: 0x2356810 VA: 0x2356810
	public void .ctor() { }

	// RVA: 0x2356818 Offset: 0x2356818 VA: 0x2356818
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2356820 Offset: 0x2356820 VA: 0x2356820
	public void <>iFixBaseProxy_RefreshUIData(UIModelLobbyAds.AdInfo P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BannerTag // TypeDefIndex: 17556
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2ShoppingMallBannerCarouselItemController.BannerTag None = 0;
	public const UILobbyV2ShoppingMallBannerCarouselItemController.BannerTag TagNew = 1;
	public const UILobbyV2ShoppingMallBannerCarouselItemController.BannerTag BreakingNews = 2;
	public const UILobbyV2ShoppingMallBannerCarouselItemController.BannerTag DiscountTag = 3;
	public const UILobbyV2ShoppingMallBannerCarouselItemController.BannerTag MostLikeTag = 4;
}
