// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarExtraAmbient : MonoBehaviour // TypeDefIndex: 297
{

	// Fields
	public AvatarExtraAmbient.Part part; // 0x20
	public float ambient; // 0x24

	// Methods

	// RVA: 0x1FDA818 Offset: 0x1FDA818 VA: 0x1FDA818
	private void OnEnable() { }

	// RVA: 0x1FDA948 Offset: 0x1FDA948 VA: 0x1FDA948
	private void OnValidate() { }

	// RVA: 0x1FDA8B0 Offset: 0x1FDA8B0 VA: 0x1FDA8B0
	private void ApplyAmbient() { }

	// RVA: 0x1FDAA0C Offset: 0x1FDAA0C VA: 0x1FDAA0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Part // TypeDefIndex: 296
{

	// Fields
	public int value__; // 0x0
	public const AvatarExtraAmbient.Part Cloth = 0;
	public const AvatarExtraAmbient.Part Skin = 1;
}
