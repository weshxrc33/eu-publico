// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LevelBalloonManager // TypeDefIndex: 13702
{

	// Fields
	private LinkedList<LevelBalloon> levelBalloonsList; // 0x10
	private readonly ResourceID[] balloonResourceIDs; // 0x18
	private readonly int maxBalloonNum; // 0x20

	// Methods

	// RVA: 0x68E826C Offset: 0x68E826C VA: 0x68E826C
	public LevelBalloon CreateBalloon(Vector3 pos) { }

	// RVA: 0x68E845C Offset: 0x68E845C VA: 0x68E845C
	private void CheckBalloonCapacity() { }

	// RVA: 0x68E80EC Offset: 0x68E80EC VA: 0x68E80EC
	public void OnBalloonDestroy(LinkedListNode<LevelBalloon> node) { }

	// RVA: 0x68E85B0 Offset: 0x68E85B0 VA: 0x68E85B0
	private ResourceID GetBalloonResource() { }

	// RVA: 0x68E863C Offset: 0x68E863C VA: 0x68E863C
	public void .ctor() { }
}
