// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ParticleVar : MonoBehaviour // TypeDefIndex: 35007
{

	// Fields
	public List<ParticleVar.Setting> Settings; // 0x20

	// Methods

	// RVA: 0x60D1954 Offset: 0x60D1954 VA: 0x60D1954
	private void OnEnable() { }

	// RVA: 0x60D19B0 Offset: 0x60D19B0 VA: 0x60D19B0
	public void Apply(string AJMECPJJKMB) { }

	// RVA: 0x60D1B3C Offset: 0x60D1B3C VA: 0x60D1B3C
	public void InternalApplySetting(ParticleVar.Setting JAFHGFBOELJ) { }

	// RVA: 0x60D207C Offset: 0x60D207C VA: 0x60D207C
	public static void TrySet(GameObject ECIBBMBDODB, string GFHPKLKJEJJ) { }

	// RVA: 0x60D21F8 Offset: 0x60D21F8 VA: 0x60D21F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HHMAONBHCAI // TypeDefIndex: 35003
{

	// Fields
	public int value__; // 0x0
	public const ParticleVar.HHMAONBHCAI Tint = 0;
	public const ParticleVar.HHMAONBHCAI Tritone = 1;
	public const ParticleVar.HHMAONBHCAI Colorama = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Setting // TypeDefIndex: 35005
{

	// Fields
	public string Name; // 0x10
	public List<ParticleVar.Setting.Binding> Bindings; // 0x18
	public ParticleVar.HHMAONBHCAI CCType; // 0x20
	public Color TintColor; // 0x24
	public Color Highlight; // 0x34
	public Color Midtone; // 0x44
	public Color Shadow; // 0x54
	public Gradient RampColor; // 0x68

	// Methods

	// RVA: 0x60D2284 Offset: 0x60D2284 VA: 0x60D2284
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Binding // TypeDefIndex: 35004
{

	// Fields
	public ParticleSystem ParticleSystem; // 0x10
	public float Weight; // 0x18

	// Methods

	// RVA: 0x60D2374 Offset: 0x60D2374 VA: 0x60D2374
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NIKELGAGBAA // TypeDefIndex: 35006
{

	// Fields
	public string AJMECPJJKMB; // 0x10

	// Methods

	// RVA: 0x60D1B34 Offset: 0x60D1B34 VA: 0x60D1B34
	public void .ctor() { }

	// RVA: 0x60D237C Offset: 0x60D237C VA: 0x60D237C
	internal bool DBBLJCHLGIE(ParticleVar.Setting ELODGGGIDLK) { }
}
