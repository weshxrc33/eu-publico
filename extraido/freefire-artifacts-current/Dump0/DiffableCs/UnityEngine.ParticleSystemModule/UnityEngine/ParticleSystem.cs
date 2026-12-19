// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[UsedByNativeCode]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[RequireComponent]
[NativeHeader(overflowDelegate = , circles = , <>1__state = , skipSpawnInBREvent = , endPos = , overflowDelegate = , outOfMemoryDelegate = , ItemMaterialNode1_NoAlpha = , <SlideNumber>k__BackingField = , , AnimType_LigthThenToFade = , , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , , , , , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , , , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , , progress = , Widget = , playableGraph = , time = , Header = , HasExplicitThis = , , , , , , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , , error = , externBeginRenderOverlays = , bytes = , , , , , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , playOnAwake = , duration = , , isDone = , error = , externBeginRenderOverlays = , bytes = , , , , HasExplicitThis = , , , , , , , System.Collections.Generic.IEnumerator<System.Object>.Current = , , , error = , externBeginRenderOverlays = , bytes = , , , )]
[NativeHeader(, systemDelegate = , endPos = , overflowDelegate = , outOfMemoryDelegate = , <isMask>k__BackingField = , nullReferenceDelegate = , ItemMaterialNode1_NoAlpha = , AnimType_LigthThenToFade = , )]
public sealed class ParticleSystem : Component // TypeDefIndex: 43739
{

	// Properties
	[Obsolete("startDelay property is deprecated. Use main.startDelay or main.startDelayMultiplier instead.", false)]
	public float startDelay { get; set; }
	[Obsolete("loop property is deprecated. Use main.loop instead.", false)]
	public bool loop { get; set; }
	[Obsolete("playOnAwake property is deprecated. Use main.playOnAwake instead.", false)]
	public bool playOnAwake { get; set; }
	[Obsolete("duration property is deprecated. Use main.duration instead.", false)]
	public float duration { get; }
	[Obsolete("playbackSpeed property is deprecated. Use main.simulationSpeed instead.", false)]
	public float playbackSpeed { get; set; }
	[Obsolete("enableEmission property is deprecated. Use emission.enabled instead.", false)]
	public bool enableEmission { get; set; }
	[Obsolete("emissionRate property is deprecated. Use emission.rateOverTime, emission.rateOverDistance, emission.rateOverTimeMultiplier or emission.rateOverDistanceMultiplier instead.", false)]
	public float emissionRate { get; set; }
	[Obsolete("startSpeed property is deprecated. Use main.startSpeed or main.startSpeedMultiplier instead.", false)]
	public float startSpeed { get; set; }
	[Obsolete("startSize property is deprecated. Use main.startSize or main.startSizeMultiplier instead.", false)]
	public float startSize { get; set; }
	[Obsolete("startColor property is deprecated. Use main.startColor instead.", false)]
	public Color startColor { get; set; }
	[Obsolete("startRotation property is deprecated. Use main.startRotation or main.startRotationMultiplier instead.", false)]
	public float startRotation { get; set; }
	[Obsolete("startRotation3D property is deprecated. Use main.startRotationX, main.startRotationY and main.startRotationZ instead. (Or main.startRotationXMultiplier, main.startRotationYMultiplier and main.startRotationZMultiplier).", false)]
	public Vector3 startRotation3D { get; set; }
	[Obsolete("startLifetime property is deprecated. Use main.startLifetime or main.startLifetimeMultiplier instead.", false)]
	public float startLifetime { get; set; }
	[Obsolete("gravityModifier property is deprecated. Use main.gravityModifier or main.gravityModifierMultiplier instead.", false)]
	public float gravityModifier { get; set; }
	[Obsolete("maxParticles property is deprecated. Use main.maxParticles instead.", false)]
	public int maxParticles { get; set; }
	[Obsolete("simulationSpace property is deprecated. Use main.simulationSpace instead.", false)]
	public ParticleSystemSimulationSpace simulationSpace { get; set; }
	[Obsolete("scalingMode property is deprecated. Use main.scalingMode instead.", false)]
	public ParticleSystemScalingMode scalingMode { get; set; }
	[Obsolete("automaticCullingEnabled property is deprecated. Use proceduralSimulationSupported instead (UnityUpgradable) -> proceduralSimulationSupported", true)]
	public bool automaticCullingEnabled { get; }
	public bool isPlaying { get; }
	public bool isEmitting { get; }
	public bool isStopped { get; }
	public bool isPaused { get; }
	public int particleCount { get; }
	public float time { get; set; }
	public float totalTime { get; }
	public uint randomSeed { get; set; }
	public bool useAutoRandomSeed { get; set; }
	public bool proceduralSimulationSupported { get; }
	public bool has3DParticleRotations { get; }
	public bool hasNonUniformParticleSizes { get; }
	public ParticleSystem.MainModule main { get; }
	public ParticleSystem.EmissionModule emission { get; }
	public ParticleSystem.ShapeModule shape { get; }
	public ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime { get; }
	public ParticleSystem.LimitVelocityOverLifetimeModule limitVelocityOverLifetime { get; }
	public ParticleSystem.InheritVelocityModule inheritVelocity { get; }
	public ParticleSystem.LifetimeByEmitterSpeedModule lifetimeByEmitterSpeed { get; }
	public ParticleSystem.ForceOverLifetimeModule forceOverLifetime { get; }
	public ParticleSystem.ColorOverLifetimeModule colorOverLifetime { get; }
	public ParticleSystem.ColorBySpeedModule colorBySpeed { get; }
	public ParticleSystem.SizeOverLifetimeModule sizeOverLifetime { get; }
	public ParticleSystem.SizeBySpeedModule sizeBySpeed { get; }
	public ParticleSystem.RotationOverLifetimeModule rotationOverLifetime { get; }
	public ParticleSystem.RotationBySpeedModule rotationBySpeed { get; }
	public ParticleSystem.ExternalForcesModule externalForces { get; }
	public ParticleSystem.NoiseModule noise { get; }
	public ParticleSystem.CollisionModule collision { get; }
	public ParticleSystem.TriggerModule trigger { get; }
	public ParticleSystem.SubEmittersModule subEmitters { get; }
	public ParticleSystem.TextureSheetAnimationModule textureSheetAnimation { get; }
	public ParticleSystem.LightsModule lights { get; }
	public ParticleSystem.TrailModule trails { get; }
	public ParticleSystem.CustomDataModule customData { get; }

	// Methods

	[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
	// RVA: 0x8DEC1C4 Offset: 0x8DEC1C4 VA: 0x8DEC1C4
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }

	[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
	// RVA: 0x8DEC418 Offset: 0x8DEC418 VA: 0x8DEC418
	public void Emit(ParticleSystem.Particle particle) { }

	// RVA: 0x8DEC47C Offset: 0x8DEC47C VA: 0x8DEC47C
	public float get_startDelay() { }

	// RVA: 0x8DEC570 Offset: 0x8DEC570 VA: 0x8DEC570
	public void set_startDelay(float value) { }

	// RVA: 0x8DEC644 Offset: 0x8DEC644 VA: 0x8DEC644
	public bool get_loop() { }

	// RVA: 0x8DEC70C Offset: 0x8DEC70C VA: 0x8DEC70C
	public void set_loop(bool value) { }

	// RVA: 0x8DEC7D8 Offset: 0x8DEC7D8 VA: 0x8DEC7D8
	public bool get_playOnAwake() { }

	// RVA: 0x8DEC8A0 Offset: 0x8DEC8A0 VA: 0x8DEC8A0
	public void set_playOnAwake(bool value) { }

	// RVA: 0x8DEC96C Offset: 0x8DEC96C VA: 0x8DEC96C
	public float get_duration() { }

	// RVA: 0x8DECA34 Offset: 0x8DECA34 VA: 0x8DECA34
	public float get_playbackSpeed() { }

	// RVA: 0x8DECAFC Offset: 0x8DECAFC VA: 0x8DECAFC
	public void set_playbackSpeed(float value) { }

	// RVA: 0x8DECBD0 Offset: 0x8DECBD0 VA: 0x8DECBD0
	public bool get_enableEmission() { }

	// RVA: 0x8DECCC4 Offset: 0x8DECCC4 VA: 0x8DECCC4
	public void set_enableEmission(bool value) { }

	// RVA: 0x8DECD90 Offset: 0x8DECD90 VA: 0x8DECD90
	public float get_emissionRate() { }

	// RVA: 0x8DECE58 Offset: 0x8DECE58 VA: 0x8DECE58
	public void set_emissionRate(float value) { }

	// RVA: 0x8DECFCC Offset: 0x8DECFCC VA: 0x8DECFCC
	public float get_startSpeed() { }

	// RVA: 0x8DED094 Offset: 0x8DED094 VA: 0x8DED094
	public void set_startSpeed(float value) { }

	// RVA: 0x8DED168 Offset: 0x8DED168 VA: 0x8DED168
	public float get_startSize() { }

	// RVA: 0x8DED230 Offset: 0x8DED230 VA: 0x8DED230
	public void set_startSize(float value) { }

	// RVA: 0x8DED304 Offset: 0x8DED304 VA: 0x8DED304
	public Color get_startColor() { }

	// RVA: 0x8DED414 Offset: 0x8DED414 VA: 0x8DED414
	public void set_startColor(Color value) { }

	// RVA: 0x8DED5F8 Offset: 0x8DED5F8 VA: 0x8DED5F8
	public float get_startRotation() { }

	// RVA: 0x8DED6C0 Offset: 0x8DED6C0 VA: 0x8DED6C0
	public void set_startRotation(float value) { }

	// RVA: 0x8DED794 Offset: 0x8DED794 VA: 0x8DED794
	public Vector3 get_startRotation3D() { }

	// RVA: 0x8DED984 Offset: 0x8DED984 VA: 0x8DED984
	public void set_startRotation3D(Vector3 value) { }

	// RVA: 0x8DEDBBC Offset: 0x8DEDBBC VA: 0x8DEDBBC
	public float get_startLifetime() { }

	// RVA: 0x8DEDC84 Offset: 0x8DEDC84 VA: 0x8DEDC84
	public void set_startLifetime(float value) { }

	// RVA: 0x8DEDD58 Offset: 0x8DEDD58 VA: 0x8DEDD58
	public float get_gravityModifier() { }

	// RVA: 0x8DEDE20 Offset: 0x8DEDE20 VA: 0x8DEDE20
	public void set_gravityModifier(float value) { }

	// RVA: 0x8DEDEF4 Offset: 0x8DEDEF4 VA: 0x8DEDEF4
	public int get_maxParticles() { }

	// RVA: 0x8DEDFBC Offset: 0x8DEDFBC VA: 0x8DEDFBC
	public void set_maxParticles(int value) { }

	// RVA: 0x8DEE088 Offset: 0x8DEE088 VA: 0x8DEE088
	public ParticleSystemSimulationSpace get_simulationSpace() { }

	// RVA: 0x8DEE150 Offset: 0x8DEE150 VA: 0x8DEE150
	public void set_simulationSpace(ParticleSystemSimulationSpace value) { }

	// RVA: 0x8DEE21C Offset: 0x8DEE21C VA: 0x8DEE21C
	public ParticleSystemScalingMode get_scalingMode() { }

	// RVA: 0x8DEE2E4 Offset: 0x8DEE2E4 VA: 0x8DEE2E4
	public void set_scalingMode(ParticleSystemScalingMode value) { }

	// RVA: 0x8DEE3B0 Offset: 0x8DEE3B0 VA: 0x8DEE3B0
	public bool get_automaticCullingEnabled() { }

	[NativeName("SyncJobs(false)->IsPlaying")]
	// RVA: 0x8DEE450 Offset: 0x8DEE450 VA: 0x8DEE450
	public bool get_isPlaying() { }

	[NativeName("SyncJobs(false)->IsEmitting")]
	// RVA: 0x8DEE4A0 Offset: 0x8DEE4A0 VA: 0x8DEE4A0
	public bool get_isEmitting() { }

	[NativeName("SyncJobs(false)->IsStopped")]
	// RVA: 0x8DEE4F0 Offset: 0x8DEE4F0 VA: 0x8DEE4F0
	public bool get_isStopped() { }

	[NativeName("SyncJobs(false)->IsPaused")]
	// RVA: 0x8DEE540 Offset: 0x8DEE540 VA: 0x8DEE540
	public bool get_isPaused() { }

	[NativeName("SyncJobs(false)->GetParticleCount")]
	// RVA: 0x8DEE590 Offset: 0x8DEE590 VA: 0x8DEE590
	public int get_particleCount() { }

	[NativeName("SyncJobs(false)->GetSecPosition")]
	// RVA: 0x8DEE5E0 Offset: 0x8DEE5E0 VA: 0x8DEE5E0
	public float get_time() { }

	[NativeName("SyncJobs(false)->SetSecPosition")]
	// RVA: 0x8DEE630 Offset: 0x8DEE630 VA: 0x8DEE630
	public void set_time(float value) { }

	[NativeName("SyncJobs(false)->GetTotalSecPosition")]
	// RVA: 0x8DEE694 Offset: 0x8DEE694 VA: 0x8DEE694
	public float get_totalTime() { }

	[NativeName("GetRandomSeed")]
	// RVA: 0x8DEE6E4 Offset: 0x8DEE6E4 VA: 0x8DEE6E4
	public uint get_randomSeed() { }

	[NativeName("SyncJobs(false)->SetRandomSeed")]
	// RVA: 0x8DEE734 Offset: 0x8DEE734 VA: 0x8DEE734
	public void set_randomSeed(uint value) { }

	[NativeName("GetAutoRandomSeed")]
	// RVA: 0x8DEE798 Offset: 0x8DEE798 VA: 0x8DEE798
	public bool get_useAutoRandomSeed() { }

	[NativeName("SyncJobs(false)->SetAutoRandomSeed")]
	// RVA: 0x8DEE7E8 Offset: 0x8DEE7E8 VA: 0x8DEE7E8
	public void set_useAutoRandomSeed(bool value) { }

	// RVA: 0x8DEE400 Offset: 0x8DEE400 VA: 0x8DEE400
	public bool get_proceduralSimulationSupported() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentSize", HasExplicitThis = true)]
	// RVA: 0x8DEE84C Offset: 0x8DEE84C VA: 0x8DEE84C
	internal float GetParticleCurrentSize(ref ParticleSystem.Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentSize3D", HasExplicitThis = true)]
	// RVA: 0x8DEE8B0 Offset: 0x8DEE8B0 VA: 0x8DEE8B0
	internal Vector3 GetParticleCurrentSize3D(ref ParticleSystem.Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentColor", HasExplicitThis = true)]
	// RVA: 0x8DEE990 Offset: 0x8DEE990 VA: 0x8DEE990
	internal Color32 GetParticleCurrentColor(ref ParticleSystem.Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleMeshIndex", HasExplicitThis = true)]
	// RVA: 0x8DEEA68 Offset: 0x8DEEA68 VA: 0x8DEEA68
	internal int GetParticleMeshIndex(ref ParticleSystem.Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetParticles", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DEEACC Offset: 0x8DEEACC VA: 0x8DEEACC
	public void SetParticles([Out] ParticleSystem.Particle[] particles, int size, int offset) { }

	// RVA: 0x8DEEB4C Offset: 0x8DEEB4C VA: 0x8DEEB4C
	public void SetParticles([Out] ParticleSystem.Particle[] particles, int size) { }

	// RVA: 0x8DEEBC0 Offset: 0x8DEEBC0 VA: 0x8DEEBC0
	public void SetParticles([Out] ParticleSystem.Particle[] particles) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetParticlesWithNativeArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DEEC34 Offset: 0x8DEEC34 VA: 0x8DEEC34
	private void SetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset) { }

	// RVA: 0x8DEECBC Offset: 0x8DEECBC VA: 0x8DEECBC
	public void SetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size, int offset) { }

	// RVA: 0x8DEED78 Offset: 0x8DEED78 VA: 0x8DEED78
	public void SetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size) { }

	// RVA: 0x8DEEE28 Offset: 0x8DEEE28 VA: 0x8DEEE28
	public void SetParticles([Out] NativeArray<ParticleSystem.Particle> particles) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticles", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DEEED4 Offset: 0x8DEEED4 VA: 0x8DEEED4
	public int GetParticles([Out] ParticleSystem.Particle[] particles, int size, int offset) { }

	// RVA: 0x8DEEF54 Offset: 0x8DEEF54 VA: 0x8DEEF54
	public int GetParticles([Out] ParticleSystem.Particle[] particles, int size) { }

	// RVA: 0x8DEEFC8 Offset: 0x8DEEFC8 VA: 0x8DEEFC8
	public int GetParticles([Out] ParticleSystem.Particle[] particles) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticlesWithNativeArray", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DEF03C Offset: 0x8DEF03C VA: 0x8DEF03C
	private int GetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset) { }

	// RVA: 0x8DEF0C4 Offset: 0x8DEF0C4 VA: 0x8DEF0C4
	public int GetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size, int offset) { }

	// RVA: 0x8DEF180 Offset: 0x8DEF180 VA: 0x8DEF180
	public int GetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size) { }

	// RVA: 0x8DEF230 Offset: 0x8DEF230 VA: 0x8DEF230
	public int GetParticles([Out] NativeArray<ParticleSystem.Particle> particles) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetCustomParticleData", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DEF2DC Offset: 0x8DEF2DC VA: 0x8DEF2DC
	public void SetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetCustomParticleData", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DEF348 Offset: 0x8DEF348 VA: 0x8DEF348
	public int GetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex) { }

	// RVA: 0x8DEF3B4 Offset: 0x8DEF3B4 VA: 0x8DEF3B4
	public ParticleSystem.PlaybackState GetPlaybackState() { }

	// RVA: 0x8DEF4B8 Offset: 0x8DEF4B8 VA: 0x8DEF4B8
	public void SetPlaybackState(ParticleSystem.PlaybackState playbackState) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetTrailData", HasExplicitThis = true)]
	// RVA: 0x8DEF580 Offset: 0x8DEF580 VA: 0x8DEF580
	private void GetTrailDataInternal(ref ParticleSystem.Trails trailData) { }

	// RVA: 0x8DEF5E4 Offset: 0x8DEF5E4 VA: 0x8DEF5E4
	public ParticleSystem.Trails GetTrails() { }

	// RVA: 0x8DEF85C Offset: 0x8DEF85C VA: 0x8DEF85C
	public int GetTrails(ref ParticleSystem.Trails trailData) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::SetTrailData", HasExplicitThis = true)]
	// RVA: 0x8DEF910 Offset: 0x8DEF910 VA: 0x8DEF910
	public void SetTrails(ParticleSystem.Trails trailData) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Simulate", HasExplicitThis = true)]
	// RVA: 0x8DEF9D8 Offset: 0x8DEF9D8 VA: 0x8DEF9D8
	public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep) { }

	// RVA: 0x8DEFA6C Offset: 0x8DEFA6C VA: 0x8DEFA6C
	public void Simulate(float t, bool withChildren, bool restart) { }

	// RVA: 0x8DEFAF4 Offset: 0x8DEFAF4 VA: 0x8DEFAF4
	public void Simulate(float t, bool withChildren) { }

	// RVA: 0x8DEFB60 Offset: 0x8DEFB60 VA: 0x8DEFB60
	public void Simulate(float t) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Play", HasExplicitThis = true)]
	// RVA: 0x8DEFBC0 Offset: 0x8DEFBC0 VA: 0x8DEFBC0
	public void Play(bool withChildren) { }

	// RVA: 0x8DEFC24 Offset: 0x8DEFC24 VA: 0x8DEFC24
	public void Play() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Pause", HasExplicitThis = true)]
	// RVA: 0x8DEFC7C Offset: 0x8DEFC7C VA: 0x8DEFC7C
	public void Pause(bool withChildren) { }

	// RVA: 0x8DEFCE0 Offset: 0x8DEFCE0 VA: 0x8DEFCE0
	public void Pause() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Stop", HasExplicitThis = true)]
	// RVA: 0x8DEFD38 Offset: 0x8DEFD38 VA: 0x8DEFD38
	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

	// RVA: 0x8DEFDA4 Offset: 0x8DEFDA4 VA: 0x8DEFDA4
	public void Stop(bool withChildren) { }

	// RVA: 0x8DEFE10 Offset: 0x8DEFE10 VA: 0x8DEFE10
	public void Stop() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Clear", HasExplicitThis = true)]
	// RVA: 0x8DEFE70 Offset: 0x8DEFE70 VA: 0x8DEFE70
	public void Clear(bool withChildren) { }

	// RVA: 0x8DEFED4 Offset: 0x8DEFED4 VA: 0x8DEFED4
	public void Clear() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::IsAlive", HasExplicitThis = true)]
	// RVA: 0x8DEFF2C Offset: 0x8DEFF2C VA: 0x8DEFF2C
	public bool IsAlive(bool withChildren) { }

	// RVA: 0x8DEFF90 Offset: 0x8DEFF90 VA: 0x8DEFF90
	public bool IsAlive() { }

	[RequiredByNativeCode]
	// RVA: 0x8DEFFE8 Offset: 0x8DEFFE8 VA: 0x8DEFFE8
	public void Emit(int count) { }

	[NativeName("SyncJobs()->Emit")]
	// RVA: 0x8DF004C Offset: 0x8DF004C VA: 0x8DF004C
	private void Emit_Internal(int count) { }

	[NativeName("SyncJobs()->EmitParticlesExternal")]
	// RVA: 0x8DF00B0 Offset: 0x8DF00B0 VA: 0x8DF00B0
	public void Emit(ParticleSystem.EmitParams emitParams, int count) { }

	[NativeName("SyncJobs()->EmitParticleExternal")]
	// RVA: 0x8DEC3B4 Offset: 0x8DEC3B4 VA: 0x8DEC3B4
	private void EmitOld_Internal(ref ParticleSystem.Particle particle) { }

	// RVA: 0x8DF0188 Offset: 0x8DF0188 VA: 0x8DF0188
	public void TriggerSubEmitter(int subEmitterIndex) { }

	// RVA: 0x8DF0260 Offset: 0x8DF0260 VA: 0x8DF0260
	public void TriggerSubEmitter(int subEmitterIndex, ref ParticleSystem.Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::TriggerSubEmitterForParticle", HasExplicitThis = true)]
	// RVA: 0x8DF02EC Offset: 0x8DF02EC VA: 0x8DF02EC
	internal void TriggerSubEmitterForParticle(int subEmitterIndex, ParticleSystem.Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::TriggerSubEmitter", HasExplicitThis = true)]
	// RVA: 0x8DF01F4 Offset: 0x8DF01F4 VA: 0x8DF01F4
	public void TriggerSubEmitter(int subEmitterIndex, List<ParticleSystem.Particle> particles) { }

	[FreeFunction(Name = "ParticleSystemGeometryJob::ResetPreMappedBufferMemory")]
	// RVA: 0x8DF03C4 Offset: 0x8DF03C4 VA: 0x8DF03C4
	public static void ResetPreMappedBufferMemory() { }

	[FreeFunction(Name = "ParticleSystemGeometryJob::SetMaximumPreMappedBufferCounts")]
	// RVA: 0x8DF0404 Offset: 0x8DF0404 VA: 0x8DF0404
	public static void SetMaximumPreMappedBufferCounts(int vertexBuffersCount, int indexBuffersCount) { }

	[NativeName("SetUsesAxisOfRotation")]
	// RVA: 0x8DF0468 Offset: 0x8DF0468 VA: 0x8DF0468
	public void AllocateAxisOfRotationAttribute() { }

	[NativeName("SetUsesMeshIndex")]
	// RVA: 0x8DF04B8 Offset: 0x8DF04B8 VA: 0x8DF04B8
	public void AllocateMeshIndexAttribute() { }

	[NativeName("SetUsesCustomData")]
	// RVA: 0x8DF0508 Offset: 0x8DF0508 VA: 0x8DF0508
	public void AllocateCustomDataAttribute(ParticleSystemCustomData stream) { }

	[NativeName("Has3DParticleRotations")]
	// RVA: 0x8DF056C Offset: 0x8DF056C VA: 0x8DF056C
	public bool get_has3DParticleRotations() { }

	[NativeName("HasNonUniformParticleSizes")]
	// RVA: 0x8DF05BC Offset: 0x8DF05BC VA: 0x8DF05BC
	public bool get_hasNonUniformParticleSizes() { }

	// RVA: 0x8DF060C Offset: 0x8DF060C VA: 0x8DF060C
	internal void* GetManagedJobData() { }

	// RVA: 0x8DF065C Offset: 0x8DF065C VA: 0x8DF065C
	internal JobHandle GetManagedJobHandle() { }

	// RVA: 0x8DF071C Offset: 0x8DF071C VA: 0x8DF071C
	internal void SetManagedJobHandle(JobHandle handle) { }

	[FreeFunction("ScheduleManagedJob", ThrowsException = true)]
	// RVA: 0x8DF07F0 Offset: 0x8DF07F0 VA: 0x8DF07F0
	internal static JobHandle ScheduleManagedJob(ref JobsUtility.JobScheduleParameters parameters, void* additionalData) { }

	[ThreadSafe]
	// RVA: 0x8DF08C8 Offset: 0x8DF08C8 VA: 0x8DF08C8
	internal static void CopyManagedJobData(void* systemPtr, out NativeParticleData particleData) { }

	// RVA: 0x8DEC4F4 Offset: 0x8DEC4F4 VA: 0x8DEC4F4
	public ParticleSystem.MainModule get_main() { }

	// RVA: 0x8DECC48 Offset: 0x8DECC48 VA: 0x8DECC48
	public ParticleSystem.EmissionModule get_emission() { }

	// RVA: 0x8DF093C Offset: 0x8DF093C VA: 0x8DF093C
	public ParticleSystem.ShapeModule get_shape() { }

	// RVA: 0x8DF0970 Offset: 0x8DF0970 VA: 0x8DF0970
	public ParticleSystem.VelocityOverLifetimeModule get_velocityOverLifetime() { }

	// RVA: 0x8DF09A4 Offset: 0x8DF09A4 VA: 0x8DF09A4
	public ParticleSystem.LimitVelocityOverLifetimeModule get_limitVelocityOverLifetime() { }

	// RVA: 0x8DF09D8 Offset: 0x8DF09D8 VA: 0x8DF09D8
	public ParticleSystem.InheritVelocityModule get_inheritVelocity() { }

	// RVA: 0x8DF0A0C Offset: 0x8DF0A0C VA: 0x8DF0A0C
	public ParticleSystem.LifetimeByEmitterSpeedModule get_lifetimeByEmitterSpeed() { }

	// RVA: 0x8DF0A40 Offset: 0x8DF0A40 VA: 0x8DF0A40
	public ParticleSystem.ForceOverLifetimeModule get_forceOverLifetime() { }

	// RVA: 0x8DF0A74 Offset: 0x8DF0A74 VA: 0x8DF0A74
	public ParticleSystem.ColorOverLifetimeModule get_colorOverLifetime() { }

	// RVA: 0x8DF0AA8 Offset: 0x8DF0AA8 VA: 0x8DF0AA8
	public ParticleSystem.ColorBySpeedModule get_colorBySpeed() { }

	// RVA: 0x8DF0ADC Offset: 0x8DF0ADC VA: 0x8DF0ADC
	public ParticleSystem.SizeOverLifetimeModule get_sizeOverLifetime() { }

	// RVA: 0x8DF0B10 Offset: 0x8DF0B10 VA: 0x8DF0B10
	public ParticleSystem.SizeBySpeedModule get_sizeBySpeed() { }

	// RVA: 0x8DF0B44 Offset: 0x8DF0B44 VA: 0x8DF0B44
	public ParticleSystem.RotationOverLifetimeModule get_rotationOverLifetime() { }

	// RVA: 0x8DF0B78 Offset: 0x8DF0B78 VA: 0x8DF0B78
	public ParticleSystem.RotationBySpeedModule get_rotationBySpeed() { }

	// RVA: 0x8DF0BAC Offset: 0x8DF0BAC VA: 0x8DF0BAC
	public ParticleSystem.ExternalForcesModule get_externalForces() { }

	// RVA: 0x8DF0BE0 Offset: 0x8DF0BE0 VA: 0x8DF0BE0
	public ParticleSystem.NoiseModule get_noise() { }

	// RVA: 0x8DF0C14 Offset: 0x8DF0C14 VA: 0x8DF0C14
	public ParticleSystem.CollisionModule get_collision() { }

	// RVA: 0x8DF0C48 Offset: 0x8DF0C48 VA: 0x8DF0C48
	public ParticleSystem.TriggerModule get_trigger() { }

	// RVA: 0x8DF0C7C Offset: 0x8DF0C7C VA: 0x8DF0C7C
	public ParticleSystem.SubEmittersModule get_subEmitters() { }

	// RVA: 0x8DF0CB0 Offset: 0x8DF0CB0 VA: 0x8DF0CB0
	public ParticleSystem.TextureSheetAnimationModule get_textureSheetAnimation() { }

	// RVA: 0x8DF0CE4 Offset: 0x8DF0CE4 VA: 0x8DF0CE4
	public ParticleSystem.LightsModule get_lights() { }

	// RVA: 0x8DF0D18 Offset: 0x8DF0D18 VA: 0x8DF0D18
	public ParticleSystem.TrailModule get_trails() { }

	// RVA: 0x8DF0D4C Offset: 0x8DF0D4C VA: 0x8DF0D4C
	public ParticleSystem.CustomDataModule get_customData() { }

	// RVA: 0x8DF0D80 Offset: 0x8DF0D80 VA: 0x8DF0D80
	public void .ctor() { }

	// RVA: 0x8DEE924 Offset: 0x8DEE924 VA: 0x8DEE924
	private void GetParticleCurrentSize3D_Injected(ref ParticleSystem.Particle particle, out Vector3 ret) { }

	// RVA: 0x8DEE9FC Offset: 0x8DEE9FC VA: 0x8DEE9FC
	private void GetParticleCurrentColor_Injected(ref ParticleSystem.Particle particle, out Color32 ret) { }

	// RVA: 0x8DEF454 Offset: 0x8DEF454 VA: 0x8DEF454
	private void GetPlaybackState_Injected(out ParticleSystem.PlaybackState ret) { }

	// RVA: 0x8DEF51C Offset: 0x8DEF51C VA: 0x8DEF51C
	private void SetPlaybackState_Injected(ref ParticleSystem.PlaybackState playbackState) { }

	// RVA: 0x8DEF974 Offset: 0x8DEF974 VA: 0x8DEF974
	private void SetTrails_Injected(ref ParticleSystem.Trails trailData) { }

	// RVA: 0x8DF011C Offset: 0x8DF011C VA: 0x8DF011C
	private void Emit_Injected(ref ParticleSystem.EmitParams emitParams, int count) { }

	// RVA: 0x8DF0358 Offset: 0x8DF0358 VA: 0x8DF0358
	private void TriggerSubEmitterForParticle_Injected(int subEmitterIndex, ref ParticleSystem.Particle particle) { }

	// RVA: 0x8DF06B8 Offset: 0x8DF06B8 VA: 0x8DF06B8
	private void GetManagedJobHandle_Injected(out JobHandle ret) { }

	// RVA: 0x8DF078C Offset: 0x8DF078C VA: 0x8DF078C
	private void SetManagedJobHandle_Injected(ref JobHandle handle) { }

	// RVA: 0x8DF085C Offset: 0x8DF085C VA: 0x8DF085C
	private static void ScheduleManagedJob_Injected(ref JobsUtility.JobScheduleParameters parameters, void* additionalData, out JobHandle ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct MainModule // TypeDefIndex: 43699
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public float duration { get; set; }
	public bool loop { get; set; }
	public bool prewarm { get; set; }
	public ParticleSystem.MinMaxCurve startDelay { get; set; }
	public float startDelayMultiplier { get; set; }
	public ParticleSystem.MinMaxCurve startLifetime { get; set; }
	public float startLifetimeMultiplier { get; set; }
	public ParticleSystem.MinMaxCurve startSpeed { get; set; }
	public float startSpeedMultiplier { get; set; }
	public bool startSize3D { get; set; }
	[NativeName("StartSizeX")]
	public ParticleSystem.MinMaxCurve startSize { get; set; }
	[NativeName("StartSizeXMultiplier")]
	public float startSizeMultiplier { get; set; }
	public ParticleSystem.MinMaxCurve startSizeX { get; set; }
	public float startSizeXMultiplier { get; }
	public ParticleSystem.MinMaxCurve startSizeY { get; set; }
	public float startSizeYMultiplier { get; }
	public ParticleSystem.MinMaxCurve startSizeZ { get; set; }
	public float startSizeZMultiplier { get; }
	public bool startRotation3D { get; }
	[NativeName("StartRotationZ")]
	public ParticleSystem.MinMaxCurve startRotation { get; set; }
	[NativeName("StartRotationZMultiplier")]
	public float startRotationMultiplier { get; set; }
	public ParticleSystem.MinMaxCurve startRotationX { get; set; }
	public float startRotationXMultiplier { get; set; }
	public ParticleSystem.MinMaxCurve startRotationY { get; set; }
	public float startRotationYMultiplier { get; set; }
	public ParticleSystem.MinMaxCurve startRotationZ { get; set; }
	public float startRotationZMultiplier { get; set; }
	public float flipRotation { get; }
	public ParticleSystem.MinMaxGradient startColor { get; set; }
	public ParticleSystem.MinMaxCurve gravityModifier { get; }
	public float gravityModifierMultiplier { get; set; }
	public ParticleSystemSimulationSpace simulationSpace { get; set; }
	public Transform customSimulationSpace { set; }
	public float simulationSpeed { get; set; }
	public bool useUnscaledTime { get; }
	public ParticleSystemScalingMode scalingMode { get; set; }
	public bool playOnAwake { get; set; }
	public int maxParticles { get; set; }
	public ParticleSystemEmitterVelocityMode emitterVelocityMode { get; }
	public ParticleSystemStopAction stopAction { get; }
	public ParticleSystemRingBufferMode ringBufferMode { get; }
	public Vector2 ringBufferLoopRange { get; }
	public ParticleSystemCullingMode cullingMode { get; set; }

	// Methods

	// RVA: 0x8DF092C Offset: 0x8DF092C VA: 0x8DF092C
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DEC9E4 Offset: 0x8DEC9E4 VA: 0x8DEC9E4
	public float get_duration() { }

	[NativeThrows]
	// RVA: 0x8DF0E6C Offset: 0x8DF0E6C VA: 0x8DF0E6C
	public void set_duration(float value) { }

	// RVA: 0x8DEC6BC Offset: 0x8DEC6BC VA: 0x8DEC6BC
	public bool get_loop() { }

	[NativeThrows]
	// RVA: 0x8DEC774 Offset: 0x8DEC774 VA: 0x8DEC774
	public void set_loop(bool value) { }

	// RVA: 0x8DF1100 Offset: 0x8DF1100 VA: 0x8DF1100
	public bool get_prewarm() { }

	[NativeThrows]
	// RVA: 0x8DF11F0 Offset: 0x8DF11F0 VA: 0x8DF11F0
	public void set_prewarm(bool value) { }

	// RVA: 0x8DF131C Offset: 0x8DF131C VA: 0x8DF131C
	public ParticleSystem.MinMaxCurve get_startDelay() { }

	[NativeThrows]
	// RVA: 0x8DF145C Offset: 0x8DF145C VA: 0x8DF145C
	public void set_startDelay(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DEC520 Offset: 0x8DEC520 VA: 0x8DEC520
	public float get_startDelayMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DEC5E0 Offset: 0x8DEC5E0 VA: 0x8DEC5E0
	public void set_startDelayMultiplier(float value) { }

	// RVA: 0x8DF16E4 Offset: 0x8DF16E4 VA: 0x8DF16E4
	public ParticleSystem.MinMaxCurve get_startLifetime() { }

	[NativeThrows]
	// RVA: 0x8DF1824 Offset: 0x8DF1824 VA: 0x8DF1824
	public void set_startLifetime(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DEDC34 Offset: 0x8DEDC34 VA: 0x8DEDC34
	public float get_startLifetimeMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DEDCF4 Offset: 0x8DEDCF4 VA: 0x8DEDCF4
	public void set_startLifetimeMultiplier(float value) { }

	// RVA: 0x8DF1AAC Offset: 0x8DF1AAC VA: 0x8DF1AAC
	public ParticleSystem.MinMaxCurve get_startSpeed() { }

	[NativeThrows]
	// RVA: 0x8DF1BEC Offset: 0x8DF1BEC VA: 0x8DF1BEC
	public void set_startSpeed(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DED044 Offset: 0x8DED044 VA: 0x8DED044
	public float get_startSpeedMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DED104 Offset: 0x8DED104 VA: 0x8DED104
	public void set_startSpeedMultiplier(float value) { }

	// RVA: 0x8DF1E74 Offset: 0x8DF1E74 VA: 0x8DF1E74
	public bool get_startSize3D() { }

	[NativeThrows]
	// RVA: 0x8DF1F64 Offset: 0x8DF1F64 VA: 0x8DF1F64
	public void set_startSize3D(bool value) { }

	// RVA: 0x8DF2090 Offset: 0x8DF2090 VA: 0x8DF2090
	public ParticleSystem.MinMaxCurve get_startSize() { }

	[NativeThrows]
	// RVA: 0x8DF21D0 Offset: 0x8DF21D0 VA: 0x8DF21D0
	public void set_startSize(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DED1E0 Offset: 0x8DED1E0 VA: 0x8DED1E0
	public float get_startSizeMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DED2A0 Offset: 0x8DED2A0 VA: 0x8DED2A0
	public void set_startSizeMultiplier(float value) { }

	// RVA: 0x8DF2458 Offset: 0x8DF2458 VA: 0x8DF2458
	public ParticleSystem.MinMaxCurve get_startSizeX() { }

	[NativeThrows]
	// RVA: 0x8DF2598 Offset: 0x8DF2598 VA: 0x8DF2598
	public void set_startSizeX(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF26B8 Offset: 0x8DF26B8 VA: 0x8DF26B8
	public float get_startSizeXMultiplier() { }

	// RVA: 0x8DF27A8 Offset: 0x8DF27A8 VA: 0x8DF27A8
	public ParticleSystem.MinMaxCurve get_startSizeY() { }

	[NativeThrows]
	// RVA: 0x8DF28E8 Offset: 0x8DF28E8 VA: 0x8DF28E8
	public void set_startSizeY(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF2A08 Offset: 0x8DF2A08 VA: 0x8DF2A08
	public float get_startSizeYMultiplier() { }

	// RVA: 0x8DF2AF8 Offset: 0x8DF2AF8 VA: 0x8DF2AF8
	public ParticleSystem.MinMaxCurve get_startSizeZ() { }

	[NativeThrows]
	// RVA: 0x8DF2C38 Offset: 0x8DF2C38 VA: 0x8DF2C38
	public void set_startSizeZ(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF2D58 Offset: 0x8DF2D58 VA: 0x8DF2D58
	public float get_startSizeZMultiplier() { }

	// RVA: 0x8DF2E48 Offset: 0x8DF2E48 VA: 0x8DF2E48
	public bool get_startRotation3D() { }

	// RVA: 0x8DF2F38 Offset: 0x8DF2F38 VA: 0x8DF2F38
	public ParticleSystem.MinMaxCurve get_startRotation() { }

	[NativeThrows]
	// RVA: 0x8DF3078 Offset: 0x8DF3078 VA: 0x8DF3078
	public void set_startRotation(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DED670 Offset: 0x8DED670 VA: 0x8DED670
	public float get_startRotationMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DED730 Offset: 0x8DED730 VA: 0x8DED730
	public void set_startRotationMultiplier(float value) { }

	// RVA: 0x8DF3300 Offset: 0x8DF3300 VA: 0x8DF3300
	public ParticleSystem.MinMaxCurve get_startRotationX() { }

	[NativeThrows]
	// RVA: 0x8DF3440 Offset: 0x8DF3440 VA: 0x8DF3440
	public void set_startRotationX(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DED894 Offset: 0x8DED894 VA: 0x8DED894
	public float get_startRotationXMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DEDA90 Offset: 0x8DEDA90 VA: 0x8DEDA90
	public void set_startRotationXMultiplier(float value) { }

	// RVA: 0x8DF36C8 Offset: 0x8DF36C8 VA: 0x8DF36C8
	public ParticleSystem.MinMaxCurve get_startRotationY() { }

	[NativeThrows]
	// RVA: 0x8DF3808 Offset: 0x8DF3808 VA: 0x8DF3808
	public void set_startRotationY(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DED8E4 Offset: 0x8DED8E4 VA: 0x8DED8E4
	public float get_startRotationYMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DEDAF4 Offset: 0x8DEDAF4 VA: 0x8DEDAF4
	public void set_startRotationYMultiplier(float value) { }

	// RVA: 0x8DF3A90 Offset: 0x8DF3A90 VA: 0x8DF3A90
	public ParticleSystem.MinMaxCurve get_startRotationZ() { }

	[NativeThrows]
	// RVA: 0x8DF3BD0 Offset: 0x8DF3BD0 VA: 0x8DF3BD0
	public void set_startRotationZ(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DED934 Offset: 0x8DED934 VA: 0x8DED934
	public float get_startRotationZMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DEDB58 Offset: 0x8DEDB58 VA: 0x8DEDB58
	public void set_startRotationZMultiplier(float value) { }

	// RVA: 0x8DF3E58 Offset: 0x8DF3E58 VA: 0x8DF3E58
	public float get_flipRotation() { }

	// RVA: 0x8DED380 Offset: 0x8DED380 VA: 0x8DED380
	public ParticleSystem.MinMaxGradient get_startColor() { }

	[NativeThrows]
	// RVA: 0x8DED594 Offset: 0x8DED594 VA: 0x8DED594
	public void set_startColor(ParticleSystem.MinMaxGradient value) { }

	// RVA: 0x8DF40FC Offset: 0x8DF40FC VA: 0x8DF40FC
	public ParticleSystem.MinMaxCurve get_gravityModifier() { }

	// RVA: 0x8DEDDD0 Offset: 0x8DEDDD0 VA: 0x8DEDDD0
	public float get_gravityModifierMultiplier() { }

	[NativeThrows]
	// RVA: 0x8DEDE90 Offset: 0x8DEDE90 VA: 0x8DEDE90
	public void set_gravityModifierMultiplier(float value) { }

	// RVA: 0x8DEE100 Offset: 0x8DEE100 VA: 0x8DEE100
	public ParticleSystemSimulationSpace get_simulationSpace() { }

	[NativeThrows]
	// RVA: 0x8DEE1B8 Offset: 0x8DEE1B8 VA: 0x8DEE1B8
	public void set_simulationSpace(ParticleSystemSimulationSpace value) { }

	[NativeThrows]
	// RVA: 0x8DF450C Offset: 0x8DF450C VA: 0x8DF450C
	public void set_customSimulationSpace(Transform value) { }

	// RVA: 0x8DECAAC Offset: 0x8DECAAC VA: 0x8DECAAC
	public float get_simulationSpeed() { }

	[NativeThrows]
	// RVA: 0x8DECB6C Offset: 0x8DECB6C VA: 0x8DECB6C
	public void set_simulationSpeed(float value) { }

	// RVA: 0x8DF47A0 Offset: 0x8DF47A0 VA: 0x8DF47A0
	public bool get_useUnscaledTime() { }

	// RVA: 0x8DEE294 Offset: 0x8DEE294 VA: 0x8DEE294
	public ParticleSystemScalingMode get_scalingMode() { }

	[NativeThrows]
	// RVA: 0x8DEE34C Offset: 0x8DEE34C VA: 0x8DEE34C
	public void set_scalingMode(ParticleSystemScalingMode value) { }

	// RVA: 0x8DEC850 Offset: 0x8DEC850 VA: 0x8DEC850
	public bool get_playOnAwake() { }

	[NativeThrows]
	// RVA: 0x8DEC908 Offset: 0x8DEC908 VA: 0x8DEC908
	public void set_playOnAwake(bool value) { }

	// RVA: 0x8DEDF6C Offset: 0x8DEDF6C VA: 0x8DEDF6C
	public int get_maxParticles() { }

	[NativeThrows]
	// RVA: 0x8DEE024 Offset: 0x8DEE024 VA: 0x8DEE024
	public void set_maxParticles(int value) { }

	// RVA: 0x8DF4CC8 Offset: 0x8DF4CC8 VA: 0x8DF4CC8
	public ParticleSystemEmitterVelocityMode get_emitterVelocityMode() { }

	// RVA: 0x8DF4DB8 Offset: 0x8DF4DB8 VA: 0x8DF4DB8
	public ParticleSystemStopAction get_stopAction() { }

	// RVA: 0x8DF4EA8 Offset: 0x8DF4EA8 VA: 0x8DF4EA8
	public ParticleSystemRingBufferMode get_ringBufferMode() { }

	// RVA: 0x8DF4F98 Offset: 0x8DF4F98 VA: 0x8DF4F98
	public Vector2 get_ringBufferLoopRange() { }

	// RVA: 0x8DF50B0 Offset: 0x8DF50B0 VA: 0x8DF50B0
	public ParticleSystemCullingMode get_cullingMode() { }

	[NativeThrows]
	// RVA: 0x8DF51A0 Offset: 0x8DF51A0 VA: 0x8DF51A0
	public void set_cullingMode(ParticleSystemCullingMode value) { }

	// RVA: 0x8DF0DCC Offset: 0x8DF0DCC VA: 0x8DF0DCC
	private static float get_duration_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF0ED0 Offset: 0x8DF0ED0 VA: 0x8DF0ED0
	private static void set_duration_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF0F98 Offset: 0x8DF0F98 VA: 0x8DF0F98
	private static bool get_loop_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF1038 Offset: 0x8DF1038 VA: 0x8DF1038
	private static void set_loop_Injected(ref ParticleSystem.MainModule _unity_self, bool value) { }

	// RVA: 0x8DF1150 Offset: 0x8DF1150 VA: 0x8DF1150
	private static bool get_prewarm_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF1254 Offset: 0x8DF1254 VA: 0x8DF1254
	private static void set_prewarm_Injected(ref ParticleSystem.MainModule _unity_self, bool value) { }

	// RVA: 0x8DF138C Offset: 0x8DF138C VA: 0x8DF138C
	private static void get_startDelay_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF14C0 Offset: 0x8DF14C0 VA: 0x8DF14C0
	private static void set_startDelay_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF157C Offset: 0x8DF157C VA: 0x8DF157C
	private static float get_startDelayMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF161C Offset: 0x8DF161C VA: 0x8DF161C
	private static void set_startDelayMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF1754 Offset: 0x8DF1754 VA: 0x8DF1754
	private static void get_startLifetime_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF1888 Offset: 0x8DF1888 VA: 0x8DF1888
	private static void set_startLifetime_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF1944 Offset: 0x8DF1944 VA: 0x8DF1944
	private static float get_startLifetimeMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF19E4 Offset: 0x8DF19E4 VA: 0x8DF19E4
	private static void set_startLifetimeMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF1B1C Offset: 0x8DF1B1C VA: 0x8DF1B1C
	private static void get_startSpeed_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF1C50 Offset: 0x8DF1C50 VA: 0x8DF1C50
	private static void set_startSpeed_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF1D0C Offset: 0x8DF1D0C VA: 0x8DF1D0C
	private static float get_startSpeedMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF1DAC Offset: 0x8DF1DAC VA: 0x8DF1DAC
	private static void set_startSpeedMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF1EC4 Offset: 0x8DF1EC4 VA: 0x8DF1EC4
	private static bool get_startSize3D_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF1FC8 Offset: 0x8DF1FC8 VA: 0x8DF1FC8
	private static void set_startSize3D_Injected(ref ParticleSystem.MainModule _unity_self, bool value) { }

	// RVA: 0x8DF2100 Offset: 0x8DF2100 VA: 0x8DF2100
	private static void get_startSize_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF2234 Offset: 0x8DF2234 VA: 0x8DF2234
	private static void set_startSize_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF22F0 Offset: 0x8DF22F0 VA: 0x8DF22F0
	private static float get_startSizeMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF2390 Offset: 0x8DF2390 VA: 0x8DF2390
	private static void set_startSizeMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF24C8 Offset: 0x8DF24C8 VA: 0x8DF24C8
	private static void get_startSizeX_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF25FC Offset: 0x8DF25FC VA: 0x8DF25FC
	private static void set_startSizeX_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF2708 Offset: 0x8DF2708 VA: 0x8DF2708
	private static float get_startSizeXMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF2818 Offset: 0x8DF2818 VA: 0x8DF2818
	private static void get_startSizeY_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF294C Offset: 0x8DF294C VA: 0x8DF294C
	private static void set_startSizeY_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF2A58 Offset: 0x8DF2A58 VA: 0x8DF2A58
	private static float get_startSizeYMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF2B68 Offset: 0x8DF2B68 VA: 0x8DF2B68
	private static void get_startSizeZ_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF2C9C Offset: 0x8DF2C9C VA: 0x8DF2C9C
	private static void set_startSizeZ_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF2DA8 Offset: 0x8DF2DA8 VA: 0x8DF2DA8
	private static float get_startSizeZMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF2E98 Offset: 0x8DF2E98 VA: 0x8DF2E98
	private static bool get_startRotation3D_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF2FA8 Offset: 0x8DF2FA8 VA: 0x8DF2FA8
	private static void get_startRotation_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF30DC Offset: 0x8DF30DC VA: 0x8DF30DC
	private static void set_startRotation_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF3198 Offset: 0x8DF3198 VA: 0x8DF3198
	private static float get_startRotationMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF3238 Offset: 0x8DF3238 VA: 0x8DF3238
	private static void set_startRotationMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF3370 Offset: 0x8DF3370 VA: 0x8DF3370
	private static void get_startRotationX_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF34A4 Offset: 0x8DF34A4 VA: 0x8DF34A4
	private static void set_startRotationX_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF3560 Offset: 0x8DF3560 VA: 0x8DF3560
	private static float get_startRotationXMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF3600 Offset: 0x8DF3600 VA: 0x8DF3600
	private static void set_startRotationXMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF3738 Offset: 0x8DF3738 VA: 0x8DF3738
	private static void get_startRotationY_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF386C Offset: 0x8DF386C VA: 0x8DF386C
	private static void set_startRotationY_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF3928 Offset: 0x8DF3928 VA: 0x8DF3928
	private static float get_startRotationYMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF39C8 Offset: 0x8DF39C8 VA: 0x8DF39C8
	private static void set_startRotationYMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF3B00 Offset: 0x8DF3B00 VA: 0x8DF3B00
	private static void get_startRotationZ_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF3C34 Offset: 0x8DF3C34 VA: 0x8DF3C34
	private static void set_startRotationZ_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF3CF0 Offset: 0x8DF3CF0 VA: 0x8DF3CF0
	private static float get_startRotationZMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF3D90 Offset: 0x8DF3D90 VA: 0x8DF3D90
	private static void set_startRotationZMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF3EA8 Offset: 0x8DF3EA8 VA: 0x8DF3EA8
	private static float get_flipRotation_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF3F48 Offset: 0x8DF3F48 VA: 0x8DF3F48
	private static void get_startColor_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxGradient ret) { }

	// RVA: 0x8DF4030 Offset: 0x8DF4030 VA: 0x8DF4030
	private static void set_startColor_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxGradient value) { }

	// RVA: 0x8DF416C Offset: 0x8DF416C VA: 0x8DF416C
	private static void get_gravityModifier_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF423C Offset: 0x8DF423C VA: 0x8DF423C
	private static float get_gravityModifierMultiplier_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF42DC Offset: 0x8DF42DC VA: 0x8DF42DC
	private static void set_gravityModifierMultiplier_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF43A4 Offset: 0x8DF43A4 VA: 0x8DF43A4
	private static ParticleSystemSimulationSpace get_simulationSpace_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4444 Offset: 0x8DF4444 VA: 0x8DF4444
	private static void set_simulationSpace_Injected(ref ParticleSystem.MainModule _unity_self, ParticleSystemSimulationSpace value) { }

	// RVA: 0x8DF4570 Offset: 0x8DF4570 VA: 0x8DF4570
	private static void set_customSimulationSpace_Injected(ref ParticleSystem.MainModule _unity_self, Transform value) { }

	// RVA: 0x8DF4638 Offset: 0x8DF4638 VA: 0x8DF4638
	private static float get_simulationSpeed_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF46D8 Offset: 0x8DF46D8 VA: 0x8DF46D8
	private static void set_simulationSpeed_Injected(ref ParticleSystem.MainModule _unity_self, float value) { }

	// RVA: 0x8DF47F0 Offset: 0x8DF47F0 VA: 0x8DF47F0
	private static bool get_useUnscaledTime_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4890 Offset: 0x8DF4890 VA: 0x8DF4890
	private static ParticleSystemScalingMode get_scalingMode_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4930 Offset: 0x8DF4930 VA: 0x8DF4930
	private static void set_scalingMode_Injected(ref ParticleSystem.MainModule _unity_self, ParticleSystemScalingMode value) { }

	// RVA: 0x8DF49F8 Offset: 0x8DF49F8 VA: 0x8DF49F8
	private static bool get_playOnAwake_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4A98 Offset: 0x8DF4A98 VA: 0x8DF4A98
	private static void set_playOnAwake_Injected(ref ParticleSystem.MainModule _unity_self, bool value) { }

	// RVA: 0x8DF4B60 Offset: 0x8DF4B60 VA: 0x8DF4B60
	private static int get_maxParticles_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4C00 Offset: 0x8DF4C00 VA: 0x8DF4C00
	private static void set_maxParticles_Injected(ref ParticleSystem.MainModule _unity_self, int value) { }

	// RVA: 0x8DF4D18 Offset: 0x8DF4D18 VA: 0x8DF4D18
	private static ParticleSystemEmitterVelocityMode get_emitterVelocityMode_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4E08 Offset: 0x8DF4E08 VA: 0x8DF4E08
	private static ParticleSystemStopAction get_stopAction_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4EF8 Offset: 0x8DF4EF8 VA: 0x8DF4EF8
	private static ParticleSystemRingBufferMode get_ringBufferMode_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF4FF4 Offset: 0x8DF4FF4 VA: 0x8DF4FF4
	private static void get_ringBufferLoopRange_Injected(ref ParticleSystem.MainModule _unity_self, out Vector2 ret) { }

	// RVA: 0x8DF5100 Offset: 0x8DF5100 VA: 0x8DF5100
	private static ParticleSystemCullingMode get_cullingMode_Injected(ref ParticleSystem.MainModule _unity_self) { }

	// RVA: 0x8DF5204 Offset: 0x8DF5204 VA: 0x8DF5204
	private static void set_cullingMode_Injected(ref ParticleSystem.MainModule _unity_self, ParticleSystemCullingMode value) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct EmissionModule // TypeDefIndex: 43700
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystem.MinMaxCurve rateOverTime { get; set; }
	public float rateOverTimeMultiplier { get; }
	public ParticleSystem.MinMaxCurve rateOverDistance { get; }
	public float rateOverDistanceMultiplier { get; }
	public int burstCount { get; }

	// Methods

	// RVA: 0x8DF0934 Offset: 0x8DF0934 VA: 0x8DF0934
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DECC74 Offset: 0x8DECC74 VA: 0x8DECC74
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8DECD2C Offset: 0x8DECD2C VA: 0x8DECD2C
	public void set_enabled(bool value) { }

	// RVA: 0x8DF5478 Offset: 0x8DF5478 VA: 0x8DF5478
	public ParticleSystem.MinMaxCurve get_rateOverTime() { }

	[NativeThrows]
	// RVA: 0x8DECF68 Offset: 0x8DECF68 VA: 0x8DECF68
	public void set_rateOverTime(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DECE08 Offset: 0x8DECE08 VA: 0x8DECE08
	public float get_rateOverTimeMultiplier() { }

	// RVA: 0x8DF5714 Offset: 0x8DF5714 VA: 0x8DF5714
	public ParticleSystem.MinMaxCurve get_rateOverDistance() { }

	// RVA: 0x8DF5854 Offset: 0x8DF5854 VA: 0x8DF5854
	public float get_rateOverDistanceMultiplier() { }

	// RVA: 0x8DF5944 Offset: 0x8DF5944 VA: 0x8DF5944
	public int GetBursts(ParticleSystem.Burst[] bursts) { }

	[NativeThrows]
	// RVA: 0x8DF5B24 Offset: 0x8DF5B24 VA: 0x8DF5B24
	public ParticleSystem.Burst GetBurst(int index) { }

	// RVA: 0x8DF5AD4 Offset: 0x8DF5AD4 VA: 0x8DF5AD4
	public int get_burstCount() { }

	// RVA: 0x8DF5310 Offset: 0x8DF5310 VA: 0x8DF5310
	private static bool get_enabled_Injected(ref ParticleSystem.EmissionModule _unity_self) { }

	// RVA: 0x8DF53B0 Offset: 0x8DF53B0 VA: 0x8DF53B0
	private static void set_enabled_Injected(ref ParticleSystem.EmissionModule _unity_self, bool value) { }

	// RVA: 0x8DF54E8 Offset: 0x8DF54E8 VA: 0x8DF54E8
	private static void get_rateOverTime_Injected(ref ParticleSystem.EmissionModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF55B8 Offset: 0x8DF55B8 VA: 0x8DF55B8
	private static void set_rateOverTime_Injected(ref ParticleSystem.EmissionModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DF5674 Offset: 0x8DF5674 VA: 0x8DF5674
	private static float get_rateOverTimeMultiplier_Injected(ref ParticleSystem.EmissionModule _unity_self) { }

	// RVA: 0x8DF5784 Offset: 0x8DF5784 VA: 0x8DF5784
	private static void get_rateOverDistance_Injected(ref ParticleSystem.EmissionModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF58A4 Offset: 0x8DF58A4 VA: 0x8DF58A4
	private static float get_rateOverDistanceMultiplier_Injected(ref ParticleSystem.EmissionModule _unity_self) { }

	// RVA: 0x8DF5BBC Offset: 0x8DF5BBC VA: 0x8DF5BBC
	private static void GetBurst_Injected(ref ParticleSystem.EmissionModule _unity_self, int index, out ParticleSystem.Burst ret) { }

	// RVA: 0x8DF5CB4 Offset: 0x8DF5CB4 VA: 0x8DF5CB4
	private static int get_burstCount_Injected(ref ParticleSystem.EmissionModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct ShapeModule // TypeDefIndex: 43701
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystemShapeType shapeType { get; set; }
	public float randomDirectionAmount { get; }
	public float sphericalDirectionAmount { get; }
	public float randomPositionAmount { get; }
	public bool alignToDirection { get; set; }
	public float radius { set; }
	public ParticleSystemShapeMultiModeValue radiusMode { get; }
	public float radiusSpread { get; }
	public ParticleSystem.MinMaxCurve radiusSpeed { get; }
	public float radiusSpeedMultiplier { get; }
	public float radiusThickness { get; }
	public float angle { get; set; }
	public float length { get; }
	public Vector3 boxThickness { get; }
	public ParticleSystemMeshShapeType meshShapeType { get; }
	public Mesh mesh { set; }
	public bool useMeshMaterialIndex { get; }
	public int meshMaterialIndex { get; }
	public bool useMeshColors { get; }
	public float normalOffset { get; }
	public ParticleSystemShapeMultiModeValue meshSpawnMode { get; set; }
	public float meshSpawnSpread { get; }
	public ParticleSystem.MinMaxCurve meshSpawnSpeed { get; }
	public float meshSpawnSpeedMultiplier { get; }
	public float arc { get; }
	public ParticleSystemShapeMultiModeValue arcMode { get; set; }
	public float arcSpread { get; }
	public ParticleSystem.MinMaxCurve arcSpeed { get; }
	public float arcSpeedMultiplier { get; }
	public float donutRadius { get; }
	public Vector3 position { get; set; }
	public Vector3 rotation { get; set; }
	public Vector3 scale { get; set; }
	public Texture2D texture { set; }
	public ParticleSystemShapeTextureChannel textureClipChannel { get; }
	public float textureClipThreshold { get; }
	public bool textureColorAffectsParticles { get; }
	public bool textureAlphaAffectsParticles { get; }
	public bool textureBilinearFiltering { get; }
	public int textureUVChannel { get; }

	// Methods

	// RVA: 0x8DF0968 Offset: 0x8DF0968 VA: 0x8DF0968
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DF5D98 Offset: 0x8DF5D98 VA: 0x8DF5D98
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8DF5E88 Offset: 0x8DF5E88 VA: 0x8DF5E88
	public void set_enabled(bool value) { }

	// RVA: 0x8DF5FB4 Offset: 0x8DF5FB4 VA: 0x8DF5FB4
	public ParticleSystemShapeType get_shapeType() { }

	[NativeThrows]
	// RVA: 0x8DF60A4 Offset: 0x8DF60A4 VA: 0x8DF60A4
	public void set_shapeType(ParticleSystemShapeType value) { }

	// RVA: 0x8DF61D0 Offset: 0x8DF61D0 VA: 0x8DF61D0
	public float get_randomDirectionAmount() { }

	// RVA: 0x8DF62C0 Offset: 0x8DF62C0 VA: 0x8DF62C0
	public float get_sphericalDirectionAmount() { }

	// RVA: 0x8DF63B0 Offset: 0x8DF63B0 VA: 0x8DF63B0
	public float get_randomPositionAmount() { }

	// RVA: 0x8DF64A0 Offset: 0x8DF64A0 VA: 0x8DF64A0
	public bool get_alignToDirection() { }

	[NativeThrows]
	// RVA: 0x8DF6590 Offset: 0x8DF6590 VA: 0x8DF6590
	public void set_alignToDirection(bool value) { }

	[NativeThrows]
	// RVA: 0x8DF66BC Offset: 0x8DF66BC VA: 0x8DF66BC
	public void set_radius(float value) { }

	// RVA: 0x8DF67E8 Offset: 0x8DF67E8 VA: 0x8DF67E8
	public ParticleSystemShapeMultiModeValue get_radiusMode() { }

	// RVA: 0x8DF68D8 Offset: 0x8DF68D8 VA: 0x8DF68D8
	public float get_radiusSpread() { }

	// RVA: 0x8DF69C8 Offset: 0x8DF69C8 VA: 0x8DF69C8
	public ParticleSystem.MinMaxCurve get_radiusSpeed() { }

	// RVA: 0x8DF6B08 Offset: 0x8DF6B08 VA: 0x8DF6B08
	public float get_radiusSpeedMultiplier() { }

	// RVA: 0x8DF6BF8 Offset: 0x8DF6BF8 VA: 0x8DF6BF8
	public float get_radiusThickness() { }

	// RVA: 0x8DF6CE8 Offset: 0x8DF6CE8 VA: 0x8DF6CE8
	public float get_angle() { }

	[NativeThrows]
	// RVA: 0x8DF6DD8 Offset: 0x8DF6DD8 VA: 0x8DF6DD8
	public void set_angle(float value) { }

	// RVA: 0x8DF6F04 Offset: 0x8DF6F04 VA: 0x8DF6F04
	public float get_length() { }

	// RVA: 0x8DF6FF4 Offset: 0x8DF6FF4 VA: 0x8DF6FF4
	public Vector3 get_boxThickness() { }

	// RVA: 0x8DF711C Offset: 0x8DF711C VA: 0x8DF711C
	public ParticleSystemMeshShapeType get_meshShapeType() { }

	[NativeThrows]
	// RVA: 0x8DF720C Offset: 0x8DF720C VA: 0x8DF720C
	public void set_mesh(Mesh value) { }

	// RVA: 0x8DF7338 Offset: 0x8DF7338 VA: 0x8DF7338
	public bool get_useMeshMaterialIndex() { }

	// RVA: 0x8DF7428 Offset: 0x8DF7428 VA: 0x8DF7428
	public int get_meshMaterialIndex() { }

	// RVA: 0x8DF7518 Offset: 0x8DF7518 VA: 0x8DF7518
	public bool get_useMeshColors() { }

	// RVA: 0x8DF7608 Offset: 0x8DF7608 VA: 0x8DF7608
	public float get_normalOffset() { }

	// RVA: 0x8DF76F8 Offset: 0x8DF76F8 VA: 0x8DF76F8
	public ParticleSystemShapeMultiModeValue get_meshSpawnMode() { }

	[NativeThrows]
	// RVA: 0x8DF77E8 Offset: 0x8DF77E8 VA: 0x8DF77E8
	public void set_meshSpawnMode(ParticleSystemShapeMultiModeValue value) { }

	// RVA: 0x8DF7914 Offset: 0x8DF7914 VA: 0x8DF7914
	public float get_meshSpawnSpread() { }

	// RVA: 0x8DF7A04 Offset: 0x8DF7A04 VA: 0x8DF7A04
	public ParticleSystem.MinMaxCurve get_meshSpawnSpeed() { }

	// RVA: 0x8DF7B44 Offset: 0x8DF7B44 VA: 0x8DF7B44
	public float get_meshSpawnSpeedMultiplier() { }

	// RVA: 0x8DF7C34 Offset: 0x8DF7C34 VA: 0x8DF7C34
	public float get_arc() { }

	// RVA: 0x8DF7D24 Offset: 0x8DF7D24 VA: 0x8DF7D24
	public ParticleSystemShapeMultiModeValue get_arcMode() { }

	[NativeThrows]
	// RVA: 0x8DF7E14 Offset: 0x8DF7E14 VA: 0x8DF7E14
	public void set_arcMode(ParticleSystemShapeMultiModeValue value) { }

	// RVA: 0x8DF7F40 Offset: 0x8DF7F40 VA: 0x8DF7F40
	public float get_arcSpread() { }

	// RVA: 0x8DF8030 Offset: 0x8DF8030 VA: 0x8DF8030
	public ParticleSystem.MinMaxCurve get_arcSpeed() { }

	// RVA: 0x8DF8170 Offset: 0x8DF8170 VA: 0x8DF8170
	public float get_arcSpeedMultiplier() { }

	// RVA: 0x8DF8260 Offset: 0x8DF8260 VA: 0x8DF8260
	public float get_donutRadius() { }

	// RVA: 0x8DF8350 Offset: 0x8DF8350 VA: 0x8DF8350
	public Vector3 get_position() { }

	[NativeThrows]
	// RVA: 0x8DF8478 Offset: 0x8DF8478 VA: 0x8DF8478
	public void set_position(Vector3 value) { }

	// RVA: 0x8DF85A8 Offset: 0x8DF85A8 VA: 0x8DF85A8
	public Vector3 get_rotation() { }

	[NativeThrows]
	// RVA: 0x8DF86D0 Offset: 0x8DF86D0 VA: 0x8DF86D0
	public void set_rotation(Vector3 value) { }

	// RVA: 0x8DF8800 Offset: 0x8DF8800 VA: 0x8DF8800
	public Vector3 get_scale() { }

	[NativeThrows]
	// RVA: 0x8DF8928 Offset: 0x8DF8928 VA: 0x8DF8928
	public void set_scale(Vector3 value) { }

	[NativeThrows]
	// RVA: 0x8DF8A58 Offset: 0x8DF8A58 VA: 0x8DF8A58
	public void set_texture(Texture2D value) { }

	// RVA: 0x8DF8B84 Offset: 0x8DF8B84 VA: 0x8DF8B84
	public ParticleSystemShapeTextureChannel get_textureClipChannel() { }

	// RVA: 0x8DF8C74 Offset: 0x8DF8C74 VA: 0x8DF8C74
	public float get_textureClipThreshold() { }

	// RVA: 0x8DF8D64 Offset: 0x8DF8D64 VA: 0x8DF8D64
	public bool get_textureColorAffectsParticles() { }

	// RVA: 0x8DF8E54 Offset: 0x8DF8E54 VA: 0x8DF8E54
	public bool get_textureAlphaAffectsParticles() { }

	// RVA: 0x8DF8F44 Offset: 0x8DF8F44 VA: 0x8DF8F44
	public bool get_textureBilinearFiltering() { }

	// RVA: 0x8DF9034 Offset: 0x8DF9034 VA: 0x8DF9034
	public int get_textureUVChannel() { }

	// RVA: 0x8DF5DE8 Offset: 0x8DF5DE8 VA: 0x8DF5DE8
	private static bool get_enabled_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF5EEC Offset: 0x8DF5EEC VA: 0x8DF5EEC
	private static void set_enabled_Injected(ref ParticleSystem.ShapeModule _unity_self, bool value) { }

	// RVA: 0x8DF6004 Offset: 0x8DF6004 VA: 0x8DF6004
	private static ParticleSystemShapeType get_shapeType_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6108 Offset: 0x8DF6108 VA: 0x8DF6108
	private static void set_shapeType_Injected(ref ParticleSystem.ShapeModule _unity_self, ParticleSystemShapeType value) { }

	// RVA: 0x8DF6220 Offset: 0x8DF6220 VA: 0x8DF6220
	private static float get_randomDirectionAmount_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6310 Offset: 0x8DF6310 VA: 0x8DF6310
	private static float get_sphericalDirectionAmount_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6400 Offset: 0x8DF6400 VA: 0x8DF6400
	private static float get_randomPositionAmount_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF64F0 Offset: 0x8DF64F0 VA: 0x8DF64F0
	private static bool get_alignToDirection_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF65F4 Offset: 0x8DF65F4 VA: 0x8DF65F4
	private static void set_alignToDirection_Injected(ref ParticleSystem.ShapeModule _unity_self, bool value) { }

	// RVA: 0x8DF6720 Offset: 0x8DF6720 VA: 0x8DF6720
	private static void set_radius_Injected(ref ParticleSystem.ShapeModule _unity_self, float value) { }

	// RVA: 0x8DF6838 Offset: 0x8DF6838 VA: 0x8DF6838
	private static ParticleSystemShapeMultiModeValue get_radiusMode_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6928 Offset: 0x8DF6928 VA: 0x8DF6928
	private static float get_radiusSpread_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6A38 Offset: 0x8DF6A38 VA: 0x8DF6A38
	private static void get_radiusSpeed_Injected(ref ParticleSystem.ShapeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF6B58 Offset: 0x8DF6B58 VA: 0x8DF6B58
	private static float get_radiusSpeedMultiplier_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6C48 Offset: 0x8DF6C48 VA: 0x8DF6C48
	private static float get_radiusThickness_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6D38 Offset: 0x8DF6D38 VA: 0x8DF6D38
	private static float get_angle_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF6E3C Offset: 0x8DF6E3C VA: 0x8DF6E3C
	private static void set_angle_Injected(ref ParticleSystem.ShapeModule _unity_self, float value) { }

	// RVA: 0x8DF6F54 Offset: 0x8DF6F54 VA: 0x8DF6F54
	private static float get_length_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7058 Offset: 0x8DF7058 VA: 0x8DF7058
	private static void get_boxThickness_Injected(ref ParticleSystem.ShapeModule _unity_self, out Vector3 ret) { }

	// RVA: 0x8DF716C Offset: 0x8DF716C VA: 0x8DF716C
	private static ParticleSystemMeshShapeType get_meshShapeType_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7270 Offset: 0x8DF7270 VA: 0x8DF7270
	private static void set_mesh_Injected(ref ParticleSystem.ShapeModule _unity_self, Mesh value) { }

	// RVA: 0x8DF7388 Offset: 0x8DF7388 VA: 0x8DF7388
	private static bool get_useMeshMaterialIndex_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7478 Offset: 0x8DF7478 VA: 0x8DF7478
	private static int get_meshMaterialIndex_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7568 Offset: 0x8DF7568 VA: 0x8DF7568
	private static bool get_useMeshColors_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7658 Offset: 0x8DF7658 VA: 0x8DF7658
	private static float get_normalOffset_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7748 Offset: 0x8DF7748 VA: 0x8DF7748
	private static ParticleSystemShapeMultiModeValue get_meshSpawnMode_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF784C Offset: 0x8DF784C VA: 0x8DF784C
	private static void set_meshSpawnMode_Injected(ref ParticleSystem.ShapeModule _unity_self, ParticleSystemShapeMultiModeValue value) { }

	// RVA: 0x8DF7964 Offset: 0x8DF7964 VA: 0x8DF7964
	private static float get_meshSpawnSpread_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7A74 Offset: 0x8DF7A74 VA: 0x8DF7A74
	private static void get_meshSpawnSpeed_Injected(ref ParticleSystem.ShapeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF7B94 Offset: 0x8DF7B94 VA: 0x8DF7B94
	private static float get_meshSpawnSpeedMultiplier_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7C84 Offset: 0x8DF7C84 VA: 0x8DF7C84
	private static float get_arc_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7D74 Offset: 0x8DF7D74 VA: 0x8DF7D74
	private static ParticleSystemShapeMultiModeValue get_arcMode_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF7E78 Offset: 0x8DF7E78 VA: 0x8DF7E78
	private static void set_arcMode_Injected(ref ParticleSystem.ShapeModule _unity_self, ParticleSystemShapeMultiModeValue value) { }

	// RVA: 0x8DF7F90 Offset: 0x8DF7F90 VA: 0x8DF7F90
	private static float get_arcSpread_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF80A0 Offset: 0x8DF80A0 VA: 0x8DF80A0
	private static void get_arcSpeed_Injected(ref ParticleSystem.ShapeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF81C0 Offset: 0x8DF81C0 VA: 0x8DF81C0
	private static float get_arcSpeedMultiplier_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF82B0 Offset: 0x8DF82B0 VA: 0x8DF82B0
	private static float get_donutRadius_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF83B4 Offset: 0x8DF83B4 VA: 0x8DF83B4
	private static void get_position_Injected(ref ParticleSystem.ShapeModule _unity_self, out Vector3 ret) { }

	// RVA: 0x8DF84EC Offset: 0x8DF84EC VA: 0x8DF84EC
	private static void set_position_Injected(ref ParticleSystem.ShapeModule _unity_self, ref Vector3 value) { }

	// RVA: 0x8DF860C Offset: 0x8DF860C VA: 0x8DF860C
	private static void get_rotation_Injected(ref ParticleSystem.ShapeModule _unity_self, out Vector3 ret) { }

	// RVA: 0x8DF8744 Offset: 0x8DF8744 VA: 0x8DF8744
	private static void set_rotation_Injected(ref ParticleSystem.ShapeModule _unity_self, ref Vector3 value) { }

	// RVA: 0x8DF8864 Offset: 0x8DF8864 VA: 0x8DF8864
	private static void get_scale_Injected(ref ParticleSystem.ShapeModule _unity_self, out Vector3 ret) { }

	// RVA: 0x8DF899C Offset: 0x8DF899C VA: 0x8DF899C
	private static void set_scale_Injected(ref ParticleSystem.ShapeModule _unity_self, ref Vector3 value) { }

	// RVA: 0x8DF8ABC Offset: 0x8DF8ABC VA: 0x8DF8ABC
	private static void set_texture_Injected(ref ParticleSystem.ShapeModule _unity_self, Texture2D value) { }

	// RVA: 0x8DF8BD4 Offset: 0x8DF8BD4 VA: 0x8DF8BD4
	private static ParticleSystemShapeTextureChannel get_textureClipChannel_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF8CC4 Offset: 0x8DF8CC4 VA: 0x8DF8CC4
	private static float get_textureClipThreshold_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF8DB4 Offset: 0x8DF8DB4 VA: 0x8DF8DB4
	private static bool get_textureColorAffectsParticles_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF8EA4 Offset: 0x8DF8EA4 VA: 0x8DF8EA4
	private static bool get_textureAlphaAffectsParticles_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF8F94 Offset: 0x8DF8F94 VA: 0x8DF8F94
	private static bool get_textureBilinearFiltering_Injected(ref ParticleSystem.ShapeModule _unity_self) { }

	// RVA: 0x8DF9084 Offset: 0x8DF9084 VA: 0x8DF9084
	private static int get_textureUVChannel_Injected(ref ParticleSystem.ShapeModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct CollisionModule // TypeDefIndex: 43702
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public ParticleSystemCollisionType type { get; }
	public ParticleSystemCollisionMode mode { get; }
	public ParticleSystem.MinMaxCurve dampen { get; }
	public float dampenMultiplier { get; }
	public ParticleSystem.MinMaxCurve bounce { get; }
	public float bounceMultiplier { get; }
	public ParticleSystem.MinMaxCurve lifetimeLoss { get; }
	public float lifetimeLossMultiplier { get; }
	public float minKillSpeed { get; }
	public float maxKillSpeed { get; }
	public LayerMask collidesWith { get; }
	public bool enableDynamicColliders { get; }
	public int maxCollisionShapes { get; }
	public ParticleSystemCollisionQuality quality { get; }
	public float voxelSize { get; }
	public float radiusScale { get; }
	public bool sendCollisionMessages { get; }
	public float colliderForce { get; }
	public bool multiplyColliderForceByCollisionAngle { get; }
	public bool multiplyColliderForceByParticleSpeed { get; }
	public bool multiplyColliderForceByParticleSize { get; }
	[NativeThrows]
	public int planeCount { get; }

	// Methods

	// RVA: 0x8DF0C40 Offset: 0x8DF0C40 VA: 0x8DF0C40
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DF9168 Offset: 0x8DF9168 VA: 0x8DF9168
	public bool get_enabled() { }

	// RVA: 0x8DF9258 Offset: 0x8DF9258 VA: 0x8DF9258
	public ParticleSystemCollisionType get_type() { }

	// RVA: 0x8DF9348 Offset: 0x8DF9348 VA: 0x8DF9348
	public ParticleSystemCollisionMode get_mode() { }

	// RVA: 0x8DF9438 Offset: 0x8DF9438 VA: 0x8DF9438
	public ParticleSystem.MinMaxCurve get_dampen() { }

	// RVA: 0x8DF9578 Offset: 0x8DF9578 VA: 0x8DF9578
	public float get_dampenMultiplier() { }

	// RVA: 0x8DF9668 Offset: 0x8DF9668 VA: 0x8DF9668
	public ParticleSystem.MinMaxCurve get_bounce() { }

	// RVA: 0x8DF97A8 Offset: 0x8DF97A8 VA: 0x8DF97A8
	public float get_bounceMultiplier() { }

	// RVA: 0x8DF9898 Offset: 0x8DF9898 VA: 0x8DF9898
	public ParticleSystem.MinMaxCurve get_lifetimeLoss() { }

	// RVA: 0x8DF99D8 Offset: 0x8DF99D8 VA: 0x8DF99D8
	public float get_lifetimeLossMultiplier() { }

	// RVA: 0x8DF9AC8 Offset: 0x8DF9AC8 VA: 0x8DF9AC8
	public float get_minKillSpeed() { }

	// RVA: 0x8DF9BB8 Offset: 0x8DF9BB8 VA: 0x8DF9BB8
	public float get_maxKillSpeed() { }

	// RVA: 0x8DF9CA8 Offset: 0x8DF9CA8 VA: 0x8DF9CA8
	public LayerMask get_collidesWith() { }

	// RVA: 0x8DF9DC0 Offset: 0x8DF9DC0 VA: 0x8DF9DC0
	public bool get_enableDynamicColliders() { }

	// RVA: 0x8DF9EB0 Offset: 0x8DF9EB0 VA: 0x8DF9EB0
	public int get_maxCollisionShapes() { }

	// RVA: 0x8DF9FA0 Offset: 0x8DF9FA0 VA: 0x8DF9FA0
	public ParticleSystemCollisionQuality get_quality() { }

	// RVA: 0x8DFA090 Offset: 0x8DFA090 VA: 0x8DFA090
	public float get_voxelSize() { }

	// RVA: 0x8DFA180 Offset: 0x8DFA180 VA: 0x8DFA180
	public float get_radiusScale() { }

	// RVA: 0x8DFA270 Offset: 0x8DFA270 VA: 0x8DFA270
	public bool get_sendCollisionMessages() { }

	// RVA: 0x8DFA360 Offset: 0x8DFA360 VA: 0x8DFA360
	public float get_colliderForce() { }

	// RVA: 0x8DFA450 Offset: 0x8DFA450 VA: 0x8DFA450
	public bool get_multiplyColliderForceByCollisionAngle() { }

	// RVA: 0x8DFA540 Offset: 0x8DFA540 VA: 0x8DFA540
	public bool get_multiplyColliderForceByParticleSpeed() { }

	// RVA: 0x8DFA630 Offset: 0x8DFA630 VA: 0x8DFA630
	public bool get_multiplyColliderForceByParticleSize() { }

	// RVA: 0x8DFA720 Offset: 0x8DFA720 VA: 0x8DFA720
	public int get_planeCount() { }

	// RVA: 0x8DF91B8 Offset: 0x8DF91B8 VA: 0x8DF91B8
	private static bool get_enabled_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF92A8 Offset: 0x8DF92A8 VA: 0x8DF92A8
	private static ParticleSystemCollisionType get_type_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9398 Offset: 0x8DF9398 VA: 0x8DF9398
	private static ParticleSystemCollisionMode get_mode_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF94A8 Offset: 0x8DF94A8 VA: 0x8DF94A8
	private static void get_dampen_Injected(ref ParticleSystem.CollisionModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF95C8 Offset: 0x8DF95C8 VA: 0x8DF95C8
	private static float get_dampenMultiplier_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF96D8 Offset: 0x8DF96D8 VA: 0x8DF96D8
	private static void get_bounce_Injected(ref ParticleSystem.CollisionModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF97F8 Offset: 0x8DF97F8 VA: 0x8DF97F8
	private static float get_bounceMultiplier_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9908 Offset: 0x8DF9908 VA: 0x8DF9908
	private static void get_lifetimeLoss_Injected(ref ParticleSystem.CollisionModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DF9A28 Offset: 0x8DF9A28 VA: 0x8DF9A28
	private static float get_lifetimeLossMultiplier_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9B18 Offset: 0x8DF9B18 VA: 0x8DF9B18
	private static float get_minKillSpeed_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9C08 Offset: 0x8DF9C08 VA: 0x8DF9C08
	private static float get_maxKillSpeed_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9D04 Offset: 0x8DF9D04 VA: 0x8DF9D04
	private static void get_collidesWith_Injected(ref ParticleSystem.CollisionModule _unity_self, out LayerMask ret) { }

	// RVA: 0x8DF9E10 Offset: 0x8DF9E10 VA: 0x8DF9E10
	private static bool get_enableDynamicColliders_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9F00 Offset: 0x8DF9F00 VA: 0x8DF9F00
	private static int get_maxCollisionShapes_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DF9FF0 Offset: 0x8DF9FF0 VA: 0x8DF9FF0
	private static ParticleSystemCollisionQuality get_quality_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA0E0 Offset: 0x8DFA0E0 VA: 0x8DFA0E0
	private static float get_voxelSize_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA1D0 Offset: 0x8DFA1D0 VA: 0x8DFA1D0
	private static float get_radiusScale_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA2C0 Offset: 0x8DFA2C0 VA: 0x8DFA2C0
	private static bool get_sendCollisionMessages_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA3B0 Offset: 0x8DFA3B0 VA: 0x8DFA3B0
	private static float get_colliderForce_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA4A0 Offset: 0x8DFA4A0 VA: 0x8DFA4A0
	private static bool get_multiplyColliderForceByCollisionAngle_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA590 Offset: 0x8DFA590 VA: 0x8DFA590
	private static bool get_multiplyColliderForceByParticleSpeed_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA680 Offset: 0x8DFA680 VA: 0x8DFA680
	private static bool get_multiplyColliderForceByParticleSize_Injected(ref ParticleSystem.CollisionModule _unity_self) { }

	// RVA: 0x8DFA770 Offset: 0x8DFA770 VA: 0x8DFA770
	private static int get_planeCount_Injected(ref ParticleSystem.CollisionModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct TriggerModule // TypeDefIndex: 43703
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystemOverlapAction inside { get; set; }
	public ParticleSystemOverlapAction outside { get; set; }
	public ParticleSystemOverlapAction enter { get; }
	public ParticleSystemOverlapAction exit { get; }
	public float radiusScale { get; }
	[NativeThrows]
	public int colliderCount { get; }

	// Methods

	// RVA: 0x8DF0C74 Offset: 0x8DF0C74 VA: 0x8DF0C74
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DFA854 Offset: 0x8DFA854 VA: 0x8DFA854
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8DFA944 Offset: 0x8DFA944 VA: 0x8DFA944
	public void set_enabled(bool value) { }

	// RVA: 0x8DFAA70 Offset: 0x8DFAA70 VA: 0x8DFAA70
	public ParticleSystemOverlapAction get_inside() { }

	[NativeThrows]
	// RVA: 0x8DFAB60 Offset: 0x8DFAB60 VA: 0x8DFAB60
	public void set_inside(ParticleSystemOverlapAction value) { }

	// RVA: 0x8DFAC8C Offset: 0x8DFAC8C VA: 0x8DFAC8C
	public ParticleSystemOverlapAction get_outside() { }

	[NativeThrows]
	// RVA: 0x8DFAD7C Offset: 0x8DFAD7C VA: 0x8DFAD7C
	public void set_outside(ParticleSystemOverlapAction value) { }

	// RVA: 0x8DFAEA8 Offset: 0x8DFAEA8 VA: 0x8DFAEA8
	public ParticleSystemOverlapAction get_enter() { }

	// RVA: 0x8DFAF98 Offset: 0x8DFAF98 VA: 0x8DFAF98
	public ParticleSystemOverlapAction get_exit() { }

	// RVA: 0x8DFB088 Offset: 0x8DFB088 VA: 0x8DFB088
	public float get_radiusScale() { }

	[NativeThrows]
	// RVA: 0x8DFB178 Offset: 0x8DFB178 VA: 0x8DFB178
	public void SetCollider(int index, Component collider) { }

	// RVA: 0x8DFB2BC Offset: 0x8DFB2BC VA: 0x8DFB2BC
	public int get_colliderCount() { }

	// RVA: 0x8DFA8A4 Offset: 0x8DFA8A4 VA: 0x8DFA8A4
	private static bool get_enabled_Injected(ref ParticleSystem.TriggerModule _unity_self) { }

	// RVA: 0x8DFA9A8 Offset: 0x8DFA9A8 VA: 0x8DFA9A8
	private static void set_enabled_Injected(ref ParticleSystem.TriggerModule _unity_self, bool value) { }

	// RVA: 0x8DFAAC0 Offset: 0x8DFAAC0 VA: 0x8DFAAC0
	private static ParticleSystemOverlapAction get_inside_Injected(ref ParticleSystem.TriggerModule _unity_self) { }

	// RVA: 0x8DFABC4 Offset: 0x8DFABC4 VA: 0x8DFABC4
	private static void set_inside_Injected(ref ParticleSystem.TriggerModule _unity_self, ParticleSystemOverlapAction value) { }

	// RVA: 0x8DFACDC Offset: 0x8DFACDC VA: 0x8DFACDC
	private static ParticleSystemOverlapAction get_outside_Injected(ref ParticleSystem.TriggerModule _unity_self) { }

	// RVA: 0x8DFADE0 Offset: 0x8DFADE0 VA: 0x8DFADE0
	private static void set_outside_Injected(ref ParticleSystem.TriggerModule _unity_self, ParticleSystemOverlapAction value) { }

	// RVA: 0x8DFAEF8 Offset: 0x8DFAEF8 VA: 0x8DFAEF8
	private static ParticleSystemOverlapAction get_enter_Injected(ref ParticleSystem.TriggerModule _unity_self) { }

	// RVA: 0x8DFAFE8 Offset: 0x8DFAFE8 VA: 0x8DFAFE8
	private static ParticleSystemOverlapAction get_exit_Injected(ref ParticleSystem.TriggerModule _unity_self) { }

	// RVA: 0x8DFB0D8 Offset: 0x8DFB0D8 VA: 0x8DFB0D8
	private static float get_radiusScale_Injected(ref ParticleSystem.TriggerModule _unity_self) { }

	// RVA: 0x8DFB1E4 Offset: 0x8DFB1E4 VA: 0x8DFB1E4
	private static void SetCollider_Injected(ref ParticleSystem.TriggerModule _unity_self, int index, Component collider) { }

	// RVA: 0x8DFB30C Offset: 0x8DFB30C VA: 0x8DFB30C
	private static int get_colliderCount_Injected(ref ParticleSystem.TriggerModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct SubEmittersModule // TypeDefIndex: 43704
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public int subEmittersCount { get; }

	// Methods

	// RVA: 0x8DF0CA8 Offset: 0x8DF0CA8 VA: 0x8DF0CA8
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DFB3F0 Offset: 0x8DFB3F0 VA: 0x8DFB3F0
	public bool get_enabled() { }

	// RVA: 0x8DFB4E0 Offset: 0x8DFB4E0 VA: 0x8DFB4E0
	public int get_subEmittersCount() { }

	[NativeThrows]
	// RVA: 0x8DFB5D0 Offset: 0x8DFB5D0 VA: 0x8DFB5D0
	public ParticleSystem GetSubEmitterSystem(int index) { }

	// RVA: 0x8DFB440 Offset: 0x8DFB440 VA: 0x8DFB440
	private static bool get_enabled_Injected(ref ParticleSystem.SubEmittersModule _unity_self) { }

	// RVA: 0x8DFB530 Offset: 0x8DFB530 VA: 0x8DFB530
	private static int get_subEmittersCount_Injected(ref ParticleSystem.SubEmittersModule _unity_self) { }

	// RVA: 0x8DFB634 Offset: 0x8DFB634 VA: 0x8DFB634
	private static ParticleSystem GetSubEmitterSystem_Injected(ref ParticleSystem.SubEmittersModule _unity_self, int index) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct TextureSheetAnimationModule // TypeDefIndex: 43705
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	[Obsolete("useRandomRow property is deprecated. Use rowMode instead.", false)]
	public bool useRandomRow { get; }
	public bool enabled { get; set; }
	public ParticleSystemAnimationMode mode { get; set; }
	public ParticleSystemAnimationTimeMode timeMode { get; set; }
	public float fps { get; set; }
	public int numTilesX { get; set; }
	public int numTilesY { get; set; }
	public ParticleSystemAnimationType animation { get; set; }
	public ParticleSystemAnimationRowMode rowMode { get; }
	public ParticleSystem.MinMaxCurve frameOverTime { get; set; }
	public float frameOverTimeMultiplier { get; }
	public ParticleSystem.MinMaxCurve startFrame { get; set; }
	public float startFrameMultiplier { get; }
	public int cycleCount { get; set; }
	public int rowIndex { get; }
	public UVChannelFlags uvChannelMask { get; }
	public int spriteCount { get; }
	public Vector2 speedRange { get; }

	// Methods

	// RVA: 0x8DFB738 Offset: 0x8DFB738 VA: 0x8DFB738
	public bool get_useRandomRow() { }

	// RVA: 0x8DF0CDC Offset: 0x8DF0CDC VA: 0x8DF0CDC
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DFB844 Offset: 0x8DFB844 VA: 0x8DFB844
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8DFB934 Offset: 0x8DFB934 VA: 0x8DFB934
	public void set_enabled(bool value) { }

	// RVA: 0x8DFBA60 Offset: 0x8DFBA60 VA: 0x8DFBA60
	public ParticleSystemAnimationMode get_mode() { }

	[NativeThrows]
	// RVA: 0x8DFBB50 Offset: 0x8DFBB50 VA: 0x8DFBB50
	public void set_mode(ParticleSystemAnimationMode value) { }

	// RVA: 0x8DFBC7C Offset: 0x8DFBC7C VA: 0x8DFBC7C
	public ParticleSystemAnimationTimeMode get_timeMode() { }

	[NativeThrows]
	// RVA: 0x8DFBD6C Offset: 0x8DFBD6C VA: 0x8DFBD6C
	public void set_timeMode(ParticleSystemAnimationTimeMode value) { }

	// RVA: 0x8DFBE98 Offset: 0x8DFBE98 VA: 0x8DFBE98
	public float get_fps() { }

	[NativeThrows]
	// RVA: 0x8DFBF88 Offset: 0x8DFBF88 VA: 0x8DFBF88
	public void set_fps(float value) { }

	// RVA: 0x8DFC0B4 Offset: 0x8DFC0B4 VA: 0x8DFC0B4
	public int get_numTilesX() { }

	[NativeThrows]
	// RVA: 0x8DFC1A4 Offset: 0x8DFC1A4 VA: 0x8DFC1A4
	public void set_numTilesX(int value) { }

	// RVA: 0x8DFC2D0 Offset: 0x8DFC2D0 VA: 0x8DFC2D0
	public int get_numTilesY() { }

	[NativeThrows]
	// RVA: 0x8DFC3C0 Offset: 0x8DFC3C0 VA: 0x8DFC3C0
	public void set_numTilesY(int value) { }

	// RVA: 0x8DFC4EC Offset: 0x8DFC4EC VA: 0x8DFC4EC
	public ParticleSystemAnimationType get_animation() { }

	[NativeThrows]
	// RVA: 0x8DFC5DC Offset: 0x8DFC5DC VA: 0x8DFC5DC
	public void set_animation(ParticleSystemAnimationType value) { }

	// RVA: 0x8DFB7A0 Offset: 0x8DFB7A0 VA: 0x8DFB7A0
	public ParticleSystemAnimationRowMode get_rowMode() { }

	// RVA: 0x8DFC7A8 Offset: 0x8DFC7A8 VA: 0x8DFC7A8
	public ParticleSystem.MinMaxCurve get_frameOverTime() { }

	[NativeThrows]
	// RVA: 0x8DFC8E8 Offset: 0x8DFC8E8 VA: 0x8DFC8E8
	public void set_frameOverTime(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFCA08 Offset: 0x8DFCA08 VA: 0x8DFCA08
	public float get_frameOverTimeMultiplier() { }

	// RVA: 0x8DFCAF8 Offset: 0x8DFCAF8 VA: 0x8DFCAF8
	public ParticleSystem.MinMaxCurve get_startFrame() { }

	[NativeThrows]
	// RVA: 0x8DFCC38 Offset: 0x8DFCC38 VA: 0x8DFCC38
	public void set_startFrame(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFCD58 Offset: 0x8DFCD58 VA: 0x8DFCD58
	public float get_startFrameMultiplier() { }

	// RVA: 0x8DFCE48 Offset: 0x8DFCE48 VA: 0x8DFCE48
	public int get_cycleCount() { }

	[NativeThrows]
	// RVA: 0x8DFCF38 Offset: 0x8DFCF38 VA: 0x8DFCF38
	public void set_cycleCount(int value) { }

	// RVA: 0x8DFD064 Offset: 0x8DFD064 VA: 0x8DFD064
	public int get_rowIndex() { }

	// RVA: 0x8DFD154 Offset: 0x8DFD154 VA: 0x8DFD154
	public UVChannelFlags get_uvChannelMask() { }

	// RVA: 0x8DFD244 Offset: 0x8DFD244 VA: 0x8DFD244
	public int get_spriteCount() { }

	// RVA: 0x8DFD334 Offset: 0x8DFD334 VA: 0x8DFD334
	public Vector2 get_speedRange() { }

	// RVA: 0x8DFB894 Offset: 0x8DFB894 VA: 0x8DFB894
	private static bool get_enabled_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFB998 Offset: 0x8DFB998 VA: 0x8DFB998
	private static void set_enabled_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, bool value) { }

	// RVA: 0x8DFBAB0 Offset: 0x8DFBAB0 VA: 0x8DFBAB0
	private static ParticleSystemAnimationMode get_mode_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFBBB4 Offset: 0x8DFBBB4 VA: 0x8DFBBB4
	private static void set_mode_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, ParticleSystemAnimationMode value) { }

	// RVA: 0x8DFBCCC Offset: 0x8DFBCCC VA: 0x8DFBCCC
	private static ParticleSystemAnimationTimeMode get_timeMode_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFBDD0 Offset: 0x8DFBDD0 VA: 0x8DFBDD0
	private static void set_timeMode_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, ParticleSystemAnimationTimeMode value) { }

	// RVA: 0x8DFBEE8 Offset: 0x8DFBEE8 VA: 0x8DFBEE8
	private static float get_fps_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFBFEC Offset: 0x8DFBFEC VA: 0x8DFBFEC
	private static void set_fps_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, float value) { }

	// RVA: 0x8DFC104 Offset: 0x8DFC104 VA: 0x8DFC104
	private static int get_numTilesX_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFC208 Offset: 0x8DFC208 VA: 0x8DFC208
	private static void set_numTilesX_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, int value) { }

	// RVA: 0x8DFC320 Offset: 0x8DFC320 VA: 0x8DFC320
	private static int get_numTilesY_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFC424 Offset: 0x8DFC424 VA: 0x8DFC424
	private static void set_numTilesY_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, int value) { }

	// RVA: 0x8DFC53C Offset: 0x8DFC53C VA: 0x8DFC53C
	private static ParticleSystemAnimationType get_animation_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFC640 Offset: 0x8DFC640 VA: 0x8DFC640
	private static void set_animation_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, ParticleSystemAnimationType value) { }

	// RVA: 0x8DFC708 Offset: 0x8DFC708 VA: 0x8DFC708
	private static ParticleSystemAnimationRowMode get_rowMode_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFC818 Offset: 0x8DFC818 VA: 0x8DFC818
	private static void get_frameOverTime_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFC94C Offset: 0x8DFC94C VA: 0x8DFC94C
	private static void set_frameOverTime_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFCA58 Offset: 0x8DFCA58 VA: 0x8DFCA58
	private static float get_frameOverTimeMultiplier_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFCB68 Offset: 0x8DFCB68 VA: 0x8DFCB68
	private static void get_startFrame_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFCC9C Offset: 0x8DFCC9C VA: 0x8DFCC9C
	private static void set_startFrame_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFCDA8 Offset: 0x8DFCDA8 VA: 0x8DFCDA8
	private static float get_startFrameMultiplier_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFCE98 Offset: 0x8DFCE98 VA: 0x8DFCE98
	private static int get_cycleCount_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFCF9C Offset: 0x8DFCF9C VA: 0x8DFCF9C
	private static void set_cycleCount_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, int value) { }

	// RVA: 0x8DFD0B4 Offset: 0x8DFD0B4 VA: 0x8DFD0B4
	private static int get_rowIndex_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFD1A4 Offset: 0x8DFD1A4 VA: 0x8DFD1A4
	private static UVChannelFlags get_uvChannelMask_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFD294 Offset: 0x8DFD294 VA: 0x8DFD294
	private static int get_spriteCount_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self) { }

	// RVA: 0x8DFD390 Offset: 0x8DFD390 VA: 0x8DFD390
	private static void get_speedRange_Injected(ref ParticleSystem.TextureSheetAnimationModule _unity_self, out Vector2 ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
[RequiredByNativeCode("particleSystemParticle", Optional = true)]
public struct Particle // TypeDefIndex: 43706
{

	// Fields
	private Vector3 m_Position; // 0x0
	private Vector3 m_Velocity; // 0xC
	private Vector3 m_AnimatedVelocity; // 0x18
	private Vector3 m_InitialVelocity; // 0x24
	private Vector3 m_AxisOfRotation; // 0x30
	private Vector3 m_Rotation; // 0x3C
	private Vector3 m_AngularVelocity; // 0x48
	private Vector3 m_StartSize; // 0x54
	private Color32 m_StartColor; // 0x60
	private uint m_RandomSeed; // 0x64
	private uint m_ParentRandomSeed; // 0x68
	private float m_Lifetime; // 0x6C
	private float m_StartLifetime; // 0x70
	private int m_MeshIndex; // 0x74
	private float m_EmitAccumulator0; // 0x78
	private float m_EmitAccumulator1; // 0x7C
	private uint m_Flags; // 0x80

	// Properties
	[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", false)]
	public float lifetime { set; }
	public Vector3 position { get; set; }
	public Vector3 velocity { set; }
	public float remainingLifetime { set; }
	public float startLifetime { set; }
	public Color32 startColor { set; }
	public uint randomSeed { set; }
	public float startSize { set; }
	public Vector3 rotation3D { set; }
	public Vector3 angularVelocity3D { set; }

	// Methods

	// RVA: 0x8DEC320 Offset: 0x8DEC320 VA: 0x8DEC320
	public void set_lifetime(float value) { }

	// RVA: 0x8DFD45C Offset: 0x8DFD45C VA: 0x8DFD45C
	public Vector3 get_position() { }

	// RVA: 0x8DEC308 Offset: 0x8DEC308 VA: 0x8DEC308
	public void set_position(Vector3 value) { }

	// RVA: 0x8DEC314 Offset: 0x8DEC314 VA: 0x8DEC314
	public void set_velocity(Vector3 value) { }

	// RVA: 0x8DFD44C Offset: 0x8DFD44C VA: 0x8DFD44C
	public void set_remainingLifetime(float value) { }

	// RVA: 0x8DEC328 Offset: 0x8DEC328 VA: 0x8DEC328
	public void set_startLifetime(float value) { }

	// RVA: 0x8DEC3A4 Offset: 0x8DEC3A4 VA: 0x8DEC3A4
	public void set_startColor(Color32 value) { }

	// RVA: 0x8DEC3AC Offset: 0x8DEC3AC VA: 0x8DEC3AC
	public void set_randomSeed(uint value) { }

	// RVA: 0x8DEC330 Offset: 0x8DEC330 VA: 0x8DEC330
	public void set_startSize(float value) { }

	// RVA: 0x8DEC33C Offset: 0x8DEC33C VA: 0x8DEC33C
	public void set_rotation3D(Vector3 value) { }

	// RVA: 0x8DEC370 Offset: 0x8DEC370 VA: 0x8DEC370
	public void set_angularVelocity3D(Vector3 value) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
[NativeType(IntermediateScriptingStructName = )]
public struct Burst // TypeDefIndex: 43707
{

	// Fields
	private float m_Time; // 0x0
	private ParticleSystem.MinMaxCurve m_Count; // 0x8
	private int m_RepeatCount; // 0x28
	private float m_RepeatInterval; // 0x2C
	private float m_InvProbability; // 0x30
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
[NativeType(IntermediateScriptingStructName = )]
[Serializable]
public struct MinMaxCurve // TypeDefIndex: 43708
{

	// Fields
	[SerializeField]
	private ParticleSystemCurveMode m_Mode; // 0x0
	[SerializeField]
	private float m_CurveMultiplier; // 0x4
	[SerializeField]
	private AnimationCurve m_CurveMin; // 0x8
	[SerializeField]
	private AnimationCurve m_CurveMax; // 0x10
	[SerializeField]
	private float m_ConstantMin; // 0x18
	[SerializeField]
	private float m_ConstantMax; // 0x1C

	// Properties
	public ParticleSystemCurveMode mode { get; }
	public float constantMax { get; set; }
	public float constantMin { get; set; }
	public float constant { get; set; }

	// Methods

	// RVA: 0x8DFD764 Offset: 0x8DFD764 VA: 0x8DFD764
	public void .ctor(float constant) { }

	// RVA: 0x8DFD804 Offset: 0x8DFD804 VA: 0x8DFD804
	public void .ctor(float multiplier, AnimationCurve curve) { }

	// RVA: 0x8DFD89C Offset: 0x8DFD89C VA: 0x8DFD89C
	public void .ctor(float multiplier, AnimationCurve min, AnimationCurve max) { }

	// RVA: 0x8DFD92C Offset: 0x8DFD92C VA: 0x8DFD92C
	public void .ctor(float min, float max) { }

	// RVA: 0x8DFD9D4 Offset: 0x8DFD9D4 VA: 0x8DFD9D4
	public ParticleSystemCurveMode get_mode() { }

	// RVA: 0x8DFD9E4 Offset: 0x8DFD9E4 VA: 0x8DFD9E4
	public float get_constantMax() { }

	// RVA: 0x8DFD9F4 Offset: 0x8DFD9F4 VA: 0x8DFD9F4
	public void set_constantMax(float value) { }

	// RVA: 0x8DFDA04 Offset: 0x8DFDA04 VA: 0x8DFDA04
	public float get_constantMin() { }

	// RVA: 0x8DFDA14 Offset: 0x8DFDA14 VA: 0x8DFDA14
	public void set_constantMin(float value) { }

	// RVA: 0x8DFDA24 Offset: 0x8DFDA24 VA: 0x8DFDA24
	public float get_constant() { }

	// RVA: 0x8DFDA34 Offset: 0x8DFDA34 VA: 0x8DFDA34
	public void set_constant(float value) { }

	// RVA: 0x8DECF00 Offset: 0x8DECF00 VA: 0x8DECF00
	public static ParticleSystem.MinMaxCurve op_Implicit(float constant) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
[NativeType(IntermediateScriptingStructName = )]
[Serializable]
public struct MinMaxGradient // TypeDefIndex: 43709
{

	// Fields
	[SerializeField]
	private ParticleSystemGradientMode m_Mode; // 0x0
	[SerializeField]
	private Gradient m_GradientMin; // 0x8
	[SerializeField]
	private Gradient m_GradientMax; // 0x10
	[SerializeField]
	private Color m_ColorMin; // 0x18
	[SerializeField]
	private Color m_ColorMax; // 0x28

	// Properties
	public Color color { get; }

	// Methods

	// RVA: 0x8DFDB88 Offset: 0x8DFDB88 VA: 0x8DFDB88
	public void .ctor(Color color) { }

	// RVA: 0x8DFDC68 Offset: 0x8DFDC68 VA: 0x8DFDC68
	public void .ctor(Gradient gradient) { }

	// RVA: 0x8DED408 Offset: 0x8DED408 VA: 0x8DED408
	public Color get_color() { }

	// RVA: 0x8DED4F4 Offset: 0x8DED4F4 VA: 0x8DED4F4
	public static ParticleSystem.MinMaxGradient op_Implicit(Color color) { }

	// RVA: 0x8DFDD1C Offset: 0x8DFDD1C VA: 0x8DFDD1C
	public static ParticleSystem.MinMaxGradient op_Implicit(Gradient gradient) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct EmitParams // TypeDefIndex: 43710
{

	// Fields
	[NativeName("particle")]
	private ParticleSystem.Particle m_Particle; // 0x0
	[NativeName("positionSet")]
	private bool m_PositionSet; // 0x84
	[NativeName("velocitySet")]
	private bool m_VelocitySet; // 0x85
	[NativeName("axisOfRotationSet")]
	private bool m_AxisOfRotationSet; // 0x86
	[NativeName("rotationSet")]
	private bool m_RotationSet; // 0x87
	[NativeName("rotationalSpeedSet")]
	private bool m_AngularVelocitySet; // 0x88
	[NativeName("startSizeSet")]
	private bool m_StartSizeSet; // 0x89
	[NativeName("startColorSet")]
	private bool m_StartColorSet; // 0x8A
	[NativeName("randomSeedSet")]
	private bool m_RandomSeedSet; // 0x8B
	[NativeName("startLifetimeSet")]
	private bool m_StartLifetimeSet; // 0x8C
	[NativeName("meshIndexSet")]
	private bool m_MeshIndexSet; // 0x8D
	[NativeName("applyShapeToPosition")]
	private bool m_ApplyShapeToPosition; // 0x8E
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct PlaybackState // TypeDefIndex: 43721
{

	// Fields
	internal float m_AccumulatedDt; // 0x0
	internal float m_StartDelay; // 0x4
	internal float m_PlaybackTime; // 0x8
	internal int m_RingBufferIndex; // 0xC
	internal ParticleSystem.PlaybackState.Emission m_Emission; // 0x10
	internal ParticleSystem.PlaybackState.Initial m_Initial; // 0x28
	internal ParticleSystem.PlaybackState.Shape m_Shape; // 0x68
	internal ParticleSystem.PlaybackState.Force m_Force; // 0xC4
	internal ParticleSystem.PlaybackState.Collision m_Collision; // 0x104
	internal ParticleSystem.PlaybackState.Noise m_Noise; // 0x144
	internal ParticleSystem.PlaybackState.Lights m_Lights; // 0x148
	internal ParticleSystem.PlaybackState.Trail m_Trail; // 0x15C
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Seed // TypeDefIndex: 43711
{

	// Fields
	public uint x; // 0x0
	public uint y; // 0x4
	public uint z; // 0x8
	public uint w; // 0xC
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Seed4 // TypeDefIndex: 43712
{

	// Fields
	public ParticleSystem.PlaybackState.Seed x; // 0x0
	public ParticleSystem.PlaybackState.Seed y; // 0x10
	public ParticleSystem.PlaybackState.Seed z; // 0x20
	public ParticleSystem.PlaybackState.Seed w; // 0x30
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Emission // TypeDefIndex: 43713
{

	// Fields
	public float m_ParticleSpacing; // 0x0
	public float m_ToEmitAccumulator; // 0x4
	public ParticleSystem.PlaybackState.Seed m_Random; // 0x8
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Initial // TypeDefIndex: 43714
{

	// Fields
	public ParticleSystem.PlaybackState.Seed4 m_Random; // 0x0
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Shape // TypeDefIndex: 43715
{

	// Fields
	public ParticleSystem.PlaybackState.Seed4 m_Random; // 0x0
	public float m_RadiusTimer; // 0x40
	public float m_RadiusTimerPrev; // 0x44
	public float m_ArcTimer; // 0x48
	public float m_ArcTimerPrev; // 0x4C
	public float m_MeshSpawnTimer; // 0x50
	public float m_MeshSpawnTimerPrev; // 0x54
	public int m_OrderedMeshVertexIndex; // 0x58
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Force // TypeDefIndex: 43716
{

	// Fields
	public ParticleSystem.PlaybackState.Seed4 m_Random; // 0x0
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Collision // TypeDefIndex: 43717
{

	// Fields
	public ParticleSystem.PlaybackState.Seed4 m_Random; // 0x0
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Noise // TypeDefIndex: 43718
{

	// Fields
	public float m_ScrollOffset; // 0x0
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Lights // TypeDefIndex: 43719
{

	// Fields
	public ParticleSystem.PlaybackState.Seed m_Random; // 0x0
	public float m_ParticleEmissionCounter; // 0x10
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct Trail // TypeDefIndex: 43720
{

	// Fields
	public float m_Timer; // 0x0
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
[NativeType]
public struct Trails // TypeDefIndex: 43722
{

	// Fields
	internal List<Vector4> positions; // 0x0
	internal List<int> frontPositions; // 0x8
	internal List<int> backPositions; // 0x10
	internal List<int> positionCounts; // 0x18
	internal List<float> textureOffsets; // 0x20
	internal int maxTrailCount; // 0x28
	internal int maxPositionsPerTrailCount; // 0x2C

	// Methods

	// RVA: 0x8DEF664 Offset: 0x8DEF664 VA: 0x8DEF664
	internal void Allocate() { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct VelocityOverLifetimeModule // TypeDefIndex: 43723
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystem.MinMaxCurve x { get; set; }
	public ParticleSystem.MinMaxCurve y { get; set; }
	public ParticleSystem.MinMaxCurve z { get; set; }
	public float xMultiplier { get; }
	public float yMultiplier { get; }
	public float zMultiplier { get; }
	public ParticleSystem.MinMaxCurve orbitalX { get; }
	public ParticleSystem.MinMaxCurve orbitalY { get; }
	public ParticleSystem.MinMaxCurve orbitalZ { get; }
	public float orbitalXMultiplier { get; }
	public float orbitalYMultiplier { get; }
	public float orbitalZMultiplier { get; }
	public ParticleSystem.MinMaxCurve orbitalOffsetX { get; }
	public ParticleSystem.MinMaxCurve orbitalOffsetY { get; }
	public ParticleSystem.MinMaxCurve orbitalOffsetZ { get; }
	public float orbitalOffsetXMultiplier { get; }
	public float orbitalOffsetYMultiplier { get; }
	public float orbitalOffsetZMultiplier { get; }
	public ParticleSystem.MinMaxCurve radial { get; }
	public float radialMultiplier { get; }
	public ParticleSystem.MinMaxCurve speedModifier { get; }
	public float speedModifierMultiplier { get; }
	public ParticleSystemSimulationSpace space { get; }

	// Methods

	// RVA: 0x8DF099C Offset: 0x8DF099C VA: 0x8DF099C
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DFDF2C Offset: 0x8DFDF2C VA: 0x8DFDF2C
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8DFE01C Offset: 0x8DFE01C VA: 0x8DFE01C
	public void set_enabled(bool value) { }

	// RVA: 0x8DFE148 Offset: 0x8DFE148 VA: 0x8DFE148
	public ParticleSystem.MinMaxCurve get_x() { }

	[NativeThrows]
	// RVA: 0x8DFE288 Offset: 0x8DFE288 VA: 0x8DFE288
	public void set_x(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFE3A8 Offset: 0x8DFE3A8 VA: 0x8DFE3A8
	public ParticleSystem.MinMaxCurve get_y() { }

	[NativeThrows]
	// RVA: 0x8DFE4E8 Offset: 0x8DFE4E8 VA: 0x8DFE4E8
	public void set_y(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFE608 Offset: 0x8DFE608 VA: 0x8DFE608
	public ParticleSystem.MinMaxCurve get_z() { }

	[NativeThrows]
	// RVA: 0x8DFE748 Offset: 0x8DFE748 VA: 0x8DFE748
	public void set_z(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFE868 Offset: 0x8DFE868 VA: 0x8DFE868
	public float get_xMultiplier() { }

	// RVA: 0x8DFE958 Offset: 0x8DFE958 VA: 0x8DFE958
	public float get_yMultiplier() { }

	// RVA: 0x8DFEA48 Offset: 0x8DFEA48 VA: 0x8DFEA48
	public float get_zMultiplier() { }

	// RVA: 0x8DFEB38 Offset: 0x8DFEB38 VA: 0x8DFEB38
	public ParticleSystem.MinMaxCurve get_orbitalX() { }

	// RVA: 0x8DFEC78 Offset: 0x8DFEC78 VA: 0x8DFEC78
	public ParticleSystem.MinMaxCurve get_orbitalY() { }

	// RVA: 0x8DFEDB8 Offset: 0x8DFEDB8 VA: 0x8DFEDB8
	public ParticleSystem.MinMaxCurve get_orbitalZ() { }

	// RVA: 0x8DFEEF8 Offset: 0x8DFEEF8 VA: 0x8DFEEF8
	public float get_orbitalXMultiplier() { }

	// RVA: 0x8DFEFE8 Offset: 0x8DFEFE8 VA: 0x8DFEFE8
	public float get_orbitalYMultiplier() { }

	// RVA: 0x8DFF0D8 Offset: 0x8DFF0D8 VA: 0x8DFF0D8
	public float get_orbitalZMultiplier() { }

	// RVA: 0x8DFF1C8 Offset: 0x8DFF1C8 VA: 0x8DFF1C8
	public ParticleSystem.MinMaxCurve get_orbitalOffsetX() { }

	// RVA: 0x8DFF308 Offset: 0x8DFF308 VA: 0x8DFF308
	public ParticleSystem.MinMaxCurve get_orbitalOffsetY() { }

	// RVA: 0x8DFF448 Offset: 0x8DFF448 VA: 0x8DFF448
	public ParticleSystem.MinMaxCurve get_orbitalOffsetZ() { }

	// RVA: 0x8DFF588 Offset: 0x8DFF588 VA: 0x8DFF588
	public float get_orbitalOffsetXMultiplier() { }

	// RVA: 0x8DFF678 Offset: 0x8DFF678 VA: 0x8DFF678
	public float get_orbitalOffsetYMultiplier() { }

	// RVA: 0x8DFF768 Offset: 0x8DFF768 VA: 0x8DFF768
	public float get_orbitalOffsetZMultiplier() { }

	// RVA: 0x8DFF858 Offset: 0x8DFF858 VA: 0x8DFF858
	public ParticleSystem.MinMaxCurve get_radial() { }

	// RVA: 0x8DFF998 Offset: 0x8DFF998 VA: 0x8DFF998
	public float get_radialMultiplier() { }

	// RVA: 0x8DFFA88 Offset: 0x8DFFA88 VA: 0x8DFFA88
	public ParticleSystem.MinMaxCurve get_speedModifier() { }

	// RVA: 0x8DFFBC8 Offset: 0x8DFFBC8 VA: 0x8DFFBC8
	public float get_speedModifierMultiplier() { }

	// RVA: 0x8DFFCB8 Offset: 0x8DFFCB8 VA: 0x8DFFCB8
	public ParticleSystemSimulationSpace get_space() { }

	// RVA: 0x8DFDF7C Offset: 0x8DFDF7C VA: 0x8DFDF7C
	private static bool get_enabled_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFE080 Offset: 0x8DFE080 VA: 0x8DFE080
	private static void set_enabled_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8DFE1B8 Offset: 0x8DFE1B8 VA: 0x8DFE1B8
	private static void get_x_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFE2EC Offset: 0x8DFE2EC VA: 0x8DFE2EC
	private static void set_x_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFE418 Offset: 0x8DFE418 VA: 0x8DFE418
	private static void get_y_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFE54C Offset: 0x8DFE54C VA: 0x8DFE54C
	private static void set_y_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFE678 Offset: 0x8DFE678 VA: 0x8DFE678
	private static void get_z_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFE7AC Offset: 0x8DFE7AC VA: 0x8DFE7AC
	private static void set_z_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8DFE8B8 Offset: 0x8DFE8B8 VA: 0x8DFE8B8
	private static float get_xMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFE9A8 Offset: 0x8DFE9A8 VA: 0x8DFE9A8
	private static float get_yMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFEA98 Offset: 0x8DFEA98 VA: 0x8DFEA98
	private static float get_zMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFEBA8 Offset: 0x8DFEBA8 VA: 0x8DFEBA8
	private static void get_orbitalX_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFECE8 Offset: 0x8DFECE8 VA: 0x8DFECE8
	private static void get_orbitalY_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFEE28 Offset: 0x8DFEE28 VA: 0x8DFEE28
	private static void get_orbitalZ_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFEF48 Offset: 0x8DFEF48 VA: 0x8DFEF48
	private static float get_orbitalXMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFF038 Offset: 0x8DFF038 VA: 0x8DFF038
	private static float get_orbitalYMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFF128 Offset: 0x8DFF128 VA: 0x8DFF128
	private static float get_orbitalZMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFF238 Offset: 0x8DFF238 VA: 0x8DFF238
	private static void get_orbitalOffsetX_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFF378 Offset: 0x8DFF378 VA: 0x8DFF378
	private static void get_orbitalOffsetY_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFF4B8 Offset: 0x8DFF4B8 VA: 0x8DFF4B8
	private static void get_orbitalOffsetZ_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFF5D8 Offset: 0x8DFF5D8 VA: 0x8DFF5D8
	private static float get_orbitalOffsetXMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFF6C8 Offset: 0x8DFF6C8 VA: 0x8DFF6C8
	private static float get_orbitalOffsetYMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFF7B8 Offset: 0x8DFF7B8 VA: 0x8DFF7B8
	private static float get_orbitalOffsetZMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFF8C8 Offset: 0x8DFF8C8 VA: 0x8DFF8C8
	private static void get_radial_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFF9E8 Offset: 0x8DFF9E8 VA: 0x8DFF9E8
	private static float get_radialMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFFAF8 Offset: 0x8DFFAF8 VA: 0x8DFFAF8
	private static void get_speedModifier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8DFFC18 Offset: 0x8DFFC18 VA: 0x8DFFC18
	private static float get_speedModifierMultiplier_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFFD08 Offset: 0x8DFFD08 VA: 0x8DFFD08
	private static ParticleSystemSimulationSpace get_space_Injected(ref ParticleSystem.VelocityOverLifetimeModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct LimitVelocityOverLifetimeModule // TypeDefIndex: 43724
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystem.MinMaxCurve limitX { get; }
	public float limitXMultiplier { get; }
	public ParticleSystem.MinMaxCurve limitY { get; }
	public float limitYMultiplier { get; }
	public ParticleSystem.MinMaxCurve limitZ { get; }
	public float limitZMultiplier { get; }
	[NativeName("Magnitude")]
	public ParticleSystem.MinMaxCurve limit { get; }
	[NativeName("MagnitudeMultiplier")]
	public float limitMultiplier { get; }
	public float dampen { get; }
	public bool separateAxes { get; }
	public ParticleSystemSimulationSpace space { get; }
	public ParticleSystem.MinMaxCurve drag { get; set; }
	public float dragMultiplier { get; }
	public bool multiplyDragByParticleSize { get; set; }
	public bool multiplyDragByParticleVelocity { get; set; }

	// Methods

	// RVA: 0x8DF09D0 Offset: 0x8DF09D0 VA: 0x8DF09D0
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8DFFDEC Offset: 0x8DFFDEC VA: 0x8DFFDEC
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8DFFEDC Offset: 0x8DFFEDC VA: 0x8DFFEDC
	public void set_enabled(bool value) { }

	// RVA: 0x8E00008 Offset: 0x8E00008 VA: 0x8E00008
	public ParticleSystem.MinMaxCurve get_limitX() { }

	// RVA: 0x8E00148 Offset: 0x8E00148 VA: 0x8E00148
	public float get_limitXMultiplier() { }

	// RVA: 0x8E00238 Offset: 0x8E00238 VA: 0x8E00238
	public ParticleSystem.MinMaxCurve get_limitY() { }

	// RVA: 0x8E00378 Offset: 0x8E00378 VA: 0x8E00378
	public float get_limitYMultiplier() { }

	// RVA: 0x8E00468 Offset: 0x8E00468 VA: 0x8E00468
	public ParticleSystem.MinMaxCurve get_limitZ() { }

	// RVA: 0x8E005A8 Offset: 0x8E005A8 VA: 0x8E005A8
	public float get_limitZMultiplier() { }

	// RVA: 0x8E00698 Offset: 0x8E00698 VA: 0x8E00698
	public ParticleSystem.MinMaxCurve get_limit() { }

	// RVA: 0x8E007D8 Offset: 0x8E007D8 VA: 0x8E007D8
	public float get_limitMultiplier() { }

	// RVA: 0x8E008C8 Offset: 0x8E008C8 VA: 0x8E008C8
	public float get_dampen() { }

	// RVA: 0x8E009B8 Offset: 0x8E009B8 VA: 0x8E009B8
	public bool get_separateAxes() { }

	// RVA: 0x8E00AA8 Offset: 0x8E00AA8 VA: 0x8E00AA8
	public ParticleSystemSimulationSpace get_space() { }

	// RVA: 0x8E00B98 Offset: 0x8E00B98 VA: 0x8E00B98
	public ParticleSystem.MinMaxCurve get_drag() { }

	[NativeThrows]
	// RVA: 0x8E00CD8 Offset: 0x8E00CD8 VA: 0x8E00CD8
	public void set_drag(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E00DF8 Offset: 0x8E00DF8 VA: 0x8E00DF8
	public float get_dragMultiplier() { }

	// RVA: 0x8E00EE8 Offset: 0x8E00EE8 VA: 0x8E00EE8
	public bool get_multiplyDragByParticleSize() { }

	[NativeThrows]
	// RVA: 0x8E00FD8 Offset: 0x8E00FD8 VA: 0x8E00FD8
	public void set_multiplyDragByParticleSize(bool value) { }

	// RVA: 0x8E01104 Offset: 0x8E01104 VA: 0x8E01104
	public bool get_multiplyDragByParticleVelocity() { }

	[NativeThrows]
	// RVA: 0x8E011F4 Offset: 0x8E011F4 VA: 0x8E011F4
	public void set_multiplyDragByParticleVelocity(bool value) { }

	// RVA: 0x8DFFE3C Offset: 0x8DFFE3C VA: 0x8DFFE3C
	private static bool get_enabled_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8DFFF40 Offset: 0x8DFFF40 VA: 0x8DFFF40
	private static void set_enabled_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8E00078 Offset: 0x8E00078 VA: 0x8E00078
	private static void get_limitX_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E00198 Offset: 0x8E00198 VA: 0x8E00198
	private static float get_limitXMultiplier_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E002A8 Offset: 0x8E002A8 VA: 0x8E002A8
	private static void get_limitY_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E003C8 Offset: 0x8E003C8 VA: 0x8E003C8
	private static float get_limitYMultiplier_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E004D8 Offset: 0x8E004D8 VA: 0x8E004D8
	private static void get_limitZ_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E005F8 Offset: 0x8E005F8 VA: 0x8E005F8
	private static float get_limitZMultiplier_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E00708 Offset: 0x8E00708 VA: 0x8E00708
	private static void get_limit_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E00828 Offset: 0x8E00828 VA: 0x8E00828
	private static float get_limitMultiplier_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E00918 Offset: 0x8E00918 VA: 0x8E00918
	private static float get_dampen_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E00A08 Offset: 0x8E00A08 VA: 0x8E00A08
	private static bool get_separateAxes_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E00AF8 Offset: 0x8E00AF8 VA: 0x8E00AF8
	private static ParticleSystemSimulationSpace get_space_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E00C08 Offset: 0x8E00C08 VA: 0x8E00C08
	private static void get_drag_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E00D3C Offset: 0x8E00D3C VA: 0x8E00D3C
	private static void set_drag_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E00E48 Offset: 0x8E00E48 VA: 0x8E00E48
	private static float get_dragMultiplier_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E00F38 Offset: 0x8E00F38 VA: 0x8E00F38
	private static bool get_multiplyDragByParticleSize_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E0103C Offset: 0x8E0103C VA: 0x8E0103C
	private static void set_multiplyDragByParticleSize_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8E01154 Offset: 0x8E01154 VA: 0x8E01154
	private static bool get_multiplyDragByParticleVelocity_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self) { }

	// RVA: 0x8E01258 Offset: 0x8E01258 VA: 0x8E01258
	private static void set_multiplyDragByParticleVelocity_Injected(ref ParticleSystem.LimitVelocityOverLifetimeModule _unity_self, bool value) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct InheritVelocityModule // TypeDefIndex: 43725
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public ParticleSystemInheritVelocityMode mode { get; }
	public ParticleSystem.MinMaxCurve curve { get; }
	public float curveMultiplier { get; }

	// Methods

	// RVA: 0x8DF0A04 Offset: 0x8DF0A04 VA: 0x8DF0A04
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E01364 Offset: 0x8E01364 VA: 0x8E01364
	public bool get_enabled() { }

	// RVA: 0x8E01454 Offset: 0x8E01454 VA: 0x8E01454
	public ParticleSystemInheritVelocityMode get_mode() { }

	// RVA: 0x8E01544 Offset: 0x8E01544 VA: 0x8E01544
	public ParticleSystem.MinMaxCurve get_curve() { }

	// RVA: 0x8E01684 Offset: 0x8E01684 VA: 0x8E01684
	public float get_curveMultiplier() { }

	// RVA: 0x8E013B4 Offset: 0x8E013B4 VA: 0x8E013B4
	private static bool get_enabled_Injected(ref ParticleSystem.InheritVelocityModule _unity_self) { }

	// RVA: 0x8E014A4 Offset: 0x8E014A4 VA: 0x8E014A4
	private static ParticleSystemInheritVelocityMode get_mode_Injected(ref ParticleSystem.InheritVelocityModule _unity_self) { }

	// RVA: 0x8E015B4 Offset: 0x8E015B4 VA: 0x8E015B4
	private static void get_curve_Injected(ref ParticleSystem.InheritVelocityModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E016D4 Offset: 0x8E016D4 VA: 0x8E016D4
	private static float get_curveMultiplier_Injected(ref ParticleSystem.InheritVelocityModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct LifetimeByEmitterSpeedModule // TypeDefIndex: 43726
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Methods

	// RVA: 0x8DF0A38 Offset: 0x8DF0A38 VA: 0x8DF0A38
	internal void .ctor(ParticleSystem particleSystem) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct ForceOverLifetimeModule // TypeDefIndex: 43727
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystem.MinMaxCurve x { get; set; }
	public ParticleSystem.MinMaxCurve y { get; set; }
	public ParticleSystem.MinMaxCurve z { get; set; }
	public float xMultiplier { get; }
	public float yMultiplier { get; }
	public float zMultiplier { get; }
	public ParticleSystemSimulationSpace space { get; }
	public bool randomized { get; }

	// Methods

	// RVA: 0x8DF0A6C Offset: 0x8DF0A6C VA: 0x8DF0A6C
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E017FC Offset: 0x8E017FC VA: 0x8E017FC
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8E018EC Offset: 0x8E018EC VA: 0x8E018EC
	public void set_enabled(bool value) { }

	// RVA: 0x8E01A18 Offset: 0x8E01A18 VA: 0x8E01A18
	public ParticleSystem.MinMaxCurve get_x() { }

	[NativeThrows]
	// RVA: 0x8E01B58 Offset: 0x8E01B58 VA: 0x8E01B58
	public void set_x(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E01C78 Offset: 0x8E01C78 VA: 0x8E01C78
	public ParticleSystem.MinMaxCurve get_y() { }

	[NativeThrows]
	// RVA: 0x8E01DB8 Offset: 0x8E01DB8 VA: 0x8E01DB8
	public void set_y(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E01ED8 Offset: 0x8E01ED8 VA: 0x8E01ED8
	public ParticleSystem.MinMaxCurve get_z() { }

	[NativeThrows]
	// RVA: 0x8E02018 Offset: 0x8E02018 VA: 0x8E02018
	public void set_z(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E02138 Offset: 0x8E02138 VA: 0x8E02138
	public float get_xMultiplier() { }

	// RVA: 0x8E02228 Offset: 0x8E02228 VA: 0x8E02228
	public float get_yMultiplier() { }

	// RVA: 0x8E02318 Offset: 0x8E02318 VA: 0x8E02318
	public float get_zMultiplier() { }

	// RVA: 0x8E02408 Offset: 0x8E02408 VA: 0x8E02408
	public ParticleSystemSimulationSpace get_space() { }

	// RVA: 0x8E024F8 Offset: 0x8E024F8 VA: 0x8E024F8
	public bool get_randomized() { }

	// RVA: 0x8E0184C Offset: 0x8E0184C VA: 0x8E0184C
	private static bool get_enabled_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self) { }

	// RVA: 0x8E01950 Offset: 0x8E01950 VA: 0x8E01950
	private static void set_enabled_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8E01A88 Offset: 0x8E01A88 VA: 0x8E01A88
	private static void get_x_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E01BBC Offset: 0x8E01BBC VA: 0x8E01BBC
	private static void set_x_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E01CE8 Offset: 0x8E01CE8 VA: 0x8E01CE8
	private static void get_y_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E01E1C Offset: 0x8E01E1C VA: 0x8E01E1C
	private static void set_y_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E01F48 Offset: 0x8E01F48 VA: 0x8E01F48
	private static void get_z_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E0207C Offset: 0x8E0207C VA: 0x8E0207C
	private static void set_z_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E02188 Offset: 0x8E02188 VA: 0x8E02188
	private static float get_xMultiplier_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self) { }

	// RVA: 0x8E02278 Offset: 0x8E02278 VA: 0x8E02278
	private static float get_yMultiplier_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self) { }

	// RVA: 0x8E02368 Offset: 0x8E02368 VA: 0x8E02368
	private static float get_zMultiplier_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self) { }

	// RVA: 0x8E02458 Offset: 0x8E02458 VA: 0x8E02458
	private static ParticleSystemSimulationSpace get_space_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self) { }

	// RVA: 0x8E02548 Offset: 0x8E02548 VA: 0x8E02548
	private static bool get_randomized_Injected(ref ParticleSystem.ForceOverLifetimeModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct ColorOverLifetimeModule // TypeDefIndex: 43728
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystem.MinMaxGradient color { get; set; }

	// Methods

	// RVA: 0x8DF0AA0 Offset: 0x8DF0AA0 VA: 0x8DF0AA0
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E0262C Offset: 0x8E0262C VA: 0x8E0262C
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8E0271C Offset: 0x8E0271C VA: 0x8E0271C
	public void set_enabled(bool value) { }

	// RVA: 0x8E02848 Offset: 0x8E02848 VA: 0x8E02848
	public ParticleSystem.MinMaxGradient get_color() { }

	[NativeThrows]
	// RVA: 0x8E029B8 Offset: 0x8E029B8 VA: 0x8E029B8
	public void set_color(ParticleSystem.MinMaxGradient value) { }

	// RVA: 0x8E0267C Offset: 0x8E0267C VA: 0x8E0267C
	private static bool get_enabled_Injected(ref ParticleSystem.ColorOverLifetimeModule _unity_self) { }

	// RVA: 0x8E02780 Offset: 0x8E02780 VA: 0x8E02780
	private static void set_enabled_Injected(ref ParticleSystem.ColorOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8E028D0 Offset: 0x8E028D0 VA: 0x8E028D0
	private static void get_color_Injected(ref ParticleSystem.ColorOverLifetimeModule _unity_self, out ParticleSystem.MinMaxGradient ret) { }

	// RVA: 0x8E02A1C Offset: 0x8E02A1C VA: 0x8E02A1C
	private static void set_color_Injected(ref ParticleSystem.ColorOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxGradient value) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct ColorBySpeedModule // TypeDefIndex: 43729
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public ParticleSystem.MinMaxGradient color { get; }
	public Vector2 range { get; }

	// Methods

	// RVA: 0x8DF0AD4 Offset: 0x8DF0AD4 VA: 0x8DF0AD4
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E02B2C Offset: 0x8E02B2C VA: 0x8E02B2C
	public bool get_enabled() { }

	// RVA: 0x8E02C1C Offset: 0x8E02C1C VA: 0x8E02C1C
	public ParticleSystem.MinMaxGradient get_color() { }

	// RVA: 0x8E02D8C Offset: 0x8E02D8C VA: 0x8E02D8C
	public Vector2 get_range() { }

	// RVA: 0x8E02B7C Offset: 0x8E02B7C VA: 0x8E02B7C
	private static bool get_enabled_Injected(ref ParticleSystem.ColorBySpeedModule _unity_self) { }

	// RVA: 0x8E02CA4 Offset: 0x8E02CA4 VA: 0x8E02CA4
	private static void get_color_Injected(ref ParticleSystem.ColorBySpeedModule _unity_self, out ParticleSystem.MinMaxGradient ret) { }

	// RVA: 0x8E02DE8 Offset: 0x8E02DE8 VA: 0x8E02DE8
	private static void get_range_Injected(ref ParticleSystem.ColorBySpeedModule _unity_self, out Vector2 ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct SizeOverLifetimeModule // TypeDefIndex: 43730
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	[NativeName("X")]
	public ParticleSystem.MinMaxCurve size { get; set; }
	[NativeName("XMultiplier")]
	public float sizeMultiplier { get; }
	public ParticleSystem.MinMaxCurve x { get; set; }
	public float xMultiplier { get; }
	public ParticleSystem.MinMaxCurve y { get; set; }
	public float yMultiplier { get; }
	public ParticleSystem.MinMaxCurve z { get; set; }
	public float zMultiplier { get; }
	public bool separateAxes { get; set; }

	// Methods

	// RVA: 0x8DF0B08 Offset: 0x8DF0B08 VA: 0x8DF0B08
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E02EE8 Offset: 0x8E02EE8 VA: 0x8E02EE8
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8E02FD8 Offset: 0x8E02FD8 VA: 0x8E02FD8
	public void set_enabled(bool value) { }

	// RVA: 0x8E03104 Offset: 0x8E03104 VA: 0x8E03104
	public ParticleSystem.MinMaxCurve get_size() { }

	[NativeThrows]
	// RVA: 0x8E03244 Offset: 0x8E03244 VA: 0x8E03244
	public void set_size(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E03364 Offset: 0x8E03364 VA: 0x8E03364
	public float get_sizeMultiplier() { }

	// RVA: 0x8E03454 Offset: 0x8E03454 VA: 0x8E03454
	public ParticleSystem.MinMaxCurve get_x() { }

	[NativeThrows]
	// RVA: 0x8E03594 Offset: 0x8E03594 VA: 0x8E03594
	public void set_x(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E036B4 Offset: 0x8E036B4 VA: 0x8E036B4
	public float get_xMultiplier() { }

	// RVA: 0x8E037A4 Offset: 0x8E037A4 VA: 0x8E037A4
	public ParticleSystem.MinMaxCurve get_y() { }

	[NativeThrows]
	// RVA: 0x8E038E4 Offset: 0x8E038E4 VA: 0x8E038E4
	public void set_y(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E03A04 Offset: 0x8E03A04 VA: 0x8E03A04
	public float get_yMultiplier() { }

	// RVA: 0x8E03AF4 Offset: 0x8E03AF4 VA: 0x8E03AF4
	public ParticleSystem.MinMaxCurve get_z() { }

	[NativeThrows]
	// RVA: 0x8E03C34 Offset: 0x8E03C34 VA: 0x8E03C34
	public void set_z(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E03D54 Offset: 0x8E03D54 VA: 0x8E03D54
	public float get_zMultiplier() { }

	// RVA: 0x8E03E44 Offset: 0x8E03E44 VA: 0x8E03E44
	public bool get_separateAxes() { }

	[NativeThrows]
	// RVA: 0x8E03F34 Offset: 0x8E03F34 VA: 0x8E03F34
	public void set_separateAxes(bool value) { }

	// RVA: 0x8E02F38 Offset: 0x8E02F38 VA: 0x8E02F38
	private static bool get_enabled_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self) { }

	// RVA: 0x8E0303C Offset: 0x8E0303C VA: 0x8E0303C
	private static void set_enabled_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8E03174 Offset: 0x8E03174 VA: 0x8E03174
	private static void get_size_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E032A8 Offset: 0x8E032A8 VA: 0x8E032A8
	private static void set_size_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E033B4 Offset: 0x8E033B4 VA: 0x8E033B4
	private static float get_sizeMultiplier_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self) { }

	// RVA: 0x8E034C4 Offset: 0x8E034C4 VA: 0x8E034C4
	private static void get_x_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E035F8 Offset: 0x8E035F8 VA: 0x8E035F8
	private static void set_x_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E03704 Offset: 0x8E03704 VA: 0x8E03704
	private static float get_xMultiplier_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self) { }

	// RVA: 0x8E03814 Offset: 0x8E03814 VA: 0x8E03814
	private static void get_y_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E03948 Offset: 0x8E03948 VA: 0x8E03948
	private static void set_y_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E03A54 Offset: 0x8E03A54 VA: 0x8E03A54
	private static float get_yMultiplier_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self) { }

	// RVA: 0x8E03B64 Offset: 0x8E03B64 VA: 0x8E03B64
	private static void get_z_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E03C98 Offset: 0x8E03C98 VA: 0x8E03C98
	private static void set_z_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E03DA4 Offset: 0x8E03DA4 VA: 0x8E03DA4
	private static float get_zMultiplier_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self) { }

	// RVA: 0x8E03E94 Offset: 0x8E03E94 VA: 0x8E03E94
	private static bool get_separateAxes_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self) { }

	// RVA: 0x8E03F98 Offset: 0x8E03F98 VA: 0x8E03F98
	private static void set_separateAxes_Injected(ref ParticleSystem.SizeOverLifetimeModule _unity_self, bool value) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct SizeBySpeedModule // TypeDefIndex: 43731
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	[NativeName("X")]
	public ParticleSystem.MinMaxCurve size { get; }
	[NativeName("XMultiplier")]
	public float sizeMultiplier { get; }
	public ParticleSystem.MinMaxCurve x { get; }
	public float xMultiplier { get; }
	public ParticleSystem.MinMaxCurve y { get; }
	public float yMultiplier { get; }
	public ParticleSystem.MinMaxCurve z { get; }
	public float zMultiplier { get; }
	public bool separateAxes { get; }
	public Vector2 range { get; }

	// Methods

	// RVA: 0x8DF0B3C Offset: 0x8DF0B3C VA: 0x8DF0B3C
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E040A4 Offset: 0x8E040A4 VA: 0x8E040A4
	public bool get_enabled() { }

	// RVA: 0x8E04194 Offset: 0x8E04194 VA: 0x8E04194
	public ParticleSystem.MinMaxCurve get_size() { }

	// RVA: 0x8E042D4 Offset: 0x8E042D4 VA: 0x8E042D4
	public float get_sizeMultiplier() { }

	// RVA: 0x8E043C4 Offset: 0x8E043C4 VA: 0x8E043C4
	public ParticleSystem.MinMaxCurve get_x() { }

	// RVA: 0x8E04504 Offset: 0x8E04504 VA: 0x8E04504
	public float get_xMultiplier() { }

	// RVA: 0x8E045F4 Offset: 0x8E045F4 VA: 0x8E045F4
	public ParticleSystem.MinMaxCurve get_y() { }

	// RVA: 0x8E04734 Offset: 0x8E04734 VA: 0x8E04734
	public float get_yMultiplier() { }

	// RVA: 0x8E04824 Offset: 0x8E04824 VA: 0x8E04824
	public ParticleSystem.MinMaxCurve get_z() { }

	// RVA: 0x8E04964 Offset: 0x8E04964 VA: 0x8E04964
	public float get_zMultiplier() { }

	// RVA: 0x8E04A54 Offset: 0x8E04A54 VA: 0x8E04A54
	public bool get_separateAxes() { }

	// RVA: 0x8E04B44 Offset: 0x8E04B44 VA: 0x8E04B44
	public Vector2 get_range() { }

	// RVA: 0x8E040F4 Offset: 0x8E040F4 VA: 0x8E040F4
	private static bool get_enabled_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self) { }

	// RVA: 0x8E04204 Offset: 0x8E04204 VA: 0x8E04204
	private static void get_size_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E04324 Offset: 0x8E04324 VA: 0x8E04324
	private static float get_sizeMultiplier_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self) { }

	// RVA: 0x8E04434 Offset: 0x8E04434 VA: 0x8E04434
	private static void get_x_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E04554 Offset: 0x8E04554 VA: 0x8E04554
	private static float get_xMultiplier_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self) { }

	// RVA: 0x8E04664 Offset: 0x8E04664 VA: 0x8E04664
	private static void get_y_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E04784 Offset: 0x8E04784 VA: 0x8E04784
	private static float get_yMultiplier_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self) { }

	// RVA: 0x8E04894 Offset: 0x8E04894 VA: 0x8E04894
	private static void get_z_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E049B4 Offset: 0x8E049B4 VA: 0x8E049B4
	private static float get_zMultiplier_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self) { }

	// RVA: 0x8E04AA4 Offset: 0x8E04AA4 VA: 0x8E04AA4
	private static bool get_separateAxes_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self) { }

	// RVA: 0x8E04BA0 Offset: 0x8E04BA0 VA: 0x8E04BA0
	private static void get_range_Injected(ref ParticleSystem.SizeBySpeedModule _unity_self, out Vector2 ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct RotationOverLifetimeModule // TypeDefIndex: 43732
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; set; }
	public ParticleSystem.MinMaxCurve x { get; }
	public float xMultiplier { get; }
	public ParticleSystem.MinMaxCurve y { get; }
	public float yMultiplier { get; }
	public ParticleSystem.MinMaxCurve z { get; set; }
	public float zMultiplier { get; }
	public bool separateAxes { get; }

	// Methods

	// RVA: 0x8DF0B70 Offset: 0x8DF0B70 VA: 0x8DF0B70
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E04CA0 Offset: 0x8E04CA0 VA: 0x8E04CA0
	public bool get_enabled() { }

	[NativeThrows]
	// RVA: 0x8E04D90 Offset: 0x8E04D90 VA: 0x8E04D90
	public void set_enabled(bool value) { }

	// RVA: 0x8E04EBC Offset: 0x8E04EBC VA: 0x8E04EBC
	public ParticleSystem.MinMaxCurve get_x() { }

	// RVA: 0x8E04FFC Offset: 0x8E04FFC VA: 0x8E04FFC
	public float get_xMultiplier() { }

	// RVA: 0x8E050EC Offset: 0x8E050EC VA: 0x8E050EC
	public ParticleSystem.MinMaxCurve get_y() { }

	// RVA: 0x8E0522C Offset: 0x8E0522C VA: 0x8E0522C
	public float get_yMultiplier() { }

	// RVA: 0x8E0531C Offset: 0x8E0531C VA: 0x8E0531C
	public ParticleSystem.MinMaxCurve get_z() { }

	[NativeThrows]
	// RVA: 0x8E0545C Offset: 0x8E0545C VA: 0x8E0545C
	public void set_z(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E0557C Offset: 0x8E0557C VA: 0x8E0557C
	public float get_zMultiplier() { }

	// RVA: 0x8E0566C Offset: 0x8E0566C VA: 0x8E0566C
	public bool get_separateAxes() { }

	// RVA: 0x8E04CF0 Offset: 0x8E04CF0 VA: 0x8E04CF0
	private static bool get_enabled_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self) { }

	// RVA: 0x8E04DF4 Offset: 0x8E04DF4 VA: 0x8E04DF4
	private static void set_enabled_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self, bool value) { }

	// RVA: 0x8E04F2C Offset: 0x8E04F2C VA: 0x8E04F2C
	private static void get_x_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E0504C Offset: 0x8E0504C VA: 0x8E0504C
	private static float get_xMultiplier_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self) { }

	// RVA: 0x8E0515C Offset: 0x8E0515C VA: 0x8E0515C
	private static void get_y_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E0527C Offset: 0x8E0527C VA: 0x8E0527C
	private static float get_yMultiplier_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self) { }

	// RVA: 0x8E0538C Offset: 0x8E0538C VA: 0x8E0538C
	private static void get_z_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E054C0 Offset: 0x8E054C0 VA: 0x8E054C0
	private static void set_z_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E055CC Offset: 0x8E055CC VA: 0x8E055CC
	private static float get_zMultiplier_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self) { }

	// RVA: 0x8E056BC Offset: 0x8E056BC VA: 0x8E056BC
	private static bool get_separateAxes_Injected(ref ParticleSystem.RotationOverLifetimeModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct RotationBySpeedModule // TypeDefIndex: 43733
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public ParticleSystem.MinMaxCurve x { get; }
	public float xMultiplier { get; }
	public ParticleSystem.MinMaxCurve y { get; }
	public float yMultiplier { get; }
	public ParticleSystem.MinMaxCurve z { get; set; }
	public float zMultiplier { get; }
	public bool separateAxes { get; }
	public Vector2 range { get; }

	// Methods

	// RVA: 0x8DF0BA4 Offset: 0x8DF0BA4 VA: 0x8DF0BA4
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E057A0 Offset: 0x8E057A0 VA: 0x8E057A0
	public bool get_enabled() { }

	// RVA: 0x8E05890 Offset: 0x8E05890 VA: 0x8E05890
	public ParticleSystem.MinMaxCurve get_x() { }

	// RVA: 0x8E059D0 Offset: 0x8E059D0 VA: 0x8E059D0
	public float get_xMultiplier() { }

	// RVA: 0x8E05AC0 Offset: 0x8E05AC0 VA: 0x8E05AC0
	public ParticleSystem.MinMaxCurve get_y() { }

	// RVA: 0x8E05C00 Offset: 0x8E05C00 VA: 0x8E05C00
	public float get_yMultiplier() { }

	// RVA: 0x8E05CF0 Offset: 0x8E05CF0 VA: 0x8E05CF0
	public ParticleSystem.MinMaxCurve get_z() { }

	[NativeThrows]
	// RVA: 0x8E05E30 Offset: 0x8E05E30 VA: 0x8E05E30
	public void set_z(ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E05F50 Offset: 0x8E05F50 VA: 0x8E05F50
	public float get_zMultiplier() { }

	// RVA: 0x8E06040 Offset: 0x8E06040 VA: 0x8E06040
	public bool get_separateAxes() { }

	// RVA: 0x8E06130 Offset: 0x8E06130 VA: 0x8E06130
	public Vector2 get_range() { }

	// RVA: 0x8E057F0 Offset: 0x8E057F0 VA: 0x8E057F0
	private static bool get_enabled_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self) { }

	// RVA: 0x8E05900 Offset: 0x8E05900 VA: 0x8E05900
	private static void get_x_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E05A20 Offset: 0x8E05A20 VA: 0x8E05A20
	private static float get_xMultiplier_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self) { }

	// RVA: 0x8E05B30 Offset: 0x8E05B30 VA: 0x8E05B30
	private static void get_y_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E05C50 Offset: 0x8E05C50 VA: 0x8E05C50
	private static float get_yMultiplier_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self) { }

	// RVA: 0x8E05D60 Offset: 0x8E05D60 VA: 0x8E05D60
	private static void get_z_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E05E94 Offset: 0x8E05E94 VA: 0x8E05E94
	private static void set_z_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self, ref ParticleSystem.MinMaxCurve value) { }

	// RVA: 0x8E05FA0 Offset: 0x8E05FA0 VA: 0x8E05FA0
	private static float get_zMultiplier_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self) { }

	// RVA: 0x8E06090 Offset: 0x8E06090 VA: 0x8E06090
	private static bool get_separateAxes_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self) { }

	// RVA: 0x8E0618C Offset: 0x8E0618C VA: 0x8E0618C
	private static void get_range_Injected(ref ParticleSystem.RotationBySpeedModule _unity_self, out Vector2 ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct ExternalForcesModule // TypeDefIndex: 43734
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public float multiplier { get; }
	public ParticleSystemGameObjectFilter influenceFilter { get; }
	[NativeThrows]
	public int influenceCount { get; }

	// Methods

	// RVA: 0x8DF0BD8 Offset: 0x8DF0BD8 VA: 0x8DF0BD8
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E0628C Offset: 0x8E0628C VA: 0x8E0628C
	public bool get_enabled() { }

	// RVA: 0x8E0637C Offset: 0x8E0637C VA: 0x8E0637C
	public float get_multiplier() { }

	// RVA: 0x8E0646C Offset: 0x8E0646C VA: 0x8E0646C
	public ParticleSystemGameObjectFilter get_influenceFilter() { }

	// RVA: 0x8E0655C Offset: 0x8E0655C VA: 0x8E0655C
	public int get_influenceCount() { }

	// RVA: 0x8E062DC Offset: 0x8E062DC VA: 0x8E062DC
	private static bool get_enabled_Injected(ref ParticleSystem.ExternalForcesModule _unity_self) { }

	// RVA: 0x8E063CC Offset: 0x8E063CC VA: 0x8E063CC
	private static float get_multiplier_Injected(ref ParticleSystem.ExternalForcesModule _unity_self) { }

	// RVA: 0x8E064BC Offset: 0x8E064BC VA: 0x8E064BC
	private static ParticleSystemGameObjectFilter get_influenceFilter_Injected(ref ParticleSystem.ExternalForcesModule _unity_self) { }

	// RVA: 0x8E065AC Offset: 0x8E065AC VA: 0x8E065AC
	private static int get_influenceCount_Injected(ref ParticleSystem.ExternalForcesModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct NoiseModule // TypeDefIndex: 43735
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public bool separateAxes { get; }
	[NativeName("StrengthX")]
	public ParticleSystem.MinMaxCurve strength { get; }
	[NativeName("StrengthXMultiplier")]
	public float strengthMultiplier { get; }
	public ParticleSystem.MinMaxCurve strengthX { get; }
	public float strengthXMultiplier { get; }
	public ParticleSystem.MinMaxCurve strengthY { get; }
	public float strengthYMultiplier { get; }
	public ParticleSystem.MinMaxCurve strengthZ { get; }
	public float strengthZMultiplier { get; }
	public float frequency { get; }
	public bool damping { get; }
	public int octaveCount { get; }
	public float octaveMultiplier { get; }
	public float octaveScale { get; }
	public ParticleSystemNoiseQuality quality { get; }
	public ParticleSystem.MinMaxCurve scrollSpeed { get; }
	public float scrollSpeedMultiplier { get; }
	public bool remapEnabled { get; }
	[NativeName("RemapX")]
	public ParticleSystem.MinMaxCurve remap { get; }
	[NativeName("RemapXMultiplier")]
	public float remapMultiplier { get; }
	public ParticleSystem.MinMaxCurve remapX { get; }
	public float remapXMultiplier { get; }
	public ParticleSystem.MinMaxCurve remapY { get; }
	public float remapYMultiplier { get; }
	public ParticleSystem.MinMaxCurve remapZ { get; }
	public float remapZMultiplier { get; }
	public ParticleSystem.MinMaxCurve positionAmount { get; }
	public ParticleSystem.MinMaxCurve rotationAmount { get; }
	public ParticleSystem.MinMaxCurve sizeAmount { get; }

	// Methods

	// RVA: 0x8DF0C0C Offset: 0x8DF0C0C VA: 0x8DF0C0C
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E06690 Offset: 0x8E06690 VA: 0x8E06690
	public bool get_enabled() { }

	// RVA: 0x8E06780 Offset: 0x8E06780 VA: 0x8E06780
	public bool get_separateAxes() { }

	// RVA: 0x8E06870 Offset: 0x8E06870 VA: 0x8E06870
	public ParticleSystem.MinMaxCurve get_strength() { }

	// RVA: 0x8E069B0 Offset: 0x8E069B0 VA: 0x8E069B0
	public float get_strengthMultiplier() { }

	// RVA: 0x8E06AA0 Offset: 0x8E06AA0 VA: 0x8E06AA0
	public ParticleSystem.MinMaxCurve get_strengthX() { }

	// RVA: 0x8E06BE0 Offset: 0x8E06BE0 VA: 0x8E06BE0
	public float get_strengthXMultiplier() { }

	// RVA: 0x8E06CD0 Offset: 0x8E06CD0 VA: 0x8E06CD0
	public ParticleSystem.MinMaxCurve get_strengthY() { }

	// RVA: 0x8E06E10 Offset: 0x8E06E10 VA: 0x8E06E10
	public float get_strengthYMultiplier() { }

	// RVA: 0x8E06F00 Offset: 0x8E06F00 VA: 0x8E06F00
	public ParticleSystem.MinMaxCurve get_strengthZ() { }

	// RVA: 0x8E07040 Offset: 0x8E07040 VA: 0x8E07040
	public float get_strengthZMultiplier() { }

	// RVA: 0x8E07130 Offset: 0x8E07130 VA: 0x8E07130
	public float get_frequency() { }

	// RVA: 0x8E07220 Offset: 0x8E07220 VA: 0x8E07220
	public bool get_damping() { }

	// RVA: 0x8E07310 Offset: 0x8E07310 VA: 0x8E07310
	public int get_octaveCount() { }

	// RVA: 0x8E07400 Offset: 0x8E07400 VA: 0x8E07400
	public float get_octaveMultiplier() { }

	// RVA: 0x8E074F0 Offset: 0x8E074F0 VA: 0x8E074F0
	public float get_octaveScale() { }

	// RVA: 0x8E075E0 Offset: 0x8E075E0 VA: 0x8E075E0
	public ParticleSystemNoiseQuality get_quality() { }

	// RVA: 0x8E076D0 Offset: 0x8E076D0 VA: 0x8E076D0
	public ParticleSystem.MinMaxCurve get_scrollSpeed() { }

	// RVA: 0x8E07810 Offset: 0x8E07810 VA: 0x8E07810
	public float get_scrollSpeedMultiplier() { }

	// RVA: 0x8E07900 Offset: 0x8E07900 VA: 0x8E07900
	public bool get_remapEnabled() { }

	// RVA: 0x8E079F0 Offset: 0x8E079F0 VA: 0x8E079F0
	public ParticleSystem.MinMaxCurve get_remap() { }

	// RVA: 0x8E07B30 Offset: 0x8E07B30 VA: 0x8E07B30
	public float get_remapMultiplier() { }

	// RVA: 0x8E07C20 Offset: 0x8E07C20 VA: 0x8E07C20
	public ParticleSystem.MinMaxCurve get_remapX() { }

	// RVA: 0x8E07D60 Offset: 0x8E07D60 VA: 0x8E07D60
	public float get_remapXMultiplier() { }

	// RVA: 0x8E07E50 Offset: 0x8E07E50 VA: 0x8E07E50
	public ParticleSystem.MinMaxCurve get_remapY() { }

	// RVA: 0x8E07F90 Offset: 0x8E07F90 VA: 0x8E07F90
	public float get_remapYMultiplier() { }

	// RVA: 0x8E08080 Offset: 0x8E08080 VA: 0x8E08080
	public ParticleSystem.MinMaxCurve get_remapZ() { }

	// RVA: 0x8E081C0 Offset: 0x8E081C0 VA: 0x8E081C0
	public float get_remapZMultiplier() { }

	// RVA: 0x8E082B0 Offset: 0x8E082B0 VA: 0x8E082B0
	public ParticleSystem.MinMaxCurve get_positionAmount() { }

	// RVA: 0x8E083F0 Offset: 0x8E083F0 VA: 0x8E083F0
	public ParticleSystem.MinMaxCurve get_rotationAmount() { }

	// RVA: 0x8E08530 Offset: 0x8E08530 VA: 0x8E08530
	public ParticleSystem.MinMaxCurve get_sizeAmount() { }

	// RVA: 0x8E066E0 Offset: 0x8E066E0 VA: 0x8E066E0
	private static bool get_enabled_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E067D0 Offset: 0x8E067D0 VA: 0x8E067D0
	private static bool get_separateAxes_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E068E0 Offset: 0x8E068E0 VA: 0x8E068E0
	private static void get_strength_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E06A00 Offset: 0x8E06A00 VA: 0x8E06A00
	private static float get_strengthMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E06B10 Offset: 0x8E06B10 VA: 0x8E06B10
	private static void get_strengthX_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E06C30 Offset: 0x8E06C30 VA: 0x8E06C30
	private static float get_strengthXMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E06D40 Offset: 0x8E06D40 VA: 0x8E06D40
	private static void get_strengthY_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E06E60 Offset: 0x8E06E60 VA: 0x8E06E60
	private static float get_strengthYMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E06F70 Offset: 0x8E06F70 VA: 0x8E06F70
	private static void get_strengthZ_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E07090 Offset: 0x8E07090 VA: 0x8E07090
	private static float get_strengthZMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07180 Offset: 0x8E07180 VA: 0x8E07180
	private static float get_frequency_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07270 Offset: 0x8E07270 VA: 0x8E07270
	private static bool get_damping_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07360 Offset: 0x8E07360 VA: 0x8E07360
	private static int get_octaveCount_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07450 Offset: 0x8E07450 VA: 0x8E07450
	private static float get_octaveMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07540 Offset: 0x8E07540 VA: 0x8E07540
	private static float get_octaveScale_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07630 Offset: 0x8E07630 VA: 0x8E07630
	private static ParticleSystemNoiseQuality get_quality_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07740 Offset: 0x8E07740 VA: 0x8E07740
	private static void get_scrollSpeed_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E07860 Offset: 0x8E07860 VA: 0x8E07860
	private static float get_scrollSpeedMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07950 Offset: 0x8E07950 VA: 0x8E07950
	private static bool get_remapEnabled_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07A60 Offset: 0x8E07A60 VA: 0x8E07A60
	private static void get_remap_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E07B80 Offset: 0x8E07B80 VA: 0x8E07B80
	private static float get_remapMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07C90 Offset: 0x8E07C90 VA: 0x8E07C90
	private static void get_remapX_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E07DB0 Offset: 0x8E07DB0 VA: 0x8E07DB0
	private static float get_remapXMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E07EC0 Offset: 0x8E07EC0 VA: 0x8E07EC0
	private static void get_remapY_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E07FE0 Offset: 0x8E07FE0 VA: 0x8E07FE0
	private static float get_remapYMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E080F0 Offset: 0x8E080F0 VA: 0x8E080F0
	private static void get_remapZ_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E08210 Offset: 0x8E08210 VA: 0x8E08210
	private static float get_remapZMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self) { }

	// RVA: 0x8E08320 Offset: 0x8E08320 VA: 0x8E08320
	private static void get_positionAmount_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E08460 Offset: 0x8E08460 VA: 0x8E08460
	private static void get_rotationAmount_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E085A0 Offset: 0x8E085A0 VA: 0x8E085A0
	private static void get_sizeAmount_Injected(ref ParticleSystem.NoiseModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct LightsModule // TypeDefIndex: 43736
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public float ratio { get; }
	public bool useRandomDistribution { get; }
	public bool useParticleColor { get; }
	public bool sizeAffectsRange { get; }
	public bool alphaAffectsIntensity { get; }
	public ParticleSystem.MinMaxCurve range { get; }
	public float rangeMultiplier { get; }
	public ParticleSystem.MinMaxCurve intensity { get; }
	public float intensityMultiplier { get; }
	public int maxLights { get; }

	// Methods

	// RVA: 0x8DF0D10 Offset: 0x8DF0D10 VA: 0x8DF0D10
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E086B4 Offset: 0x8E086B4 VA: 0x8E086B4
	public bool get_enabled() { }

	// RVA: 0x8E087A4 Offset: 0x8E087A4 VA: 0x8E087A4
	public float get_ratio() { }

	// RVA: 0x8E08894 Offset: 0x8E08894 VA: 0x8E08894
	public bool get_useRandomDistribution() { }

	// RVA: 0x8E08984 Offset: 0x8E08984 VA: 0x8E08984
	public bool get_useParticleColor() { }

	// RVA: 0x8E08A74 Offset: 0x8E08A74 VA: 0x8E08A74
	public bool get_sizeAffectsRange() { }

	// RVA: 0x8E08B64 Offset: 0x8E08B64 VA: 0x8E08B64
	public bool get_alphaAffectsIntensity() { }

	// RVA: 0x8E08C54 Offset: 0x8E08C54 VA: 0x8E08C54
	public ParticleSystem.MinMaxCurve get_range() { }

	// RVA: 0x8E08D94 Offset: 0x8E08D94 VA: 0x8E08D94
	public float get_rangeMultiplier() { }

	// RVA: 0x8E08E84 Offset: 0x8E08E84 VA: 0x8E08E84
	public ParticleSystem.MinMaxCurve get_intensity() { }

	// RVA: 0x8E08FC4 Offset: 0x8E08FC4 VA: 0x8E08FC4
	public float get_intensityMultiplier() { }

	// RVA: 0x8E090B4 Offset: 0x8E090B4 VA: 0x8E090B4
	public int get_maxLights() { }

	// RVA: 0x8E08704 Offset: 0x8E08704 VA: 0x8E08704
	private static bool get_enabled_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E087F4 Offset: 0x8E087F4 VA: 0x8E087F4
	private static float get_ratio_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E088E4 Offset: 0x8E088E4 VA: 0x8E088E4
	private static bool get_useRandomDistribution_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E089D4 Offset: 0x8E089D4 VA: 0x8E089D4
	private static bool get_useParticleColor_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E08AC4 Offset: 0x8E08AC4 VA: 0x8E08AC4
	private static bool get_sizeAffectsRange_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E08BB4 Offset: 0x8E08BB4 VA: 0x8E08BB4
	private static bool get_alphaAffectsIntensity_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E08CC4 Offset: 0x8E08CC4 VA: 0x8E08CC4
	private static void get_range_Injected(ref ParticleSystem.LightsModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E08DE4 Offset: 0x8E08DE4 VA: 0x8E08DE4
	private static float get_rangeMultiplier_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E08EF4 Offset: 0x8E08EF4 VA: 0x8E08EF4
	private static void get_intensity_Injected(ref ParticleSystem.LightsModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E09014 Offset: 0x8E09014 VA: 0x8E09014
	private static float get_intensityMultiplier_Injected(ref ParticleSystem.LightsModule _unity_self) { }

	// RVA: 0x8E09104 Offset: 0x8E09104 VA: 0x8E09104
	private static int get_maxLights_Injected(ref ParticleSystem.LightsModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct TrailModule // TypeDefIndex: 43737
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }
	public ParticleSystemTrailMode mode { get; }
	public float ratio { get; }
	public ParticleSystem.MinMaxCurve lifetime { get; }
	public float lifetimeMultiplier { get; }
	public float minVertexDistance { get; }
	public ParticleSystemTrailTextureMode textureMode { get; }
	public bool worldSpace { get; }
	public bool dieWithParticles { get; }
	public bool sizeAffectsWidth { get; }
	public bool sizeAffectsLifetime { get; }
	public bool inheritParticleColor { get; }
	public ParticleSystem.MinMaxGradient colorOverLifetime { get; }
	public ParticleSystem.MinMaxCurve widthOverTrail { get; }
	public float widthOverTrailMultiplier { get; }
	public ParticleSystem.MinMaxGradient colorOverTrail { get; }
	public bool generateLightingData { get; }
	public int ribbonCount { get; }
	public float shadowBias { get; }
	public bool splitSubEmitterRibbons { get; }
	public bool attachRibbonsToTransform { get; }

	// Methods

	// RVA: 0x8DF0D44 Offset: 0x8DF0D44 VA: 0x8DF0D44
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E091E8 Offset: 0x8E091E8 VA: 0x8E091E8
	public bool get_enabled() { }

	// RVA: 0x8E092D8 Offset: 0x8E092D8 VA: 0x8E092D8
	public ParticleSystemTrailMode get_mode() { }

	// RVA: 0x8E093C8 Offset: 0x8E093C8 VA: 0x8E093C8
	public float get_ratio() { }

	// RVA: 0x8E094B8 Offset: 0x8E094B8 VA: 0x8E094B8
	public ParticleSystem.MinMaxCurve get_lifetime() { }

	// RVA: 0x8E095F8 Offset: 0x8E095F8 VA: 0x8E095F8
	public float get_lifetimeMultiplier() { }

	// RVA: 0x8E096E8 Offset: 0x8E096E8 VA: 0x8E096E8
	public float get_minVertexDistance() { }

	// RVA: 0x8E097D8 Offset: 0x8E097D8 VA: 0x8E097D8
	public ParticleSystemTrailTextureMode get_textureMode() { }

	// RVA: 0x8E098C8 Offset: 0x8E098C8 VA: 0x8E098C8
	public bool get_worldSpace() { }

	// RVA: 0x8E099B8 Offset: 0x8E099B8 VA: 0x8E099B8
	public bool get_dieWithParticles() { }

	// RVA: 0x8E09AA8 Offset: 0x8E09AA8 VA: 0x8E09AA8
	public bool get_sizeAffectsWidth() { }

	// RVA: 0x8E09B98 Offset: 0x8E09B98 VA: 0x8E09B98
	public bool get_sizeAffectsLifetime() { }

	// RVA: 0x8E09C88 Offset: 0x8E09C88 VA: 0x8E09C88
	public bool get_inheritParticleColor() { }

	// RVA: 0x8E09D78 Offset: 0x8E09D78 VA: 0x8E09D78
	public ParticleSystem.MinMaxGradient get_colorOverLifetime() { }

	// RVA: 0x8E09EE8 Offset: 0x8E09EE8 VA: 0x8E09EE8
	public ParticleSystem.MinMaxCurve get_widthOverTrail() { }

	// RVA: 0x8E0A028 Offset: 0x8E0A028 VA: 0x8E0A028
	public float get_widthOverTrailMultiplier() { }

	// RVA: 0x8E0A118 Offset: 0x8E0A118 VA: 0x8E0A118
	public ParticleSystem.MinMaxGradient get_colorOverTrail() { }

	// RVA: 0x8E0A288 Offset: 0x8E0A288 VA: 0x8E0A288
	public bool get_generateLightingData() { }

	// RVA: 0x8E0A378 Offset: 0x8E0A378 VA: 0x8E0A378
	public int get_ribbonCount() { }

	// RVA: 0x8E0A468 Offset: 0x8E0A468 VA: 0x8E0A468
	public float get_shadowBias() { }

	// RVA: 0x8E0A558 Offset: 0x8E0A558 VA: 0x8E0A558
	public bool get_splitSubEmitterRibbons() { }

	// RVA: 0x8E0A648 Offset: 0x8E0A648 VA: 0x8E0A648
	public bool get_attachRibbonsToTransform() { }

	// RVA: 0x8E09238 Offset: 0x8E09238 VA: 0x8E09238
	private static bool get_enabled_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09328 Offset: 0x8E09328 VA: 0x8E09328
	private static ParticleSystemTrailMode get_mode_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09418 Offset: 0x8E09418 VA: 0x8E09418
	private static float get_ratio_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09528 Offset: 0x8E09528 VA: 0x8E09528
	private static void get_lifetime_Injected(ref ParticleSystem.TrailModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E09648 Offset: 0x8E09648 VA: 0x8E09648
	private static float get_lifetimeMultiplier_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09738 Offset: 0x8E09738 VA: 0x8E09738
	private static float get_minVertexDistance_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09828 Offset: 0x8E09828 VA: 0x8E09828
	private static ParticleSystemTrailTextureMode get_textureMode_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09918 Offset: 0x8E09918 VA: 0x8E09918
	private static bool get_worldSpace_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09A08 Offset: 0x8E09A08 VA: 0x8E09A08
	private static bool get_dieWithParticles_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09AF8 Offset: 0x8E09AF8 VA: 0x8E09AF8
	private static bool get_sizeAffectsWidth_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09BE8 Offset: 0x8E09BE8 VA: 0x8E09BE8
	private static bool get_sizeAffectsLifetime_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09CD8 Offset: 0x8E09CD8 VA: 0x8E09CD8
	private static bool get_inheritParticleColor_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E09E00 Offset: 0x8E09E00 VA: 0x8E09E00
	private static void get_colorOverLifetime_Injected(ref ParticleSystem.TrailModule _unity_self, out ParticleSystem.MinMaxGradient ret) { }

	// RVA: 0x8E09F58 Offset: 0x8E09F58 VA: 0x8E09F58
	private static void get_widthOverTrail_Injected(ref ParticleSystem.TrailModule _unity_self, out ParticleSystem.MinMaxCurve ret) { }

	// RVA: 0x8E0A078 Offset: 0x8E0A078 VA: 0x8E0A078
	private static float get_widthOverTrailMultiplier_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E0A1A0 Offset: 0x8E0A1A0 VA: 0x8E0A1A0
	private static void get_colorOverTrail_Injected(ref ParticleSystem.TrailModule _unity_self, out ParticleSystem.MinMaxGradient ret) { }

	// RVA: 0x8E0A2D8 Offset: 0x8E0A2D8 VA: 0x8E0A2D8
	private static bool get_generateLightingData_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E0A3C8 Offset: 0x8E0A3C8 VA: 0x8E0A3C8
	private static int get_ribbonCount_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E0A4B8 Offset: 0x8E0A4B8 VA: 0x8E0A4B8
	private static float get_shadowBias_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E0A5A8 Offset: 0x8E0A5A8 VA: 0x8E0A5A8
	private static bool get_splitSubEmitterRibbons_Injected(ref ParticleSystem.TrailModule _unity_self) { }

	// RVA: 0x8E0A698 Offset: 0x8E0A698 VA: 0x8E0A698
	private static bool get_attachRibbonsToTransform_Injected(ref ParticleSystem.TrailModule _unity_self) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
public struct CustomDataModule // TypeDefIndex: 43738
{

	// Fields
	internal ParticleSystem m_ParticleSystem; // 0x0

	// Properties
	public bool enabled { get; }

	// Methods

	// RVA: 0x8DF0D78 Offset: 0x8DF0D78 VA: 0x8DF0D78
	internal void .ctor(ParticleSystem particleSystem) { }

	// RVA: 0x8E0A77C Offset: 0x8E0A77C VA: 0x8E0A77C
	public bool get_enabled() { }

	// RVA: 0x8E0A7CC Offset: 0x8E0A7CC VA: 0x8E0A7CC
	private static bool get_enabled_Injected(ref ParticleSystem.CustomDataModule _unity_self) { }
}
