// Dll : Assembly-CSharp.dll
// Namespace: 
public class DropGroup : MonoBehaviour // TypeDefIndex: 196
{

	// Fields
	[DisplayName("掉落波次ID")]
	public int DropGroupID; // 0x20
	[DisplayName("掉落波次高度")]
	public float Height; // 0x24
	[HideInInspector]
	public float Speed; // 0x28
	[DisplayName("掉落数量")]
	public int Num; // 0x2C
	public List<DropConfig> DropStartPoints; // 0x30

	// Methods

	// RVA: 0x1559EBC Offset: 0x1559EBC VA: 0x1559EBC
	public void .ctor() { }
}
