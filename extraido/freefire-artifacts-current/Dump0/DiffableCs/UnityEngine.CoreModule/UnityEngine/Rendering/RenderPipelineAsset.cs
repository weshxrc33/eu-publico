// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
public abstract class RenderPipelineAsset : ScriptableObject // TypeDefIndex: 42776
{

	// Properties
	public virtual string[] renderingLayerMaskNames { get; }
	public virtual string[] prefixedRenderingLayerMaskNames { get; }
	public virtual Material defaultMaterial { get; }
	public virtual Shader autodeskInteractiveShader { get; }
	public virtual Shader autodeskInteractiveTransparentShader { get; }
	public virtual Shader autodeskInteractiveMaskedShader { get; }
	public virtual Shader terrainDetailLitShader { get; }
	public virtual Shader terrainDetailGrassShader { get; }
	public virtual Shader terrainDetailGrassBillboardShader { get; }
	public virtual Material defaultParticleMaterial { get; }
	public virtual Material defaultLineMaterial { get; }
	public virtual Material defaultTerrainMaterial { get; }
	public virtual Material defaultUIMaterial { get; }
	public virtual Material defaultUIOverdrawMaterial { get; }
	public virtual Material defaultUIETC1SupportedMaterial { get; }
	public virtual Material default2DMaterial { get; }
	public virtual Material default2DMaskMaterial { get; }
	public virtual Shader defaultShader { get; }
	public virtual Shader defaultSpeedTree7Shader { get; }
	public virtual Shader defaultSpeedTree8Shader { get; }
	public virtual string renderPipelineShaderTag { get; }

	// Methods

	// RVA: 0x8DBF1F4 Offset: 0x8DBF1F4 VA: 0x8DBF1F4
	internal RenderPipeline InternalCreatePipeline() { }

	// RVA: 0x8DBF424 Offset: 0x8DBF424 VA: 0x8DBF424 Slot: 4
	public virtual string[] get_renderingLayerMaskNames() { }

	// RVA: 0x8DBF42C Offset: 0x8DBF42C VA: 0x8DBF42C Slot: 5
	public virtual string[] get_prefixedRenderingLayerMaskNames() { }

	// RVA: 0x8DBF434 Offset: 0x8DBF434 VA: 0x8DBF434 Slot: 6
	public virtual Material get_defaultMaterial() { }

	// RVA: 0x8DBF43C Offset: 0x8DBF43C VA: 0x8DBF43C Slot: 7
	public virtual Shader get_autodeskInteractiveShader() { }

	// RVA: 0x8DBF444 Offset: 0x8DBF444 VA: 0x8DBF444 Slot: 8
	public virtual Shader get_autodeskInteractiveTransparentShader() { }

	// RVA: 0x8DBF44C Offset: 0x8DBF44C VA: 0x8DBF44C Slot: 9
	public virtual Shader get_autodeskInteractiveMaskedShader() { }

	// RVA: 0x8DBF454 Offset: 0x8DBF454 VA: 0x8DBF454 Slot: 10
	public virtual Shader get_terrainDetailLitShader() { }

	// RVA: 0x8DBF45C Offset: 0x8DBF45C VA: 0x8DBF45C Slot: 11
	public virtual Shader get_terrainDetailGrassShader() { }

	// RVA: 0x8DBF464 Offset: 0x8DBF464 VA: 0x8DBF464 Slot: 12
	public virtual Shader get_terrainDetailGrassBillboardShader() { }

	// RVA: 0x8DBF46C Offset: 0x8DBF46C VA: 0x8DBF46C Slot: 13
	public virtual Material get_defaultParticleMaterial() { }

	// RVA: 0x8DBF474 Offset: 0x8DBF474 VA: 0x8DBF474 Slot: 14
	public virtual Material get_defaultLineMaterial() { }

	// RVA: 0x8DBF47C Offset: 0x8DBF47C VA: 0x8DBF47C Slot: 15
	public virtual Material get_defaultTerrainMaterial() { }

	// RVA: 0x8DBF484 Offset: 0x8DBF484 VA: 0x8DBF484 Slot: 16
	public virtual Material get_defaultUIMaterial() { }

	// RVA: 0x8DBF48C Offset: 0x8DBF48C VA: 0x8DBF48C Slot: 17
	public virtual Material get_defaultUIOverdrawMaterial() { }

	// RVA: 0x8DBF494 Offset: 0x8DBF494 VA: 0x8DBF494 Slot: 18
	public virtual Material get_defaultUIETC1SupportedMaterial() { }

	// RVA: 0x8DBF49C Offset: 0x8DBF49C VA: 0x8DBF49C Slot: 19
	public virtual Material get_default2DMaterial() { }

	// RVA: 0x8DBF4A4 Offset: 0x8DBF4A4 VA: 0x8DBF4A4 Slot: 20
	public virtual Material get_default2DMaskMaterial() { }

	// RVA: 0x8DBF4AC Offset: 0x8DBF4AC VA: 0x8DBF4AC Slot: 21
	public virtual Shader get_defaultShader() { }

	// RVA: 0x8DBF4B4 Offset: 0x8DBF4B4 VA: 0x8DBF4B4 Slot: 22
	public virtual Shader get_defaultSpeedTree7Shader() { }

	// RVA: 0x8DBF4BC Offset: 0x8DBF4BC VA: 0x8DBF4BC Slot: 23
	public virtual Shader get_defaultSpeedTree8Shader() { }

	// RVA: 0x8DBF4C4 Offset: 0x8DBF4C4 VA: 0x8DBF4C4 Slot: 24
	public virtual string get_renderPipelineShaderTag() { }

	//  Slot: 25
	protected abstract RenderPipeline CreatePipeline();

	// RVA: 0x8DBF55C Offset: 0x8DBF55C VA: 0x8DBF55C Slot: 26
	protected virtual void OnValidate() { }

	// RVA: 0x8DBFBBC Offset: 0x8DBFBBC VA: 0x8DBFBBC Slot: 27
	protected virtual void OnDisable() { }

	// RVA: 0x8DBFC24 Offset: 0x8DBFC24 VA: 0x8DBFC24
	protected void .ctor() { }
}
