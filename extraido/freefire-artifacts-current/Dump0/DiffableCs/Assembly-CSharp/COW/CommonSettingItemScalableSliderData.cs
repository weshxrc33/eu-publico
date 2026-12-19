// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonSettingItemScalableSliderData : CommonSettingItemDataBase // TypeDefIndex: 20240
{

	// Fields
	public Func<float> GetSliderValueFunc; // 0x60
	public Func<float, int> SliderValueProcess; // 0x68
	public Func<float, float> GetOrigionValue; // 0x70
	public Action<float> SetSliderValue; // 0x78
	public bool IsShowAdhesionPoint; // 0x80
	public Func<Vector3, Vector3> ResetAdhesionPoint; // 0x88
	public Func<float, float> Adhesion; // 0x90

	// Methods

	// RVA: 0x2FC2B50 Offset: 0x2FC2B50 VA: 0x2FC2B50
	public void .ctor() { }
}
