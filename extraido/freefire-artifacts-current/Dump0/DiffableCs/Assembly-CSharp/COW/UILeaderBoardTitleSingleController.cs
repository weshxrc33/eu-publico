// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILeaderBoardTitleSingleController : UIBaseController // TypeDefIndex: 22479
{

	// Fields
	private UILeaderBoardTitleSingleView m_View; // 0xB0
	private UIModelLeaderBoardTitle m_Model; // 0xB8
	private UILeaderBoardTitleIconController m_IconCtrl; // 0xC0
	private const int MINWIDTH_TO_SCROLL = 158;
	private const int MAXWIDTH_TO_SHRINK = 478;
	private Vector3 m_IconScale; // 0xC8

	// Methods

	// RVA: 0x3B184F4 Offset: 0x3B184F4 VA: 0x3B184F4 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3B18550 Offset: 0x3B18550 VA: 0x3B18550
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B185FC Offset: 0x3B185FC VA: 0x3B185FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B1881C Offset: 0x3B1881C VA: 0x3B1881C
	private void SetBG(ResourceID bgRes, UILeaderBoardTitleSingleController.ELeaderBoardTitlePivot pivot) { }

	// RVA: 0x3B18910 Offset: 0x3B18910 VA: 0x3B18910
	private void SetBGAnchor(UILeaderBoardTitleSingleController.ELeaderBoardTitlePivot pivot) { }

	// RVA: 0x3B18B58 Offset: 0x3B18B58 VA: 0x3B18B58
	private void OpenIconController(uint rank, ResourceID iconRes, ResourceID iconVFXRes, Transform trans, Color iconLabelColor, Color iconShadowColor, bool isPeakTitle = false) { }

	// RVA: 0x3B18DAC Offset: 0x3B18DAC VA: 0x3B18DAC
	public void SetData(LeaderBoardTitleShowingParams showParams, UILeaderBoardTitleSingleController.ELeaderBoardTitlePivot pivot, bool needAutoFit = false, ELeaderBoardTitleIconScale scaleType = 0) { }

	// RVA: 0x3B19284 Offset: 0x3B19284 VA: 0x3B19284
	public float GetSizeY(bool isIcon = true) { }

	// RVA: 0x3B193AC Offset: 0x3B193AC VA: 0x3B193AC
	public void SetVFXVisibility(bool isVisible) { }

	// RVA: 0x3B1949C Offset: 0x3B1949C VA: 0x3B1949C
	public void .ctor() { }

	// RVA: 0x3B19524 Offset: 0x3B19524 VA: 0x3B19524
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3B195A0 Offset: 0x3B195A0 VA: 0x3B195A0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELeaderBoardTitlePivot // TypeDefIndex: 22478
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardTitleSingleController.ELeaderBoardTitlePivot None = 0;
	public const UILeaderBoardTitleSingleController.ELeaderBoardTitlePivot Left = 1;
	public const UILeaderBoardTitleSingleController.ELeaderBoardTitlePivot Right = 2;
}
