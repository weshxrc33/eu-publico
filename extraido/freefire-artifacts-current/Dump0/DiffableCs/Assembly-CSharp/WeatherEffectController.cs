// Dll : Assembly-CSharp.dll
// Namespace: 
public class WeatherEffectController : MonoBehaviour // TypeDefIndex: 441
{

	// Fields
	[SerializeField]
	[HideInInspector]
	public List<GameObject> gameObjects; // 0x20
	[SerializeField]
	[HideInInspector]
	public List<Color> blueList; // 0x28
	[HideInInspector]
	[SerializeField]
	public List<Color> yellowList; // 0x30
	[SerializeField]
	[HideInInspector]
	public List<Color> redList; // 0x38
	private WeatherEffectController.MainColor m_MainColor; // 0x40
	private static readonly int m_EffectMainColor; // 0x0
	public static readonly int EffectAlpha; // 0x4

	// Methods

	// RVA: 0x3531974 Offset: 0x3531974 VA: 0x3531974
	public void AddNullData() { }

	// RVA: 0x3531BC8 Offset: 0x3531BC8 VA: 0x3531BC8
	public void RemoveData(int index) { }

	// RVA: 0x3531CA4 Offset: 0x3531CA4 VA: 0x3531CA4
	public void TrySetMainColor(WeatherEffectController.MainColor mainColor) { }

	// RVA: 0x3531EE4 Offset: 0x3531EE4 VA: 0x3531EE4
	public void TrySetAlpha(float ratio) { }

	// RVA: 0x35320A4 Offset: 0x35320A4 VA: 0x35320A4
	public WeatherEffectController.MainColor GetMainColor() { }

	// RVA: 0x35320AC Offset: 0x35320AC VA: 0x35320AC
	public void .ctor() { }

	// RVA: 0x35321D4 Offset: 0x35321D4 VA: 0x35321D4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MainColor // TypeDefIndex: 440
{

	// Fields
	public int value__; // 0x0
	public const WeatherEffectController.MainColor blue = 0;
	public const WeatherEffectController.MainColor yellow = 1;
	public const WeatherEffectController.MainColor red = 2;
}
