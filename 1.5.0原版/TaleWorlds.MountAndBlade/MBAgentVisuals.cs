using System;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200019F RID: 415
	[EngineClass("Agent_visuals")]
	public sealed class MBAgentVisuals : NativeObject
	{
		// Token: 0x06001639 RID: 5689 RVA: 0x0005202A File Offset: 0x0005022A
		internal MBAgentVisuals(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x00052039 File Offset: 0x00050239
		private UIntPtr GetPtr()
		{
			return base.Pointer;
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00052041 File Offset: 0x00050241
		public static MBAgentVisuals CreateAgentVisuals(Scene scene, string ownerName, Vec3 eyeOffset)
		{
			return MBAPI.IMBAgentVisuals.CreateAgentVisuals(scene.Pointer, ownerName, eyeOffset);
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00052055 File Offset: 0x00050255
		public void Tick(MBAgentVisuals parentAgentVisuals, float dt, bool entityMoving, float speed)
		{
			MBAPI.IMBAgentVisuals.Tick(this.GetPtr(), (parentAgentVisuals != null) ? parentAgentVisuals.GetPtr() : UIntPtr.Zero, dt, entityMoving, speed);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x0005207C File Offset: 0x0005027C
		public MatrixFrame GetGlobalFrame()
		{
			MatrixFrame result = default(MatrixFrame);
			MBAPI.IMBAgentVisuals.GetGlobalFrame(this.GetPtr(), ref result);
			return result;
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000520A4 File Offset: 0x000502A4
		public MatrixFrame GetFrame()
		{
			MatrixFrame result = default(MatrixFrame);
			MBAPI.IMBAgentVisuals.GetFrame(this.GetPtr(), ref result);
			return result;
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x000520CC File Offset: 0x000502CC
		public GameEntity GetEntity()
		{
			return MBAPI.IMBAgentVisuals.GetEntity(this.GetPtr());
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000520DE File Offset: 0x000502DE
		public WeakGameEntity GetWeakEntity()
		{
			return new WeakGameEntity(MBAPI.IMBAgentVisuals.GetEntityPointer(this.GetPtr()));
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000520F5 File Offset: 0x000502F5
		public bool IsValid()
		{
			return MBAPI.IMBAgentVisuals.IsValid(this.GetPtr());
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00052107 File Offset: 0x00050307
		public Vec3 GetGlobalStableEyePoint(bool isHumanoid)
		{
			return MBAPI.IMBAgentVisuals.GetGlobalStableEyePoint(this.GetPtr(), isHumanoid);
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0005211A File Offset: 0x0005031A
		public Vec3 GetGlobalStableNeckPoint(bool isHumanoid)
		{
			return MBAPI.IMBAgentVisuals.GetGlobalStableNeckPoint(this.GetPtr(), isHumanoid);
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00052130 File Offset: 0x00050330
		public MatrixFrame GetBoneEntitialFrame(sbyte bone, bool useBoneMapping)
		{
			MatrixFrame result = default(MatrixFrame);
			MBAPI.IMBAgentVisuals.GetBoneEntitialFrame(base.Pointer, bone, useBoneMapping, ref result);
			return result;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x0005215A File Offset: 0x0005035A
		public void SetAttachedPositionForMeshAfterAnimationPostIntegrate(WeakGameEntity ropeEntity, sbyte bone)
		{
			MBAPI.IMBAgentVisuals.SetAttachedPositionForRopeEntityAfterAnimationPostIntegrate(base.Pointer, ropeEntity.Pointer, bone);
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00052174 File Offset: 0x00050374
		public Vec3 GetCurrentHeadLookDirection()
		{
			return MBAPI.IMBAgentVisuals.GetCurrentHeadLookDirection(base.Pointer);
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x00052186 File Offset: 0x00050386
		public HumanWalkingMovementMode GetMovementMode()
		{
			return (HumanWalkingMovementMode)MBAPI.IMBAgentVisuals.GetMovementMode(base.Pointer);
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00052198 File Offset: 0x00050398
		public float GetVisualStrengthOfAgentVisual(MBAgentVisuals targetAgentVisual, Mission mission, float ambientLightStrength, float sunMoonLightStrength, int agentIndexToIgnore)
		{
			return MBAPI.IMBAgentVisuals.GetVisualStrengthOfAgentVisual(base.Pointer, targetAgentVisual.Pointer, mission.Pointer, ambientLightStrength, sunMoonLightStrength, agentIndexToIgnore);
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000521BB File Offset: 0x000503BB
		public RagdollState GetCurrentRagdollState()
		{
			return MBAPI.IMBAgentVisuals.GetCurrentRagdollState(base.Pointer);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000521CD File Offset: 0x000503CD
		public sbyte GetRealBoneIndex(HumanBone boneType)
		{
			return MBAPI.IMBAgentVisuals.GetRealBoneIndex(this.GetPtr(), boneType);
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000521E0 File Offset: 0x000503E0
		public CompositeComponent AddPrefabToAgentVisualBoneByBoneType(string prefabName, HumanBone boneType)
		{
			return MBAPI.IMBAgentVisuals.AddPrefabToAgentVisualBoneByBoneType(this.GetPtr(), prefabName, boneType);
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000521F4 File Offset: 0x000503F4
		public CompositeComponent AddPrefabToAgentVisualBoneByRealBoneIndex(string prefabName, sbyte realBoneIndex)
		{
			return MBAPI.IMBAgentVisuals.AddPrefabToAgentVisualBoneByRealBoneIndex(this.GetPtr(), prefabName, realBoneIndex);
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00052208 File Offset: 0x00050408
		public GameEntity GetAttachedWeaponEntity(int attachedWeaponIndex)
		{
			return MBAPI.IMBAgentVisuals.GetAttachedWeaponEntity(this.GetPtr(), attachedWeaponIndex);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0005221B File Offset: 0x0005041B
		public void SetFrame(ref MatrixFrame frame)
		{
			MBAPI.IMBAgentVisuals.SetFrame(this.GetPtr(), ref frame);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0005222E File Offset: 0x0005042E
		public void SetEntity(GameEntity value)
		{
			MBAPI.IMBAgentVisuals.SetEntity(this.GetPtr(), value.Pointer);
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00052246 File Offset: 0x00050446
		public static void FillEntityWithBodyMeshesWithoutAgentVisuals(GameEntity entity, SkinGenerationParams skinParams, BodyProperties bodyProperties, MetaMesh glovesMesh)
		{
			MBAPI.IMBAgentVisuals.FillEntityWithBodyMeshesWithoutAgentVisuals(entity.Pointer, ref skinParams, ref bodyProperties, glovesMesh);
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00052260 File Offset: 0x00050460
		public BoneBodyTypeData GetBoneTypeData(sbyte boneIndex)
		{
			BoneBodyTypeData result = default(BoneBodyTypeData);
			MBAPI.IMBAgentVisuals.GetBoneTypeData(base.Pointer, boneIndex, ref result);
			return result;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00052289 File Offset: 0x00050489
		public Skeleton GetSkeleton()
		{
			return MBAPI.IMBAgentVisuals.GetSkeleton(this.GetPtr());
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x0005229B File Offset: 0x0005049B
		public void SetSkeleton(Skeleton newSkeleton)
		{
			MBAPI.IMBAgentVisuals.SetSkeleton(this.GetPtr(), newSkeleton.Pointer);
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x000522B4 File Offset: 0x000504B4
		public void CreateParticleSystemAttachedToBone(string particleName, sbyte boneIndex, ref MatrixFrame boneLocalParticleFrame)
		{
			int runtimeIdByName = ParticleSystemManager.GetRuntimeIdByName(particleName);
			this.CreateParticleSystemAttachedToBone(runtimeIdByName, boneIndex, ref boneLocalParticleFrame);
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x000522D1 File Offset: 0x000504D1
		public void CreateParticleSystemAttachedToBone(int runtimeParticleindex, sbyte boneIndex, ref MatrixFrame boneLocalParticleFrame)
		{
			MBAPI.IMBAgentVisuals.CreateParticleSystemAttachedToBone(this.GetPtr(), runtimeParticleindex, boneIndex, ref boneLocalParticleFrame);
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x000522E6 File Offset: 0x000504E6
		public void SetVisible(bool value)
		{
			MBAPI.IMBAgentVisuals.SetVisible(this.GetPtr(), value);
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x000522F9 File Offset: 0x000504F9
		public bool GetVisible()
		{
			return MBAPI.IMBAgentVisuals.GetVisible(this.GetPtr());
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x0005230B File Offset: 0x0005050B
		public void AddChildEntity(GameEntity entity)
		{
			MBAPI.IMBAgentVisuals.AddChildEntity(this.GetPtr(), entity.Pointer);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00052324 File Offset: 0x00050524
		public void SetClothWindToWeaponAtIndex(Vec3 windVector, bool isLocal, EquipmentIndex weaponIndex)
		{
			MBAPI.IMBAgentVisuals.SetClothWindToWeaponAtIndex(this.GetPtr(), windVector, isLocal, (int)weaponIndex);
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00052339 File Offset: 0x00050539
		public void RemoveChildEntity(GameEntity entity, int removeReason)
		{
			MBAPI.IMBAgentVisuals.RemoveChildEntity(this.GetPtr(), entity.Pointer, removeReason);
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00052352 File Offset: 0x00050552
		public bool CheckResources(bool addToQueue)
		{
			return MBAPI.IMBAgentVisuals.CheckResources(this.GetPtr(), addToQueue);
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00052365 File Offset: 0x00050565
		public void AddSkinMeshes(SkinGenerationParams skinParams, BodyProperties bodyProperties, bool useGPUMorph, bool useFaceCache)
		{
			MBAPI.IMBAgentVisuals.AddSkinMeshesToAgentEntity(this.GetPtr(), ref skinParams, ref bodyProperties, useGPUMorph, useFaceCache);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x0005237E File Offset: 0x0005057E
		public void SetFaceGenerationParams(FaceGenerationParams faceGenerationParams)
		{
			MBAPI.IMBAgentVisuals.SetFaceGenerationParams(this.GetPtr(), faceGenerationParams);
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00052391 File Offset: 0x00050591
		public void SetLodAtlasShadingIndex(int index, bool useTeamColor, uint teamColor1, uint teamColor2)
		{
			MBAPI.IMBAgentVisuals.SetLodAtlasShadingIndex(this.GetPtr(), index, useTeamColor, teamColor1, teamColor2);
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x000523A8 File Offset: 0x000505A8
		public void ClearVisualComponents(bool removeSkeleton, bool removeLabel = true)
		{
			MBAPI.IMBAgentVisuals.ClearVisualComponents(this.GetPtr(), removeSkeleton, removeLabel);
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x000523BC File Offset: 0x000505BC
		public void LazyUpdateAgentRendererData()
		{
			MBAPI.IMBAgentVisuals.LazyUpdateAgentRendererData(this.GetPtr());
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x000523CE File Offset: 0x000505CE
		public void AddMultiMesh(MetaMesh metaMesh, BodyMeshTypes bodyMeshIndex)
		{
			MBAPI.IMBAgentVisuals.AddMultiMesh(this.GetPtr(), metaMesh.Pointer, (int)bodyMeshIndex);
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x000523E7 File Offset: 0x000505E7
		public void ApplySkeletonScale(Vec3 mountSitBoneScale, float mountRadiusAdder, sbyte[] boneIndices, Vec3[] boneScales)
		{
			MBAPI.IMBAgentVisuals.ApplySkeletonScale(base.Pointer, mountSitBoneScale, mountRadiusAdder, (byte)boneIndices.Length, boneIndices, boneScales);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00052402 File Offset: 0x00050602
		public void UpdateSkeletonScale(int bodyDeformType)
		{
			MBAPI.IMBAgentVisuals.UpdateSkeletonScale(base.Pointer, bodyDeformType);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00052415 File Offset: 0x00050615
		public void AddHorseReinsClothMesh(MetaMesh reinMesh, MetaMesh ropeMesh)
		{
			MBAPI.IMBAgentVisuals.AddHorseReinsClothMesh(base.Pointer, reinMesh.Pointer, ropeMesh.Pointer);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00052433 File Offset: 0x00050633
		public void BatchLastLodMeshes()
		{
			MBAPI.IMBAgentVisuals.BatchLastLodMeshes(this.GetPtr());
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00052448 File Offset: 0x00050648
		public void AddWeaponToAgentEntity(int slotIndex, in WeaponData weaponData, WeaponStatsData[] weaponStatsData, in WeaponData ammoWeaponData, WeaponStatsData[] ammoWeaponStatsData, GameEntity cachedEntity)
		{
			MBAPI.IMBAgentVisuals.AddWeaponToAgentEntity(this.GetPtr(), slotIndex, weaponData, weaponStatsData, weaponStatsData.Length, ammoWeaponData, ammoWeaponStatsData, ammoWeaponStatsData.Length, cachedEntity);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00052475 File Offset: 0x00050675
		public void UpdateQuiverMeshesWithoutAgent(int weaponIndex, int ammoCount)
		{
			MBAPI.IMBAgentVisuals.UpdateQuiverMeshesWithoutAgent(this.GetPtr(), weaponIndex, ammoCount);
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00052489 File Offset: 0x00050689
		public void SetWieldedWeaponIndices(int slotIndexRightHand, int slotIndexLeftHand)
		{
			MBAPI.IMBAgentVisuals.SetWieldedWeaponIndices(this.GetPtr(), slotIndexRightHand, slotIndexLeftHand);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0005249D File Offset: 0x0005069D
		public void ClearAllWeaponMeshes()
		{
			MBAPI.IMBAgentVisuals.ClearAllWeaponMeshes(this.GetPtr());
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000524AF File Offset: 0x000506AF
		public void ClearWeaponMeshes(EquipmentIndex index)
		{
			MBAPI.IMBAgentVisuals.ClearWeaponMeshes(this.GetPtr(), (int)index);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000524C2 File Offset: 0x000506C2
		public void MakeVoice(int voiceId, Vec3 position)
		{
			MBAPI.IMBAgentVisuals.MakeVoice(this.GetPtr(), voiceId, ref position);
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000524D7 File Offset: 0x000506D7
		public void SetSetupMorphNode(bool value)
		{
			MBAPI.IMBAgentVisuals.SetSetupMorphNode(this.GetPtr(), value);
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x000524EA File Offset: 0x000506EA
		public void UseScaledWeapons(bool value)
		{
			MBAPI.IMBAgentVisuals.UseScaledWeapons(this.GetPtr(), value);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x000524FD File Offset: 0x000506FD
		public void SetClothComponentKeepStateOfAllMeshes(bool keepState)
		{
			MBAPI.IMBAgentVisuals.SetClothComponentKeepStateOfAllMeshes(this.GetPtr(), keepState);
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00052510 File Offset: 0x00050710
		public MatrixFrame GetFacegenScalingMatrix()
		{
			MatrixFrame identity = MatrixFrame.Identity;
			Vec3 currentHelmetScalingFactor = MBAPI.IMBAgentVisuals.GetCurrentHelmetScalingFactor(this.GetPtr());
			identity.rotation.ApplyScaleLocal(currentHelmetScalingFactor);
			return identity;
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00052544 File Offset: 0x00050744
		public void ReplaceMeshWithMesh(MetaMesh oldMetaMesh, MetaMesh newMetaMesh, BodyMeshTypes bodyMeshIndex)
		{
			if (oldMetaMesh != null)
			{
				MBAPI.IMBAgentVisuals.RemoveMultiMesh(this.GetPtr(), oldMetaMesh.Pointer, (int)bodyMeshIndex);
			}
			if (newMetaMesh != null)
			{
				MBAPI.IMBAgentVisuals.AddMultiMesh(this.GetPtr(), newMetaMesh.Pointer, (int)bodyMeshIndex);
			}
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x00052591 File Offset: 0x00050791
		public void SetAgentActionChannel(int actionChannelNo, int actionIndex, float channelParameter = 0f, float blendPeriodOverride = -0.2f, bool forceFaceMorphRestart = true, float blendWithNextActionFactor = 0f)
		{
			MBAPI.IMBSkeletonExtensions.SetAgentActionChannel(this.GetSkeleton().Pointer, actionChannelNo, actionIndex, channelParameter, blendPeriodOverride, forceFaceMorphRestart, blendWithNextActionFactor);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x000525B1 File Offset: 0x000507B1
		public void SetVoiceDefinitionIndex(int voiceDefinitionIndex, float voicePitch)
		{
			MBAPI.IMBAgentVisuals.SetVoiceDefinitionIndex(this.GetPtr(), voiceDefinitionIndex, voicePitch);
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000525C5 File Offset: 0x000507C5
		public void StartRhubarbRecord(string path, int soundId)
		{
			MBAPI.IMBAgentVisuals.StartRhubarbRecord(this.GetPtr(), path, soundId);
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x000525DC File Offset: 0x000507DC
		public void SetContourColor(uint? color, bool alwaysVisible = true)
		{
			if (color != null)
			{
				MBAPI.IMBAgentVisuals.SetAsContourEntity(this.GetPtr(), color.Value);
				MBAPI.IMBAgentVisuals.SetContourState(this.GetPtr(), alwaysVisible);
				return;
			}
			MBAPI.IMBAgentVisuals.DisableContour(this.GetPtr());
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x0005262B File Offset: 0x0005082B
		public void SetEnableOcclusionCulling(bool enable)
		{
			MBAPI.IMBAgentVisuals.SetEnableOcclusionCulling(this.GetPtr(), enable);
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x0005263E File Offset: 0x0005083E
		public void SetAgentLodZeroOrMax(bool makeZero)
		{
			MBAPI.IMBAgentVisuals.SetAgentLodMakeZeroOrMax(this.GetPtr(), makeZero);
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x00052651 File Offset: 0x00050851
		public void SetAgentLocalSpeed(Vec2 speed)
		{
			MBAPI.IMBAgentVisuals.SetAgentLocalSpeed(this.GetPtr(), speed);
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x00052664 File Offset: 0x00050864
		public void SetLookDirection(Vec3 direction)
		{
			MBAPI.IMBAgentVisuals.SetLookDirection(this.GetPtr(), direction);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x00052678 File Offset: 0x00050878
		public static BodyMeshTypes GetBodyMeshIndex(EquipmentIndex equipmentIndex)
		{
			switch (equipmentIndex)
			{
			case EquipmentIndex.NumAllWeaponSlots:
				return BodyMeshTypes.Cap;
			case EquipmentIndex.Body:
				return BodyMeshTypes.Chestpiece;
			case EquipmentIndex.Leg:
				return BodyMeshTypes.Footwear;
			case EquipmentIndex.Gloves:
				return BodyMeshTypes.Gloves;
			case EquipmentIndex.Cape:
				return BodyMeshTypes.Shoulderpiece;
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Base\\MBAgentVisuals.cs", "GetBodyMeshIndex", 434);
				return BodyMeshTypes.Invalid;
			}
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x000526CA File Offset: 0x000508CA
		public MatrixFrame GetBoneEntitialFrameAtAnimationProgress(sbyte boneIndex, int animationIndex, float progress)
		{
			return MBAPI.IMBAgentVisuals.GetBoneEntitialFrameAtAnimationProgress(this.GetPtr(), boneIndex, animationIndex, progress);
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x000526DF File Offset: 0x000508DF
		public void Reset()
		{
			MBAPI.IMBAgentVisuals.Reset(this.GetPtr());
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x000526F1 File Offset: 0x000508F1
		public void ResetNextFrame()
		{
			MBAPI.IMBAgentVisuals.ResetNextFrame(this.GetPtr());
		}
	}
}
