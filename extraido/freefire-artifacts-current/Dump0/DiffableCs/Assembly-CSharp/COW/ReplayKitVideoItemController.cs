// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class ReplayKitVideoItemController : UIBaseController // TypeDefIndex: 18433
{

	// Fields
	private ReplayKitVideoItemView m_View; // 0xB0
	private ReplayKitVideoInfo videoInfo; // 0xB8
	private Texture2D m_ThumbnailTexture; // 0xC0

	// Methods

	// RVA: 0x2778238 Offset: 0x2778238 VA: 0x2778238
	public static ResourceID GetResourceID() { }

	// RVA: 0x27782E4 Offset: 0x27782E4 VA: 0x27782E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27785B0 Offset: 0x27785B0 VA: 0x27785B0
	public void SetVideoInfo(ReplayKitVideoInfo info) { }

	// RVA: 0x2778A74 Offset: 0x2778A74 VA: 0x2778A74
	private void DisplayThumbnail() { }

	// RVA: 0x2778960 Offset: 0x2778960 VA: 0x2778960
	private void DisplayVideoInfo() { }

	// RVA: 0x2778D00 Offset: 0x2778D00 VA: 0x2778D00
	public bool OnVideoInfoCallback(string path) { }

	// RVA: 0x2778DF8 Offset: 0x2778DF8 VA: 0x2778DF8
	public bool OnThumbnailCallback(string path) { }

	// RVA: 0x2778EE0 Offset: 0x2778EE0 VA: 0x2778EE0
	public bool OnVideoDeleteCallback(string path) { }

	// RVA: 0x2778B80 Offset: 0x2778B80 VA: 0x2778B80
	private void SetThumbnailTexture(byte[] bytes) { }

	// RVA: 0x2778F70 Offset: 0x2778F70 VA: 0x2778F70
	private void ReleaseThumbnailTexture() { }

	// RVA: 0x2779188 Offset: 0x2779188 VA: 0x2779188 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27791F4 Offset: 0x27791F4 VA: 0x27791F4
	private void OnClickDeleteBtn() { }

	// RVA: 0x27792A4 Offset: 0x27792A4 VA: 0x27792A4
	private void OnClickPlayBtn() { }

	// RVA: 0x2779884 Offset: 0x2779884 VA: 0x2779884
	public void .ctor() { }

	// RVA: 0x277990C Offset: 0x277990C VA: 0x277990C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2779914 Offset: 0x2779914 VA: 0x2779914
	public void <>iFixBaseProxy_OnUIDestory() { }
}
