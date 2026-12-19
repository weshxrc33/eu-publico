// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResHashFileLoader : ResFileLoader // TypeDefIndex: 39170
{

	// Fields
	public Action<string, ResHashFileLoader> OnLoaded; // 0x50
	private FileStream m_FileStream; // 0x58
	private long m_SizeHashed; // 0x60
	private byte[] m_Buffer; // 0x68
	private bool m_IsFinished; // 0x70
	private SHA1CryptoServiceProvider m_HashWorker; // 0x78

	// Methods

	// RVA: 0x72136DC Offset: 0x72136DC VA: 0x72136DC Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x7213920 Offset: 0x7213920 VA: 0x7213920 Slot: 10
	public override bool HasStarted() { }

	// RVA: 0x7213930 Offset: 0x7213930 VA: 0x7213930 Slot: 6
	public override bool IsFinished() { }

	// RVA: 0x7213938 Offset: 0x7213938 VA: 0x7213938 Slot: 11
	protected override void OnUpdate(float time) { }

	// RVA: 0x7213DB4 Offset: 0x7213DB4 VA: 0x7213DB4 Slot: 9
	protected override void OnNotify() { }

	// RVA: 0x7213EA4 Offset: 0x7213EA4 VA: 0x7213EA4 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x7213FA4 Offset: 0x7213FA4 VA: 0x7213FA4 Slot: 5
	public override bool IsTimeout(float time) { }

	// RVA: 0x7213F1C Offset: 0x7213F1C VA: 0x7213F1C
	public void CloseInput() { }

	// RVA: 0x7213F60 Offset: 0x7213F60 VA: 0x7213F60
	private void ClearHashWorker() { }

	// RVA: 0x7213FAC Offset: 0x7213FAC VA: 0x7213FAC
	public void .ctor() { }
}
