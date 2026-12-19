// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIKolSensiSettingSlider : CommonSettingItemDataBase // TypeDefIndex: 22414
{

	// Fields
	public bool IsSlider; // 0x5C
	public Func<float> GetSliderValueFunc; // 0x60
	public Action<float> SetSliderValue; // 0x68
	public float MinValue; // 0x70
	public float MaxValue; // 0x74
	public Func<float> OnMinusClick; // 0x78
	public Func<float> OnPlusClick; // 0x80

	// Methods

	// RVA: 0x3AB0B70 Offset: 0x3AB0B70 VA: 0x3AB0B70
	public void .ctor() { }
}
