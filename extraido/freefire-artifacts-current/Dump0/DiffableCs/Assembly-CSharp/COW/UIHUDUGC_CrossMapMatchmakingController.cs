// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_CrossMapMatchmakingController : UIBaseController // TypeDefIndex: 19571
{

	// Fields
	private UIHUDUGC_CrossMapMatchMakingWaitingView m_View; // 0xB0
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0xB8
	private UGCSimpleDownloadTask m_DownloadTask; // 0xC0
	private float m_Time; // 0xC8
	private int m_TimeoutS; // 0xCC
	private Action m_OnTimeout; // 0xD0
	public Action OnCancel; // 0xD8

	// Methods

	// RVA: 0x2C42538 Offset: 0x2C42538 VA: 0x2C42538
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C425EC Offset: 0x2C425EC VA: 0x2C425EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C4292C Offset: 0x2C4292C VA: 0x2C4292C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C429FC Offset: 0x2C429FC VA: 0x2C429FC
	private void Update() { }

	// RVA: 0x2C42BD4 Offset: 0x2C42BD4 VA: 0x2C42BD4
	protected void OnBtnCancel() { }

	// RVA: 0x2C42C58 Offset: 0x2C42C58 VA: 0x2C42C58
	public void StartDownloadTask(UGCSimpleDownloadTask downloadTask) { }

	// RVA: 0x2C42F00 Offset: 0x2C42F00 VA: 0x2C42F00
	public void UpdateResReadyProgress(int ready, int total) { }

	// RVA: 0x2C43128 Offset: 0x2C43128 VA: 0x2C43128
	public void UpdateMatchmakingProgress(int pre, int after) { }

	// RVA: 0x2C434B8 Offset: 0x2C434B8 VA: 0x2C434B8
	public void .ctor() { }

	// RVA: 0x2C43540 Offset: 0x2C43540 VA: 0x2C43540
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C43548 Offset: 0x2C43548 VA: 0x2C43548
	public void <>iFixBaseProxy_OnUIDestory() { }
}
