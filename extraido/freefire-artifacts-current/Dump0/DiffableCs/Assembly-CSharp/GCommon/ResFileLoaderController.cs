// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResFileLoaderController // TypeDefIndex: 39178
{

	// Fields
	private int m_MaxLoaderCountSimultaneously; // 0x10
	private bool m_IsPause; // 0x14
	private long m_SizeLoaded; // 0x18
	private LinkedList<ResFileLoader> m_Loaders; // 0x20
	private LinkedList<ResFileLoader> m_RunningLoaders; // 0x28
	private LinkedList<ResFileLoader> m_BackGroundLoaders; // 0x30
	private LinkedList<ResFileLoader> m_BackGroundRunningLoaders; // 0x38
	private HashSet<string> m_FinishedFilePath; // 0x40
	private Action<ResVersionInfo.FileInfo> m_LoaderFinishedCallBack; // 0x48
	private bool m_SupportBackgroundDownload; // 0x50
	private List<ResHashFileLoader> m_PoolLoader; // 0x58
	private int m_TotalHashWorkerCount; // 0x60
	private long m_MTHashLoadingSize; // 0x68
	private ManualResetEvent mtHashDoneEvents; // 0x70
	private List<ResFileLoader> m_FinishedLoader; // 0x78

	// Methods

	// RVA: 0x7219DA0 Offset: 0x7219DA0 VA: 0x7219DA0
	public void .ctor(int maxLoaderCountSimultaneously) { }

	// RVA: 0x7219FA0 Offset: 0x7219FA0 VA: 0x7219FA0
	public void SetControllerSupportBackground(bool support = false) { }

	// RVA: 0x7219FA8 Offset: 0x7219FA8 VA: 0x7219FA8
	public void AddLoader(ResFileLoader loader, bool addToFirst = false) { }

	// RVA: 0x721A068 Offset: 0x721A068 VA: 0x721A068
	public void AddLoaderToMTQueue(ResFileLoader loader) { }

	// RVA: 0x721A298 Offset: 0x721A298 VA: 0x721A298
	public void BeginMultiThreadHash() { }

	// RVA: 0x721A7B8 Offset: 0x721A7B8 VA: 0x721A7B8
	private void poolHashWorker(object d) { }

	// RVA: 0x721ADCC Offset: 0x721ADCC VA: 0x721ADCC
	public void PauseAndRemoveAllLoader() { }

	// RVA: 0x721AFA8 Offset: 0x721AFA8 VA: 0x721AFA8
	public void RemoveLoader(ResFileLoader loader) { }

	// RVA: 0x721B148 Offset: 0x721B148 VA: 0x721B148
	public void RemoveLoaderForDelete(ResFileLoader loader) { }

	// RVA: 0x721B298 Offset: 0x721B298 VA: 0x721B298
	public void Clear() { }

	// RVA: 0x721B3C4 Offset: 0x721B3C4 VA: 0x721B3C4
	public static void ClearReusedMemMap() { }

	// RVA: 0x721B664 Offset: 0x721B664 VA: 0x721B664
	public void PauseDownload(bool isPause, bool is_auto_pause) { }

	// RVA: 0x721B794 Offset: 0x721B794 VA: 0x721B794
	public long Update(float time) { }

	// RVA: 0x721BD34 Offset: 0x721BD34 VA: 0x721BD34
	private long UpdateDownload(float time) { }

	// RVA: 0x721B7BC Offset: 0x721B7BC VA: 0x721B7BC
	public long UpdateInBackgroundDownload(float time) { }

	// RVA: 0x721C454 Offset: 0x721C454 VA: 0x721C454
	public bool IsFinished() { }

	// RVA: 0x721C508 Offset: 0x721C508 VA: 0x721C508
	public void WaitForMTHashFinish() { }

	// RVA: 0x721C5CC Offset: 0x721C5CC VA: 0x721C5CC
	public ResVersionInfo.FileInfo CurrentDownloadFileInfo() { }

	// RVA: 0x721C690 Offset: 0x721C690 VA: 0x721C690
	public void SetLoaderFinishedCallBack(Action<ResVersionInfo.FileInfo> call_back) { }

	// RVA: 0x721C3F8 Offset: 0x721C3F8 VA: 0x721C3F8
	private void LoaderRemoveAction(ResVersionInfo.FileInfo fileinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HashWorkerData // TypeDefIndex: 39176
{

	// Fields
	public List<ResHashFileLoader> loaders; // 0x10
	public ManualResetEvent doneEvent; // 0x18

	// Methods

	// RVA: 0x721A6EC Offset: 0x721A6EC VA: 0x721A6EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 39177
{

	// Fields
	public ResHashFileLoader loader; // 0x10
	public ResFileLoaderController <>4__this; // 0x18

	// Methods

	// RVA: 0x721ADC4 Offset: 0x721ADC4 VA: 0x721ADC4
	public void .ctor() { }

	// RVA: 0x721C698 Offset: 0x721C698 VA: 0x721C698
	internal void <poolHashWorker>b__0() { }
}
