// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ServerSettingsData // TypeDefIndex: 11876
{

	// Fields
	public const string SBT_SERVER = "1";
	public const string LIVE_SERVER = "2";
	public const string IOS_SERVER = "3";
	public const string RCT_SERVER = "4";
	public const string PREVIEW_SERVER = "5";
	public const string BETA_SERVER = "6";
	public const string EXP_SERVER = "7";
	public const string ART_SERVER = "8";
	public const string DESIGN_SERVER = "9";
	public const string ACT_SERVER = "10";
	public int ID; // 0x10
	public string VerAddr; // 0x18
	public string CDNAddr; // 0x20
	public string IconCDNAddr; // 0x28
	public string ABHotUpdateCDNAddr; // 0x30
	public string ServerAdd; // 0x38
	public string BillboardServerAdd; // 0x40
	public bool IsIOSReview; // 0x48
	public string name; // 0x50
	public bool Production; // 0x58

	// Methods

	// RVA: 0x50134E0 Offset: 0x50134E0 VA: 0x50134E0
	public void .ctor() { }
}
