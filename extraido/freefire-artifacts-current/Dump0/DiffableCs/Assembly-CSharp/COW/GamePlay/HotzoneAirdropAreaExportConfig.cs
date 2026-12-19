// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[RequireComponent]
public class HotzoneAirdropAreaExportConfig : MonoBehaviour // TypeDefIndex: 35312
{

	// Fields
	[Tooltip("Target LevelHotzone.uniqueID; multiple areas may bind the same Hotzone.")]
	public uint bindhotzoneid; // 0x20
	[Tooltip("Full world length (X) and width (Z). Transform scale is ignored.")]
	public Vector2 size; // 0x24
	[Tooltip("World Y rotation in degrees. Transform rotation is ignored.")]
	public float rot; // 0x2C

	// Methods

	// RVA: 0x6218C70 Offset: 0x6218C70 VA: 0x6218C70
	public void .ctor() { }
}
