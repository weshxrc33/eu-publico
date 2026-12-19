// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewWeaponTransform : MonoBehaviour // TypeDefIndex: 13818
{

	// Fields
	public Vector3 localPos; // 0x20
	public Vector3 localScale; // 0x2C
	public Vector3 localQuaternion; // 0x38
	public Vector3 localQuaternionForMax; // 0x44
	public PreviewWeaponTransform.WeaponPreviewType previewType; // 0x50

	// Methods

	// RVA: 0x6A2F284 Offset: 0x6A2F284 VA: 0x6A2F284
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum WeaponPreviewType // TypeDefIndex: 13817
{

	// Fields
	public int value__; // 0x0
	public const PreviewWeaponTransform.WeaponPreviewType None = 0;
	public const PreviewWeaponTransform.WeaponPreviewType Blade = 1;
	public const PreviewWeaponTransform.WeaponPreviewType Scabbard = 2;
}
