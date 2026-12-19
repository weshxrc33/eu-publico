// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIArcGeneratorLineController : UIBaseController // TypeDefIndex: 18015
{

	// Fields
	public int CurGroupId; // 0xAC
	private BezierSlide m_Slide; // 0xB0
	private UIArcGeneratorLineView m_View; // 0xB8
	private UIMapBaseController m_MapBaseCtrl; // 0xC0
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xC8
	private float DefaultDetectionWidth; // 0xD0
	private float DefaultGrowWidth; // 0xD4
	private float DefaultDarkWidth; // 0xD8
	private List<GameObject> m_StationUIs; // 0xE0

	// Methods

	// RVA: 0x25FB890 Offset: 0x25FB890 VA: 0x25FB890
	public static ResourceID GetResourceID() { }

	// RVA: 0x25FB93C Offset: 0x25FB93C VA: 0x25FB93C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x25FBBC4 Offset: 0x25FBBC4 VA: 0x25FBBC4
	private void Update() { }

	// RVA: 0x25FBE10 Offset: 0x25FBE10 VA: 0x25FBE10
	private bool CheckLocalPlayerOn() { }

	// RVA: 0x25FBF34 Offset: 0x25FBF34 VA: 0x25FBF34
	public void SetData(int groupId, BezierSlide slide, UIMapBaseController mapBaseCtrl, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x25FD060 Offset: 0x25FD060 VA: 0x25FD060
	private void OnEnable() { }

	// RVA: 0x25FC524 Offset: 0x25FC524 VA: 0x25FC524
	private void RefreshLine() { }

	// RVA: 0x25FC8EC Offset: 0x25FC8EC VA: 0x25FC8EC
	private void RefreshScan() { }

	// RVA: 0x25FD0C8 Offset: 0x25FD0C8 VA: 0x25FD0C8
	public void .ctor() { }

	// RVA: 0x25FD19C Offset: 0x25FD19C VA: 0x25FD19C
	public void <>iFixBaseProxy_OnUIInit() { }
}
