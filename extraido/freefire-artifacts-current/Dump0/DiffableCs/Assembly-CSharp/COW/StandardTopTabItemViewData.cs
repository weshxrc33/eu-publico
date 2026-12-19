// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StandardTopTabItemViewData // TypeDefIndex: 19255
{

	// Fields
	public string tabName; // 0x10
	public string tabIconName; // 0x18
	public string selectIconName; // 0x20
	public string unSelectIconName; // 0x28
	public string tabNameColor; // 0x30
	public bool changeSelectedNameColorOnly; // 0x38
	public ETipsType tipType; // 0x3C
	public Action onClick; // 0x40
	public Action onButtonClick; // 0x48
	public object extraPara; // 0x50
	public Color SelectIconColor; // 0x58
	public bool textCentered; // 0x68
	public bool hideUnSelectLine; // 0x69
	public Func<bool> CheckCanClick; // 0x70
	public Vector3 TabIconScale; // 0x78
	public bool showNotice; // 0x84
	public string noticeText; // 0x88
	public uint noticeBg02Color; // 0x90
	public uint noticeTextColor; // 0x94
	public bool showNoticeBg; // 0x98
	public bool ShowLine; // 0x99
	public string iconCdnUrl; // 0xA0
	public string unSelectIconCdnUrl; // 0xA8
	public string selectBgCdnUrl; // 0xB0

	// Methods

	// RVA: 0x2B0BA40 Offset: 0x2B0BA40 VA: 0x2B0BA40
	public void .ctor(string tabName, string tabIconName, ETipsType tipType = 0) { }
}
