// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIImageCoverPreviewWindowController : UIPopupWindowController // TypeDefIndex: 18834
{

	// Fields
	public Action OnClose; // 0xF0
	public Action OnShareFunc; // 0xF8
	public Action<byte[]> OnSave; // 0x100
	private UIImageCoverPreviewWindowView m_View; // 0x108
	private const uint HEIGHTOFFSETINPORTRAIT = 24;
	private int mCoverHeight; // 0x110
	private int mCoverWidth; // 0x114
	private BNOIPMIBMLF mEditGame; // 0x118

	// Methods

	// RVA: 0x29103DC Offset: 0x29103DC VA: 0x29103DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2910488 Offset: 0x2910488 VA: 0x2910488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2910A60 Offset: 0x2910A60 VA: 0x2910A60
	public void SetImage(string filePath) { }

	// RVA: 0x2910F74 Offset: 0x2910F74 VA: 0x2910F74
	public void OnCloseClick() { }

	// RVA: 0x2910FF0 Offset: 0x2910FF0 VA: 0x2910FF0
	public void OnSetAsCoverClick() { }

	// RVA: 0x2911188 Offset: 0x2911188 VA: 0x2911188
	public void OnShareClick() { }

	// RVA: 0x291135C Offset: 0x291135C VA: 0x291135C Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x29113D4 Offset: 0x29113D4 VA: 0x29113D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2911598 Offset: 0x2911598 VA: 0x2911598
	public void .ctor() { }

	// RVA: 0x29115AC Offset: 0x29115AC VA: 0x29115AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29115B4 Offset: 0x29115B4 VA: 0x29115B4
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x29115BC Offset: 0x29115BC VA: 0x29115BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
