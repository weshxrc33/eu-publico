// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StandardTabItemViewData // TypeDefIndex: 19242
{

	// Fields
	public string tabName; // 0x10
	public string tabBgName; // 0x18
	public string selectSpriteName; // 0x20
	public ETipsType tipType; // 0x28
	public EEventTag eventTag; // 0x2C
	public Action onClick; // 0x30
	public Action onButtonClick; // 0x38
	public bool hasRedPoint; // 0x40
	public object extraPara; // 0x48
	public bool clearTagOnClick; // 0x50
	public Func<bool> canClick; // 0x58
	public StandardTabItemViewData.StandardTabType standardTabType; // 0x60
	public ulong countDowntEndTime; // 0x68
	public bool IsAlwaysShowSubItem; // 0x70
	public bool useNewTabCountDown; // 0x71
	public bool shortDisplay; // 0x72

	// Methods

	// RVA: 0x2B03988 Offset: 0x2B03988 VA: 0x2B03988
	public void .ctor(string tabName, ETipsType tipType = 0, EEventTag eventTag = 0, string tabSpriteName = "", Action onClick, object extraPara, Func<bool> canClick, string selectSpriteName = "") { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum StandardTabType // TypeDefIndex: 19241
{

	// Fields
	public int value__; // 0x0
	public const StandardTabItemViewData.StandardTabType Normal = 0;
	public const StandardTabItemViewData.StandardTabType ClanWar = 1;
	public const StandardTabItemViewData.StandardTabType Member = 2;
	public const StandardTabItemViewData.StandardTabType ClanActive = 3;
}
