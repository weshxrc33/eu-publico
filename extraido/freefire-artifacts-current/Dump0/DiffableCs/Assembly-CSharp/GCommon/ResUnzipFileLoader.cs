// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResUnzipFileLoader : ResFileLoader, ICopyToBackground // TypeDefIndex: 39169
{

	// Fields
	public string OutputPath; // 0x50
	public Action<string, ResUnzipFileLoader> OnLoaded; // 0x58
	public int BufferSize; // 0x60
	private GZipInputStream m_GZipStream; // 0x68
	private FileStream m_OutputStream; // 0x70
	private bool m_ReadOptimize; // 0x78
	private long m_SizeUnzipped; // 0x80
	private byte[] m_Buffer; // 0x88
	private bool m_IsFinished; // 0x90
	private SHA1CryptoServiceProvider m_HashWorker; // 0x98

	// Methods

	// RVA: 0x7212B5C Offset: 0x7212B5C VA: 0x7212B5C
	public void .ctor(bool OptimizeRead) { }

	// RVA: 0x7212BD8 Offset: 0x7212BD8 VA: 0x7212BD8 Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x7212E94 Offset: 0x7212E94 VA: 0x7212E94 Slot: 10
	public override bool HasStarted() { }

	// RVA: 0x7212EA4 Offset: 0x7212EA4 VA: 0x7212EA4 Slot: 6
	public override bool IsFinished() { }

	// RVA: 0x7212EAC Offset: 0x7212EAC VA: 0x7212EAC Slot: 11
	protected override void OnUpdate(float time) { }

	// RVA: 0x721336C Offset: 0x721336C VA: 0x721336C Slot: 12
	protected override void OnUpdateInThread(float time) { }

	// RVA: 0x72133AC Offset: 0x72133AC VA: 0x72133AC Slot: 9
	protected override void OnNotify() { }

	// RVA: 0x7213534 Offset: 0x7213534 VA: 0x7213534 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x72136A4 Offset: 0x72136A4 VA: 0x72136A4 Slot: 5
	public override bool IsTimeout(float time) { }

	// RVA: 0x7213608 Offset: 0x7213608 VA: 0x7213608
	public void CloseInput() { }

	// RVA: 0x72134DC Offset: 0x72134DC VA: 0x72134DC
	private void CloseOutput() { }

	// RVA: 0x7213660 Offset: 0x7213660 VA: 0x7213660
	private void ClearHashWorker() { }

	// RVA: 0x72136AC Offset: 0x72136AC VA: 0x72136AC Slot: 16
	public ResFileLoader CopyToBackGroundLoader() { }
}
