// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class CSVThreadLoad : SingletonModule<CSVThreadLoad> // TypeDefIndex: 38999
{

	// Fields
	private Thread m_CSVThread; // 0x18
	private AutoResetEvent m_AutoEvent; // 0x20
	private AutoResetEvent m_AnoymousMappingTmpLock; // 0x28
	private bool m_NeedReleaseAnoymousMappingTmp; // 0x30
	private List<CSVThreadWork> m_RecvCSVWork; // 0x38
	private List<CSVThreadWork> m_TempRecvCSVWork; // 0x40

	// Methods

	// RVA: 0x71AA18C Offset: 0x71AA18C VA: 0x71AA18C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x71AA190 Offset: 0x71AA190 VA: 0x71AA190 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x71A9D14 Offset: 0x71A9D14 VA: 0x71A9D14
	public void StarCSVThread() { }

	// RVA: 0x71A9EB4 Offset: 0x71A9EB4 VA: 0x71A9EB4
	public void ClearCSVThreadAndSignal() { }

	// RVA: 0x71AA194 Offset: 0x71AA194 VA: 0x71AA194
	public void ProduceCSVWork(CSVThreadWork work) { }

	// RVA: 0x71AA3F8 Offset: 0x71AA3F8 VA: 0x71AA3F8
	public void UnregisterAnoymousMappingTmp() { }

	// RVA: 0x71AA53C Offset: 0x71AA53C VA: 0x71AA53C
	public void RleaseAnoymousMappingTmpLock() { }

	// RVA: 0x71AA550 Offset: 0x71AA550 VA: 0x71AA550
	public void RegisterAnoymousMappingTmp() { }

	// RVA: 0x71AA5A4 Offset: 0x71AA5A4 VA: 0x71AA5A4
	private void UnregisterAnoymousMappingTmpAndBlockThread() { }

	// RVA: 0x71AA36C Offset: 0x71AA36C VA: 0x71AA36C
	private void ProceedCSV() { }

	// RVA: 0x71AA688 Offset: 0x71AA688 VA: 0x71AA688
	private void OnCSVThread() { }

	// RVA: 0x71AADA0 Offset: 0x71AADA0 VA: 0x71AADA0
	public void .ctor() { }
}
