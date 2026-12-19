// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class RequestCoolDownManager : SingletonModule<RequestCoolDownManager> // TypeDefIndex: 24575
{

	// Fields
	private Dictionary<string, Timer> m_CoolDownTimerDictionary; // 0x18

	// Methods

	// RVA: 0x4457990 Offset: 0x4457990 VA: 0x4457990 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44579EC Offset: 0x44579EC VA: 0x44579EC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4457A48 Offset: 0x4457A48 VA: 0x4457A48
	public bool CheckIsNeedRequest(string requestType, float CoolDownSecounds = 1) { }

	// RVA: 0x4457CC0 Offset: 0x4457CC0 VA: 0x4457CC0
	public void UpdateExpiredTime(string requestType, float CoolDownSecounds = 1) { }

	// RVA: 0x4457DE0 Offset: 0x4457DE0 VA: 0x4457DE0
	public void .ctor() { }
}
