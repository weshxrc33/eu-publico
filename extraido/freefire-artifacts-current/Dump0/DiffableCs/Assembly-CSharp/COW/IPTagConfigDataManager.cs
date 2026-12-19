// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class IPTagConfigDataManager : SingletonModule<IPTagConfigDataManager> // TypeDefIndex: 24518
{

	// Fields
	private Dictionary<uint, IPTagConfigData> m_IPTagConfigDict; // 0x18

	// Methods

	// RVA: 0x442B224 Offset: 0x442B224 VA: 0x442B224 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x442B31C Offset: 0x442B31C VA: 0x442B31C
	public void ProcessServerIPTagConfigData(CSGetIPTagConfigRes res) { }

	// RVA: 0x442B64C Offset: 0x442B64C VA: 0x442B64C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x442B6DC Offset: 0x442B6DC VA: 0x442B6DC Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x442B73C Offset: 0x442B73C VA: 0x442B73C
	public IPTagConfigData GetIPTagConfigData(uint id) { }

	// RVA: 0x442B7F8 Offset: 0x442B7F8 VA: 0x442B7F8
	public void .ctor() { }

	// RVA: 0x442B8A0 Offset: 0x442B8A0 VA: 0x442B8A0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
