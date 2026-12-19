// Dll : Assembly-CSharp.dll
// Namespace: 
public class SharedSceneObjectManager : MonoSingleton<SharedSceneObjectManager> // TypeDefIndex: 845
{

	// Fields
	private Dictionary<int, SharedSceneObjectRecord> objectDict; // 0x20

	// Methods

	// RVA: 0x6FC46B4 Offset: 0x6FC46B4 VA: 0x6FC46B4
	public void Register(SharedSceneObject obj, int key) { }

	// RVA: 0x6FC4924 Offset: 0x6FC4924 VA: 0x6FC4924
	public void Unregister(SharedSceneObject obj, int key) { }

	// RVA: 0x6FC4A54 Offset: 0x6FC4A54 VA: 0x6FC4A54 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x6FC4C90 Offset: 0x6FC4C90 VA: 0x6FC4C90
	public void .ctor() { }
}
