// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[Serializable]
internal class ObjectEqualityComparer<T> : EqualityComparer<T> // TypeDefIndex: 41403
{

	// Methods

	// RVA: -1 Offset: -1 Slot: 8
	public override bool Equals(T x, T y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8474F50 Offset: 0x8474F50 VA: 0x8474F50
	|-ObjectEqualityComparer<ArraySegment<byte>>.Equals
	|
	|-RVA: 0x8475518 Offset: 0x8475518 VA: 0x8475518
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>.Equals
	|
	|-RVA: 0x8475A6C Offset: 0x8475A6C VA: 0x8475A6C
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>.Equals
	|
	|-RVA: 0x8475F88 Offset: 0x8475F88 VA: 0x8475F88
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>.Equals
	|
	|-RVA: 0x847647C Offset: 0x847647C VA: 0x847647C
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.Equals
	|
	|-RVA: 0x8476998 Offset: 0x8476998 VA: 0x8476998
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>.Equals
	|
	|-RVA: 0x8476E8C Offset: 0x8476E8C VA: 0x8476E8C
	|-ObjectEqualityComparer<KeyValuePair<int, short>>.Equals
	|
	|-RVA: 0x8477380 Offset: 0x8477380 VA: 0x8477380
	|-ObjectEqualityComparer<KeyValuePair<int, int>>.Equals
	|
	|-RVA: 0x8477874 Offset: 0x8477874 VA: 0x8477874
	|-ObjectEqualityComparer<KeyValuePair<int, object>>.Equals
	|
	|-RVA: 0x8477D88 Offset: 0x8477D88 VA: 0x8477D88
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>.Equals
	|
	|-RVA: 0x847827C Offset: 0x847827C VA: 0x847827C
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>.Equals
	|
	|-RVA: 0x8478770 Offset: 0x8478770 VA: 0x8478770
	|-ObjectEqualityComparer<KeyValuePair<long, object>>.Equals
	|
	|-RVA: 0x8478C84 Offset: 0x8478C84 VA: 0x8478C84
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>.Equals
	|
	|-RVA: 0x8479198 Offset: 0x8479198 VA: 0x8479198
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>.Equals
	|
	|-RVA: 0x84796AC Offset: 0x84796AC VA: 0x84796AC
	|-ObjectEqualityComparer<KeyValuePair<object, int>>.Equals
	|
	|-RVA: 0x8479BC0 Offset: 0x8479BC0 VA: 0x8479BC0
	|-ObjectEqualityComparer<KeyValuePair<object, long>>.Equals
	|
	|-RVA: 0x847A0D4 Offset: 0x847A0D4 VA: 0x847A0D4
	|-ObjectEqualityComparer<KeyValuePair<object, object>>.Equals
	|
	|-RVA: 0x847A5E8 Offset: 0x847A5E8 VA: 0x847A5E8
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>.Equals
	|
	|-RVA: 0x847AAFC Offset: 0x847AAFC VA: 0x847AAFC
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>.Equals
	|
	|-RVA: 0x847B010 Offset: 0x847B010 VA: 0x847B010
	|-ObjectEqualityComparer<KeyValuePair<float, object>>.Equals
	|
	|-RVA: 0x847B524 Offset: 0x847B524 VA: 0x847B524
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>.Equals
	|
	|-RVA: 0x847BA18 Offset: 0x847BA18 VA: 0x847BA18
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>.Equals
	|
	|-RVA: 0x847BF0C Offset: 0x847BF0C VA: 0x847BF0C
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>.Equals
	|
	|-RVA: 0x847C420 Offset: 0x847C420 VA: 0x847C420
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>.Equals
	|
	|-RVA: 0x847C914 Offset: 0x847C914 VA: 0x847C914
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>.Equals
	|
	|-RVA: 0x847CE8C Offset: 0x847CE8C VA: 0x847CE8C
	|-ObjectEqualityComparer<Nullable<bool>>.Equals
	|
	|-RVA: 0x847D394 Offset: 0x847D394 VA: 0x847D394
	|-ObjectEqualityComparer<Nullable<Vector3>>.Equals
	|
	|-RVA: 0x847D924 Offset: 0x847D924 VA: 0x847D924
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>.Equals
	|
	|-RVA: 0x847DD28 Offset: 0x847DD28 VA: 0x847DD28
	|-ObjectEqualityComparer<Pair<uint, object>>.Equals
	|
	|-RVA: 0x847E138 Offset: 0x847E138 VA: 0x847E138
	|-ObjectEqualityComparer<Pair<uint, uint>>.Equals
	|
	|-RVA: 0x847E53C Offset: 0x847E53C VA: 0x847E53C
	|-ObjectEqualityComparer<ValueTuple<bool>>.Equals
	|
	|-RVA: 0x847E948 Offset: 0x847E948 VA: 0x847E948
	|-ObjectEqualityComparer<ValueTuple<object, object>>.Equals
	|
	|-RVA: 0x847ED58 Offset: 0x847ED58 VA: 0x847ED58
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>.Equals
	|
	|-RVA: 0x847F18C Offset: 0x847F18C VA: 0x847F18C
	|-ObjectEqualityComparer<AnimatorClipInfo>.Equals
	|
	|-RVA: 0x847F680 Offset: 0x847F680 VA: 0x847F680
	|-ObjectEqualityComparer<AnimatorClipInfoEx>.Equals
	|
	|-RVA: 0x847FBC4 Offset: 0x847FBC4 VA: 0x847FBC4
	|-ObjectEqualityComparer<ArrayMetadata>.Equals
	|
	|-RVA: 0x84800D8 Offset: 0x84800D8 VA: 0x84800D8
	|-ObjectEqualityComparer<ArrayMetadata>.Equals
	|
	|-RVA: 0x84805EC Offset: 0x84805EC VA: 0x84805EC
	|-ObjectEqualityComparer<BoneWeight>.Equals
	|
	|-RVA: 0x8480A08 Offset: 0x8480A08 VA: 0x8480A08
	|-ObjectEqualityComparer<bool>.Equals
	|
	|-RVA: 0x8480FB8 Offset: 0x8480FB8 VA: 0x8480FB8
	|-ObjectEqualityComparer<Bounds>.Equals
	|
	|-RVA: 0x84816EC Offset: 0x84816EC VA: 0x84816EC
	|-ObjectEqualityComparer<byte>.Equals
	|
	|-RVA: 0x8481AF8 Offset: 0x8481AF8 VA: 0x8481AF8
	|-ObjectEqualityComparer<char>.Equals
	|
	|-RVA: 0x84820A4 Offset: 0x84820A4 VA: 0x84820A4
	|-ObjectEqualityComparer<Color>.Equals
	|
	|-RVA: 0x8482558 Offset: 0x8482558 VA: 0x8482558
	|-ObjectEqualityComparer<Color32>.Equals
	|
	|-RVA: 0x8482A4C Offset: 0x8482A4C VA: 0x8482A4C
	|-ObjectEqualityComparer<CombineInstance>.Equals
	|
	|-RVA: 0x84834C4 Offset: 0x84834C4 VA: 0x84834C4
	|-ObjectEqualityComparer<ConstraintSource>.Equals
	|
	|-RVA: 0x84839D8 Offset: 0x84839D8 VA: 0x84839D8
	|-ObjectEqualityComparer<double>.Equals
	|
	|-RVA: 0x8483DEC Offset: 0x8483DEC VA: 0x8483DEC
	|-ObjectEqualityComparer<EntityInfo>.Equals
	|
	|-RVA: 0x8484220 Offset: 0x8484220 VA: 0x8484220
	|-ObjectEqualityComparer<FCoroutine>.Equals
	|
	|-RVA: 0x8484734 Offset: 0x8484734 VA: 0x8484734
	|-ObjectEqualityComparer<Frame>.Equals
	|
	|-RVA: 0x8484C50 Offset: 0x8484C50 VA: 0x8484C50
	|-ObjectEqualityComparer<GCHandle>.Equals
	|
	|-RVA: 0x8485054 Offset: 0x8485054 VA: 0x8485054
	|-ObjectEqualityComparer<HMGPJFPFGNN>.Equals
	|
	|-RVA: 0x8485634 Offset: 0x8485634 VA: 0x8485634
	|-ObjectEqualityComparer<short>.Equals
	|
	|-RVA: 0x8485A3C Offset: 0x8485A3C VA: 0x8485A3C
	|-ObjectEqualityComparer<int>.Equals
	|
	|-RVA: 0x8485E40 Offset: 0x8485E40 VA: 0x8485E40
	|-ObjectEqualityComparer<Int32Enum>.Equals
	|
	|-RVA: 0x84862F0 Offset: 0x84862F0 VA: 0x84862F0
	|-ObjectEqualityComparer<long>.Equals
	|
	|-RVA: 0x84866F4 Offset: 0x84866F4 VA: 0x84866F4
	|-ObjectEqualityComparer<IntPtr>.Equals
	|
	|-RVA: 0x8486AF8 Offset: 0x8486AF8 VA: 0x8486AF8
	|-ObjectEqualityComparer<IntervalNode>.Equals
	|
	|-RVA: 0x848700C Offset: 0x848700C VA: 0x848700C
	|-ObjectEqualityComparer<IntervalTreeNode>.Equals
	|
	|-RVA: 0x8487560 Offset: 0x8487560 VA: 0x8487560
	|-ObjectEqualityComparer<Matrix4x4>.Equals
	|
	|-RVA: 0x8487B54 Offset: 0x8487B54 VA: 0x8487B54
	|-ObjectEqualityComparer<object>.Equals
	|
	|-RVA: 0x8487F4C Offset: 0x8487F4C VA: 0x8487F4C
	|-ObjectEqualityComparer<ObjectMetadata>.Equals
	|
	|-RVA: 0x84884A0 Offset: 0x84884A0 VA: 0x84884A0
	|-ObjectEqualityComparer<ObjectMetadata>.Equals
	|
	|-RVA: 0x84889F4 Offset: 0x84889F4 VA: 0x84889F4
	|-ObjectEqualityComparer<Playable>.Equals
	|
	|-RVA: 0x8488F08 Offset: 0x8488F08 VA: 0x8488F08
	|-ObjectEqualityComparer<PlayableBinding>.Equals
	|
	|-RVA: 0x8489424 Offset: 0x8489424 VA: 0x8489424
	|-ObjectEqualityComparer<PlayableGraph>.Equals
	|
	|-RVA: 0x8489938 Offset: 0x8489938 VA: 0x8489938
	|-ObjectEqualityComparer<PropertyMetadata>.Equals
	|
	|-RVA: 0x8489E8C Offset: 0x8489E8C VA: 0x8489E8C
	|-ObjectEqualityComparer<PropertyMetadata>.Equals
	|
	|-RVA: 0x848A3E0 Offset: 0x848A3E0 VA: 0x848A3E0
	|-ObjectEqualityComparer<Quaternion>.Equals
	|
	|-RVA: 0x848A874 Offset: 0x848A874 VA: 0x848A874
	|-ObjectEqualityComparer<RaycastHit>.Equals
	|
	|-RVA: 0x848ADC8 Offset: 0x848ADC8 VA: 0x848ADC8
	|-ObjectEqualityComparer<RaycastHit2D>.Equals
	|
	|-RVA: 0x848B324 Offset: 0x848B324 VA: 0x848B324
	|-ObjectEqualityComparer<Rect>.Equals
	|
	|-RVA: 0x848B768 Offset: 0x848B768 VA: 0x848B768
	|-ObjectEqualityComparer<RenderInstancedDataLayout>.Equals
	|
	|-RVA: 0x848BC7C Offset: 0x848BC7C VA: 0x848BC7C
	|-ObjectEqualityComparer<ResourceID>.Equals
	|
	|-RVA: 0x848C228 Offset: 0x848C228 VA: 0x848C228
	|-ObjectEqualityComparer<ResourceLocator>.Equals
	|
	|-RVA: 0x848C73C Offset: 0x848C73C VA: 0x848C73C
	|-ObjectEqualityComparer<sbyte>.Equals
	|
	|-RVA: 0x848CB48 Offset: 0x848CB48 VA: 0x848CB48
	|-ObjectEqualityComparer<Scene>.Equals
	|
	|-RVA: 0x848CF4C Offset: 0x848CF4C VA: 0x848CF4C
	|-ObjectEqualityComparer<float>.Equals
	|
	|-RVA: 0x848D350 Offset: 0x848D350 VA: 0x848D350
	|-ObjectEqualityComparer<SphericalHarmonicsL2>.Equals
	|
	|-RVA: 0x848D7B4 Offset: 0x848D7B4 VA: 0x848D7B4
	|-ObjectEqualityComparer<StringSlice>.Equals
	|
	|-RVA: 0x848DD7C Offset: 0x848DD7C VA: 0x848DD7C
	|-ObjectEqualityComparer<SubMeshDescriptor>.Equals
	|
	|-RVA: 0x848E2D0 Offset: 0x848E2D0 VA: 0x848E2D0
	|-ObjectEqualityComparer<SubmeshInstruction>.Equals
	|
	|-RVA: 0x848E824 Offset: 0x848E824 VA: 0x848E824
	|-ObjectEqualityComparer<TerrainTileCoord>.Equals
	|
	|-RVA: 0x848ED18 Offset: 0x848ED18 VA: 0x848ED18
	|-ObjectEqualityComparer<UGCBytecodeInstruction>.Equals
	|
	|-RVA: 0x848F26C Offset: 0x848F26C VA: 0x848F26C
	|-ObjectEqualityComparer<UIVertex>.Equals
	|
	|-RVA: 0x848F830 Offset: 0x848F830 VA: 0x848F830
	|-ObjectEqualityComparer<UInt128>.Equals
	|
	|-RVA: 0x848FC40 Offset: 0x848FC40 VA: 0x848FC40
	|-ObjectEqualityComparer<ushort>.Equals
	|
	|-RVA: 0x8490048 Offset: 0x8490048 VA: 0x8490048
	|-ObjectEqualityComparer<uint>.Equals
	|
	|-RVA: 0x849044C Offset: 0x849044C VA: 0x849044C
	|-ObjectEqualityComparer<UInt32Enum>.Equals
	|
	|-RVA: 0x84908FC Offset: 0x84908FC VA: 0x84908FC
	|-ObjectEqualityComparer<ulong>.Equals
	|
	|-RVA: 0x8490D00 Offset: 0x8490D00 VA: 0x8490D00
	|-ObjectEqualityComparer<Vector2>.Equals
	|
	|-RVA: 0x84912E0 Offset: 0x84912E0 VA: 0x84912E0
	|-ObjectEqualityComparer<Vector2Int>.Equals
	|
	|-RVA: 0x84918B8 Offset: 0x84918B8 VA: 0x84918B8
	|-ObjectEqualityComparer<Vector3>.Equals
	|
	|-RVA: 0x8491F1C Offset: 0x8491F1C VA: 0x8491F1C
	|-ObjectEqualityComparer<Vector4>.Equals
	|
	|-RVA: 0x84925C4 Offset: 0x84925C4 VA: 0x84925C4
	|-ObjectEqualityComparer<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x84929D4 Offset: 0x84929D4 VA: 0x84929D4
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x849390C Offset: 0x849390C VA: 0x849390C
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.Equals
	|
	|-RVA: 0x8493E20 Offset: 0x8493E20 VA: 0x8493E20
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.Equals
	|
	|-RVA: 0x84942EC Offset: 0x84942EC VA: 0x84942EC
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.Equals
	|
	|-RVA: 0x849484C Offset: 0x849484C VA: 0x849484C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.Equals
	|
	|-RVA: 0x8494C5C Offset: 0x8494C5C VA: 0x8494C5C
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.Equals
	|
	|-RVA: 0x84951B8 Offset: 0x84951B8 VA: 0x84951B8
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>.Equals
	|
	|-RVA: 0x84956CC Offset: 0x84956CC VA: 0x84956CC
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.Equals
	|
	|-RVA: 0x8495BE0 Offset: 0x8495BE0 VA: 0x8495BE0
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>.Equals
	|
	|-RVA: 0x84960D4 Offset: 0x84960D4 VA: 0x84960D4
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>.Equals
	|
	|-RVA: 0x84965F0 Offset: 0x84965F0 VA: 0x84965F0
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.Equals
	|
	|-RVA: 0x8496AE4 Offset: 0x8496AE4 VA: 0x8496AE4
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.Equals
	|
	|-RVA: 0x8497038 Offset: 0x8497038 VA: 0x8497038
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>.Equals
	|
	|-RVA: 0x849754C Offset: 0x849754C VA: 0x849754C
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>.Equals
	|
	|-RVA: 0x8497A68 Offset: 0x8497A68 VA: 0x8497A68
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>.Equals
	|
	|-RVA: 0x8497FBC Offset: 0x8497FBC VA: 0x8497FBC
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>.Equals
	|
	|-RVA: 0x84984D8 Offset: 0x84984D8 VA: 0x84984D8
	|-ObjectEqualityComparer<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x8498B00 Offset: 0x8498B00 VA: 0x8498B00
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>.Equals
	|
	|-RVA: 0x8499054 Offset: 0x8499054 VA: 0x8499054
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>.Equals
	|
	|-RVA: 0x8499548 Offset: 0x8499548 VA: 0x8499548
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>.Equals
	|
	|-RVA: 0x849997C Offset: 0x849997C VA: 0x849997C
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>.Equals
	|
	|-RVA: 0x8499E70 Offset: 0x8499E70 VA: 0x8499E70
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>.Equals
	|
	|-RVA: 0x849A3C4 Offset: 0x849A3C4 VA: 0x849A3C4
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>.Equals
	|
	|-RVA: 0x849A918 Offset: 0x849A918 VA: 0x849A918
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.Equals
	|
	|-RVA: 0x849AE6C Offset: 0x849AE6C VA: 0x849AE6C
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.Equals
	|
	|-RVA: 0x849B380 Offset: 0x849B380 VA: 0x849B380
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>.Equals
	|
	|-RVA: 0x849B894 Offset: 0x849B894 VA: 0x849B894
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.Equals
	|
	|-RVA: 0x849BDA8 Offset: 0x849BDA8 VA: 0x849BDA8
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Equals
	|
	|-RVA: 0x849C2B4 Offset: 0x849C2B4 VA: 0x849C2B4
	|-ObjectEqualityComparer<UICamera.DepthEntry>.Equals
	|
	|-RVA: 0x849C850 Offset: 0x849C850 VA: 0x849C850
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.Equals
	|
	|-RVA: 0x849CDE4 Offset: 0x849CDE4 VA: 0x849CDE4
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.Equals
	|
	|-RVA: 0x849D3A8 Offset: 0x849D3A8 VA: 0x849D3A8
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>.Equals
	|
	|-RVA: 0x849D8BC Offset: 0x849D8BC VA: 0x849D8BC
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Equals
	|
	|-RVA: 0x849DDD8 Offset: 0x849DDD8 VA: 0x849DDD8
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.Equals
	|
	|-RVA: 0x849E2F4 Offset: 0x849E2F4 VA: 0x849E2F4
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.Equals
	|
	|-RVA: 0x849E7E8 Offset: 0x849E7E8 VA: 0x849E7E8
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>.Equals
	|
	|-RVA: 0x849ECE4 Offset: 0x849ECE4 VA: 0x849ECE4
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>.Equals
	|
	|-RVA: 0x849F200 Offset: 0x849F200 VA: 0x849F200
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.Equals
	|
	|-RVA: 0x849F79C Offset: 0x849F79C VA: 0x849F79C
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>.Equals
	|
	|-RVA: 0x849FCF0 Offset: 0x849FCF0 VA: 0x849FCF0
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public override int GetHashCode(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8475044 Offset: 0x8475044 VA: 0x8475044
	|-ObjectEqualityComparer<ArraySegment<byte>>.GetHashCode
	|
	|-RVA: 0x84755DC Offset: 0x84755DC VA: 0x84755DC
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>.GetHashCode
	|
	|-RVA: 0x8475B20 Offset: 0x8475B20 VA: 0x8475B20
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>.GetHashCode
	|
	|-RVA: 0x8476034 Offset: 0x8476034 VA: 0x8476034
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>.GetHashCode
	|
	|-RVA: 0x8476530 Offset: 0x8476530 VA: 0x8476530
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.GetHashCode
	|
	|-RVA: 0x8476A44 Offset: 0x8476A44 VA: 0x8476A44
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>.GetHashCode
	|
	|-RVA: 0x8476F38 Offset: 0x8476F38 VA: 0x8476F38
	|-ObjectEqualityComparer<KeyValuePair<int, short>>.GetHashCode
	|
	|-RVA: 0x847742C Offset: 0x847742C VA: 0x847742C
	|-ObjectEqualityComparer<KeyValuePair<int, int>>.GetHashCode
	|
	|-RVA: 0x8477924 Offset: 0x8477924 VA: 0x8477924
	|-ObjectEqualityComparer<KeyValuePair<int, object>>.GetHashCode
	|
	|-RVA: 0x8477E34 Offset: 0x8477E34 VA: 0x8477E34
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>.GetHashCode
	|
	|-RVA: 0x8478328 Offset: 0x8478328 VA: 0x8478328
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>.GetHashCode
	|
	|-RVA: 0x8478820 Offset: 0x8478820 VA: 0x8478820
	|-ObjectEqualityComparer<KeyValuePair<long, object>>.GetHashCode
	|
	|-RVA: 0x8478D34 Offset: 0x8478D34 VA: 0x8478D34
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>.GetHashCode
	|
	|-RVA: 0x8479248 Offset: 0x8479248 VA: 0x8479248
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>.GetHashCode
	|
	|-RVA: 0x847975C Offset: 0x847975C VA: 0x847975C
	|-ObjectEqualityComparer<KeyValuePair<object, int>>.GetHashCode
	|
	|-RVA: 0x8479C70 Offset: 0x8479C70 VA: 0x8479C70
	|-ObjectEqualityComparer<KeyValuePair<object, long>>.GetHashCode
	|
	|-RVA: 0x847A184 Offset: 0x847A184 VA: 0x847A184
	|-ObjectEqualityComparer<KeyValuePair<object, object>>.GetHashCode
	|
	|-RVA: 0x847A698 Offset: 0x847A698 VA: 0x847A698
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>.GetHashCode
	|
	|-RVA: 0x847ABAC Offset: 0x847ABAC VA: 0x847ABAC
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>.GetHashCode
	|
	|-RVA: 0x847B0C0 Offset: 0x847B0C0 VA: 0x847B0C0
	|-ObjectEqualityComparer<KeyValuePair<float, object>>.GetHashCode
	|
	|-RVA: 0x847B5D0 Offset: 0x847B5D0 VA: 0x847B5D0
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>.GetHashCode
	|
	|-RVA: 0x847BAC4 Offset: 0x847BAC4 VA: 0x847BAC4
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>.GetHashCode
	|
	|-RVA: 0x847BFBC Offset: 0x847BFBC VA: 0x847BFBC
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>.GetHashCode
	|
	|-RVA: 0x847C4CC Offset: 0x847C4CC VA: 0x847C4CC
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x847C9DC Offset: 0x847C9DC VA: 0x847C9DC
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>.GetHashCode
	|
	|-RVA: 0x847CF50 Offset: 0x847CF50 VA: 0x847CF50
	|-ObjectEqualityComparer<Nullable<bool>>.GetHashCode
	|
	|-RVA: 0x847D450 Offset: 0x847D450 VA: 0x847D450
	|-ObjectEqualityComparer<Nullable<Vector3>>.GetHashCode
	|
	|-RVA: 0x847D9A0 Offset: 0x847D9A0 VA: 0x847D9A0
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>.GetHashCode
	|
	|-RVA: 0x847DDA8 Offset: 0x847DDA8 VA: 0x847DDA8
	|-ObjectEqualityComparer<Pair<uint, object>>.GetHashCode
	|
	|-RVA: 0x847E1B4 Offset: 0x847E1B4 VA: 0x847E1B4
	|-ObjectEqualityComparer<Pair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x847E5BC Offset: 0x847E5BC VA: 0x847E5BC
	|-ObjectEqualityComparer<ValueTuple<bool>>.GetHashCode
	|
	|-RVA: 0x847E9C8 Offset: 0x847E9C8 VA: 0x847E9C8
	|-ObjectEqualityComparer<ValueTuple<object, object>>.GetHashCode
	|
	|-RVA: 0x847EDEC Offset: 0x847EDEC VA: 0x847EDEC
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>.GetHashCode
	|
	|-RVA: 0x847F238 Offset: 0x847F238 VA: 0x847F238
	|-ObjectEqualityComparer<AnimatorClipInfo>.GetHashCode
	|
	|-RVA: 0x847F738 Offset: 0x847F738 VA: 0x847F738
	|-ObjectEqualityComparer<AnimatorClipInfoEx>.GetHashCode
	|
	|-RVA: 0x847FC74 Offset: 0x847FC74 VA: 0x847FC74
	|-ObjectEqualityComparer<ArrayMetadata>.GetHashCode
	|
	|-RVA: 0x8480188 Offset: 0x8480188 VA: 0x8480188
	|-ObjectEqualityComparer<ArrayMetadata>.GetHashCode
	|
	|-RVA: 0x8480678 Offset: 0x8480678 VA: 0x8480678
	|-ObjectEqualityComparer<BoneWeight>.GetHashCode
	|
	|-RVA: 0x8480AF8 Offset: 0x8480AF8 VA: 0x8480AF8
	|-ObjectEqualityComparer<bool>.GetHashCode
	|
	|-RVA: 0x8481134 Offset: 0x8481134 VA: 0x8481134
	|-ObjectEqualityComparer<Bounds>.GetHashCode
	|
	|-RVA: 0x848176C Offset: 0x848176C VA: 0x848176C
	|-ObjectEqualityComparer<byte>.GetHashCode
	|
	|-RVA: 0x8481BE8 Offset: 0x8481BE8 VA: 0x8481BE8
	|-ObjectEqualityComparer<char>.GetHashCode
	|
	|-RVA: 0x848212C Offset: 0x848212C VA: 0x848212C
	|-ObjectEqualityComparer<Color>.GetHashCode
	|
	|-RVA: 0x8482604 Offset: 0x8482604 VA: 0x8482604
	|-ObjectEqualityComparer<Color32>.GetHashCode
	|
	|-RVA: 0x8482B44 Offset: 0x8482B44 VA: 0x8482B44
	|-ObjectEqualityComparer<CombineInstance>.GetHashCode
	|
	|-RVA: 0x8483574 Offset: 0x8483574 VA: 0x8483574
	|-ObjectEqualityComparer<ConstraintSource>.GetHashCode
	|
	|-RVA: 0x8483A54 Offset: 0x8483A54 VA: 0x8483A54
	|-ObjectEqualityComparer<double>.GetHashCode
	|
	|-RVA: 0x8483E80 Offset: 0x8483E80 VA: 0x8483E80
	|-ObjectEqualityComparer<EntityInfo>.GetHashCode
	|
	|-RVA: 0x84842D0 Offset: 0x84842D0 VA: 0x84842D0
	|-ObjectEqualityComparer<FCoroutine>.GetHashCode
	|
	|-RVA: 0x84847E8 Offset: 0x84847E8 VA: 0x84847E8
	|-ObjectEqualityComparer<Frame>.GetHashCode
	|
	|-RVA: 0x8484CCC Offset: 0x8484CCC VA: 0x8484CCC
	|-ObjectEqualityComparer<GCHandle>.GetHashCode
	|
	|-RVA: 0x8485150 Offset: 0x8485150 VA: 0x8485150
	|-ObjectEqualityComparer<HMGPJFPFGNN>.GetHashCode
	|
	|-RVA: 0x84856B4 Offset: 0x84856B4 VA: 0x84856B4
	|-ObjectEqualityComparer<short>.GetHashCode
	|
	|-RVA: 0x8485AB8 Offset: 0x8485AB8 VA: 0x8485AB8
	|-ObjectEqualityComparer<int>.GetHashCode
	|
	|-RVA: 0x8485EEC Offset: 0x8485EEC VA: 0x8485EEC
	|-ObjectEqualityComparer<Int32Enum>.GetHashCode
	|
	|-RVA: 0x848636C Offset: 0x848636C VA: 0x848636C
	|-ObjectEqualityComparer<long>.GetHashCode
	|
	|-RVA: 0x8486770 Offset: 0x8486770 VA: 0x8486770
	|-ObjectEqualityComparer<IntPtr>.GetHashCode
	|
	|-RVA: 0x8486BA8 Offset: 0x8486BA8 VA: 0x8486BA8
	|-ObjectEqualityComparer<IntervalNode>.GetHashCode
	|
	|-RVA: 0x84870D0 Offset: 0x84870D0 VA: 0x84870D0
	|-ObjectEqualityComparer<IntervalTreeNode>.GetHashCode
	|
	|-RVA: 0x848769C Offset: 0x848769C VA: 0x848769C
	|-ObjectEqualityComparer<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x8487BAC Offset: 0x8487BAC VA: 0x8487BAC
	|-ObjectEqualityComparer<object>.GetHashCode
	|
	|-RVA: 0x8488010 Offset: 0x8488010 VA: 0x8488010
	|-ObjectEqualityComparer<ObjectMetadata>.GetHashCode
	|
	|-RVA: 0x8488564 Offset: 0x8488564 VA: 0x8488564
	|-ObjectEqualityComparer<ObjectMetadata>.GetHashCode
	|
	|-RVA: 0x8488AA4 Offset: 0x8488AA4 VA: 0x8488AA4
	|-ObjectEqualityComparer<Playable>.GetHashCode
	|
	|-RVA: 0x8488FBC Offset: 0x8488FBC VA: 0x8488FBC
	|-ObjectEqualityComparer<PlayableBinding>.GetHashCode
	|
	|-RVA: 0x84894D4 Offset: 0x84894D4 VA: 0x84894D4
	|-ObjectEqualityComparer<PlayableGraph>.GetHashCode
	|
	|-RVA: 0x84899FC Offset: 0x84899FC VA: 0x84899FC
	|-ObjectEqualityComparer<PropertyMetadata>.GetHashCode
	|
	|-RVA: 0x8489F50 Offset: 0x8489F50 VA: 0x8489F50
	|-ObjectEqualityComparer<PropertyMetadata>.GetHashCode
	|
	|-RVA: 0x848A468 Offset: 0x848A468 VA: 0x848A468
	|-ObjectEqualityComparer<Quaternion>.GetHashCode
	|
	|-RVA: 0x848A938 Offset: 0x848A938 VA: 0x848A938
	|-ObjectEqualityComparer<RaycastHit>.GetHashCode
	|
	|-RVA: 0x848AE90 Offset: 0x848AE90 VA: 0x848AE90
	|-ObjectEqualityComparer<RaycastHit2D>.GetHashCode
	|
	|-RVA: 0x848B3AC Offset: 0x848B3AC VA: 0x848B3AC
	|-ObjectEqualityComparer<Rect>.GetHashCode
	|
	|-RVA: 0x848B818 Offset: 0x848B818 VA: 0x848B818
	|-ObjectEqualityComparer<RenderInstancedDataLayout>.GetHashCode
	|
	|-RVA: 0x848BD6C Offset: 0x848BD6C VA: 0x848BD6C
	|-ObjectEqualityComparer<ResourceID>.GetHashCode
	|
	|-RVA: 0x848C2D8 Offset: 0x848C2D8 VA: 0x848C2D8
	|-ObjectEqualityComparer<ResourceLocator>.GetHashCode
	|
	|-RVA: 0x848C7BC Offset: 0x848C7BC VA: 0x848C7BC
	|-ObjectEqualityComparer<sbyte>.GetHashCode
	|
	|-RVA: 0x848CBC4 Offset: 0x848CBC4 VA: 0x848CBC4
	|-ObjectEqualityComparer<Scene>.GetHashCode
	|
	|-RVA: 0x848CFC8 Offset: 0x848CFC8 VA: 0x848CFC8
	|-ObjectEqualityComparer<float>.GetHashCode
	|
	|-RVA: 0x848D3F4 Offset: 0x848D3F4 VA: 0x848D3F4
	|-ObjectEqualityComparer<SphericalHarmonicsL2>.GetHashCode
	|
	|-RVA: 0x848D8A8 Offset: 0x848D8A8 VA: 0x848D8A8
	|-ObjectEqualityComparer<StringSlice>.GetHashCode
	|
	|-RVA: 0x848DE40 Offset: 0x848DE40 VA: 0x848DE40
	|-ObjectEqualityComparer<SubMeshDescriptor>.GetHashCode
	|
	|-RVA: 0x848E394 Offset: 0x848E394 VA: 0x848E394
	|-ObjectEqualityComparer<SubmeshInstruction>.GetHashCode
	|
	|-RVA: 0x848E8D0 Offset: 0x848E8D0 VA: 0x848E8D0
	|-ObjectEqualityComparer<TerrainTileCoord>.GetHashCode
	|
	|-RVA: 0x848EDDC Offset: 0x848EDDC VA: 0x848EDDC
	|-ObjectEqualityComparer<UGCBytecodeInstruction>.GetHashCode
	|
	|-RVA: 0x848F350 Offset: 0x848F350 VA: 0x848F350
	|-ObjectEqualityComparer<UIVertex>.GetHashCode
	|
	|-RVA: 0x848F8B0 Offset: 0x848F8B0 VA: 0x848F8B0
	|-ObjectEqualityComparer<UInt128>.GetHashCode
	|
	|-RVA: 0x848FCC0 Offset: 0x848FCC0 VA: 0x848FCC0
	|-ObjectEqualityComparer<ushort>.GetHashCode
	|
	|-RVA: 0x84900C4 Offset: 0x84900C4 VA: 0x84900C4
	|-ObjectEqualityComparer<uint>.GetHashCode
	|
	|-RVA: 0x84904F8 Offset: 0x84904F8 VA: 0x84904F8
	|-ObjectEqualityComparer<UInt32Enum>.GetHashCode
	|
	|-RVA: 0x8490978 Offset: 0x8490978 VA: 0x8490978
	|-ObjectEqualityComparer<ulong>.GetHashCode
	|
	|-RVA: 0x8490E18 Offset: 0x8490E18 VA: 0x8490E18
	|-ObjectEqualityComparer<Vector2>.GetHashCode
	|
	|-RVA: 0x84913F8 Offset: 0x84913F8 VA: 0x84913F8
	|-ObjectEqualityComparer<Vector2Int>.GetHashCode
	|
	|-RVA: 0x84919F0 Offset: 0x84919F0 VA: 0x84919F0
	|-ObjectEqualityComparer<Vector3>.GetHashCode
	|
	|-RVA: 0x8492060 Offset: 0x8492060 VA: 0x8492060
	|-ObjectEqualityComparer<Vector4>.GetHashCode
	|
	|-RVA: 0x8492644 Offset: 0x8492644 VA: 0x8492644
	|-ObjectEqualityComparer<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x8492D9C Offset: 0x8492D9C VA: 0x8492D9C
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x84939BC Offset: 0x84939BC VA: 0x84939BC
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.GetHashCode
	|
	|-RVA: 0x8493EE4 Offset: 0x8493EE4 VA: 0x8493EE4
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.GetHashCode
	|
	|-RVA: 0x84943B4 Offset: 0x84943B4 VA: 0x84943B4
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.GetHashCode
	|
	|-RVA: 0x84948CC Offset: 0x84948CC VA: 0x84948CC
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.GetHashCode
	|
	|-RVA: 0x8494D24 Offset: 0x8494D24 VA: 0x8494D24
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.GetHashCode
	|
	|-RVA: 0x8495268 Offset: 0x8495268 VA: 0x8495268
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>.GetHashCode
	|
	|-RVA: 0x849577C Offset: 0x849577C VA: 0x849577C
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.GetHashCode
	|
	|-RVA: 0x8495C8C Offset: 0x8495C8C VA: 0x8495C8C
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>.GetHashCode
	|
	|-RVA: 0x8496188 Offset: 0x8496188 VA: 0x8496188
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>.GetHashCode
	|
	|-RVA: 0x849669C Offset: 0x849669C VA: 0x849669C
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.GetHashCode
	|
	|-RVA: 0x8496BA8 Offset: 0x8496BA8 VA: 0x8496BA8
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.GetHashCode
	|
	|-RVA: 0x84970E8 Offset: 0x84970E8 VA: 0x84970E8
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>.GetHashCode
	|
	|-RVA: 0x8497600 Offset: 0x8497600 VA: 0x8497600
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>.GetHashCode
	|
	|-RVA: 0x8497B2C Offset: 0x8497B2C VA: 0x8497B2C
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>.GetHashCode
	|
	|-RVA: 0x8498070 Offset: 0x8498070 VA: 0x8498070
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>.GetHashCode
	|
	|-RVA: 0x84985E0 Offset: 0x84985E0 VA: 0x84985E0
	|-ObjectEqualityComparer<ParticleSystem.Particle>.GetHashCode
	|
	|-RVA: 0x8498BC4 Offset: 0x8498BC4 VA: 0x8498BC4
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>.GetHashCode
	|
	|-RVA: 0x8499100 Offset: 0x8499100 VA: 0x8499100
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>.GetHashCode
	|
	|-RVA: 0x84995DC Offset: 0x84995DC VA: 0x84995DC
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>.GetHashCode
	|
	|-RVA: 0x8499A28 Offset: 0x8499A28 VA: 0x8499A28
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>.GetHashCode
	|
	|-RVA: 0x8499F34 Offset: 0x8499F34 VA: 0x8499F34
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>.GetHashCode
	|
	|-RVA: 0x849A488 Offset: 0x849A488 VA: 0x849A488
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>.GetHashCode
	|
	|-RVA: 0x849A9DC Offset: 0x849A9DC VA: 0x849A9DC
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.GetHashCode
	|
	|-RVA: 0x849AF1C Offset: 0x849AF1C VA: 0x849AF1C
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.GetHashCode
	|
	|-RVA: 0x849B430 Offset: 0x849B430 VA: 0x849B430
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>.GetHashCode
	|
	|-RVA: 0x849B944 Offset: 0x849B944 VA: 0x849B944
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.GetHashCode
	|
	|-RVA: 0x849BE58 Offset: 0x849BE58 VA: 0x849BE58
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.GetHashCode
	|
	|-RVA: 0x849C390 Offset: 0x849C390 VA: 0x849C390
	|-ObjectEqualityComparer<UICamera.DepthEntry>.GetHashCode
	|
	|-RVA: 0x849C928 Offset: 0x849C928 VA: 0x849C928
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.GetHashCode
	|
	|-RVA: 0x849CEC8 Offset: 0x849CEC8 VA: 0x849CEC8
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.GetHashCode
	|
	|-RVA: 0x849D458 Offset: 0x849D458 VA: 0x849D458
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>.GetHashCode
	|
	|-RVA: 0x849D970 Offset: 0x849D970 VA: 0x849D970
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.GetHashCode
	|
	|-RVA: 0x849DE8C Offset: 0x849DE8C VA: 0x849DE8C
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.GetHashCode
	|
	|-RVA: 0x849E3A0 Offset: 0x849E3A0 VA: 0x849E3A0
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.GetHashCode
	|
	|-RVA: 0x849E894 Offset: 0x849E894 VA: 0x849E894
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>.GetHashCode
	|
	|-RVA: 0x849ED98 Offset: 0x849ED98 VA: 0x849ED98
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>.GetHashCode
	|
	|-RVA: 0x849F2DC Offset: 0x849F2DC VA: 0x849F2DC
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.GetHashCode
	|
	|-RVA: 0x849F860 Offset: 0x849F860 VA: 0x849F860
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>.GetHashCode
	|
	|-RVA: 0x849FDA0 Offset: 0x849FDA0 VA: 0x849FDA0
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 10
	internal override int IndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84750F0 Offset: 0x84750F0 VA: 0x84750F0
	|-ObjectEqualityComparer<ArraySegment<byte>>.IndexOf
	|
	|-RVA: 0x8475654 Offset: 0x8475654 VA: 0x8475654
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x8475B90 Offset: 0x8475B90 VA: 0x8475B90
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>.IndexOf
	|
	|-RVA: 0x84760A0 Offset: 0x84760A0 VA: 0x84760A0
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>.IndexOf
	|
	|-RVA: 0x84765A0 Offset: 0x84765A0 VA: 0x84765A0
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.IndexOf
	|
	|-RVA: 0x8476AB0 Offset: 0x8476AB0 VA: 0x8476AB0
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>.IndexOf
	|
	|-RVA: 0x8476FA4 Offset: 0x8476FA4 VA: 0x8476FA4
	|-ObjectEqualityComparer<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x8477498 Offset: 0x8477498 VA: 0x8477498
	|-ObjectEqualityComparer<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x847799C Offset: 0x847799C VA: 0x847799C
	|-ObjectEqualityComparer<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x8477EA0 Offset: 0x8477EA0 VA: 0x8477EA0
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>.IndexOf
	|
	|-RVA: 0x8478394 Offset: 0x8478394 VA: 0x8478394
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>.IndexOf
	|
	|-RVA: 0x8478898 Offset: 0x8478898 VA: 0x8478898
	|-ObjectEqualityComparer<KeyValuePair<long, object>>.IndexOf
	|
	|-RVA: 0x8478DAC Offset: 0x8478DAC VA: 0x8478DAC
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>.IndexOf
	|
	|-RVA: 0x84792C0 Offset: 0x84792C0 VA: 0x84792C0
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>.IndexOf
	|
	|-RVA: 0x84797D4 Offset: 0x84797D4 VA: 0x84797D4
	|-ObjectEqualityComparer<KeyValuePair<object, int>>.IndexOf
	|
	|-RVA: 0x8479CE8 Offset: 0x8479CE8 VA: 0x8479CE8
	|-ObjectEqualityComparer<KeyValuePair<object, long>>.IndexOf
	|
	|-RVA: 0x847A1FC Offset: 0x847A1FC VA: 0x847A1FC
	|-ObjectEqualityComparer<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x847A710 Offset: 0x847A710 VA: 0x847A710
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>.IndexOf
	|
	|-RVA: 0x847AC24 Offset: 0x847AC24 VA: 0x847AC24
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>.IndexOf
	|
	|-RVA: 0x847B138 Offset: 0x847B138 VA: 0x847B138
	|-ObjectEqualityComparer<KeyValuePair<float, object>>.IndexOf
	|
	|-RVA: 0x847B63C Offset: 0x847B63C VA: 0x847B63C
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>.IndexOf
	|
	|-RVA: 0x847BB30 Offset: 0x847BB30 VA: 0x847BB30
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>.IndexOf
	|
	|-RVA: 0x847C034 Offset: 0x847C034 VA: 0x847C034
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>.IndexOf
	|
	|-RVA: 0x847C538 Offset: 0x847C538 VA: 0x847C538
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>.IndexOf
	|
	|-RVA: 0x847CA68 Offset: 0x847CA68 VA: 0x847CA68
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>.IndexOf
	|
	|-RVA: 0x847CFA4 Offset: 0x847CFA4 VA: 0x847CFA4
	|-ObjectEqualityComparer<Nullable<bool>>.IndexOf
	|
	|-RVA: 0x847D538 Offset: 0x847D538 VA: 0x847D538
	|-ObjectEqualityComparer<Nullable<Vector3>>.IndexOf
	|
	|-RVA: 0x847D9E0 Offset: 0x847D9E0 VA: 0x847D9E0
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>.IndexOf
	|
	|-RVA: 0x847DDE8 Offset: 0x847DDE8 VA: 0x847DDE8
	|-ObjectEqualityComparer<Pair<uint, object>>.IndexOf
	|
	|-RVA: 0x847E1F4 Offset: 0x847E1F4 VA: 0x847E1F4
	|-ObjectEqualityComparer<Pair<uint, uint>>.IndexOf
	|
	|-RVA: 0x847E5FC Offset: 0x847E5FC VA: 0x847E5FC
	|-ObjectEqualityComparer<ValueTuple<bool>>.IndexOf
	|
	|-RVA: 0x847EA08 Offset: 0x847EA08 VA: 0x847EA08
	|-ObjectEqualityComparer<ValueTuple<object, object>>.IndexOf
	|
	|-RVA: 0x847EE28 Offset: 0x847EE28 VA: 0x847EE28
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>.IndexOf
	|
	|-RVA: 0x847F2A4 Offset: 0x847F2A4 VA: 0x847F2A4
	|-ObjectEqualityComparer<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x847F7B4 Offset: 0x847F7B4 VA: 0x847F7B4
	|-ObjectEqualityComparer<AnimatorClipInfoEx>.IndexOf
	|
	|-RVA: 0x847FCEC Offset: 0x847FCEC VA: 0x847FCEC
	|-ObjectEqualityComparer<ArrayMetadata>.IndexOf
	|
	|-RVA: 0x8480200 Offset: 0x8480200 VA: 0x8480200
	|-ObjectEqualityComparer<ArrayMetadata>.IndexOf
	|
	|-RVA: 0x84806B4 Offset: 0x84806B4 VA: 0x84806B4
	|-ObjectEqualityComparer<BoneWeight>.IndexOf
	|
	|-RVA: 0x8480BA4 Offset: 0x8480BA4 VA: 0x8480BA4
	|-ObjectEqualityComparer<bool>.IndexOf
	|
	|-RVA: 0x8481218 Offset: 0x8481218 VA: 0x8481218
	|-ObjectEqualityComparer<Bounds>.IndexOf
	|
	|-RVA: 0x84817AC Offset: 0x84817AC VA: 0x84817AC
	|-ObjectEqualityComparer<byte>.IndexOf
	|
	|-RVA: 0x8481C94 Offset: 0x8481C94 VA: 0x8481C94
	|-ObjectEqualityComparer<char>.IndexOf
	|
	|-RVA: 0x84821E0 Offset: 0x84821E0 VA: 0x84821E0
	|-ObjectEqualityComparer<Color>.IndexOf
	|
	|-RVA: 0x8482670 Offset: 0x8482670 VA: 0x8482670
	|-ObjectEqualityComparer<Color32>.IndexOf
	|
	|-RVA: 0x8482BD8 Offset: 0x8482BD8 VA: 0x8482BD8
	|-ObjectEqualityComparer<CombineInstance>.IndexOf
	|
	|-RVA: 0x84835EC Offset: 0x84835EC VA: 0x84835EC
	|-ObjectEqualityComparer<ConstraintSource>.IndexOf
	|
	|-RVA: 0x8483AA4 Offset: 0x8483AA4 VA: 0x8483AA4
	|-ObjectEqualityComparer<double>.IndexOf
	|
	|-RVA: 0x8483EBC Offset: 0x8483EBC VA: 0x8483EBC
	|-ObjectEqualityComparer<EntityInfo>.IndexOf
	|
	|-RVA: 0x8484348 Offset: 0x8484348 VA: 0x8484348
	|-ObjectEqualityComparer<FCoroutine>.IndexOf
	|
	|-RVA: 0x8484858 Offset: 0x8484858 VA: 0x8484858
	|-ObjectEqualityComparer<Frame>.IndexOf
	|
	|-RVA: 0x8484D0C Offset: 0x8484D0C VA: 0x8484D0C
	|-ObjectEqualityComparer<GCHandle>.IndexOf
	|
	|-RVA: 0x8485200 Offset: 0x8485200 VA: 0x8485200
	|-ObjectEqualityComparer<HMGPJFPFGNN>.IndexOf
	|
	|-RVA: 0x84856F4 Offset: 0x84856F4 VA: 0x84856F4
	|-ObjectEqualityComparer<short>.IndexOf
	|
	|-RVA: 0x8485AF8 Offset: 0x8485AF8 VA: 0x8485AF8
	|-ObjectEqualityComparer<int>.IndexOf
	|
	|-RVA: 0x8485F14 Offset: 0x8485F14 VA: 0x8485F14
	|-ObjectEqualityComparer<Int32Enum>.IndexOf
	|
	|-RVA: 0x84863AC Offset: 0x84863AC VA: 0x84863AC
	|-ObjectEqualityComparer<long>.IndexOf
	|
	|-RVA: 0x84867B0 Offset: 0x84867B0 VA: 0x84867B0
	|-ObjectEqualityComparer<IntPtr>.IndexOf
	|
	|-RVA: 0x8486C20 Offset: 0x8486C20 VA: 0x8486C20
	|-ObjectEqualityComparer<IntervalNode>.IndexOf
	|
	|-RVA: 0x8487148 Offset: 0x8487148 VA: 0x8487148
	|-ObjectEqualityComparer<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x84876D8 Offset: 0x84876D8 VA: 0x84876D8
	|-ObjectEqualityComparer<Matrix4x4>.IndexOf
	|
	|-RVA: 0x8487BE8 Offset: 0x8487BE8 VA: 0x8487BE8
	|-ObjectEqualityComparer<object>.IndexOf
	|
	|-RVA: 0x8488088 Offset: 0x8488088 VA: 0x8488088
	|-ObjectEqualityComparer<ObjectMetadata>.IndexOf
	|
	|-RVA: 0x84885DC Offset: 0x84885DC VA: 0x84885DC
	|-ObjectEqualityComparer<ObjectMetadata>.IndexOf
	|
	|-RVA: 0x8488B1C Offset: 0x8488B1C VA: 0x8488B1C
	|-ObjectEqualityComparer<Playable>.IndexOf
	|
	|-RVA: 0x848902C Offset: 0x848902C VA: 0x848902C
	|-ObjectEqualityComparer<PlayableBinding>.IndexOf
	|
	|-RVA: 0x848954C Offset: 0x848954C VA: 0x848954C
	|-ObjectEqualityComparer<PlayableGraph>.IndexOf
	|
	|-RVA: 0x8489A74 Offset: 0x8489A74 VA: 0x8489A74
	|-ObjectEqualityComparer<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x8489FC8 Offset: 0x8489FC8 VA: 0x8489FC8
	|-ObjectEqualityComparer<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x848A4FC Offset: 0x848A4FC VA: 0x848A4FC
	|-ObjectEqualityComparer<Quaternion>.IndexOf
	|
	|-RVA: 0x848A9B0 Offset: 0x848A9B0 VA: 0x848A9B0
	|-ObjectEqualityComparer<RaycastHit>.IndexOf
	|
	|-RVA: 0x848AF0C Offset: 0x848AF0C VA: 0x848AF0C
	|-ObjectEqualityComparer<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x848B3F0 Offset: 0x848B3F0 VA: 0x848B3F0
	|-ObjectEqualityComparer<Rect>.IndexOf
	|
	|-RVA: 0x848B890 Offset: 0x848B890 VA: 0x848B890
	|-ObjectEqualityComparer<RenderInstancedDataLayout>.IndexOf
	|
	|-RVA: 0x848BE18 Offset: 0x848BE18 VA: 0x848BE18
	|-ObjectEqualityComparer<ResourceID>.IndexOf
	|
	|-RVA: 0x848C350 Offset: 0x848C350 VA: 0x848C350
	|-ObjectEqualityComparer<ResourceLocator>.IndexOf
	|
	|-RVA: 0x848C7FC Offset: 0x848C7FC VA: 0x848C7FC
	|-ObjectEqualityComparer<sbyte>.IndexOf
	|
	|-RVA: 0x848CC04 Offset: 0x848CC04 VA: 0x848CC04
	|-ObjectEqualityComparer<Scene>.IndexOf
	|
	|-RVA: 0x848D008 Offset: 0x848D008 VA: 0x848D008
	|-ObjectEqualityComparer<float>.IndexOf
	|
	|-RVA: 0x848D430 Offset: 0x848D430 VA: 0x848D430
	|-ObjectEqualityComparer<SphericalHarmonicsL2>.IndexOf
	|
	|-RVA: 0x848D954 Offset: 0x848D954 VA: 0x848D954
	|-ObjectEqualityComparer<StringSlice>.IndexOf
	|
	|-RVA: 0x848DEB8 Offset: 0x848DEB8 VA: 0x848DEB8
	|-ObjectEqualityComparer<SubMeshDescriptor>.IndexOf
	|
	|-RVA: 0x848E40C Offset: 0x848E40C VA: 0x848E40C
	|-ObjectEqualityComparer<SubmeshInstruction>.IndexOf
	|
	|-RVA: 0x848E93C Offset: 0x848E93C VA: 0x848E93C
	|-ObjectEqualityComparer<TerrainTileCoord>.IndexOf
	|
	|-RVA: 0x848EE54 Offset: 0x848EE54 VA: 0x848EE54
	|-ObjectEqualityComparer<UGCBytecodeInstruction>.IndexOf
	|
	|-RVA: 0x848F3D8 Offset: 0x848F3D8 VA: 0x848F3D8
	|-ObjectEqualityComparer<UIVertex>.IndexOf
	|
	|-RVA: 0x848F8F0 Offset: 0x848F8F0 VA: 0x848F8F0
	|-ObjectEqualityComparer<UInt128>.IndexOf
	|
	|-RVA: 0x848FD00 Offset: 0x848FD00 VA: 0x848FD00
	|-ObjectEqualityComparer<ushort>.IndexOf
	|
	|-RVA: 0x8490104 Offset: 0x8490104 VA: 0x8490104
	|-ObjectEqualityComparer<uint>.IndexOf
	|
	|-RVA: 0x8490520 Offset: 0x8490520 VA: 0x8490520
	|-ObjectEqualityComparer<UInt32Enum>.IndexOf
	|
	|-RVA: 0x84909B8 Offset: 0x84909B8 VA: 0x84909B8
	|-ObjectEqualityComparer<ulong>.IndexOf
	|
	|-RVA: 0x8490E78 Offset: 0x8490E78 VA: 0x8490E78
	|-ObjectEqualityComparer<Vector2>.IndexOf
	|
	|-RVA: 0x8491460 Offset: 0x8491460 VA: 0x8491460
	|-ObjectEqualityComparer<Vector2Int>.IndexOf
	|
	|-RVA: 0x8491A70 Offset: 0x8491A70 VA: 0x8491A70
	|-ObjectEqualityComparer<Vector3>.IndexOf
	|
	|-RVA: 0x84920F4 Offset: 0x84920F4 VA: 0x84920F4
	|-ObjectEqualityComparer<Vector4>.IndexOf
	|
	|-RVA: 0x8492684 Offset: 0x8492684 VA: 0x8492684
	|-ObjectEqualityComparer<VertexAttributeDescriptor>.IndexOf
	|
	|-RVA: 0x849302C Offset: 0x849302C VA: 0x849302C
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>.IndexOf
	|
	|-RVA: 0x8493A34 Offset: 0x8493A34 VA: 0x8493A34
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.IndexOf
	|
	|-RVA: 0x8493F20 Offset: 0x8493F20 VA: 0x8493F20
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.IndexOf
	|
	|-RVA: 0x8494438 Offset: 0x8494438 VA: 0x8494438
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.IndexOf
	|
	|-RVA: 0x849490C Offset: 0x849490C VA: 0x849490C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.IndexOf
	|
	|-RVA: 0x8494DA0 Offset: 0x8494DA0 VA: 0x8494DA0
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x84952E0 Offset: 0x84952E0 VA: 0x84952E0
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x84957F4 Offset: 0x84957F4 VA: 0x84957F4
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.IndexOf
	|
	|-RVA: 0x8495CF8 Offset: 0x8495CF8 VA: 0x8495CF8
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>.IndexOf
	|
	|-RVA: 0x84961F8 Offset: 0x84961F8 VA: 0x84961F8
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>.IndexOf
	|
	|-RVA: 0x8496708 Offset: 0x8496708 VA: 0x8496708
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.IndexOf
	|
	|-RVA: 0x8496C20 Offset: 0x8496C20 VA: 0x8496C20
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.IndexOf
	|
	|-RVA: 0x8497160 Offset: 0x8497160 VA: 0x8497160
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>.IndexOf
	|
	|-RVA: 0x8497670 Offset: 0x8497670 VA: 0x8497670
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>.IndexOf
	|
	|-RVA: 0x8497BA4 Offset: 0x8497BA4 VA: 0x8497BA4
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>.IndexOf
	|
	|-RVA: 0x84980E0 Offset: 0x84980E0 VA: 0x84980E0
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>.IndexOf
	|
	|-RVA: 0x8498680 Offset: 0x8498680 VA: 0x8498680
	|-ObjectEqualityComparer<ParticleSystem.Particle>.IndexOf
	|
	|-RVA: 0x8498C3C Offset: 0x8498C3C VA: 0x8498C3C
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>.IndexOf
	|
	|-RVA: 0x849916C Offset: 0x849916C VA: 0x849916C
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>.IndexOf
	|
	|-RVA: 0x8499618 Offset: 0x8499618 VA: 0x8499618
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>.IndexOf
	|
	|-RVA: 0x8499A94 Offset: 0x8499A94 VA: 0x8499A94
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>.IndexOf
	|
	|-RVA: 0x8499FAC Offset: 0x8499FAC VA: 0x8499FAC
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x849A500 Offset: 0x849A500 VA: 0x849A500
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>.IndexOf
	|
	|-RVA: 0x849AA54 Offset: 0x849AA54 VA: 0x849AA54
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.IndexOf
	|
	|-RVA: 0x849AF94 Offset: 0x849AF94 VA: 0x849AF94
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.IndexOf
	|
	|-RVA: 0x849B4A8 Offset: 0x849B4A8 VA: 0x849B4A8
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>.IndexOf
	|
	|-RVA: 0x849B9BC Offset: 0x849B9BC VA: 0x849B9BC
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.IndexOf
	|
	|-RVA: 0x849BED0 Offset: 0x849BED0 VA: 0x849BED0
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IndexOf
	|
	|-RVA: 0x849C418 Offset: 0x849C418 VA: 0x849C418
	|-ObjectEqualityComparer<UICamera.DepthEntry>.IndexOf
	|
	|-RVA: 0x849C9AC Offset: 0x849C9AC VA: 0x849C9AC
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.IndexOf
	|
	|-RVA: 0x849CF50 Offset: 0x849CF50 VA: 0x849CF50
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.IndexOf
	|
	|-RVA: 0x849D4D0 Offset: 0x849D4D0 VA: 0x849D4D0
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>.IndexOf
	|
	|-RVA: 0x849D9E0 Offset: 0x849D9E0 VA: 0x849D9E0
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.IndexOf
	|
	|-RVA: 0x849DEFC Offset: 0x849DEFC VA: 0x849DEFC
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.IndexOf
	|
	|-RVA: 0x849E40C Offset: 0x849E40C VA: 0x849E40C
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.IndexOf
	|
	|-RVA: 0x849E908 Offset: 0x849E908 VA: 0x849E908
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>.IndexOf
	|
	|-RVA: 0x849EE08 Offset: 0x849EE08 VA: 0x849EE08
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>.IndexOf
	|
	|-RVA: 0x849F364 Offset: 0x849F364 VA: 0x849F364
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.IndexOf
	|
	|-RVA: 0x849F8D8 Offset: 0x849F8D8 VA: 0x849F8D8
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>.IndexOf
	|
	|-RVA: 0x849FE18 Offset: 0x849FE18 VA: 0x849FE18
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 11
	internal override int LastIndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x847525C Offset: 0x847525C VA: 0x847525C
	|-ObjectEqualityComparer<ArraySegment<byte>>.LastIndexOf
	|
	|-RVA: 0x84757B8 Offset: 0x84757B8 VA: 0x84757B8
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x8475CE4 Offset: 0x8475CE4 VA: 0x8475CE4
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>.LastIndexOf
	|
	|-RVA: 0x84761E8 Offset: 0x84761E8 VA: 0x84761E8
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>.LastIndexOf
	|
	|-RVA: 0x84766F4 Offset: 0x84766F4 VA: 0x84766F4
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.LastIndexOf
	|
	|-RVA: 0x8476BF8 Offset: 0x8476BF8 VA: 0x8476BF8
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>.LastIndexOf
	|
	|-RVA: 0x84770EC Offset: 0x84770EC VA: 0x84770EC
	|-ObjectEqualityComparer<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x84775E0 Offset: 0x84775E0 VA: 0x84775E0
	|-ObjectEqualityComparer<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x8477AEC Offset: 0x8477AEC VA: 0x8477AEC
	|-ObjectEqualityComparer<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x8477FE8 Offset: 0x8477FE8 VA: 0x8477FE8
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>.LastIndexOf
	|
	|-RVA: 0x84784DC Offset: 0x84784DC VA: 0x84784DC
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>.LastIndexOf
	|
	|-RVA: 0x84789E8 Offset: 0x84789E8 VA: 0x84789E8
	|-ObjectEqualityComparer<KeyValuePair<long, object>>.LastIndexOf
	|
	|-RVA: 0x8478EFC Offset: 0x8478EFC VA: 0x8478EFC
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>.LastIndexOf
	|
	|-RVA: 0x8479410 Offset: 0x8479410 VA: 0x8479410
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>.LastIndexOf
	|
	|-RVA: 0x8479924 Offset: 0x8479924 VA: 0x8479924
	|-ObjectEqualityComparer<KeyValuePair<object, int>>.LastIndexOf
	|
	|-RVA: 0x8479E38 Offset: 0x8479E38 VA: 0x8479E38
	|-ObjectEqualityComparer<KeyValuePair<object, long>>.LastIndexOf
	|
	|-RVA: 0x847A34C Offset: 0x847A34C VA: 0x847A34C
	|-ObjectEqualityComparer<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x847A860 Offset: 0x847A860 VA: 0x847A860
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>.LastIndexOf
	|
	|-RVA: 0x847AD74 Offset: 0x847AD74 VA: 0x847AD74
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>.LastIndexOf
	|
	|-RVA: 0x847B288 Offset: 0x847B288 VA: 0x847B288
	|-ObjectEqualityComparer<KeyValuePair<float, object>>.LastIndexOf
	|
	|-RVA: 0x847B784 Offset: 0x847B784 VA: 0x847B784
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>.LastIndexOf
	|
	|-RVA: 0x847BC78 Offset: 0x847BC78 VA: 0x847BC78
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>.LastIndexOf
	|
	|-RVA: 0x847C184 Offset: 0x847C184 VA: 0x847C184
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x847C680 Offset: 0x847C680 VA: 0x847C680
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x847CBD4 Offset: 0x847CBD4 VA: 0x847CBD4
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>.LastIndexOf
	|
	|-RVA: 0x847D0F8 Offset: 0x847D0F8 VA: 0x847D0F8
	|-ObjectEqualityComparer<Nullable<bool>>.LastIndexOf
	|
	|-RVA: 0x847D688 Offset: 0x847D688 VA: 0x847D688
	|-ObjectEqualityComparer<Nullable<Vector3>>.LastIndexOf
	|
	|-RVA: 0x847DADC Offset: 0x847DADC VA: 0x847DADC
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>.LastIndexOf
	|
	|-RVA: 0x847DEE8 Offset: 0x847DEE8 VA: 0x847DEE8
	|-ObjectEqualityComparer<Pair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x847E2F0 Offset: 0x847E2F0 VA: 0x847E2F0
	|-ObjectEqualityComparer<Pair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x847E6FC Offset: 0x847E6FC VA: 0x847E6FC
	|-ObjectEqualityComparer<ValueTuple<bool>>.LastIndexOf
	|
	|-RVA: 0x847EB08 Offset: 0x847EB08 VA: 0x847EB08
	|-ObjectEqualityComparer<ValueTuple<object, object>>.LastIndexOf
	|
	|-RVA: 0x847EF34 Offset: 0x847EF34 VA: 0x847EF34
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>.LastIndexOf
	|
	|-RVA: 0x847F3EC Offset: 0x847F3EC VA: 0x847F3EC
	|-ObjectEqualityComparer<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x847F914 Offset: 0x847F914 VA: 0x847F914
	|-ObjectEqualityComparer<AnimatorClipInfoEx>.LastIndexOf
	|
	|-RVA: 0x847FE3C Offset: 0x847FE3C VA: 0x847FE3C
	|-ObjectEqualityComparer<ArrayMetadata>.LastIndexOf
	|
	|-RVA: 0x8480350 Offset: 0x8480350 VA: 0x8480350
	|-ObjectEqualityComparer<ArrayMetadata>.LastIndexOf
	|
	|-RVA: 0x84807B8 Offset: 0x84807B8 VA: 0x84807B8
	|-ObjectEqualityComparer<BoneWeight>.LastIndexOf
	|
	|-RVA: 0x8480D08 Offset: 0x8480D08 VA: 0x8480D08
	|-ObjectEqualityComparer<bool>.LastIndexOf
	|
	|-RVA: 0x84813D4 Offset: 0x84813D4 VA: 0x84813D4
	|-ObjectEqualityComparer<Bounds>.LastIndexOf
	|
	|-RVA: 0x84818AC Offset: 0x84818AC VA: 0x84818AC
	|-ObjectEqualityComparer<byte>.LastIndexOf
	|
	|-RVA: 0x8481DF4 Offset: 0x8481DF4 VA: 0x8481DF4
	|-ObjectEqualityComparer<char>.LastIndexOf
	|
	|-RVA: 0x84822F4 Offset: 0x84822F4 VA: 0x84822F4
	|-ObjectEqualityComparer<Color>.LastIndexOf
	|
	|-RVA: 0x84827B8 Offset: 0x84827B8 VA: 0x84827B8
	|-ObjectEqualityComparer<Color32>.LastIndexOf
	|
	|-RVA: 0x8482D64 Offset: 0x8482D64 VA: 0x8482D64
	|-ObjectEqualityComparer<CombineInstance>.LastIndexOf
	|
	|-RVA: 0x848373C Offset: 0x848373C VA: 0x848373C
	|-ObjectEqualityComparer<ConstraintSource>.LastIndexOf
	|
	|-RVA: 0x8483BA0 Offset: 0x8483BA0 VA: 0x8483BA0
	|-ObjectEqualityComparer<double>.LastIndexOf
	|
	|-RVA: 0x8483FC8 Offset: 0x8483FC8 VA: 0x8483FC8
	|-ObjectEqualityComparer<EntityInfo>.LastIndexOf
	|
	|-RVA: 0x8484498 Offset: 0x8484498 VA: 0x8484498
	|-ObjectEqualityComparer<FCoroutine>.LastIndexOf
	|
	|-RVA: 0x84849AC Offset: 0x84849AC VA: 0x84849AC
	|-ObjectEqualityComparer<Frame>.LastIndexOf
	|
	|-RVA: 0x8484E08 Offset: 0x8484E08 VA: 0x8484E08
	|-ObjectEqualityComparer<GCHandle>.LastIndexOf
	|
	|-RVA: 0x8485370 Offset: 0x8485370 VA: 0x8485370
	|-ObjectEqualityComparer<HMGPJFPFGNN>.LastIndexOf
	|
	|-RVA: 0x84857F0 Offset: 0x84857F0 VA: 0x84857F0
	|-ObjectEqualityComparer<short>.LastIndexOf
	|
	|-RVA: 0x8485BF4 Offset: 0x8485BF4 VA: 0x8485BF4
	|-ObjectEqualityComparer<int>.LastIndexOf
	|
	|-RVA: 0x848605C Offset: 0x848605C VA: 0x848605C
	|-ObjectEqualityComparer<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x84864A8 Offset: 0x84864A8 VA: 0x84864A8
	|-ObjectEqualityComparer<long>.LastIndexOf
	|
	|-RVA: 0x84868AC Offset: 0x84868AC VA: 0x84868AC
	|-ObjectEqualityComparer<IntPtr>.LastIndexOf
	|
	|-RVA: 0x8486D70 Offset: 0x8486D70 VA: 0x8486D70
	|-ObjectEqualityComparer<IntervalNode>.LastIndexOf
	|
	|-RVA: 0x84872AC Offset: 0x84872AC VA: 0x84872AC
	|-ObjectEqualityComparer<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x8487868 Offset: 0x8487868 VA: 0x8487868
	|-ObjectEqualityComparer<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x8487D0C Offset: 0x8487D0C VA: 0x8487D0C
	|-ObjectEqualityComparer<object>.LastIndexOf
	|
	|-RVA: 0x84881EC Offset: 0x84881EC VA: 0x84881EC
	|-ObjectEqualityComparer<ObjectMetadata>.LastIndexOf
	|
	|-RVA: 0x8488740 Offset: 0x8488740 VA: 0x8488740
	|-ObjectEqualityComparer<ObjectMetadata>.LastIndexOf
	|
	|-RVA: 0x8488C6C Offset: 0x8488C6C VA: 0x8488C6C
	|-ObjectEqualityComparer<Playable>.LastIndexOf
	|
	|-RVA: 0x8489180 Offset: 0x8489180 VA: 0x8489180
	|-ObjectEqualityComparer<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x848969C Offset: 0x848969C VA: 0x848969C
	|-ObjectEqualityComparer<PlayableGraph>.LastIndexOf
	|
	|-RVA: 0x8489BD8 Offset: 0x8489BD8 VA: 0x8489BD8
	|-ObjectEqualityComparer<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x848A12C Offset: 0x848A12C VA: 0x848A12C
	|-ObjectEqualityComparer<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x848A610 Offset: 0x848A610 VA: 0x848A610
	|-ObjectEqualityComparer<Quaternion>.LastIndexOf
	|
	|-RVA: 0x848AB14 Offset: 0x848AB14 VA: 0x848AB14
	|-ObjectEqualityComparer<RaycastHit>.LastIndexOf
	|
	|-RVA: 0x848B070 Offset: 0x848B070 VA: 0x848B070
	|-ObjectEqualityComparer<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x848B504 Offset: 0x848B504 VA: 0x848B504
	|-ObjectEqualityComparer<Rect>.LastIndexOf
	|
	|-RVA: 0x848B9E0 Offset: 0x848B9E0 VA: 0x848B9E0
	|-ObjectEqualityComparer<RenderInstancedDataLayout>.LastIndexOf
	|
	|-RVA: 0x848BF78 Offset: 0x848BF78 VA: 0x848BF78
	|-ObjectEqualityComparer<ResourceID>.LastIndexOf
	|
	|-RVA: 0x848C4A0 Offset: 0x848C4A0 VA: 0x848C4A0
	|-ObjectEqualityComparer<ResourceLocator>.LastIndexOf
	|
	|-RVA: 0x848C8FC Offset: 0x848C8FC VA: 0x848C8FC
	|-ObjectEqualityComparer<sbyte>.LastIndexOf
	|
	|-RVA: 0x848CD00 Offset: 0x848CD00 VA: 0x848CD00
	|-ObjectEqualityComparer<Scene>.LastIndexOf
	|
	|-RVA: 0x848D104 Offset: 0x848D104 VA: 0x848D104
	|-ObjectEqualityComparer<float>.LastIndexOf
	|
	|-RVA: 0x848D54C Offset: 0x848D54C VA: 0x848D54C
	|-ObjectEqualityComparer<SphericalHarmonicsL2>.LastIndexOf
	|
	|-RVA: 0x848DAC0 Offset: 0x848DAC0 VA: 0x848DAC0
	|-ObjectEqualityComparer<StringSlice>.LastIndexOf
	|
	|-RVA: 0x848E01C Offset: 0x848E01C VA: 0x848E01C
	|-ObjectEqualityComparer<SubMeshDescriptor>.LastIndexOf
	|
	|-RVA: 0x848E570 Offset: 0x848E570 VA: 0x848E570
	|-ObjectEqualityComparer<SubmeshInstruction>.LastIndexOf
	|
	|-RVA: 0x848EA84 Offset: 0x848EA84 VA: 0x848EA84
	|-ObjectEqualityComparer<TerrainTileCoord>.LastIndexOf
	|
	|-RVA: 0x848EFB8 Offset: 0x848EFB8 VA: 0x848EFB8
	|-ObjectEqualityComparer<UGCBytecodeInstruction>.LastIndexOf
	|
	|-RVA: 0x848F55C Offset: 0x848F55C VA: 0x848F55C
	|-ObjectEqualityComparer<UIVertex>.LastIndexOf
	|
	|-RVA: 0x848F9F0 Offset: 0x848F9F0 VA: 0x848F9F0
	|-ObjectEqualityComparer<UInt128>.LastIndexOf
	|
	|-RVA: 0x848FDFC Offset: 0x848FDFC VA: 0x848FDFC
	|-ObjectEqualityComparer<ushort>.LastIndexOf
	|
	|-RVA: 0x8490200 Offset: 0x8490200 VA: 0x8490200
	|-ObjectEqualityComparer<uint>.LastIndexOf
	|
	|-RVA: 0x8490668 Offset: 0x8490668 VA: 0x8490668
	|-ObjectEqualityComparer<UInt32Enum>.LastIndexOf
	|
	|-RVA: 0x8490AB4 Offset: 0x8490AB4 VA: 0x8490AB4
	|-ObjectEqualityComparer<ulong>.LastIndexOf
	|
	|-RVA: 0x8491000 Offset: 0x8491000 VA: 0x8491000
	|-ObjectEqualityComparer<Vector2>.LastIndexOf
	|
	|-RVA: 0x84915DC Offset: 0x84915DC VA: 0x84915DC
	|-ObjectEqualityComparer<Vector2Int>.LastIndexOf
	|
	|-RVA: 0x8491C1C Offset: 0x8491C1C VA: 0x8491C1C
	|-ObjectEqualityComparer<Vector3>.LastIndexOf
	|
	|-RVA: 0x84922B0 Offset: 0x84922B0 VA: 0x84922B0
	|-ObjectEqualityComparer<Vector4>.LastIndexOf
	|
	|-RVA: 0x8492784 Offset: 0x8492784 VA: 0x8492784
	|-ObjectEqualityComparer<VertexAttributeDescriptor>.LastIndexOf
	|
	|-RVA: 0x84933D0 Offset: 0x84933D0 VA: 0x84933D0
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>.LastIndexOf
	|
	|-RVA: 0x8493B84 Offset: 0x8493B84 VA: 0x8493B84
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.LastIndexOf
	|
	|-RVA: 0x849405C Offset: 0x849405C VA: 0x849405C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.LastIndexOf
	|
	|-RVA: 0x849459C Offset: 0x849459C VA: 0x849459C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.LastIndexOf
	|
	|-RVA: 0x8494A0C Offset: 0x8494A0C VA: 0x8494A0C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.LastIndexOf
	|
	|-RVA: 0x8494F04 Offset: 0x8494F04 VA: 0x8494F04
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x8495430 Offset: 0x8495430 VA: 0x8495430
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x8495944 Offset: 0x8495944 VA: 0x8495944
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.LastIndexOf
	|
	|-RVA: 0x8495E40 Offset: 0x8495E40 VA: 0x8495E40
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>.LastIndexOf
	|
	|-RVA: 0x849634C Offset: 0x849634C VA: 0x849634C
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>.LastIndexOf
	|
	|-RVA: 0x8496850 Offset: 0x8496850 VA: 0x8496850
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.LastIndexOf
	|
	|-RVA: 0x8496D84 Offset: 0x8496D84 VA: 0x8496D84
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.LastIndexOf
	|
	|-RVA: 0x84972B0 Offset: 0x84972B0 VA: 0x84972B0
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>.LastIndexOf
	|
	|-RVA: 0x84977C4 Offset: 0x84977C4 VA: 0x84977C4
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>.LastIndexOf
	|
	|-RVA: 0x8497D08 Offset: 0x8497D08 VA: 0x8497D08
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>.LastIndexOf
	|
	|-RVA: 0x8498234 Offset: 0x8498234 VA: 0x8498234
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>.LastIndexOf
	|
	|-RVA: 0x8498818 Offset: 0x8498818 VA: 0x8498818
	|-ObjectEqualityComparer<ParticleSystem.Particle>.LastIndexOf
	|
	|-RVA: 0x8498DA0 Offset: 0x8498DA0 VA: 0x8498DA0
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>.LastIndexOf
	|
	|-RVA: 0x84992B4 Offset: 0x84992B4 VA: 0x84992B4
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>.LastIndexOf
	|
	|-RVA: 0x8499724 Offset: 0x8499724 VA: 0x8499724
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>.LastIndexOf
	|
	|-RVA: 0x8499BDC Offset: 0x8499BDC VA: 0x8499BDC
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>.LastIndexOf
	|
	|-RVA: 0x849A110 Offset: 0x849A110 VA: 0x849A110
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x849A664 Offset: 0x849A664 VA: 0x849A664
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>.LastIndexOf
	|
	|-RVA: 0x849ABB8 Offset: 0x849ABB8 VA: 0x849ABB8
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.LastIndexOf
	|
	|-RVA: 0x849B0E4 Offset: 0x849B0E4 VA: 0x849B0E4
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.LastIndexOf
	|
	|-RVA: 0x849B5F8 Offset: 0x849B5F8 VA: 0x849B5F8
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>.LastIndexOf
	|
	|-RVA: 0x849BB0C Offset: 0x849BB0C VA: 0x849BB0C
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.LastIndexOf
	|
	|-RVA: 0x849C01C Offset: 0x849C01C VA: 0x849C01C
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.LastIndexOf
	|
	|-RVA: 0x849C58C Offset: 0x849C58C VA: 0x849C58C
	|-ObjectEqualityComparer<UICamera.DepthEntry>.LastIndexOf
	|
	|-RVA: 0x849CB20 Offset: 0x849CB20 VA: 0x849CB20
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.LastIndexOf
	|
	|-RVA: 0x849D0D4 Offset: 0x849D0D4 VA: 0x849D0D4
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.LastIndexOf
	|
	|-RVA: 0x849D620 Offset: 0x849D620 VA: 0x849D620
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>.LastIndexOf
	|
	|-RVA: 0x849DB34 Offset: 0x849DB34 VA: 0x849DB34
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.LastIndexOf
	|
	|-RVA: 0x849E050 Offset: 0x849E050 VA: 0x849E050
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.LastIndexOf
	|
	|-RVA: 0x849E554 Offset: 0x849E554 VA: 0x849E554
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.LastIndexOf
	|
	|-RVA: 0x849EA50 Offset: 0x849EA50 VA: 0x849EA50
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>.LastIndexOf
	|
	|-RVA: 0x849EF5C Offset: 0x849EF5C VA: 0x849EF5C
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>.LastIndexOf
	|
	|-RVA: 0x849F4D8 Offset: 0x849F4D8 VA: 0x849F4D8
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.LastIndexOf
	|
	|-RVA: 0x849FA3C Offset: 0x849FA3C VA: 0x849FA3C
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	|
	|-RVA: 0x849FF64 Offset: 0x849FF64 VA: 0x849FF64
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.LastIndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84753C0 Offset: 0x84753C0 VA: 0x84753C0
	|-ObjectEqualityComparer<ArraySegment<byte>>.Equals
	|
	|-RVA: 0x8475914 Offset: 0x8475914 VA: 0x8475914
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>.Equals
	|
	|-RVA: 0x8475E30 Offset: 0x8475E30 VA: 0x8475E30
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>.Equals
	|
	|-RVA: 0x8476324 Offset: 0x8476324 VA: 0x8476324
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>.Equals
	|
	|-RVA: 0x8476840 Offset: 0x8476840 VA: 0x8476840
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.Equals
	|
	|-RVA: 0x8476D34 Offset: 0x8476D34 VA: 0x8476D34
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>.Equals
	|
	|-RVA: 0x8477228 Offset: 0x8477228 VA: 0x8477228
	|-ObjectEqualityComparer<KeyValuePair<int, short>>.Equals
	|
	|-RVA: 0x847771C Offset: 0x847771C VA: 0x847771C
	|-ObjectEqualityComparer<KeyValuePair<int, int>>.Equals
	|
	|-RVA: 0x8477C30 Offset: 0x8477C30 VA: 0x8477C30
	|-ObjectEqualityComparer<KeyValuePair<int, object>>.Equals
	|
	|-RVA: 0x8478124 Offset: 0x8478124 VA: 0x8478124
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>.Equals
	|
	|-RVA: 0x8478618 Offset: 0x8478618 VA: 0x8478618
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>.Equals
	|
	|-RVA: 0x8478B2C Offset: 0x8478B2C VA: 0x8478B2C
	|-ObjectEqualityComparer<KeyValuePair<long, object>>.Equals
	|
	|-RVA: 0x8479040 Offset: 0x8479040 VA: 0x8479040
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>.Equals
	|
	|-RVA: 0x8479554 Offset: 0x8479554 VA: 0x8479554
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>.Equals
	|
	|-RVA: 0x8479A68 Offset: 0x8479A68 VA: 0x8479A68
	|-ObjectEqualityComparer<KeyValuePair<object, int>>.Equals
	|
	|-RVA: 0x8479F7C Offset: 0x8479F7C VA: 0x8479F7C
	|-ObjectEqualityComparer<KeyValuePair<object, long>>.Equals
	|
	|-RVA: 0x847A490 Offset: 0x847A490 VA: 0x847A490
	|-ObjectEqualityComparer<KeyValuePair<object, object>>.Equals
	|
	|-RVA: 0x847A9A4 Offset: 0x847A9A4 VA: 0x847A9A4
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>.Equals
	|
	|-RVA: 0x847AEB8 Offset: 0x847AEB8 VA: 0x847AEB8
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>.Equals
	|
	|-RVA: 0x847B3CC Offset: 0x847B3CC VA: 0x847B3CC
	|-ObjectEqualityComparer<KeyValuePair<float, object>>.Equals
	|
	|-RVA: 0x847B8C0 Offset: 0x847B8C0 VA: 0x847B8C0
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>.Equals
	|
	|-RVA: 0x847BDB4 Offset: 0x847BDB4 VA: 0x847BDB4
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>.Equals
	|
	|-RVA: 0x847C2C8 Offset: 0x847C2C8 VA: 0x847C2C8
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>.Equals
	|
	|-RVA: 0x847C7BC Offset: 0x847C7BC VA: 0x847C7BC
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>.Equals
	|
	|-RVA: 0x847CD34 Offset: 0x847CD34 VA: 0x847CD34
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>.Equals
	|
	|-RVA: 0x847D23C Offset: 0x847D23C VA: 0x847D23C
	|-ObjectEqualityComparer<Nullable<bool>>.Equals
	|
	|-RVA: 0x847D7CC Offset: 0x847D7CC VA: 0x847D7CC
	|-ObjectEqualityComparer<Nullable<Vector3>>.Equals
	|
	|-RVA: 0x847DBD0 Offset: 0x847DBD0 VA: 0x847DBD0
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>.Equals
	|
	|-RVA: 0x847DFE0 Offset: 0x847DFE0 VA: 0x847DFE0
	|-ObjectEqualityComparer<Pair<uint, object>>.Equals
	|
	|-RVA: 0x847E3E4 Offset: 0x847E3E4 VA: 0x847E3E4
	|-ObjectEqualityComparer<Pair<uint, uint>>.Equals
	|
	|-RVA: 0x847E7F0 Offset: 0x847E7F0 VA: 0x847E7F0
	|-ObjectEqualityComparer<ValueTuple<bool>>.Equals
	|
	|-RVA: 0x847EC00 Offset: 0x847EC00 VA: 0x847EC00
	|-ObjectEqualityComparer<ValueTuple<object, object>>.Equals
	|
	|-RVA: 0x847F034 Offset: 0x847F034 VA: 0x847F034
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>.Equals
	|
	|-RVA: 0x847F528 Offset: 0x847F528 VA: 0x847F528
	|-ObjectEqualityComparer<AnimatorClipInfo>.Equals
	|
	|-RVA: 0x847FA6C Offset: 0x847FA6C VA: 0x847FA6C
	|-ObjectEqualityComparer<AnimatorClipInfoEx>.Equals
	|
	|-RVA: 0x847FF80 Offset: 0x847FF80 VA: 0x847FF80
	|-ObjectEqualityComparer<ArrayMetadata>.Equals
	|
	|-RVA: 0x8480494 Offset: 0x8480494 VA: 0x8480494
	|-ObjectEqualityComparer<ArrayMetadata>.Equals
	|
	|-RVA: 0x84808B0 Offset: 0x84808B0 VA: 0x84808B0
	|-ObjectEqualityComparer<BoneWeight>.Equals
	|
	|-RVA: 0x8480E60 Offset: 0x8480E60 VA: 0x8480E60
	|-ObjectEqualityComparer<bool>.Equals
	|
	|-RVA: 0x8481594 Offset: 0x8481594 VA: 0x8481594
	|-ObjectEqualityComparer<Bounds>.Equals
	|
	|-RVA: 0x84819A0 Offset: 0x84819A0 VA: 0x84819A0
	|-ObjectEqualityComparer<byte>.Equals
	|
	|-RVA: 0x8481F4C Offset: 0x8481F4C VA: 0x8481F4C
	|-ObjectEqualityComparer<char>.Equals
	|
	|-RVA: 0x8482400 Offset: 0x8482400 VA: 0x8482400
	|-ObjectEqualityComparer<Color>.Equals
	|
	|-RVA: 0x84828F4 Offset: 0x84828F4 VA: 0x84828F4
	|-ObjectEqualityComparer<Color32>.Equals
	|
	|-RVA: 0x8482EE8 Offset: 0x8482EE8 VA: 0x8482EE8
	|-ObjectEqualityComparer<CombineInstance>.Equals
	|
	|-RVA: 0x8483880 Offset: 0x8483880 VA: 0x8483880
	|-ObjectEqualityComparer<ConstraintSource>.Equals
	|
	|-RVA: 0x8483C94 Offset: 0x8483C94 VA: 0x8483C94
	|-ObjectEqualityComparer<double>.Equals
	|
	|-RVA: 0x84840C8 Offset: 0x84840C8 VA: 0x84840C8
	|-ObjectEqualityComparer<EntityInfo>.Equals
	|
	|-RVA: 0x84845DC Offset: 0x84845DC VA: 0x84845DC
	|-ObjectEqualityComparer<FCoroutine>.Equals
	|
	|-RVA: 0x8484AF8 Offset: 0x8484AF8 VA: 0x8484AF8
	|-ObjectEqualityComparer<Frame>.Equals
	|
	|-RVA: 0x8484EFC Offset: 0x8484EFC VA: 0x8484EFC
	|-ObjectEqualityComparer<GCHandle>.Equals
	|
	|-RVA: 0x84854DC Offset: 0x84854DC VA: 0x84854DC
	|-ObjectEqualityComparer<HMGPJFPFGNN>.Equals
	|
	|-RVA: 0x84858E4 Offset: 0x84858E4 VA: 0x84858E4
	|-ObjectEqualityComparer<short>.Equals
	|
	|-RVA: 0x8485CE8 Offset: 0x8485CE8 VA: 0x8485CE8
	|-ObjectEqualityComparer<int>.Equals
	|
	|-RVA: 0x8486198 Offset: 0x8486198 VA: 0x8486198
	|-ObjectEqualityComparer<Int32Enum>.Equals
	|
	|-RVA: 0x848659C Offset: 0x848659C VA: 0x848659C
	|-ObjectEqualityComparer<long>.Equals
	|
	|-RVA: 0x84869A0 Offset: 0x84869A0 VA: 0x84869A0
	|-ObjectEqualityComparer<IntPtr>.Equals
	|
	|-RVA: 0x8486EB4 Offset: 0x8486EB4 VA: 0x8486EB4
	|-ObjectEqualityComparer<IntervalNode>.Equals
	|
	|-RVA: 0x8487408 Offset: 0x8487408 VA: 0x8487408
	|-ObjectEqualityComparer<IntervalTreeNode>.Equals
	|
	|-RVA: 0x84879FC Offset: 0x84879FC VA: 0x84879FC
	|-ObjectEqualityComparer<Matrix4x4>.Equals
	|
	|-RVA: 0x8487DF4 Offset: 0x8487DF4 VA: 0x8487DF4
	|-ObjectEqualityComparer<object>.Equals
	|
	|-RVA: 0x8488348 Offset: 0x8488348 VA: 0x8488348
	|-ObjectEqualityComparer<ObjectMetadata>.Equals
	|
	|-RVA: 0x848889C Offset: 0x848889C VA: 0x848889C
	|-ObjectEqualityComparer<ObjectMetadata>.Equals
	|
	|-RVA: 0x8488DB0 Offset: 0x8488DB0 VA: 0x8488DB0
	|-ObjectEqualityComparer<Playable>.Equals
	|
	|-RVA: 0x84892CC Offset: 0x84892CC VA: 0x84892CC
	|-ObjectEqualityComparer<PlayableBinding>.Equals
	|
	|-RVA: 0x84897E0 Offset: 0x84897E0 VA: 0x84897E0
	|-ObjectEqualityComparer<PlayableGraph>.Equals
	|
	|-RVA: 0x8489D34 Offset: 0x8489D34 VA: 0x8489D34
	|-ObjectEqualityComparer<PropertyMetadata>.Equals
	|
	|-RVA: 0x848A288 Offset: 0x848A288 VA: 0x848A288
	|-ObjectEqualityComparer<PropertyMetadata>.Equals
	|
	|-RVA: 0x848A71C Offset: 0x848A71C VA: 0x848A71C
	|-ObjectEqualityComparer<Quaternion>.Equals
	|
	|-RVA: 0x848AC70 Offset: 0x848AC70 VA: 0x848AC70
	|-ObjectEqualityComparer<RaycastHit>.Equals
	|
	|-RVA: 0x848B1CC Offset: 0x848B1CC VA: 0x848B1CC
	|-ObjectEqualityComparer<RaycastHit2D>.Equals
	|
	|-RVA: 0x848B610 Offset: 0x848B610 VA: 0x848B610
	|-ObjectEqualityComparer<Rect>.Equals
	|
	|-RVA: 0x848BB24 Offset: 0x848BB24 VA: 0x848BB24
	|-ObjectEqualityComparer<RenderInstancedDataLayout>.Equals
	|
	|-RVA: 0x848C0D0 Offset: 0x848C0D0 VA: 0x848C0D0
	|-ObjectEqualityComparer<ResourceID>.Equals
	|
	|-RVA: 0x848C5E4 Offset: 0x848C5E4 VA: 0x848C5E4
	|-ObjectEqualityComparer<ResourceLocator>.Equals
	|
	|-RVA: 0x848C9F0 Offset: 0x848C9F0 VA: 0x848C9F0
	|-ObjectEqualityComparer<sbyte>.Equals
	|
	|-RVA: 0x848CDF4 Offset: 0x848CDF4 VA: 0x848CDF4
	|-ObjectEqualityComparer<Scene>.Equals
	|
	|-RVA: 0x848D1F8 Offset: 0x848D1F8 VA: 0x848D1F8
	|-ObjectEqualityComparer<float>.Equals
	|
	|-RVA: 0x848D65C Offset: 0x848D65C VA: 0x848D65C
	|-ObjectEqualityComparer<SphericalHarmonicsL2>.Equals
	|
	|-RVA: 0x848DC24 Offset: 0x848DC24 VA: 0x848DC24
	|-ObjectEqualityComparer<StringSlice>.Equals
	|
	|-RVA: 0x848E178 Offset: 0x848E178 VA: 0x848E178
	|-ObjectEqualityComparer<SubMeshDescriptor>.Equals
	|
	|-RVA: 0x848E6CC Offset: 0x848E6CC VA: 0x848E6CC
	|-ObjectEqualityComparer<SubmeshInstruction>.Equals
	|
	|-RVA: 0x848EBC0 Offset: 0x848EBC0 VA: 0x848EBC0
	|-ObjectEqualityComparer<TerrainTileCoord>.Equals
	|
	|-RVA: 0x848F114 Offset: 0x848F114 VA: 0x848F114
	|-ObjectEqualityComparer<UGCBytecodeInstruction>.Equals
	|
	|-RVA: 0x848F6D8 Offset: 0x848F6D8 VA: 0x848F6D8
	|-ObjectEqualityComparer<UIVertex>.Equals
	|
	|-RVA: 0x848FAE8 Offset: 0x848FAE8 VA: 0x848FAE8
	|-ObjectEqualityComparer<UInt128>.Equals
	|
	|-RVA: 0x848FEF0 Offset: 0x848FEF0 VA: 0x848FEF0
	|-ObjectEqualityComparer<ushort>.Equals
	|
	|-RVA: 0x84902F4 Offset: 0x84902F4 VA: 0x84902F4
	|-ObjectEqualityComparer<uint>.Equals
	|
	|-RVA: 0x84907A4 Offset: 0x84907A4 VA: 0x84907A4
	|-ObjectEqualityComparer<UInt32Enum>.Equals
	|
	|-RVA: 0x8490BA8 Offset: 0x8490BA8 VA: 0x8490BA8
	|-ObjectEqualityComparer<ulong>.Equals
	|
	|-RVA: 0x8491188 Offset: 0x8491188 VA: 0x8491188
	|-ObjectEqualityComparer<Vector2>.Equals
	|
	|-RVA: 0x8491760 Offset: 0x8491760 VA: 0x8491760
	|-ObjectEqualityComparer<Vector2Int>.Equals
	|
	|-RVA: 0x8491DC4 Offset: 0x8491DC4 VA: 0x8491DC4
	|-ObjectEqualityComparer<Vector3>.Equals
	|
	|-RVA: 0x849246C Offset: 0x849246C VA: 0x849246C
	|-ObjectEqualityComparer<Vector4>.Equals
	|
	|-RVA: 0x849287C Offset: 0x849287C VA: 0x849287C
	|-ObjectEqualityComparer<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x8493778 Offset: 0x8493778 VA: 0x8493778
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x8493CC8 Offset: 0x8493CC8 VA: 0x8493CC8
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.Equals
	|
	|-RVA: 0x8494194 Offset: 0x8494194 VA: 0x8494194
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.Equals
	|
	|-RVA: 0x84946F4 Offset: 0x84946F4 VA: 0x84946F4
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.Equals
	|
	|-RVA: 0x8494B04 Offset: 0x8494B04 VA: 0x8494B04
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.Equals
	|
	|-RVA: 0x8495060 Offset: 0x8495060 VA: 0x8495060
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.Equals
	|
	|-RVA: 0x8495574 Offset: 0x8495574 VA: 0x8495574
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>.Equals
	|
	|-RVA: 0x8495A88 Offset: 0x8495A88 VA: 0x8495A88
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.Equals
	|
	|-RVA: 0x8495F7C Offset: 0x8495F7C VA: 0x8495F7C
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>.Equals
	|
	|-RVA: 0x8496498 Offset: 0x8496498 VA: 0x8496498
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>.Equals
	|
	|-RVA: 0x849698C Offset: 0x849698C VA: 0x849698C
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.Equals
	|
	|-RVA: 0x8496EE0 Offset: 0x8496EE0 VA: 0x8496EE0
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.Equals
	|
	|-RVA: 0x84973F4 Offset: 0x84973F4 VA: 0x84973F4
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>.Equals
	|
	|-RVA: 0x8497910 Offset: 0x8497910 VA: 0x8497910
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>.Equals
	|
	|-RVA: 0x8497E64 Offset: 0x8497E64 VA: 0x8497E64
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>.Equals
	|
	|-RVA: 0x8498380 Offset: 0x8498380 VA: 0x8498380
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>.Equals
	|
	|-RVA: 0x84989A8 Offset: 0x84989A8 VA: 0x84989A8
	|-ObjectEqualityComparer<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x8498EFC Offset: 0x8498EFC VA: 0x8498EFC
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>.Equals
	|
	|-RVA: 0x84993F0 Offset: 0x84993F0 VA: 0x84993F0
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>.Equals
	|
	|-RVA: 0x8499824 Offset: 0x8499824 VA: 0x8499824
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>.Equals
	|
	|-RVA: 0x8499D18 Offset: 0x8499D18 VA: 0x8499D18
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>.Equals
	|
	|-RVA: 0x849A26C Offset: 0x849A26C VA: 0x849A26C
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>.Equals
	|
	|-RVA: 0x849A7C0 Offset: 0x849A7C0 VA: 0x849A7C0
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>.Equals
	|
	|-RVA: 0x849AD14 Offset: 0x849AD14 VA: 0x849AD14
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.Equals
	|
	|-RVA: 0x849B228 Offset: 0x849B228 VA: 0x849B228
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.Equals
	|
	|-RVA: 0x849B73C Offset: 0x849B73C VA: 0x849B73C
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>.Equals
	|
	|-RVA: 0x849BC50 Offset: 0x849BC50 VA: 0x849BC50
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.Equals
	|
	|-RVA: 0x849C15C Offset: 0x849C15C VA: 0x849C15C
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Equals
	|
	|-RVA: 0x849C6F8 Offset: 0x849C6F8 VA: 0x849C6F8
	|-ObjectEqualityComparer<UICamera.DepthEntry>.Equals
	|
	|-RVA: 0x849CC8C Offset: 0x849CC8C VA: 0x849CC8C
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.Equals
	|
	|-RVA: 0x849D250 Offset: 0x849D250 VA: 0x849D250
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.Equals
	|
	|-RVA: 0x849D764 Offset: 0x849D764 VA: 0x849D764
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>.Equals
	|
	|-RVA: 0x849DC80 Offset: 0x849DC80 VA: 0x849DC80
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Equals
	|
	|-RVA: 0x849E19C Offset: 0x849E19C VA: 0x849E19C
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.Equals
	|
	|-RVA: 0x849E690 Offset: 0x849E690 VA: 0x849E690
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.Equals
	|
	|-RVA: 0x849EB8C Offset: 0x849EB8C VA: 0x849EB8C
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>.Equals
	|
	|-RVA: 0x849F0A8 Offset: 0x849F0A8 VA: 0x849F0A8
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>.Equals
	|
	|-RVA: 0x849F644 Offset: 0x849F644 VA: 0x849F644
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.Equals
	|
	|-RVA: 0x849FB98 Offset: 0x849FB98 VA: 0x849FB98
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>.Equals
	|
	|-RVA: 0x84A00A4 Offset: 0x84A00A4 VA: 0x84A00A4
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8475468 Offset: 0x8475468 VA: 0x8475468
	|-ObjectEqualityComparer<ArraySegment<byte>>.GetHashCode
	|
	|-RVA: 0x84759BC Offset: 0x84759BC VA: 0x84759BC
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>.GetHashCode
	|
	|-RVA: 0x8475ED8 Offset: 0x8475ED8 VA: 0x8475ED8
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>.GetHashCode
	|
	|-RVA: 0x84763CC Offset: 0x84763CC VA: 0x84763CC
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>.GetHashCode
	|
	|-RVA: 0x84768E8 Offset: 0x84768E8 VA: 0x84768E8
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>.GetHashCode
	|
	|-RVA: 0x8476DDC Offset: 0x8476DDC VA: 0x8476DDC
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>.GetHashCode
	|
	|-RVA: 0x84772D0 Offset: 0x84772D0 VA: 0x84772D0
	|-ObjectEqualityComparer<KeyValuePair<int, short>>.GetHashCode
	|
	|-RVA: 0x84777C4 Offset: 0x84777C4 VA: 0x84777C4
	|-ObjectEqualityComparer<KeyValuePair<int, int>>.GetHashCode
	|
	|-RVA: 0x8477CD8 Offset: 0x8477CD8 VA: 0x8477CD8
	|-ObjectEqualityComparer<KeyValuePair<int, object>>.GetHashCode
	|
	|-RVA: 0x84781CC Offset: 0x84781CC VA: 0x84781CC
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>.GetHashCode
	|
	|-RVA: 0x84786C0 Offset: 0x84786C0 VA: 0x84786C0
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>.GetHashCode
	|
	|-RVA: 0x8478BD4 Offset: 0x8478BD4 VA: 0x8478BD4
	|-ObjectEqualityComparer<KeyValuePair<long, object>>.GetHashCode
	|
	|-RVA: 0x84790E8 Offset: 0x84790E8 VA: 0x84790E8
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>.GetHashCode
	|
	|-RVA: 0x84795FC Offset: 0x84795FC VA: 0x84795FC
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>.GetHashCode
	|
	|-RVA: 0x8479B10 Offset: 0x8479B10 VA: 0x8479B10
	|-ObjectEqualityComparer<KeyValuePair<object, int>>.GetHashCode
	|
	|-RVA: 0x847A024 Offset: 0x847A024 VA: 0x847A024
	|-ObjectEqualityComparer<KeyValuePair<object, long>>.GetHashCode
	|
	|-RVA: 0x847A538 Offset: 0x847A538 VA: 0x847A538
	|-ObjectEqualityComparer<KeyValuePair<object, object>>.GetHashCode
	|
	|-RVA: 0x847AA4C Offset: 0x847AA4C VA: 0x847AA4C
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>.GetHashCode
	|
	|-RVA: 0x847AF60 Offset: 0x847AF60 VA: 0x847AF60
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>.GetHashCode
	|
	|-RVA: 0x847B474 Offset: 0x847B474 VA: 0x847B474
	|-ObjectEqualityComparer<KeyValuePair<float, object>>.GetHashCode
	|
	|-RVA: 0x847B968 Offset: 0x847B968 VA: 0x847B968
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>.GetHashCode
	|
	|-RVA: 0x847BE5C Offset: 0x847BE5C VA: 0x847BE5C
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>.GetHashCode
	|
	|-RVA: 0x847C370 Offset: 0x847C370 VA: 0x847C370
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>.GetHashCode
	|
	|-RVA: 0x847C864 Offset: 0x847C864 VA: 0x847C864
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x847CDDC Offset: 0x847CDDC VA: 0x847CDDC
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>.GetHashCode
	|
	|-RVA: 0x847D2E4 Offset: 0x847D2E4 VA: 0x847D2E4
	|-ObjectEqualityComparer<Nullable<bool>>.GetHashCode
	|
	|-RVA: 0x847D874 Offset: 0x847D874 VA: 0x847D874
	|-ObjectEqualityComparer<Nullable<Vector3>>.GetHashCode
	|
	|-RVA: 0x847DC78 Offset: 0x847DC78 VA: 0x847DC78
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>.GetHashCode
	|
	|-RVA: 0x847E088 Offset: 0x847E088 VA: 0x847E088
	|-ObjectEqualityComparer<Pair<uint, object>>.GetHashCode
	|
	|-RVA: 0x847E48C Offset: 0x847E48C VA: 0x847E48C
	|-ObjectEqualityComparer<Pair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x847E898 Offset: 0x847E898 VA: 0x847E898
	|-ObjectEqualityComparer<ValueTuple<bool>>.GetHashCode
	|
	|-RVA: 0x847ECA8 Offset: 0x847ECA8 VA: 0x847ECA8
	|-ObjectEqualityComparer<ValueTuple<object, object>>.GetHashCode
	|
	|-RVA: 0x847F0DC Offset: 0x847F0DC VA: 0x847F0DC
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>.GetHashCode
	|
	|-RVA: 0x847F5D0 Offset: 0x847F5D0 VA: 0x847F5D0
	|-ObjectEqualityComparer<AnimatorClipInfo>.GetHashCode
	|
	|-RVA: 0x847FB14 Offset: 0x847FB14 VA: 0x847FB14
	|-ObjectEqualityComparer<AnimatorClipInfoEx>.GetHashCode
	|
	|-RVA: 0x8480028 Offset: 0x8480028 VA: 0x8480028
	|-ObjectEqualityComparer<ArrayMetadata>.GetHashCode
	|
	|-RVA: 0x848053C Offset: 0x848053C VA: 0x848053C
	|-ObjectEqualityComparer<ArrayMetadata>.GetHashCode
	|
	|-RVA: 0x8480958 Offset: 0x8480958 VA: 0x8480958
	|-ObjectEqualityComparer<BoneWeight>.GetHashCode
	|
	|-RVA: 0x8480F08 Offset: 0x8480F08 VA: 0x8480F08
	|-ObjectEqualityComparer<bool>.GetHashCode
	|
	|-RVA: 0x848163C Offset: 0x848163C VA: 0x848163C
	|-ObjectEqualityComparer<Bounds>.GetHashCode
	|
	|-RVA: 0x8481A48 Offset: 0x8481A48 VA: 0x8481A48
	|-ObjectEqualityComparer<byte>.GetHashCode
	|
	|-RVA: 0x8481FF4 Offset: 0x8481FF4 VA: 0x8481FF4
	|-ObjectEqualityComparer<char>.GetHashCode
	|
	|-RVA: 0x84824A8 Offset: 0x84824A8 VA: 0x84824A8
	|-ObjectEqualityComparer<Color>.GetHashCode
	|
	|-RVA: 0x848299C Offset: 0x848299C VA: 0x848299C
	|-ObjectEqualityComparer<Color32>.GetHashCode
	|
	|-RVA: 0x8482F90 Offset: 0x8482F90 VA: 0x8482F90
	|-ObjectEqualityComparer<CombineInstance>.GetHashCode
	|
	|-RVA: 0x8483928 Offset: 0x8483928 VA: 0x8483928
	|-ObjectEqualityComparer<ConstraintSource>.GetHashCode
	|
	|-RVA: 0x8483D3C Offset: 0x8483D3C VA: 0x8483D3C
	|-ObjectEqualityComparer<double>.GetHashCode
	|
	|-RVA: 0x8484170 Offset: 0x8484170 VA: 0x8484170
	|-ObjectEqualityComparer<EntityInfo>.GetHashCode
	|
	|-RVA: 0x8484684 Offset: 0x8484684 VA: 0x8484684
	|-ObjectEqualityComparer<FCoroutine>.GetHashCode
	|
	|-RVA: 0x8484BA0 Offset: 0x8484BA0 VA: 0x8484BA0
	|-ObjectEqualityComparer<Frame>.GetHashCode
	|
	|-RVA: 0x8484FA4 Offset: 0x8484FA4 VA: 0x8484FA4
	|-ObjectEqualityComparer<GCHandle>.GetHashCode
	|
	|-RVA: 0x8485584 Offset: 0x8485584 VA: 0x8485584
	|-ObjectEqualityComparer<HMGPJFPFGNN>.GetHashCode
	|
	|-RVA: 0x848598C Offset: 0x848598C VA: 0x848598C
	|-ObjectEqualityComparer<short>.GetHashCode
	|
	|-RVA: 0x8485D90 Offset: 0x8485D90 VA: 0x8485D90
	|-ObjectEqualityComparer<int>.GetHashCode
	|
	|-RVA: 0x8486240 Offset: 0x8486240 VA: 0x8486240
	|-ObjectEqualityComparer<Int32Enum>.GetHashCode
	|
	|-RVA: 0x8486644 Offset: 0x8486644 VA: 0x8486644
	|-ObjectEqualityComparer<long>.GetHashCode
	|
	|-RVA: 0x8486A48 Offset: 0x8486A48 VA: 0x8486A48
	|-ObjectEqualityComparer<IntPtr>.GetHashCode
	|
	|-RVA: 0x8486F5C Offset: 0x8486F5C VA: 0x8486F5C
	|-ObjectEqualityComparer<IntervalNode>.GetHashCode
	|
	|-RVA: 0x84874B0 Offset: 0x84874B0 VA: 0x84874B0
	|-ObjectEqualityComparer<IntervalTreeNode>.GetHashCode
	|
	|-RVA: 0x8487AA4 Offset: 0x8487AA4 VA: 0x8487AA4
	|-ObjectEqualityComparer<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x8487E9C Offset: 0x8487E9C VA: 0x8487E9C
	|-ObjectEqualityComparer<object>.GetHashCode
	|
	|-RVA: 0x84883F0 Offset: 0x84883F0 VA: 0x84883F0
	|-ObjectEqualityComparer<ObjectMetadata>.GetHashCode
	|
	|-RVA: 0x8488944 Offset: 0x8488944 VA: 0x8488944
	|-ObjectEqualityComparer<ObjectMetadata>.GetHashCode
	|
	|-RVA: 0x8488E58 Offset: 0x8488E58 VA: 0x8488E58
	|-ObjectEqualityComparer<Playable>.GetHashCode
	|
	|-RVA: 0x8489374 Offset: 0x8489374 VA: 0x8489374
	|-ObjectEqualityComparer<PlayableBinding>.GetHashCode
	|
	|-RVA: 0x8489888 Offset: 0x8489888 VA: 0x8489888
	|-ObjectEqualityComparer<PlayableGraph>.GetHashCode
	|
	|-RVA: 0x8489DDC Offset: 0x8489DDC VA: 0x8489DDC
	|-ObjectEqualityComparer<PropertyMetadata>.GetHashCode
	|
	|-RVA: 0x848A330 Offset: 0x848A330 VA: 0x848A330
	|-ObjectEqualityComparer<PropertyMetadata>.GetHashCode
	|
	|-RVA: 0x848A7C4 Offset: 0x848A7C4 VA: 0x848A7C4
	|-ObjectEqualityComparer<Quaternion>.GetHashCode
	|
	|-RVA: 0x848AD18 Offset: 0x848AD18 VA: 0x848AD18
	|-ObjectEqualityComparer<RaycastHit>.GetHashCode
	|
	|-RVA: 0x848B274 Offset: 0x848B274 VA: 0x848B274
	|-ObjectEqualityComparer<RaycastHit2D>.GetHashCode
	|
	|-RVA: 0x848B6B8 Offset: 0x848B6B8 VA: 0x848B6B8
	|-ObjectEqualityComparer<Rect>.GetHashCode
	|
	|-RVA: 0x848BBCC Offset: 0x848BBCC VA: 0x848BBCC
	|-ObjectEqualityComparer<RenderInstancedDataLayout>.GetHashCode
	|
	|-RVA: 0x848C178 Offset: 0x848C178 VA: 0x848C178
	|-ObjectEqualityComparer<ResourceID>.GetHashCode
	|
	|-RVA: 0x848C68C Offset: 0x848C68C VA: 0x848C68C
	|-ObjectEqualityComparer<ResourceLocator>.GetHashCode
	|
	|-RVA: 0x848CA98 Offset: 0x848CA98 VA: 0x848CA98
	|-ObjectEqualityComparer<sbyte>.GetHashCode
	|
	|-RVA: 0x848CE9C Offset: 0x848CE9C VA: 0x848CE9C
	|-ObjectEqualityComparer<Scene>.GetHashCode
	|
	|-RVA: 0x848D2A0 Offset: 0x848D2A0 VA: 0x848D2A0
	|-ObjectEqualityComparer<float>.GetHashCode
	|
	|-RVA: 0x848D704 Offset: 0x848D704 VA: 0x848D704
	|-ObjectEqualityComparer<SphericalHarmonicsL2>.GetHashCode
	|
	|-RVA: 0x848DCCC Offset: 0x848DCCC VA: 0x848DCCC
	|-ObjectEqualityComparer<StringSlice>.GetHashCode
	|
	|-RVA: 0x848E220 Offset: 0x848E220 VA: 0x848E220
	|-ObjectEqualityComparer<SubMeshDescriptor>.GetHashCode
	|
	|-RVA: 0x848E774 Offset: 0x848E774 VA: 0x848E774
	|-ObjectEqualityComparer<SubmeshInstruction>.GetHashCode
	|
	|-RVA: 0x848EC68 Offset: 0x848EC68 VA: 0x848EC68
	|-ObjectEqualityComparer<TerrainTileCoord>.GetHashCode
	|
	|-RVA: 0x848F1BC Offset: 0x848F1BC VA: 0x848F1BC
	|-ObjectEqualityComparer<UGCBytecodeInstruction>.GetHashCode
	|
	|-RVA: 0x848F780 Offset: 0x848F780 VA: 0x848F780
	|-ObjectEqualityComparer<UIVertex>.GetHashCode
	|
	|-RVA: 0x848FB90 Offset: 0x848FB90 VA: 0x848FB90
	|-ObjectEqualityComparer<UInt128>.GetHashCode
	|
	|-RVA: 0x848FF98 Offset: 0x848FF98 VA: 0x848FF98
	|-ObjectEqualityComparer<ushort>.GetHashCode
	|
	|-RVA: 0x849039C Offset: 0x849039C VA: 0x849039C
	|-ObjectEqualityComparer<uint>.GetHashCode
	|
	|-RVA: 0x849084C Offset: 0x849084C VA: 0x849084C
	|-ObjectEqualityComparer<UInt32Enum>.GetHashCode
	|
	|-RVA: 0x8490C50 Offset: 0x8490C50 VA: 0x8490C50
	|-ObjectEqualityComparer<ulong>.GetHashCode
	|
	|-RVA: 0x8491230 Offset: 0x8491230 VA: 0x8491230
	|-ObjectEqualityComparer<Vector2>.GetHashCode
	|
	|-RVA: 0x8491808 Offset: 0x8491808 VA: 0x8491808
	|-ObjectEqualityComparer<Vector2Int>.GetHashCode
	|
	|-RVA: 0x8491E6C Offset: 0x8491E6C VA: 0x8491E6C
	|-ObjectEqualityComparer<Vector3>.GetHashCode
	|
	|-RVA: 0x8492514 Offset: 0x8492514 VA: 0x8492514
	|-ObjectEqualityComparer<Vector4>.GetHashCode
	|
	|-RVA: 0x8492924 Offset: 0x8492924 VA: 0x8492924
	|-ObjectEqualityComparer<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x8493820 Offset: 0x8493820 VA: 0x8493820
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x8493D70 Offset: 0x8493D70 VA: 0x8493D70
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>.GetHashCode
	|
	|-RVA: 0x849423C Offset: 0x849423C VA: 0x849423C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.GetHashCode
	|
	|-RVA: 0x849479C Offset: 0x849479C VA: 0x849479C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>.GetHashCode
	|
	|-RVA: 0x8494BAC Offset: 0x8494BAC VA: 0x8494BAC
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.GetHashCode
	|
	|-RVA: 0x8495108 Offset: 0x8495108 VA: 0x8495108
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>.GetHashCode
	|
	|-RVA: 0x849561C Offset: 0x849561C VA: 0x849561C
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>.GetHashCode
	|
	|-RVA: 0x8495B30 Offset: 0x8495B30 VA: 0x8495B30
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>.GetHashCode
	|
	|-RVA: 0x8496024 Offset: 0x8496024 VA: 0x8496024
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>.GetHashCode
	|
	|-RVA: 0x8496540 Offset: 0x8496540 VA: 0x8496540
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>.GetHashCode
	|
	|-RVA: 0x8496A34 Offset: 0x8496A34 VA: 0x8496A34
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>.GetHashCode
	|
	|-RVA: 0x8496F88 Offset: 0x8496F88 VA: 0x8496F88
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>.GetHashCode
	|
	|-RVA: 0x849749C Offset: 0x849749C VA: 0x849749C
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>.GetHashCode
	|
	|-RVA: 0x84979B8 Offset: 0x84979B8 VA: 0x84979B8
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>.GetHashCode
	|
	|-RVA: 0x8497F0C Offset: 0x8497F0C VA: 0x8497F0C
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>.GetHashCode
	|
	|-RVA: 0x8498428 Offset: 0x8498428 VA: 0x8498428
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>.GetHashCode
	|
	|-RVA: 0x8498A50 Offset: 0x8498A50 VA: 0x8498A50
	|-ObjectEqualityComparer<ParticleSystem.Particle>.GetHashCode
	|
	|-RVA: 0x8498FA4 Offset: 0x8498FA4 VA: 0x8498FA4
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>.GetHashCode
	|
	|-RVA: 0x8499498 Offset: 0x8499498 VA: 0x8499498
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>.GetHashCode
	|
	|-RVA: 0x84998CC Offset: 0x84998CC VA: 0x84998CC
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>.GetHashCode
	|
	|-RVA: 0x8499DC0 Offset: 0x8499DC0 VA: 0x8499DC0
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>.GetHashCode
	|
	|-RVA: 0x849A314 Offset: 0x849A314 VA: 0x849A314
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>.GetHashCode
	|
	|-RVA: 0x849A868 Offset: 0x849A868 VA: 0x849A868
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>.GetHashCode
	|
	|-RVA: 0x849ADBC Offset: 0x849ADBC VA: 0x849ADBC
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>.GetHashCode
	|
	|-RVA: 0x849B2D0 Offset: 0x849B2D0 VA: 0x849B2D0
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.GetHashCode
	|
	|-RVA: 0x849B7E4 Offset: 0x849B7E4 VA: 0x849B7E4
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>.GetHashCode
	|
	|-RVA: 0x849BCF8 Offset: 0x849BCF8 VA: 0x849BCF8
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>.GetHashCode
	|
	|-RVA: 0x849C204 Offset: 0x849C204 VA: 0x849C204
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.GetHashCode
	|
	|-RVA: 0x849C7A0 Offset: 0x849C7A0 VA: 0x849C7A0
	|-ObjectEqualityComparer<UICamera.DepthEntry>.GetHashCode
	|
	|-RVA: 0x849CD34 Offset: 0x849CD34 VA: 0x849CD34
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>.GetHashCode
	|
	|-RVA: 0x849D2F8 Offset: 0x849D2F8 VA: 0x849D2F8
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>.GetHashCode
	|
	|-RVA: 0x849D80C Offset: 0x849D80C VA: 0x849D80C
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>.GetHashCode
	|
	|-RVA: 0x849DD28 Offset: 0x849DD28 VA: 0x849DD28
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>.GetHashCode
	|
	|-RVA: 0x849E244 Offset: 0x849E244 VA: 0x849E244
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>.GetHashCode
	|
	|-RVA: 0x849E738 Offset: 0x849E738 VA: 0x849E738
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>.GetHashCode
	|
	|-RVA: 0x849EC34 Offset: 0x849EC34 VA: 0x849EC34
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>.GetHashCode
	|
	|-RVA: 0x849F150 Offset: 0x849F150 VA: 0x849F150
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>.GetHashCode
	|
	|-RVA: 0x849F6EC Offset: 0x849F6EC VA: 0x849F6EC
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>.GetHashCode
	|
	|-RVA: 0x849FC40 Offset: 0x849FC40 VA: 0x849FC40
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>.GetHashCode
	|
	|-RVA: 0x84A014C Offset: 0x84A014C VA: 0x84A014C
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84754D8 Offset: 0x84754D8 VA: 0x84754D8
	|-ObjectEqualityComparer<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x8475A2C Offset: 0x8475A2C VA: 0x8475A2C
	|-ObjectEqualityComparer<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x8475F48 Offset: 0x8475F48 VA: 0x8475F48
	|-ObjectEqualityComparer<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x847643C Offset: 0x847643C VA: 0x847643C
	|-ObjectEqualityComparer<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x8476958 Offset: 0x8476958 VA: 0x8476958
	|-ObjectEqualityComparer<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x8476E4C Offset: 0x8476E4C VA: 0x8476E4C
	|-ObjectEqualityComparer<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x8477340 Offset: 0x8477340 VA: 0x8477340
	|-ObjectEqualityComparer<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x8477834 Offset: 0x8477834 VA: 0x8477834
	|-ObjectEqualityComparer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x8477D48 Offset: 0x8477D48 VA: 0x8477D48
	|-ObjectEqualityComparer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x847823C Offset: 0x847823C VA: 0x847823C
	|-ObjectEqualityComparer<KeyValuePair<int, ResourceID>>..ctor
	|
	|-RVA: 0x8478730 Offset: 0x8478730 VA: 0x8478730
	|-ObjectEqualityComparer<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x8478C44 Offset: 0x8478C44 VA: 0x8478C44
	|-ObjectEqualityComparer<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x8479158 Offset: 0x8479158 VA: 0x8479158
	|-ObjectEqualityComparer<KeyValuePair<IntPtr, int>>..ctor
	|
	|-RVA: 0x847966C Offset: 0x847966C VA: 0x847966C
	|-ObjectEqualityComparer<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x8479B80 Offset: 0x8479B80 VA: 0x8479B80
	|-ObjectEqualityComparer<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x847A094 Offset: 0x847A094 VA: 0x847A094
	|-ObjectEqualityComparer<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x847A5A8 Offset: 0x847A5A8 VA: 0x847A5A8
	|-ObjectEqualityComparer<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x847AABC Offset: 0x847AABC VA: 0x847AABC
	|-ObjectEqualityComparer<KeyValuePair<object, uint>>..ctor
	|
	|-RVA: 0x847AFD0 Offset: 0x847AFD0 VA: 0x847AFD0
	|-ObjectEqualityComparer<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x847B4E4 Offset: 0x847B4E4 VA: 0x847B4E4
	|-ObjectEqualityComparer<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x847B9D8 Offset: 0x847B9D8 VA: 0x847B9D8
	|-ObjectEqualityComparer<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x847BECC Offset: 0x847BECC VA: 0x847BECC
	|-ObjectEqualityComparer<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x847C3E0 Offset: 0x847C3E0 VA: 0x847C3E0
	|-ObjectEqualityComparer<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x847C8D4 Offset: 0x847C8D4 VA: 0x847C8D4
	|-ObjectEqualityComparer<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x847CE4C Offset: 0x847CE4C VA: 0x847CE4C
	|-ObjectEqualityComparer<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x847D354 Offset: 0x847D354 VA: 0x847D354
	|-ObjectEqualityComparer<Nullable<bool>>..ctor
	|
	|-RVA: 0x847D8E4 Offset: 0x847D8E4 VA: 0x847D8E4
	|-ObjectEqualityComparer<Nullable<Vector3>>..ctor
	|
	|-RVA: 0x847DCE8 Offset: 0x847DCE8 VA: 0x847DCE8
	|-ObjectEqualityComparer<Pair<uint, Int32Enum>>..ctor
	|
	|-RVA: 0x847E0F8 Offset: 0x847E0F8 VA: 0x847E0F8
	|-ObjectEqualityComparer<Pair<uint, object>>..ctor
	|
	|-RVA: 0x847E4FC Offset: 0x847E4FC VA: 0x847E4FC
	|-ObjectEqualityComparer<Pair<uint, uint>>..ctor
	|
	|-RVA: 0x847E908 Offset: 0x847E908 VA: 0x847E908
	|-ObjectEqualityComparer<ValueTuple<bool>>..ctor
	|
	|-RVA: 0x847ED18 Offset: 0x847ED18 VA: 0x847ED18
	|-ObjectEqualityComparer<ValueTuple<object, object>>..ctor
	|
	|-RVA: 0x847F14C Offset: 0x847F14C VA: 0x847F14C
	|-ObjectEqualityComparer<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x847F640 Offset: 0x847F640 VA: 0x847F640
	|-ObjectEqualityComparer<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x847FB84 Offset: 0x847FB84 VA: 0x847FB84
	|-ObjectEqualityComparer<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x8480098 Offset: 0x8480098 VA: 0x8480098
	|-ObjectEqualityComparer<ArrayMetadata>..ctor
	|
	|-RVA: 0x84805AC Offset: 0x84805AC VA: 0x84805AC
	|-ObjectEqualityComparer<ArrayMetadata>..ctor
	|
	|-RVA: 0x84809C8 Offset: 0x84809C8 VA: 0x84809C8
	|-ObjectEqualityComparer<BoneWeight>..ctor
	|
	|-RVA: 0x8480F78 Offset: 0x8480F78 VA: 0x8480F78
	|-ObjectEqualityComparer<bool>..ctor
	|
	|-RVA: 0x84816AC Offset: 0x84816AC VA: 0x84816AC
	|-ObjectEqualityComparer<Bounds>..ctor
	|
	|-RVA: 0x8481AB8 Offset: 0x8481AB8 VA: 0x8481AB8
	|-ObjectEqualityComparer<byte>..ctor
	|
	|-RVA: 0x8482064 Offset: 0x8482064 VA: 0x8482064
	|-ObjectEqualityComparer<char>..ctor
	|
	|-RVA: 0x8482518 Offset: 0x8482518 VA: 0x8482518
	|-ObjectEqualityComparer<Color>..ctor
	|
	|-RVA: 0x8482A0C Offset: 0x8482A0C VA: 0x8482A0C
	|-ObjectEqualityComparer<Color32>..ctor
	|
	|-RVA: 0x8483000 Offset: 0x8483000 VA: 0x8483000
	|-ObjectEqualityComparer<CombineInstance>..ctor
	|
	|-RVA: 0x8483998 Offset: 0x8483998 VA: 0x8483998
	|-ObjectEqualityComparer<ConstraintSource>..ctor
	|
	|-RVA: 0x8483DAC Offset: 0x8483DAC VA: 0x8483DAC
	|-ObjectEqualityComparer<double>..ctor
	|
	|-RVA: 0x84841E0 Offset: 0x84841E0 VA: 0x84841E0
	|-ObjectEqualityComparer<EntityInfo>..ctor
	|
	|-RVA: 0x84846F4 Offset: 0x84846F4 VA: 0x84846F4
	|-ObjectEqualityComparer<FCoroutine>..ctor
	|
	|-RVA: 0x8484C10 Offset: 0x8484C10 VA: 0x8484C10
	|-ObjectEqualityComparer<Frame>..ctor
	|
	|-RVA: 0x8485014 Offset: 0x8485014 VA: 0x8485014
	|-ObjectEqualityComparer<GCHandle>..ctor
	|
	|-RVA: 0x84855F4 Offset: 0x84855F4 VA: 0x84855F4
	|-ObjectEqualityComparer<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x84859FC Offset: 0x84859FC VA: 0x84859FC
	|-ObjectEqualityComparer<short>..ctor
	|
	|-RVA: 0x8485E00 Offset: 0x8485E00 VA: 0x8485E00
	|-ObjectEqualityComparer<int>..ctor
	|
	|-RVA: 0x84862B0 Offset: 0x84862B0 VA: 0x84862B0
	|-ObjectEqualityComparer<Int32Enum>..ctor
	|
	|-RVA: 0x84866B4 Offset: 0x84866B4 VA: 0x84866B4
	|-ObjectEqualityComparer<long>..ctor
	|
	|-RVA: 0x8486AB8 Offset: 0x8486AB8 VA: 0x8486AB8
	|-ObjectEqualityComparer<IntPtr>..ctor
	|
	|-RVA: 0x8486FCC Offset: 0x8486FCC VA: 0x8486FCC
	|-ObjectEqualityComparer<IntervalNode>..ctor
	|
	|-RVA: 0x8487520 Offset: 0x8487520 VA: 0x8487520
	|-ObjectEqualityComparer<IntervalTreeNode>..ctor
	|
	|-RVA: 0x8487B14 Offset: 0x8487B14 VA: 0x8487B14
	|-ObjectEqualityComparer<Matrix4x4>..ctor
	|
	|-RVA: 0x8487F0C Offset: 0x8487F0C VA: 0x8487F0C
	|-ObjectEqualityComparer<object>..ctor
	|
	|-RVA: 0x8488460 Offset: 0x8488460 VA: 0x8488460
	|-ObjectEqualityComparer<ObjectMetadata>..ctor
	|
	|-RVA: 0x84889B4 Offset: 0x84889B4 VA: 0x84889B4
	|-ObjectEqualityComparer<ObjectMetadata>..ctor
	|
	|-RVA: 0x8488EC8 Offset: 0x8488EC8 VA: 0x8488EC8
	|-ObjectEqualityComparer<Playable>..ctor
	|
	|-RVA: 0x84893E4 Offset: 0x84893E4 VA: 0x84893E4
	|-ObjectEqualityComparer<PlayableBinding>..ctor
	|
	|-RVA: 0x84898F8 Offset: 0x84898F8 VA: 0x84898F8
	|-ObjectEqualityComparer<PlayableGraph>..ctor
	|
	|-RVA: 0x8489E4C Offset: 0x8489E4C VA: 0x8489E4C
	|-ObjectEqualityComparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x848A3A0 Offset: 0x848A3A0 VA: 0x848A3A0
	|-ObjectEqualityComparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x848A834 Offset: 0x848A834 VA: 0x848A834
	|-ObjectEqualityComparer<Quaternion>..ctor
	|
	|-RVA: 0x848AD88 Offset: 0x848AD88 VA: 0x848AD88
	|-ObjectEqualityComparer<RaycastHit>..ctor
	|
	|-RVA: 0x848B2E4 Offset: 0x848B2E4 VA: 0x848B2E4
	|-ObjectEqualityComparer<RaycastHit2D>..ctor
	|
	|-RVA: 0x848B728 Offset: 0x848B728 VA: 0x848B728
	|-ObjectEqualityComparer<Rect>..ctor
	|
	|-RVA: 0x848BC3C Offset: 0x848BC3C VA: 0x848BC3C
	|-ObjectEqualityComparer<RenderInstancedDataLayout>..ctor
	|
	|-RVA: 0x848C1E8 Offset: 0x848C1E8 VA: 0x848C1E8
	|-ObjectEqualityComparer<ResourceID>..ctor
	|
	|-RVA: 0x848C6FC Offset: 0x848C6FC VA: 0x848C6FC
	|-ObjectEqualityComparer<ResourceLocator>..ctor
	|
	|-RVA: 0x848CB08 Offset: 0x848CB08 VA: 0x848CB08
	|-ObjectEqualityComparer<sbyte>..ctor
	|
	|-RVA: 0x848CF0C Offset: 0x848CF0C VA: 0x848CF0C
	|-ObjectEqualityComparer<Scene>..ctor
	|
	|-RVA: 0x848D310 Offset: 0x848D310 VA: 0x848D310
	|-ObjectEqualityComparer<float>..ctor
	|
	|-RVA: 0x848D774 Offset: 0x848D774 VA: 0x848D774
	|-ObjectEqualityComparer<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x848DD3C Offset: 0x848DD3C VA: 0x848DD3C
	|-ObjectEqualityComparer<StringSlice>..ctor
	|
	|-RVA: 0x848E290 Offset: 0x848E290 VA: 0x848E290
	|-ObjectEqualityComparer<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x848E7E4 Offset: 0x848E7E4 VA: 0x848E7E4
	|-ObjectEqualityComparer<SubmeshInstruction>..ctor
	|
	|-RVA: 0x848ECD8 Offset: 0x848ECD8 VA: 0x848ECD8
	|-ObjectEqualityComparer<TerrainTileCoord>..ctor
	|
	|-RVA: 0x848F22C Offset: 0x848F22C VA: 0x848F22C
	|-ObjectEqualityComparer<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x848F7F0 Offset: 0x848F7F0 VA: 0x848F7F0
	|-ObjectEqualityComparer<UIVertex>..ctor
	|
	|-RVA: 0x848FC00 Offset: 0x848FC00 VA: 0x848FC00
	|-ObjectEqualityComparer<UInt128>..ctor
	|
	|-RVA: 0x8490008 Offset: 0x8490008 VA: 0x8490008
	|-ObjectEqualityComparer<ushort>..ctor
	|
	|-RVA: 0x849040C Offset: 0x849040C VA: 0x849040C
	|-ObjectEqualityComparer<uint>..ctor
	|
	|-RVA: 0x84908BC Offset: 0x84908BC VA: 0x84908BC
	|-ObjectEqualityComparer<UInt32Enum>..ctor
	|
	|-RVA: 0x8490CC0 Offset: 0x8490CC0 VA: 0x8490CC0
	|-ObjectEqualityComparer<ulong>..ctor
	|
	|-RVA: 0x84912A0 Offset: 0x84912A0 VA: 0x84912A0
	|-ObjectEqualityComparer<Vector2>..ctor
	|
	|-RVA: 0x8491878 Offset: 0x8491878 VA: 0x8491878
	|-ObjectEqualityComparer<Vector2Int>..ctor
	|
	|-RVA: 0x8491EDC Offset: 0x8491EDC VA: 0x8491EDC
	|-ObjectEqualityComparer<Vector3>..ctor
	|
	|-RVA: 0x8492584 Offset: 0x8492584 VA: 0x8492584
	|-ObjectEqualityComparer<Vector4>..ctor
	|
	|-RVA: 0x8492994 Offset: 0x8492994 VA: 0x8492994
	|-ObjectEqualityComparer<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8493890 Offset: 0x8493890 VA: 0x8493890
	|-ObjectEqualityComparer<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8493DE0 Offset: 0x8493DE0 VA: 0x8493DE0
	|-ObjectEqualityComparer<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x84942AC Offset: 0x84942AC VA: 0x84942AC
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	|
	|-RVA: 0x849480C Offset: 0x849480C VA: 0x849480C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x8494C1C Offset: 0x8494C1C VA: 0x8494C1C
	|-ObjectEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x8495178 Offset: 0x8495178 VA: 0x8495178
	|-ObjectEqualityComparer<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x849568C Offset: 0x849568C VA: 0x849568C
	|-ObjectEqualityComparer<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x8495BA0 Offset: 0x8495BA0 VA: 0x8495BA0
	|-ObjectEqualityComparer<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x8496094 Offset: 0x8496094 VA: 0x8496094
	|-ObjectEqualityComparer<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x84965B0 Offset: 0x84965B0 VA: 0x84965B0
	|-ObjectEqualityComparer<GrassSystem.GrassInstSimInfo>..ctor
	|
	|-RVA: 0x8496AA4 Offset: 0x8496AA4 VA: 0x8496AA4
	|-ObjectEqualityComparer<HGLGCJPLLHH.MJDOPGJPFFE>..ctor
	|
	|-RVA: 0x8496FF8 Offset: 0x8496FF8 VA: 0x8496FF8
	|-ObjectEqualityComparer<IngameQuickChatV2Manager.PendingMarkVoiceData>..ctor
	|
	|-RVA: 0x849750C Offset: 0x849750C VA: 0x849750C
	|-ObjectEqualityComparer<LevelAirdrop.IFMCJJLPJIF>..ctor
	|
	|-RVA: 0x8497A28 Offset: 0x8497A28 VA: 0x8497A28
	|-ObjectEqualityComparer<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x8497F7C Offset: 0x8497F7C VA: 0x8497F7C
	|-ObjectEqualityComparer<MeteorEffectController.MeteorShowerTime>..ctor
	|
	|-RVA: 0x8498498 Offset: 0x8498498 VA: 0x8498498
	|-ObjectEqualityComparer<ParticleSystem.MinMaxCurve>..ctor
	|
	|-RVA: 0x8498AC0 Offset: 0x8498AC0 VA: 0x8498AC0
	|-ObjectEqualityComparer<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x8499014 Offset: 0x8499014 VA: 0x8499014
	|-ObjectEqualityComparer<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x8499508 Offset: 0x8499508 VA: 0x8499508
	|-ObjectEqualityComparer<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x849993C Offset: 0x849993C VA: 0x849993C
	|-ObjectEqualityComparer<Regex.CachedCodeEntryKey>..ctor
	|
	|-RVA: 0x8499E30 Offset: 0x8499E30 VA: 0x8499E30
	|-ObjectEqualityComparer<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x849A384 Offset: 0x849A384 VA: 0x849A384
	|-ObjectEqualityComparer<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x849A8D8 Offset: 0x849A8D8 VA: 0x849A8D8
	|-ObjectEqualityComparer<TypewriterEffect.FadeEntry>..ctor
	|
	|-RVA: 0x849AE2C Offset: 0x849AE2C VA: 0x849AE2C
	|-ObjectEqualityComparer<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x849B340 Offset: 0x849B340 VA: 0x849B340
	|-ObjectEqualityComparer<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>..ctor
	|
	|-RVA: 0x849B854 Offset: 0x849B854 VA: 0x849B854
	|-ObjectEqualityComparer<UGCEditorManager.ExportPendingCallback>..ctor
	|
	|-RVA: 0x849BD68 Offset: 0x849BD68 VA: 0x849BD68
	|-ObjectEqualityComparer<UGCReusableEntityPoolContext.AcquireRequest>..ctor
	|
	|-RVA: 0x849C274 Offset: 0x849C274 VA: 0x849C274
	|-ObjectEqualityComparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x849C810 Offset: 0x849C810 VA: 0x849C810
	|-ObjectEqualityComparer<UICamera.DepthEntry>..ctor
	|
	|-RVA: 0x849CDA4 Offset: 0x849CDA4 VA: 0x849CDA4
	|-ObjectEqualityComparer<UIFlashStoreNavigation.UICommonGuideData>..ctor
	|
	|-RVA: 0x849D368 Offset: 0x849D368 VA: 0x849D368
	|-ObjectEqualityComparer<UIHudNameEnemyController.DamageLabelRequest>..ctor
	|
	|-RVA: 0x849D87C Offset: 0x849D87C VA: 0x849D87C
	|-ObjectEqualityComparer<UIHudOBCountController.LikeDisplayData>..ctor
	|
	|-RVA: 0x849DD98 Offset: 0x849DD98 VA: 0x849DD98
	|-ObjectEqualityComparer<UIHudSkillShowPanelController.DetectiveScanReadBarState>..ctor
	|
	|-RVA: 0x849E2B4 Offset: 0x849E2B4 VA: 0x849E2B4
	|-ObjectEqualityComparer<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x849E7A8 Offset: 0x849E7A8 VA: 0x849E7A8
	|-ObjectEqualityComparer<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x849ECA4 Offset: 0x849ECA4 VA: 0x849ECA4
	|-ObjectEqualityComparer<UINIP26SYSStarBoardController.BoardSound>..ctor
	|
	|-RVA: 0x849F1C0 Offset: 0x849F1C0 VA: 0x849F1C0
	|-ObjectEqualityComparer<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x849F75C Offset: 0x849F75C VA: 0x849F75C
	|-ObjectEqualityComparer<UIUnBlockOtherHudScript.DepthEntry>..ctor
	|
	|-RVA: 0x849FCB0 Offset: 0x849FCB0 VA: 0x849FCB0
	|-ObjectEqualityComparer<UnitySynchronizationContext.WorkRequest>..ctor
	|
	|-RVA: 0x84A01BC Offset: 0x84A01BC VA: 0x84A01BC
	|-ObjectEqualityComparer<EventLogger.EventFPS_RuntimeData.JankTime>..ctor
	*/
}
