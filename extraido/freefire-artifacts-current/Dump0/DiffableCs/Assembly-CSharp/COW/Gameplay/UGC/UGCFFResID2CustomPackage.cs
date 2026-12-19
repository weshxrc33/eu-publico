// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCFFResID2CustomPackage : UGCICodeResourcePackage // TypeDefIndex: 33275
{

	// Fields
	protected Dictionary<string, ResourceID> m_resUUID2ResourceID; // 0x10

	// Methods

	// RVA: 0x58F0C28 Offset: 0x58F0C28 VA: 0x58F0C28 Slot: 4
	public override bool IsHaveResource(string uuid) { }

	// RVA: 0x58F0CE0 Offset: 0x58F0CE0 VA: 0x58F0CE0 Slot: 5
	public override bool LoadToUGCResourceByUUID(string uuid, UGCResource ugcResource, Action<bool, UGCResource> callback) { }

	// RVA: 0x58F0F88 Offset: 0x58F0F88 VA: 0x58F0F88
	protected void add(UGCResourcePackage pck, string resUUID, ResourceID resID) { }

	// RVA: 0x58F1104 Offset: 0x58F1104 VA: 0x58F1104
	public void .ctor() { }

	// RVA: 0x58F110C Offset: 0x58F110C VA: 0x58F110C
	public bool <>iFixBaseProxy_IsHaveResource(string P0) { }

	// RVA: 0x58F1114 Offset: 0x58F1114 VA: 0x58F1114
	public bool <>iFixBaseProxy_LoadToUGCResourceByUUID(string P0, UGCResource P1, Action<bool, UGCResource> P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 33274
{

	// Fields
	public UGCResource ugcResource; // 0x10
	public Action<bool, UGCResource> callback; // 0x18

	// Methods

	// RVA: 0x58F0F80 Offset: 0x58F0F80 VA: 0x58F0F80
	public void .ctor() { }

	// RVA: 0x58F111C Offset: 0x58F111C VA: 0x58F111C
	internal void <LoadToUGCResourceByUUID>b__0(uint tid, bool ret, Object ffRes) { }
}
