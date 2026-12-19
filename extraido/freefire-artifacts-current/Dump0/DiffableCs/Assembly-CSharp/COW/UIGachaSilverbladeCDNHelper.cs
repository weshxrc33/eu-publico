// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaSilverbladeCDNHelper // TypeDefIndex: 20746
{

	// Methods

	// RVA: 0x32314DC Offset: 0x32314DC VA: 0x32314DC
	public static void SetCDNBG(UINetworkTexture texture, UIGachaSilverbladeCDNHelper.ECDNSubType subType, Action successCallBack) { }

	// RVA: 0x3231688 Offset: 0x3231688 VA: 0x3231688
	public static string GetCDNURL(UIGachaSilverbladeCDNHelper.ECDNSubType subType) { }

	// RVA: 0x32317CC Offset: 0x32317CC VA: 0x32317CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECDNSubType // TypeDefIndex: 20745
{

	// Fields
	public int value__; // 0x0
	public const UIGachaSilverbladeCDNHelper.ECDNSubType NONE = 0;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType CONTENT_BG = 1;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType PURCHASE_BG = 2;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType PURCHASE_BG_ICON = 3;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType REWARD_PREVIEW_BG = 6;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType COMPLETE_REMINDER_ICON = 7;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType COMPLETE_REMINDER_BG = 9;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType REWARD_BG = 10;
	public const UIGachaSilverbladeCDNHelper.ECDNSubType SHARE_BG = 12;
}
