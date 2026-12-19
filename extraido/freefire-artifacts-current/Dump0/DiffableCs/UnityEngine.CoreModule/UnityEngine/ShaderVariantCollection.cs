// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public sealed class ShaderVariantCollection : Object // TypeDefIndex: 42476
{

	// Properties
	public int shaderCount { get; }
	public int variantCount { get; }
	public int warmedUpVariantCount { get; }
	public bool isWarmedUp { get; }

	// Methods

	// RVA: 0x8DA530C Offset: 0x8DA530C VA: 0x8DA530C
	public int get_shaderCount() { }

	// RVA: 0x8DA535C Offset: 0x8DA535C VA: 0x8DA535C
	public int get_variantCount() { }

	// RVA: 0x8DA53AC Offset: 0x8DA53AC VA: 0x8DA53AC
	public int get_warmedUpVariantCount() { }

	[NativeName("IsWarmedUp")]
	// RVA: 0x8DA53FC Offset: 0x8DA53FC VA: 0x8DA53FC
	public bool get_isWarmedUp() { }

	// RVA: 0x8DA544C Offset: 0x8DA544C VA: 0x8DA544C
	private bool AddVariant(Shader shader, PassType passType, string[] keywords) { }

	// RVA: 0x8DA54CC Offset: 0x8DA54CC VA: 0x8DA54CC
	private bool RemoveVariant(Shader shader, PassType passType, string[] keywords) { }

	// RVA: 0x8DA554C Offset: 0x8DA554C VA: 0x8DA554C
	private bool ContainsVariant(Shader shader, PassType passType, string[] keywords) { }

	[NativeName("ClearVariants")]
	// RVA: 0x8DA55CC Offset: 0x8DA55CC VA: 0x8DA55CC
	public void Clear() { }

	[NativeName("WarmupShaders")]
	// RVA: 0x8DA561C Offset: 0x8DA561C VA: 0x8DA561C
	public void WarmUp() { }

	[NativeName("WarmupShadersProgressively")]
	// RVA: 0x8DA566C Offset: 0x8DA566C VA: 0x8DA566C
	public bool WarmUpProgressively(int variantCount) { }

	[NativeName("WarmupShadersWithAdditionalLod")]
	// RVA: 0x8DA56D0 Offset: 0x8DA56D0 VA: 0x8DA56D0
	public void WarmupShadersWithAdditionalLod(int additionalLod) { }

	[NativeName("WarmupShadersProgressivelyWithAdditionalLod")]
	// RVA: 0x8DA5734 Offset: 0x8DA5734 VA: 0x8DA5734
	public bool WarmupShadersProgressivelyWithAdditionalLod(int variantCount, int additionalLod) { }

	[NativeName("CreateFromScript")]
	// RVA: 0x8DA57A0 Offset: 0x8DA57A0 VA: 0x8DA57A0
	private static void Internal_Create(ShaderVariantCollection svc) { }

	// RVA: 0x8DA57F0 Offset: 0x8DA57F0 VA: 0x8DA57F0
	public void .ctor() { }

	// RVA: 0x8DA58B4 Offset: 0x8DA58B4 VA: 0x8DA58B4
	public bool Add(ShaderVariantCollection.ShaderVariant variant) { }

	// RVA: 0x8DA5920 Offset: 0x8DA5920 VA: 0x8DA5920
	public bool Remove(ShaderVariantCollection.ShaderVariant variant) { }

	// RVA: 0x8DA598C Offset: 0x8DA598C VA: 0x8DA598C
	public bool Contains(ShaderVariantCollection.ShaderVariant variant) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public struct ShaderVariant // TypeDefIndex: 42475
{

	// Fields
	public Shader shader; // 0x0
	public PassType passType; // 0x8
	public string[] keywords; // 0x10
}
