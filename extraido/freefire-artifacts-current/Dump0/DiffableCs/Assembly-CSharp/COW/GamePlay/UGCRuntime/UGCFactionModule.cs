// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCFactionModule : IUGCModule // TypeDefIndex: 38371
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private Dictionary<string, string> m_Entity2Faction; // 0x18

	// Methods

	// RVA: 0x6F90D9C Offset: 0x6F90D9C VA: 0x6F90D9C
	public UGCFactionModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6F90E14 Offset: 0x6F90E14 VA: 0x6F90E14 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6F90FB0 Offset: 0x6F90FB0 VA: 0x6F90FB0 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6F91014 Offset: 0x6F91014 VA: 0x6F91014 Slot: 6
	public void Destroy() { }

	// RVA: 0x6F9115C Offset: 0x6F9115C VA: 0x6F9115C
	public string GetEntityFaction(string entityID) { }

	// RVA: 0x6F91238 Offset: 0x6F91238 VA: 0x6F91238
	private void OnReceiveUpdatingMsg(UgcFactionModuleJoinContext ctx) { }

	// RVA: 0x6F9148C Offset: 0x6F9148C VA: 0x6F9148C
	public void .ctor() { }
}
