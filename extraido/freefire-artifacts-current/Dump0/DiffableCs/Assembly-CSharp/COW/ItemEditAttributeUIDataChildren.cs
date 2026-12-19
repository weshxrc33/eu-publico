// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ItemEditAttributeUIDataChildren : ItemEditAttributeUIData_V2 // TypeDefIndex: 14188
{

	// Fields
	public ItemEditAttributeUIDataChildren.EChildType ChildType; // 0xB0

	// Methods

	// RVA: 0x77C0BAC Offset: 0x77C0BAC VA: 0x77C0BAC Slot: 4
	public override SceneEditItemAttributeUIType GetUIType() { }

	// RVA: 0x77B7B30 Offset: 0x77B7B30 VA: 0x77B7B30
	public void .ctor() { }

	// RVA: 0x77C0C04 Offset: 0x77C0C04 VA: 0x77C0C04
	public SceneEditItemAttributeUIType <>iFixBaseProxy_GetUIType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EChildType // TypeDefIndex: 14187
{

	// Fields
	public int value__; // 0x0
	public const ItemEditAttributeUIDataChildren.EChildType Normal = 0;
	public const ItemEditAttributeUIDataChildren.EChildType WayPoint = 1;
}
