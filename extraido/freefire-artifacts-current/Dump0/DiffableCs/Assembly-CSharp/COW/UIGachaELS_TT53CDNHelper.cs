// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaELS_TT53CDNHelper // TypeDefIndex: 20605
{

	// Methods

	// RVA: 0x3160EC0 Offset: 0x3160EC0 VA: 0x3160EC0
	public static void SetCDNBG(UINetworkTexture texture, UIGachaELS_TT53CDNHelper.ECDNSubType subType, Action successCallBack) { }

	// RVA: 0x316106C Offset: 0x316106C VA: 0x316106C
	public static string GetCDNURL(UIGachaELS_TT53CDNHelper.ECDNSubType subType) { }

	// RVA: 0x31611A8 Offset: 0x31611A8 VA: 0x31611A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECDNSubType // TypeDefIndex: 20604
{

	// Fields
	public int value__; // 0x0
	public const UIGachaELS_TT53CDNHelper.ECDNSubType NONE = 0;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType CONTENT_BG = 1;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType PURCHASE_BG = 2;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType PURCHASE_BG_ICON = 3;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType REWARD_PREVIEW_BG = 6;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType COMPLETE_REMINDER_ICON = 7;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType COMPLETE_REMINDER_BG = 9;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType REWARD_BG = 10;
	public const UIGachaELS_TT53CDNHelper.ECDNSubType SHARE_BG = 12;
}
