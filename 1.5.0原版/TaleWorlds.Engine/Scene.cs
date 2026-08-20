using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000081 RID: 129
	[EngineClass("rglScene")]
	public sealed class Scene : NativeObject
	{
		// Token: 0x06000AC8 RID: 2760 RVA: 0x0000B2F3 File Offset: 0x000094F3
		private Scene()
		{
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0000B2FB File Offset: 0x000094FB
		internal Scene(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0000B30A File Offset: 0x0000950A
		public bool IsDefaultEditorScene()
		{
			return EngineApplicationInterface.IScene.IsDefaultEditorScene(this);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0000B317 File Offset: 0x00009517
		public bool IsMultiplayerScene()
		{
			return EngineApplicationInterface.IScene.IsMultiplayerScene(this);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0000B324 File Offset: 0x00009524
		public string TakePhotoModePicture(bool saveAmbientOcclusionPass, bool savingObjectIdPass, bool saveShadowPass)
		{
			return EngineApplicationInterface.IScene.TakePhotoModePicture(this, saveAmbientOcclusionPass, savingObjectIdPass, saveShadowPass);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0000B334 File Offset: 0x00009534
		public string GetAllColorGradeNames()
		{
			return EngineApplicationInterface.IScene.GetAllColorGradeNames(this);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0000B341 File Offset: 0x00009541
		public string GetAllFilterNames()
		{
			return EngineApplicationInterface.IScene.GetAllFilterNames(this);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0000B34E File Offset: 0x0000954E
		public float GetPhotoModeRoll()
		{
			return EngineApplicationInterface.IScene.GetPhotoModeRoll(this);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0000B35B File Offset: 0x0000955B
		public bool GetPhotoModeOrbit()
		{
			return EngineApplicationInterface.IScene.GetPhotoModeOrbit(this);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0000B368 File Offset: 0x00009568
		public bool GetPhotoModeOn()
		{
			return EngineApplicationInterface.IScene.GetPhotoModeOn(this);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0000B375 File Offset: 0x00009575
		public void GetPhotoModeFocus(ref float focus, ref float focusStart, ref float focusEnd, ref float exposure, ref bool vignetteOn)
		{
			EngineApplicationInterface.IScene.GetPhotoModeFocus(this, ref focus, ref focusStart, ref focusEnd, ref exposure, ref vignetteOn);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0000B389 File Offset: 0x00009589
		public int GetSceneColorGradeIndex()
		{
			return EngineApplicationInterface.IScene.GetSceneColorGradeIndex(this);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0000B396 File Offset: 0x00009596
		public int GetSceneFilterIndex()
		{
			return EngineApplicationInterface.IScene.GetSceneFilterIndex(this);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0000B3A3 File Offset: 0x000095A3
		public void EnableFixedTick()
		{
			EngineApplicationInterface.IScene.EnableFixedTick(this);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0000B3B0 File Offset: 0x000095B0
		public string GetLoadingStateName()
		{
			return EngineApplicationInterface.IScene.GetLoadingStateName(this);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0000B3BD File Offset: 0x000095BD
		public bool IsLoadingFinished()
		{
			return EngineApplicationInterface.IScene.IsLoadingFinished(this);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0000B3CA File Offset: 0x000095CA
		public void SetPhotoModeRoll(float roll)
		{
			EngineApplicationInterface.IScene.SetPhotoModeRoll(this, roll);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0000B3D8 File Offset: 0x000095D8
		public void SetPhotoModeOrbit(bool orbit)
		{
			EngineApplicationInterface.IScene.SetPhotoModeOrbit(this, orbit);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0000B3E6 File Offset: 0x000095E6
		public float GetFallDensity()
		{
			return EngineApplicationInterface.IScene.GetFallDensity(base.Pointer);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0000B3F8 File Offset: 0x000095F8
		public void SetPhotoModeOn(bool on)
		{
			EngineApplicationInterface.IScene.SetPhotoModeOn(this, on);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0000B406 File Offset: 0x00009606
		public void SetPhotoModeFocus(float focusStart, float focusEnd, float focus, float exposure)
		{
			EngineApplicationInterface.IScene.SetPhotoModeFocus(this, focusStart, focusEnd, focus, exposure);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0000B418 File Offset: 0x00009618
		public void SetPhotoModeFov(float verticalFov)
		{
			EngineApplicationInterface.IScene.SetPhotoModeFov(this, verticalFov);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0000B426 File Offset: 0x00009626
		public float GetPhotoModeFov()
		{
			return EngineApplicationInterface.IScene.GetPhotoModeFov(this);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0000B433 File Offset: 0x00009633
		public bool HasDecalRenderer()
		{
			return EngineApplicationInterface.IScene.HasDecalRenderer(base.Pointer);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0000B445 File Offset: 0x00009645
		public void SetPhotoModeVignette(bool vignetteOn)
		{
			EngineApplicationInterface.IScene.SetPhotoModeVignette(this, vignetteOn);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0000B453 File Offset: 0x00009653
		public void SetSceneColorGradeIndex(int index)
		{
			EngineApplicationInterface.IScene.SetSceneColorGradeIndex(this, index);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0000B461 File Offset: 0x00009661
		public int SetSceneFilterIndex(int index)
		{
			return EngineApplicationInterface.IScene.SetSceneFilterIndex(this, index);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0000B46F File Offset: 0x0000966F
		public void SetSceneColorGrade(string textureName)
		{
			EngineApplicationInterface.IScene.SetSceneColorGrade(this, textureName);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0000B47D File Offset: 0x0000967D
		public void SetUpgradeLevel(int level)
		{
			EngineApplicationInterface.IScene.SetUpgradeLevel(base.Pointer, level);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0000B490 File Offset: 0x00009690
		public void CreateBurstParticle(int particleId, MatrixFrame frame)
		{
			EngineApplicationInterface.IScene.CreateBurstParticle(this, particleId, ref frame);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0000B4A0 File Offset: 0x000096A0
		public float[] GetTerrainHeightData(int nodeXIndex, int nodeYIndex)
		{
			float[] array = new float[EngineApplicationInterface.IScene.GetNodeDataCount(this, nodeXIndex, nodeYIndex)];
			EngineApplicationInterface.IScene.FillTerrainHeightData(this, nodeXIndex, nodeYIndex, array);
			return array;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0000B4D0 File Offset: 0x000096D0
		public short[] GetTerrainPhysicsMaterialIndexData(int nodeXIndex, int nodeYIndex)
		{
			short[] array = new short[EngineApplicationInterface.IScene.GetNodeDataCount(this, nodeXIndex, nodeYIndex)];
			EngineApplicationInterface.IScene.FillTerrainPhysicsMaterialIndexData(this, nodeXIndex, nodeYIndex, array);
			return array;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0000B4FF File Offset: 0x000096FF
		public void GetTerrainData(out Vec2i nodeDimension, out float nodeSize, out int layerCount, out int layerVersion)
		{
			EngineApplicationInterface.IScene.GetTerrainData(this, out nodeDimension, out nodeSize, out layerCount, out layerVersion);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0000B511 File Offset: 0x00009711
		public void GetTerrainNodeData(int xIndex, int yIndex, out int vertexCountAlongAxis, out float quadLength, out float minHeight, out float maxHeight)
		{
			EngineApplicationInterface.IScene.GetTerrainNodeData(this, xIndex, yIndex, out vertexCountAlongAxis, out quadLength, out minHeight, out maxHeight);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0000B528 File Offset: 0x00009728
		public PhysicsMaterial GetTerrainPhysicsMaterialAtLayer(int layerIndex)
		{
			int terrainPhysicsMaterialIndexAtLayer = EngineApplicationInterface.IScene.GetTerrainPhysicsMaterialIndexAtLayer(this, layerIndex);
			return new PhysicsMaterial(terrainPhysicsMaterialIndexAtLayer);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0000B548 File Offset: 0x00009748
		public void SetSceneColorGrade(Scene scene, string textureName)
		{
			EngineApplicationInterface.IScene.SetSceneColorGrade(scene, textureName);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0000B556 File Offset: 0x00009756
		public float GetWaterLevel()
		{
			return EngineApplicationInterface.IScene.GetWaterLevel(this);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0000B563 File Offset: 0x00009763
		public float GetWaterLevelAtPosition(Vec2 position, bool useWaterRenderer, bool checkWaterBodyEntities)
		{
			return EngineApplicationInterface.IScene.GetWaterLevelAtPosition(this, position, useWaterRenderer, checkWaterBodyEntities);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0000B573 File Offset: 0x00009773
		public Vec3 GetWaterSpeedAtPosition(Vec2 position, bool doChoppinessCorrection)
		{
			return EngineApplicationInterface.IScene.GetWaterSpeedAtPosition(base.Pointer, position, doChoppinessCorrection);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0000B588 File Offset: 0x00009788
		public void GetBulkWaterLevelAtPositions(Vec2[] waterHeightQueryArray, ref float[] waterHeightsAtVolumes, ref Vec3[] waterSurfaceNormals)
		{
			EngineApplicationInterface.IScene.GetBulkWaterLevelAtPositions(this, waterHeightQueryArray, waterHeightQueryArray.Length, waterHeightsAtVolumes, waterSurfaceNormals);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0000B59D File Offset: 0x0000979D
		public void GetInterpolationFactorForBodyWorldTransformSmoothing(out float interpolationFactor, out float fixedDt)
		{
			EngineApplicationInterface.IScene.GetInterpolationFactorForBodyWorldTransformSmoothing(this, out interpolationFactor, out fixedDt);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0000B5AC File Offset: 0x000097AC
		public void GetBulkWaterLevelAtVolumes(UIntPtr waterHeightQueryArray, int waterHeightQueryArrayCount, in MatrixFrame globalFrame)
		{
			EngineApplicationInterface.IScene.GetBulkWaterLevelAtVolumes(base.Pointer, waterHeightQueryArray, waterHeightQueryArrayCount, globalFrame);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0000B5C1 File Offset: 0x000097C1
		public float GetWaterStrength()
		{
			return EngineApplicationInterface.IScene.GetWaterStrength(this);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0000B5CE File Offset: 0x000097CE
		public void DeRegisterShipVisual(UIntPtr visualPointer)
		{
			EngineApplicationInterface.IScene.DeRegisterShipVisual(base.Pointer, visualPointer);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0000B5E1 File Offset: 0x000097E1
		public UIntPtr RegisterShipVisualToWaterRenderer(WeakGameEntity entity, in Vec3 waterEffectBB)
		{
			return EngineApplicationInterface.IScene.RegisterShipVisualToWaterRenderer(base.Pointer, entity.Pointer, waterEffectBB);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0000B5FB File Offset: 0x000097FB
		public void SetWaterStrength(float newWaterStrength)
		{
			EngineApplicationInterface.IScene.SetWaterStrength(this, newWaterStrength);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0000B609 File Offset: 0x00009809
		public void AddWaterWakeWithSphere(Vec3 position, float radius, float wakeVisibility, float foamVisibility)
		{
			this.AddWaterWakeWithCapsule(position, radius, position, radius, wakeVisibility, foamVisibility);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0000B618 File Offset: 0x00009818
		public void AddWaterWakeWithCapsule(Vec3 positionA, float radiusA, Vec3 positionB, float radiusB, float wakeVisibility, float foamVisibility)
		{
			EngineApplicationInterface.IScene.AddWaterWakeWithCapsule(this, positionA, radiusA, positionB, radiusB, wakeVisibility, foamVisibility);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0000B630 File Offset: 0x00009830
		public bool GetPathBetweenAIFaces(UIntPtr startingFace, UIntPtr endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds)
		{
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFacePointers(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0))
			{
				path.Size = size;
				return true;
			}
			path.Size = 0;
			return false;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0000B68C File Offset: 0x0000988C
		public bool GetPathBetweenAIFaces(UIntPtr startingFace, UIntPtr endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, int excludedFaceIndex)
		{
			bool flag = false;
			if (excludedFaceIndex >= 0)
			{
				flag = EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, false, false);
			}
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFacePointers(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0))
			{
				path.Size = size;
				if (excludedFaceIndex >= 0 && flag)
				{
					EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
				}
				return true;
			}
			path.Size = 0;
			if (excludedFaceIndex >= 0 && flag)
			{
				EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
			}
			return false;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0000B743 File Offset: 0x00009943
		public bool HasNavmeshFaceUnsharedEdges(in PathFaceRecord faceRecord)
		{
			return EngineApplicationInterface.IScene.HasNavmeshFaceUnsharedEdges(base.Pointer, faceRecord);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0000B756 File Offset: 0x00009956
		public int GetNavmeshFaceCountBetweenTwoIds(int firstId, int secondId)
		{
			return EngineApplicationInterface.IScene.GetNavmeshFaceCountBetweenTwoIds(base.Pointer, firstId, secondId);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0000B76A File Offset: 0x0000996A
		public void GetNavmeshFaceRecordsBetweenTwoIds(int firstId, int secondId, PathFaceRecord[] faceRecords)
		{
			EngineApplicationInterface.IScene.GetNavmeshFaceRecordsBetweenTwoIds(base.Pointer, firstId, secondId, faceRecords);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0000B77F File Offset: 0x0000997F
		public void SetFixedTickCallbackActive(bool isActive)
		{
			EngineApplicationInterface.IScene.SetFixedTickCallbackActive(this, isActive);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0000B78D File Offset: 0x0000998D
		public void SetOnCollisionFilterCallbackActive(bool isActive)
		{
			EngineApplicationInterface.IScene.SetOnCollisionFilterCallbackActive(this, isActive);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0000B79C File Offset: 0x0000999C
		public bool GetPathBetweenAIFaces(UIntPtr startingFace, UIntPtr endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, int regionSwitchCostTo0, int regionSwitchCostTo1)
		{
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFacePointersWithRegionSwitchCost(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, regionSwitchCostTo0, regionSwitchCostTo1))
			{
				path.Size = size;
				return true;
			}
			path.Size = 0;
			return false;
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0000B7FC File Offset: 0x000099FC
		public bool GetPathBetweenAIFaces(UIntPtr startingFace, UIntPtr endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, int regionSwitchCostTo0, int regionSwitchCostTo1, int excludedFaceIndex)
		{
			bool flag = false;
			if (excludedFaceIndex >= 0)
			{
				flag = EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, false, false);
			}
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFacePointersWithRegionSwitchCost(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, regionSwitchCostTo0, regionSwitchCostTo1))
			{
				path.Size = size;
				if (excludedFaceIndex >= 0 && flag)
				{
					EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
				}
				return true;
			}
			path.Size = 0;
			if (excludedFaceIndex >= 0 && flag)
			{
				EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
			}
			return false;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		public bool GetPathBetweenAIFaces(int startingFace, int endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, float extraCostMultiplier)
		{
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFaceIndices(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, extraCostMultiplier))
			{
				path.Size = size;
				return true;
			}
			path.Size = 0;
			return false;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0000B914 File Offset: 0x00009B14
		public bool GetPathBetweenAIFaces(int startingFace, int endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, float extraCostMultiplier, int excludedFaceIndex)
		{
			bool flag = false;
			if (excludedFaceIndex >= 0)
			{
				flag = EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, false, false);
			}
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFaceIndices(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, extraCostMultiplier))
			{
				path.Size = size;
				if (excludedFaceIndex >= 0 && flag)
				{
					EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
				}
				return true;
			}
			path.Size = 0;
			if (excludedFaceIndex >= 0 && flag)
			{
				EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
			}
			return false;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0000B9D0 File Offset: 0x00009BD0
		public bool GetPathBetweenAIFaces(int startingFace, int endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, float extraCostMultiplier, int regionSwitchCostTo0, int regionSwitchCostTo1)
		{
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFaceIndicesWithRegionSwitchCost(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, extraCostMultiplier, regionSwitchCostTo0, regionSwitchCostTo1))
			{
				path.Size = size;
				return true;
			}
			path.Size = 0;
			return false;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0000BA30 File Offset: 0x00009C30
		public bool GetPathBetweenAIFaces(int startingFace, int endingFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, NavigationPath path, int[] excludedFaceIds, float extraCostMultiplier, int regionSwitchCostTo0, int regionSwitchCostTo1, int excludedFaceIndex)
		{
			bool flag = false;
			if (excludedFaceIndex >= 0)
			{
				flag = EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, false, false);
			}
			int size = path.PathPoints.Length;
			if (EngineApplicationInterface.IScene.GetPathBetweenAIFaceIndicesWithRegionSwitchCost(base.Pointer, startingFace, endingFace, startingPosition, endingPosition, agentRadius, path.PathPoints, ref size, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, extraCostMultiplier, regionSwitchCostTo0, regionSwitchCostTo1))
			{
				path.Size = size;
				if (excludedFaceIndex >= 0 && flag)
				{
					EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
				}
				return true;
			}
			path.Size = 0;
			if (excludedFaceIndex >= 0 && flag)
			{
				EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, excludedFaceIndex, true, false);
			}
			return false;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0000BAF0 File Offset: 0x00009CF0
		public bool GetPathDistanceBetweenAIFaces(int startingAiFace, int endingAiFace, Vec2 startingPosition, Vec2 endingPosition, float agentRadius, float distanceLimit, out float distance, int[] excludedFaceIds, int regionSwitchCostTo0, int regionSwitchCostTo1)
		{
			return EngineApplicationInterface.IScene.GetPathDistanceBetweenAIFaces(base.Pointer, startingAiFace, endingAiFace, startingPosition, endingPosition, agentRadius, distanceLimit, out distance, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0, regionSwitchCostTo0, regionSwitchCostTo1);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0000BB29 File Offset: 0x00009D29
		public void GetNavMeshFaceIndex(ref PathFaceRecord record, Vec2 position, bool isRegion1, bool checkIfDisabled, bool ignoreHeight = false)
		{
			EngineApplicationInterface.IScene.GetNavMeshFaceIndex(base.Pointer, ref record, position, isRegion1, checkIfDisabled, ignoreHeight);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0000BB42 File Offset: 0x00009D42
		public void GetNavMeshFaceIndex(ref PathFaceRecord record, Vec3 position, bool checkIfDisabled)
		{
			EngineApplicationInterface.IScene.GetNavMeshFaceIndex3(base.Pointer, ref record, position, checkIfDisabled);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0000BB57 File Offset: 0x00009D57
		public static Scene CreateNewScene(bool initialize_physics = true, bool enable_decals = true, DecalAtlasGroup atlasGroup = DecalAtlasGroup.All, string sceneName = "mono_renderscene")
		{
			return EngineApplicationInterface.IScene.CreateNewScene(initialize_physics, enable_decals, (int)atlasGroup, sceneName);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0000BB67 File Offset: 0x00009D67
		public void AddAlwaysRenderedSkeleton(Skeleton skeleton)
		{
			EngineApplicationInterface.IScene.AddAlwaysRenderedSkeleton(base.Pointer, skeleton.Pointer);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0000BB7F File Offset: 0x00009D7F
		public void RemoveAlwaysRenderedSkeleton(Skeleton skeleton)
		{
			EngineApplicationInterface.IScene.RemoveAlwaysRenderedSkeleton(base.Pointer, skeleton.Pointer);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0000BB97 File Offset: 0x00009D97
		public MetaMesh CreatePathMesh(string baseEntityName, bool isWaterPath)
		{
			return EngineApplicationInterface.IScene.CreatePathMesh(base.Pointer, baseEntityName, isWaterPath);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0000BBAC File Offset: 0x00009DAC
		public void SetActiveVisibilityLevels(List<string> levelsToActivate)
		{
			string text = "";
			for (int i = 0; i < levelsToActivate.Count; i++)
			{
				if (!levelsToActivate[i].Contains("$"))
				{
					if (i != 0)
					{
						text += "$";
					}
					text += levelsToActivate[i];
				}
			}
			EngineApplicationInterface.IScene.SetActiveVisibilityLevels(base.Pointer, text);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0000BC11 File Offset: 0x00009E11
		public void SetDoNotWaitForLoadingStatesToRender(bool value)
		{
			EngineApplicationInterface.IScene.SetDoNotWaitForLoadingStatesToRender(base.Pointer, value);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0000BC24 File Offset: 0x00009E24
		public void SetDynamicSnowTexture(Texture texture)
		{
			EngineApplicationInterface.IScene.SetDynamicSnowTexture(base.Pointer, (texture != null) ? texture.Pointer : UIntPtr.Zero);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0000BC4C File Offset: 0x00009E4C
		public void GetWindFlowMapData(float[] flowMapData)
		{
			EngineApplicationInterface.IScene.GetWindFlowMapData(base.Pointer, flowMapData);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0000BC5F File Offset: 0x00009E5F
		public void CreateDynamicRainTexture(int w, int h)
		{
			EngineApplicationInterface.IScene.CreateDynamicRainTexture(base.Pointer, w, h);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0000BC74 File Offset: 0x00009E74
		public MetaMesh CreatePathMesh(IList<GameEntity> pathNodes, bool isWaterPath = false)
		{
			return EngineApplicationInterface.IScene.CreatePathMesh2(base.Pointer, (from e in pathNodes
			select e.Pointer).ToArray<UIntPtr>(), pathNodes.Count, isWaterPath);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0000BCC2 File Offset: 0x00009EC2
		public GameEntity GetEntityWithGuid(string guid)
		{
			return EngineApplicationInterface.IScene.GetEntityWithGuid(base.Pointer, guid);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0000BCD5 File Offset: 0x00009ED5
		public bool IsEntityFrameChanged(string containsName)
		{
			return EngineApplicationInterface.IScene.CheckPathEntitiesFrameChanged(base.Pointer, containsName);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		public void GetTerrainHeightAndNormal(Vec2 position, out float height, out Vec3 normal)
		{
			EngineApplicationInterface.IScene.GetTerrainHeightAndNormal(base.Pointer, position, out height, out normal);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0000BCFD File Offset: 0x00009EFD
		public int GetFloraInstanceCount()
		{
			return EngineApplicationInterface.IScene.GetFloraInstanceCount(base.Pointer);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0000BD0F File Offset: 0x00009F0F
		public int GetFloraRendererTextureUsage()
		{
			return EngineApplicationInterface.IScene.GetFloraRendererTextureUsage(base.Pointer);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0000BD21 File Offset: 0x00009F21
		public int GetTerrainMemoryUsage()
		{
			return EngineApplicationInterface.IScene.GetTerrainMemoryUsage(base.Pointer);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0000BD33 File Offset: 0x00009F33
		public void SetFetchCrcInfoOfScene(bool value)
		{
			EngineApplicationInterface.IScene.SetFetchCrcInfoOfScene(base.Pointer, value);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0000BD46 File Offset: 0x00009F46
		public uint GetSceneXMLCRC()
		{
			return EngineApplicationInterface.IScene.GetSceneXMLCRC(base.Pointer);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0000BD58 File Offset: 0x00009F58
		public uint GetNavigationMeshCRC()
		{
			return EngineApplicationInterface.IScene.GetNavigationMeshCRC(base.Pointer);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0000BD6A File Offset: 0x00009F6A
		public void SetGlobalWindStrengthVector(in Vec2 windVector)
		{
			EngineApplicationInterface.IScene.SetGlobalWindStrengthVector(base.Pointer, windVector);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0000BD7D File Offset: 0x00009F7D
		public Vec2 GetGlobalWindStrengthVector()
		{
			return EngineApplicationInterface.IScene.GetGlobalWindStrengthVector(base.Pointer);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0000BD8F File Offset: 0x00009F8F
		public Vec2 GetGlobalWindVelocity()
		{
			return EngineApplicationInterface.IScene.GetGlobalWindVelocity(base.Pointer);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0000BDA1 File Offset: 0x00009FA1
		public void SetGlobalWindVelocity(in Vec2 windVector)
		{
			EngineApplicationInterface.IScene.SetGlobalWindVelocity(base.Pointer, windVector);
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		public bool GetEnginePhysicsEnabled()
		{
			return EngineApplicationInterface.IScene.GetEnginePhysicsEnabled(base.Pointer);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0000BDC6 File Offset: 0x00009FC6
		public void ClearNavMesh()
		{
			EngineApplicationInterface.IScene.ClearNavMesh(base.Pointer);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		public void StallLoadingRenderingsUntilFurtherNotice()
		{
			EngineApplicationInterface.IScene.StallLoadingRenderingsUntilFurtherNotice(base.Pointer);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0000BDEA File Offset: 0x00009FEA
		public int GetNavMeshFaceCount()
		{
			return EngineApplicationInterface.IScene.GetNavMeshFaceCount(base.Pointer);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0000BDFC File Offset: 0x00009FFC
		public void ResumeLoadingRenderings()
		{
			EngineApplicationInterface.IScene.ResumeLoadingRenderings(base.Pointer);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0000BE0E File Offset: 0x0000A00E
		public uint GetUpgradeLevelMask()
		{
			return EngineApplicationInterface.IScene.GetUpgradeLevelMask(base.Pointer);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0000BE20 File Offset: 0x0000A020
		public void SetUpgradeLevelVisibility(uint mask)
		{
			EngineApplicationInterface.IScene.SetUpgradeLevelVisibilityWithMask(base.Pointer, mask);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0000BE34 File Offset: 0x0000A034
		public void SetUpgradeLevelVisibility(List<string> levels)
		{
			string text = "";
			for (int i = 0; i < levels.Count - 1; i++)
			{
				text = text + levels[i] + "|";
			}
			text += levels[levels.Count - 1];
			EngineApplicationInterface.IScene.SetUpgradeLevelVisibility(base.Pointer, text);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0000BE93 File Offset: 0x0000A093
		public int GetIdOfNavMeshFace(int faceIndex)
		{
			return EngineApplicationInterface.IScene.GetIdOfNavMeshFace(base.Pointer, faceIndex);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0000BEA6 File Offset: 0x0000A0A6
		public void SetClothSimulationState(bool state)
		{
			EngineApplicationInterface.IScene.SetClothSimulationState(base.Pointer, state);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0000BEB9 File Offset: 0x0000A0B9
		public void GetNavMeshCenterPosition(int faceIndex, ref Vec3 centerPosition)
		{
			EngineApplicationInterface.IScene.GetNavMeshFaceCenterPosition(base.Pointer, faceIndex, ref centerPosition);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0000BECD File Offset: 0x0000A0CD
		public PathFaceRecord GetNavMeshPathFaceRecord(int faceIndex)
		{
			return EngineApplicationInterface.IScene.GetNavMeshPathFaceRecord(base.Pointer, faceIndex);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		public PathFaceRecord GetPathFaceRecordFromNavMeshFacePointer(UIntPtr navMeshFacePointer)
		{
			return EngineApplicationInterface.IScene.GetPathFaceRecordFromNavMeshFacePointer(base.Pointer, navMeshFacePointer);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0000BEF3 File Offset: 0x0000A0F3
		public void GetAllNavmeshFaceRecords(PathFaceRecord[] faceRecords)
		{
			EngineApplicationInterface.IScene.GetAllNavmeshFaceRecords(base.Pointer, faceRecords);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0000BF06 File Offset: 0x0000A106
		public GameEntity GetFirstEntityWithName(string name)
		{
			return EngineApplicationInterface.IScene.GetFirstEntityWithName(base.Pointer, name);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0000BF19 File Offset: 0x0000A119
		public GameEntity GetCampaignEntityWithName(string name)
		{
			return EngineApplicationInterface.IScene.GetCampaignEntityWithName(base.Pointer, name);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0000BF2C File Offset: 0x0000A12C
		public void GetAllEntitiesWithScriptComponent<T>(ref List<GameEntity> entities) where T : ScriptComponentBehavior
		{
			NativeObjectArray nativeObjectArray = NativeObjectArray.Create();
			string name = typeof(T).Name;
			EngineApplicationInterface.IScene.GetAllEntitiesWithScriptComponent(base.Pointer, name, nativeObjectArray.Pointer);
			for (int i = 0; i < nativeObjectArray.Count; i++)
			{
				entities.Add(nativeObjectArray.GetElementAt(i) as GameEntity);
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0000BF8C File Offset: 0x0000A18C
		public GameEntity GetFirstEntityWithScriptComponent<T>() where T : ScriptComponentBehavior
		{
			string name = typeof(T).Name;
			return EngineApplicationInterface.IScene.GetFirstEntityWithScriptComponent(base.Pointer, name);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0000BFBA File Offset: 0x0000A1BA
		public GameEntity GetFirstEntityWithScriptComponent(string scriptName)
		{
			return EngineApplicationInterface.IScene.GetFirstEntityWithScriptComponent(base.Pointer, scriptName);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0000BFCD File Offset: 0x0000A1CD
		public uint GetUpgradeLevelMaskOfLevelName(string levelName)
		{
			return EngineApplicationInterface.IScene.GetUpgradeLevelMaskOfLevelName(base.Pointer, levelName);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
		public string GetUpgradeLevelNameOfIndex(int index)
		{
			return EngineApplicationInterface.IScene.GetUpgradeLevelNameOfIndex(base.Pointer, index);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0000BFF3 File Offset: 0x0000A1F3
		public int GetUpgradeLevelCount()
		{
			return EngineApplicationInterface.IScene.GetUpgradeLevelCount(base.Pointer);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0000C005 File Offset: 0x0000A205
		public float GetWinterTimeFactor()
		{
			return EngineApplicationInterface.IScene.GetWinterTimeFactor(base.Pointer);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0000C017 File Offset: 0x0000A217
		public float GetNavMeshFaceFirstVertexZ(int faceIndex)
		{
			return EngineApplicationInterface.IScene.GetNavMeshFaceFirstVertexZ(base.Pointer, faceIndex);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0000C02A File Offset: 0x0000A22A
		public void SetWinterTimeFactor(float winterTimeFactor)
		{
			EngineApplicationInterface.IScene.SetWinterTimeFactor(base.Pointer, winterTimeFactor);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0000C03D File Offset: 0x0000A23D
		public void SetDrynessFactor(float drynessFactor)
		{
			EngineApplicationInterface.IScene.SetDrynessFactor(base.Pointer, drynessFactor);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0000C050 File Offset: 0x0000A250
		public float GetFog()
		{
			return EngineApplicationInterface.IScene.GetFog(base.Pointer);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0000C062 File Offset: 0x0000A262
		public void SetFog(float fogDensity, ref Vec3 fogColor, float fogFalloff)
		{
			EngineApplicationInterface.IScene.SetFog(base.Pointer, fogDensity, ref fogColor, fogFalloff);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0000C077 File Offset: 0x0000A277
		public void SetFogAdvanced(float fogFalloffOffset, float fogFalloffMinFog, float fogFalloffStartDist)
		{
			EngineApplicationInterface.IScene.SetFogAdvanced(base.Pointer, fogFalloffOffset, fogFalloffMinFog, fogFalloffStartDist);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0000C08C File Offset: 0x0000A28C
		public void SetFogAmbientColor(ref Vec3 fogAmbientColor)
		{
			EngineApplicationInterface.IScene.SetFogAmbientColor(base.Pointer, ref fogAmbientColor);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0000C09F File Offset: 0x0000A29F
		public void SetTemperature(float temperature)
		{
			EngineApplicationInterface.IScene.SetTemperature(base.Pointer, temperature);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0000C0B2 File Offset: 0x0000A2B2
		public void SetHumidity(float humidity)
		{
			EngineApplicationInterface.IScene.SetHumidity(base.Pointer, humidity);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0000C0C5 File Offset: 0x0000A2C5
		public void SetDynamicShadowmapCascadesRadiusMultiplier(float multiplier)
		{
			EngineApplicationInterface.IScene.SetDynamicShadowmapCascadesRadiusMultiplier(base.Pointer, multiplier);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		public void SetEnvironmentMultiplier(bool useMultiplier, float multiplier)
		{
			EngineApplicationInterface.IScene.SetEnvironmentMultiplier(base.Pointer, useMultiplier, multiplier);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0000C0EC File Offset: 0x0000A2EC
		public void SetSkyRotation(float rotation)
		{
			EngineApplicationInterface.IScene.SetSkyRotation(base.Pointer, rotation);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0000C0FF File Offset: 0x0000A2FF
		public void SetSkyBrightness(float brightness)
		{
			EngineApplicationInterface.IScene.SetSkyBrightness(base.Pointer, brightness);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0000C112 File Offset: 0x0000A312
		public void SetForcedSnow(bool value)
		{
			EngineApplicationInterface.IScene.SetForcedSnow(base.Pointer, value);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0000C125 File Offset: 0x0000A325
		public void SetSunLight(ref Vec3 color, ref Vec3 direction)
		{
			EngineApplicationInterface.IScene.SetSunLight(base.Pointer, color, direction);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0000C143 File Offset: 0x0000A343
		public void SetSunDirection(ref Vec3 direction)
		{
			EngineApplicationInterface.IScene.SetSunDirection(base.Pointer, direction);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0000C15B File Offset: 0x0000A35B
		public void SetSun(ref Vec3 color, float altitude, float angle, float intensity)
		{
			EngineApplicationInterface.IScene.SetSun(base.Pointer, color, altitude, angle, intensity);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0000C177 File Offset: 0x0000A377
		public void SetSunAngleAltitude(float angle, float altitude)
		{
			EngineApplicationInterface.IScene.SetSunAngleAltitude(base.Pointer, angle, altitude);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0000C18B File Offset: 0x0000A38B
		public void SetSunSize(float size)
		{
			EngineApplicationInterface.IScene.SetSunSize(base.Pointer, size);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0000C19E File Offset: 0x0000A39E
		public void SetSunShaftStrength(float strength)
		{
			EngineApplicationInterface.IScene.SetSunShaftStrength(base.Pointer, strength);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0000C1B1 File Offset: 0x0000A3B1
		public float GetRainDensity()
		{
			return EngineApplicationInterface.IScene.GetRainDensity(base.Pointer);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0000C1C3 File Offset: 0x0000A3C3
		public void SetRainDensity(float density)
		{
			EngineApplicationInterface.IScene.SetRainDensity(base.Pointer, density);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0000C1D6 File Offset: 0x0000A3D6
		public float GetSnowDensity()
		{
			return EngineApplicationInterface.IScene.GetSnowDensity(base.Pointer);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		public void SetSnowDensity(float density)
		{
			EngineApplicationInterface.IScene.SetSnowDensity(base.Pointer, density);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0000C1FB File Offset: 0x0000A3FB
		public void AddDecalInstance(Decal decal, string decalSetID, bool deletable)
		{
			EngineApplicationInterface.IScene.AddDecalInstance(base.Pointer, decal.Pointer, decalSetID, deletable);
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0000C215 File Offset: 0x0000A415
		public void RemoveDecalInstance(Decal decal, string decalSetID)
		{
			EngineApplicationInterface.IScene.RemoveDecalInstance(base.Pointer, decal.Pointer, decalSetID);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0000C22E File Offset: 0x0000A42E
		public void SetShadow(bool shadowEnabled)
		{
			EngineApplicationInterface.IScene.SetShadow(base.Pointer, shadowEnabled);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0000C241 File Offset: 0x0000A441
		public int AddPointLight(ref Vec3 position, float radius)
		{
			return EngineApplicationInterface.IScene.AddPointLight(base.Pointer, position, radius);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0000C25A File Offset: 0x0000A45A
		public int AddDirectionalLight(ref Vec3 position, ref Vec3 direction, float radius)
		{
			return EngineApplicationInterface.IScene.AddDirectionalLight(base.Pointer, position, direction, radius);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0000C279 File Offset: 0x0000A479
		public void SetLightPosition(int lightIndex, ref Vec3 position)
		{
			EngineApplicationInterface.IScene.SetLightPosition(base.Pointer, lightIndex, position);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0000C292 File Offset: 0x0000A492
		public void SetLightDiffuseColor(int lightIndex, ref Vec3 diffuseColor)
		{
			EngineApplicationInterface.IScene.SetLightDiffuseColor(base.Pointer, lightIndex, diffuseColor);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0000C2AB File Offset: 0x0000A4AB
		public void SetLightDirection(int lightIndex, ref Vec3 direction)
		{
			EngineApplicationInterface.IScene.SetLightDirection(base.Pointer, lightIndex, direction);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0000C2C4 File Offset: 0x0000A4C4
		public void SetMieScatterFocus(float strength)
		{
			EngineApplicationInterface.IScene.SetMieScatterFocus(base.Pointer, strength);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0000C2D7 File Offset: 0x0000A4D7
		public void SetMieScatterStrength(float strength)
		{
			EngineApplicationInterface.IScene.SetMieScatterStrength(base.Pointer, strength);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0000C2EA File Offset: 0x0000A4EA
		public void SetBrightpassThreshold(float threshold)
		{
			EngineApplicationInterface.IScene.SetBrightpassTreshold(base.Pointer, threshold);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0000C2FD File Offset: 0x0000A4FD
		public void SetLensDistortion(float amount)
		{
			EngineApplicationInterface.IScene.SetLensDistortion(base.Pointer, amount);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0000C310 File Offset: 0x0000A510
		public void SetHexagonVignetteAlpha(float amount)
		{
			EngineApplicationInterface.IScene.SetHexagonVignetteAlpha(base.Pointer, amount);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0000C323 File Offset: 0x0000A523
		public void SetMinExposure(float minExposure)
		{
			EngineApplicationInterface.IScene.SetMinExposure(base.Pointer, minExposure);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0000C336 File Offset: 0x0000A536
		public void SetMaxExposure(float maxExposure)
		{
			EngineApplicationInterface.IScene.SetMaxExposure(base.Pointer, maxExposure);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0000C349 File Offset: 0x0000A549
		public void SetTargetExposure(float targetExposure)
		{
			EngineApplicationInterface.IScene.SetTargetExposure(base.Pointer, targetExposure);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0000C35C File Offset: 0x0000A55C
		public void SetMiddleGray(float middleGray)
		{
			EngineApplicationInterface.IScene.SetMiddleGray(base.Pointer, middleGray);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0000C36F File Offset: 0x0000A56F
		public void SetBloomStrength(float bloomStrength)
		{
			EngineApplicationInterface.IScene.SetBloomStrength(base.Pointer, bloomStrength);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0000C382 File Offset: 0x0000A582
		public void SetBloomAmount(float bloomAmount)
		{
			EngineApplicationInterface.IScene.SetBloomAmount(base.Pointer, bloomAmount);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0000C395 File Offset: 0x0000A595
		public void SetGrainAmount(float grainAmount)
		{
			EngineApplicationInterface.IScene.SetGrainAmount(base.Pointer, grainAmount);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		public GameEntity AddItemEntity(ref MatrixFrame placementFrame, MetaMesh metaMesh)
		{
			return EngineApplicationInterface.IScene.AddItemEntity(base.Pointer, ref placementFrame, metaMesh.Pointer);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0000C3C1 File Offset: 0x0000A5C1
		public void RemoveEntity(GameEntity entity, int removeReason)
		{
			EngineApplicationInterface.IScene.RemoveEntity(base.Pointer, entity.Pointer, removeReason);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0000C3DA File Offset: 0x0000A5DA
		public void RemoveEntity(WeakGameEntity entity, int removeReason)
		{
			EngineApplicationInterface.IScene.RemoveEntity(base.Pointer, entity.Pointer, removeReason);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		public bool AttachEntity(GameEntity entity, bool showWarnings = false)
		{
			return EngineApplicationInterface.IScene.AttachEntity(base.Pointer, entity.Pointer, showWarnings);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0000C40D File Offset: 0x0000A60D
		public bool AttachEntity(WeakGameEntity entity, bool showWarnings = false)
		{
			return EngineApplicationInterface.IScene.AttachEntity(base.Pointer, entity.Pointer, showWarnings);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0000C427 File Offset: 0x0000A627
		public void AddEntityWithMesh(Mesh mesh, ref MatrixFrame frame)
		{
			EngineApplicationInterface.IScene.AddEntityWithMesh(base.Pointer, mesh.Pointer, ref frame);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0000C440 File Offset: 0x0000A640
		public void AddEntityWithMultiMesh(MetaMesh mesh, ref MatrixFrame frame)
		{
			EngineApplicationInterface.IScene.AddEntityWithMultiMesh(base.Pointer, mesh.Pointer, ref frame);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0000C459 File Offset: 0x0000A659
		public void Tick(float dt)
		{
			EngineApplicationInterface.IScene.Tick(base.Pointer, dt);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0000C46C File Offset: 0x0000A66C
		public void ClearAll()
		{
			EngineApplicationInterface.IScene.ClearAll(base.Pointer);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0000C480 File Offset: 0x0000A680
		public void SetDefaultLighting()
		{
			Vec3 vec = new Vec3(1.15f, 1.2f, 1.25f, -1f);
			Vec3 vec2 = new Vec3(1f, -1f, -1f, -1f);
			vec2.Normalize();
			this.SetSunLight(ref vec, ref vec2);
			this.SetShadow(false);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0000C4DC File Offset: 0x0000A6DC
		public bool CalculateEffectiveLighting()
		{
			return EngineApplicationInterface.IScene.CalculateEffectiveLighting(base.Pointer);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0000C4EE File Offset: 0x0000A6EE
		public bool GetPathDistanceBetweenPositions(ref WorldPosition point0, ref WorldPosition point1, float agentRadius, out float pathDistance)
		{
			pathDistance = 0f;
			return EngineApplicationInterface.IScene.GetPathDistanceBetweenPositions(base.Pointer, ref point0, ref point1, agentRadius, ref pathDistance);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0000C50D File Offset: 0x0000A70D
		public bool IsLineToPointClear(ref WorldPosition position, ref WorldPosition destination, float agentRadius)
		{
			return EngineApplicationInterface.IScene.IsLineToPointClear2(base.Pointer, position.GetNavMesh(), position.AsVec2, destination.AsVec2, agentRadius);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0000C532 File Offset: 0x0000A732
		public bool IsLineToPointClear(UIntPtr startingFace, Vec2 position, Vec2 destination, float agentRadius)
		{
			return EngineApplicationInterface.IScene.IsLineToPointClear2(base.Pointer, startingFace, position, destination, agentRadius);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0000C549 File Offset: 0x0000A749
		public bool IsLineToPointClear(int startingFace, Vec2 position, Vec2 destination, float agentRadius)
		{
			return EngineApplicationInterface.IScene.IsLineToPointClear(base.Pointer, startingFace, position, destination, agentRadius);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0000C560 File Offset: 0x0000A760
		public Vec2 GetLastPointOnNavigationMeshFromPositionToDestination(int startingFace, Vec2 position, Vec2 destination, int[] excludedFaceIds)
		{
			return EngineApplicationInterface.IScene.GetLastPointOnNavigationMeshFromPositionToDestination(base.Pointer, startingFace, position, destination, excludedFaceIds, (excludedFaceIds != null) ? excludedFaceIds.Length : 0);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0000C582 File Offset: 0x0000A782
		public Vec2 GetLastPositionOnNavMeshFaceForPointAndDirection(PathFaceRecord record, Vec2 position, Vec2 destination)
		{
			return EngineApplicationInterface.IScene.GetLastPositionOnNavMeshFaceForPointAndDirection(base.Pointer, record, position, destination);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0000C598 File Offset: 0x0000A798
		public Vec3 GetLastPointOnNavigationMeshFromWorldPositionToDestination(ref WorldPosition position, Vec2 destination)
		{
			return EngineApplicationInterface.IScene.GetLastPointOnNavigationMeshFromWorldPositionToDestination(base.Pointer, ref position, destination);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		public bool DoesPathExistBetweenFaces(int firstNavMeshFace, int secondNavMeshFace, bool ignoreDisabled)
		{
			return EngineApplicationInterface.IScene.DoesPathExistBetweenFaces(base.Pointer, firstNavMeshFace, secondNavMeshFace, ignoreDisabled);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0000C5C1 File Offset: 0x0000A7C1
		public bool GetHeightAtPoint(Vec2 point, BodyFlags excludeBodyFlags, ref float height)
		{
			return EngineApplicationInterface.IScene.GetHeightAtPoint(base.Pointer, point, excludeBodyFlags, ref height);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0000C5D6 File Offset: 0x0000A7D6
		public Vec3 GetNormalAt(Vec2 position)
		{
			return EngineApplicationInterface.IScene.GetNormalAt(base.Pointer, position);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0000C5EC File Offset: 0x0000A7EC
		public void GetEntities(ref List<GameEntity> entities)
		{
			NativeObjectArray nativeObjectArray = NativeObjectArray.Create();
			EngineApplicationInterface.IScene.GetEntities(base.Pointer, nativeObjectArray.Pointer);
			for (int i = 0; i < nativeObjectArray.Count; i++)
			{
				entities.Add(nativeObjectArray.GetElementAt(i) as GameEntity);
			}
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0000C63C File Offset: 0x0000A83C
		public void GetEntitiesAsWeak(ref List<WeakGameEntity> entities)
		{
			int entityCount = EngineApplicationInterface.IScene.GetEntityCount(base.Pointer);
			if (entityCount <= 0)
			{
				return;
			}
			UIntPtr[] array = new UIntPtr[entityCount];
			int entitiesAsWeak = EngineApplicationInterface.IScene.GetEntitiesAsWeak(base.Pointer, array, entityCount);
			for (int i = 0; i < entitiesAsWeak; i++)
			{
				entities.Add(new WeakGameEntity(array[i]));
			}
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0000C694 File Offset: 0x0000A894
		public void GetRootEntities(NativeObjectArray entities)
		{
			EngineApplicationInterface.IScene.GetRootEntities(this, entities);
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0000C6A2 File Offset: 0x0000A8A2
		public int RootEntityCount
		{
			get
			{
				return EngineApplicationInterface.IScene.GetRootEntityCount(base.Pointer);
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		public int SelectEntitiesInBoxWithScriptComponent<T>(ref Vec3 boundingBoxMin, ref Vec3 boundingBoxMax, WeakGameEntity[] entitiesOutput, UIntPtr[] entityIds, bool isFixedTick) where T : ScriptComponentBehavior
		{
			string name = typeof(T).Name;
			int num = EngineApplicationInterface.IScene.SelectEntitiesInBoxWithScriptComponent(base.Pointer, ref boundingBoxMin, ref boundingBoxMax, entityIds, entitiesOutput.Length, name, isFixedTick);
			for (int i = 0; i < num; i++)
			{
				entitiesOutput[i] = new WeakGameEntity(entityIds[i]);
			}
			return num;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0000C709 File Offset: 0x0000A909
		public int SelectEntitiesCollidedWith(ref Ray ray, Intersection[] intersectionsOutput, UIntPtr[] entityIds)
		{
			return EngineApplicationInterface.IScene.SelectEntitiesCollidedWith(base.Pointer, ref ray, entityIds, intersectionsOutput);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0000C71E File Offset: 0x0000A91E
		public bool RayCastExcludingTwoEntities(BodyFlags flags, in Ray ray, WeakGameEntity entity1, WeakGameEntity entity2)
		{
			return EngineApplicationInterface.IScene.RayCastExcludingTwoEntities(flags, base.Pointer, ray, entity1.Pointer, entity2.Pointer);
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0000C740 File Offset: 0x0000A940
		public int GenerateContactsWithCapsule(ref CapsuleData capsule, BodyFlags exclude_flags, bool isFixedTick, Intersection[] intersectionsOutput, WeakGameEntity[] gameEntities, UIntPtr[] entityPointers)
		{
			int num = EngineApplicationInterface.IScene.GenerateContactsWithCapsule(base.Pointer, ref capsule, exclude_flags, isFixedTick, intersectionsOutput, entityPointers);
			for (int i = 0; i < num; i++)
			{
				if (entityPointers[i] != UIntPtr.Zero)
				{
					gameEntities[i] = new WeakGameEntity(entityPointers[i]);
				}
				else
				{
					gameEntities[i] = WeakGameEntity.Invalid;
				}
			}
			return num;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0000C7A2 File Offset: 0x0000A9A2
		public int GenerateContactsWithCapsuleAgainstEntity(ref CapsuleData capsule, BodyFlags excludeFlags, WeakGameEntity entity, Intersection[] intersectionsOutput)
		{
			return EngineApplicationInterface.IScene.GenerateContactsWithCapsuleAgainstEntity(base.Pointer, ref capsule, excludeFlags, entity.Pointer, intersectionsOutput);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0000C7BF File Offset: 0x0000A9BF
		public void InvalidateTerrainPhysicsMaterials()
		{
			EngineApplicationInterface.IScene.InvalidateTerrainPhysicsMaterials(base.Pointer);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		public void Read(string sceneName)
		{
			SceneInitializationData sceneInitializationData = new SceneInitializationData(true);
			EngineApplicationInterface.IScene.Read(base.Pointer, sceneName, ref sceneInitializationData, "");
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0000C801 File Offset: 0x0000AA01
		public void Read(string sceneName, string moduleId, ref SceneInitializationData initData, string forcedAtmoName = "")
		{
			EngineApplicationInterface.IScene.ReadInModule(base.Pointer, sceneName, moduleId, ref initData, forcedAtmoName);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0000C818 File Offset: 0x0000AA18
		public void Read(string sceneName, ref SceneInitializationData initData, string forcedAtmoName = "")
		{
			EngineApplicationInterface.IScene.Read(base.Pointer, sceneName, ref initData, forcedAtmoName);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0000C830 File Offset: 0x0000AA30
		public MatrixFrame ReadAndCalculateInitialCamera()
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.IScene.ReadAndCalculateInitialCamera(base.Pointer, ref result);
			return result;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0000C858 File Offset: 0x0000AA58
		public void OptimizeScene(bool optimizeFlora = true, bool optimizeOro = false)
		{
			EngineApplicationInterface.IScene.OptimizeScene(base.Pointer, optimizeFlora, optimizeOro);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0000C86C File Offset: 0x0000AA6C
		public float GetTerrainHeight(Vec2 position, bool checkHoles = true)
		{
			return EngineApplicationInterface.IScene.GetTerrainHeight(base.Pointer, position, checkHoles);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0000C880 File Offset: 0x0000AA80
		public void CheckResources(bool checkInvisibleEntities)
		{
			EngineApplicationInterface.IScene.CheckResources(base.Pointer, checkInvisibleEntities);
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0000C893 File Offset: 0x0000AA93
		public void ForceLoadResources(bool checkInvisibleEntities)
		{
			EngineApplicationInterface.IScene.ForceLoadResources(base.Pointer, checkInvisibleEntities);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0000C8A6 File Offset: 0x0000AAA6
		public void SetDepthOfFieldParameters(float depthOfFieldFocusStart, float depthOfFieldFocusEnd, bool isVignetteOn)
		{
			EngineApplicationInterface.IScene.SetDofParams(base.Pointer, depthOfFieldFocusStart, depthOfFieldFocusEnd, isVignetteOn);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0000C8BB File Offset: 0x0000AABB
		public void SetDepthOfFieldFocus(float depthOfFieldFocus)
		{
			EngineApplicationInterface.IScene.SetDofFocus(base.Pointer, depthOfFieldFocus);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0000C8CE File Offset: 0x0000AACE
		public void ResetDepthOfFieldParams()
		{
			EngineApplicationInterface.IScene.SetDofFocus(base.Pointer, 0f);
			EngineApplicationInterface.IScene.SetDofParams(base.Pointer, 0f, 0f, true);
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0000C900 File Offset: 0x0000AB00
		public bool HasTerrainHeightmap
		{
			get
			{
				return EngineApplicationInterface.IScene.HasTerrainHeightmap(base.Pointer);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0000C912 File Offset: 0x0000AB12
		public bool ContainsTerrain
		{
			get
			{
				return EngineApplicationInterface.IScene.ContainsTerrain(base.Pointer);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0000C937 File Offset: 0x0000AB37
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x0000C924 File Offset: 0x0000AB24
		public float TimeOfDay
		{
			get
			{
				return EngineApplicationInterface.IScene.GetTimeOfDay(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IScene.SetTimeOfDay(base.Pointer, value);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0000C94C File Offset: 0x0000AB4C
		public bool IsDayTime
		{
			get
			{
				int num = MathF.Floor(this.TimeOfDay);
				return num >= 2 && num < 22;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0000C970 File Offset: 0x0000AB70
		public bool IsAtmosphereIndoor
		{
			get
			{
				return EngineApplicationInterface.IScene.IsAtmosphereIndoor(base.Pointer);
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0000C982 File Offset: 0x0000AB82
		public void PreloadForRendering()
		{
			EngineApplicationInterface.IScene.PreloadForRendering(base.Pointer);
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0000C994 File Offset: 0x0000AB94
		public Vec3 LastFinalRenderCameraPosition
		{
			get
			{
				return EngineApplicationInterface.IScene.GetLastFinalRenderCameraPosition(base.Pointer);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		public MatrixFrame LastFinalRenderCameraFrame
		{
			get
			{
				MatrixFrame result = default(MatrixFrame);
				EngineApplicationInterface.IScene.GetLastFinalRenderCameraFrame(base.Pointer, ref result);
				return result;
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public void SetColorGradeBlend(string texture1, string texture2, float alpha)
		{
			EngineApplicationInterface.IScene.SetColorGradeBlend(base.Pointer, texture1, texture2, alpha);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0000C9E5 File Offset: 0x0000ABE5
		public float GetGroundHeightAtPosition(Vec3 position, BodyFlags excludeFlags = BodyFlags.CommonCollisionExcludeFlags)
		{
			return EngineApplicationInterface.IScene.GetGroundHeightAtPosition(base.Pointer, position, (uint)excludeFlags);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0000C9F9 File Offset: 0x0000ABF9
		public float GetGroundHeightAndBodyFlagsAtPosition(Vec3 position, out BodyFlags contactPointFlags, BodyFlags excludeFlags = BodyFlags.CommonCollisionExcludeFlags)
		{
			return EngineApplicationInterface.IScene.GetGroundHeightAndBodyFlagsAtPosition(base.Pointer, position, out contactPointFlags, excludeFlags);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0000CA0E File Offset: 0x0000AC0E
		public float GetGroundHeightAtPosition(Vec3 position, out Vec3 normal, BodyFlags excludeFlags = BodyFlags.CommonCollisionExcludeFlags)
		{
			normal = Vec3.Invalid;
			return EngineApplicationInterface.IScene.GetGroundHeightAtPosition(base.Pointer, position, (uint)excludeFlags);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0000CA2D File Offset: 0x0000AC2D
		public void PauseSceneSounds()
		{
			EngineApplicationInterface.IScene.PauseSceneSounds(base.Pointer);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0000CA3F File Offset: 0x0000AC3F
		public void ResumeSceneSounds()
		{
			EngineApplicationInterface.IScene.ResumeSceneSounds(base.Pointer);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0000CA51 File Offset: 0x0000AC51
		public void FinishSceneSounds()
		{
			EngineApplicationInterface.IScene.FinishSceneSounds(base.Pointer);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0000CA64 File Offset: 0x0000AC64
		public bool BoxCastOnlyForCamera(Vec3[] boxPoints, in Vec3 centerPoint, bool castSupportRay, in Vec3 supportRaycastPoint, in Vec3 dir, float distance, WeakGameEntity ignoredEntity, out float collisionDistance, out Vec3 closestPoint, out WeakGameEntity collidedEntity, BodyFlags excludedBodyFlags = BodyFlags.Disabled | BodyFlags.Dynamic | BodyFlags.Ladder | BodyFlags.OnlyCollideWithRaycast | BodyFlags.AILimiter | BodyFlags.Barrier | BodyFlags.Barrier3D | BodyFlags.Ragdoll | BodyFlags.RagdollLimiter | BodyFlags.DroppedItem | BodyFlags.DoNotCollideWithRaycast | BodyFlags.DontCollideWithCamera | BodyFlags.WaterBody | BodyFlags.AgentOnly | BodyFlags.MissileOnly | BodyFlags.StealthBox)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			bool flag = castSupportRay && EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrainIgnoreEntity(base.Pointer, supportRaycastPoint, centerPoint, 0f, ref collisionDistance, ref closestPoint, ref zero, excludedBodyFlags, ignoredEntity.Pointer);
			if (!flag)
			{
				flag = EngineApplicationInterface.IScene.BoxCastOnlyForCamera(base.Pointer, boxPoints, centerPoint, dir, distance, ignoredEntity.Pointer, ref collisionDistance, ref closestPoint, ref zero, excludedBodyFlags);
			}
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new WeakGameEntity(zero);
			}
			else
			{
				collidedEntity = WeakGameEntity.Invalid;
			}
			return flag;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0000CB10 File Offset: 0x0000AD10
		public bool BoxCast(Vec3 boxMin, Vec3 boxMax, bool castSupportRay, Vec3 supportRaycastPoint, Vec3 dir, float distance, out float collisionDistance, out Vec3 closestPoint, out WeakGameEntity collidedEntity, BodyFlags excludedBodyFlags = BodyFlags.CameraCollisionRayCastExludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			Vec3 vec = (boxMin + boxMax) * 0.5f;
			bool flag = castSupportRay && EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrain(base.Pointer, supportRaycastPoint, vec, 0f, ref collisionDistance, ref closestPoint, ref zero, excludedBodyFlags, false);
			if (!flag)
			{
				flag = EngineApplicationInterface.IScene.BoxCast(base.Pointer, ref boxMin, ref boxMax, ref dir, distance, ref collisionDistance, ref closestPoint, ref zero, excludedBodyFlags);
			}
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new WeakGameEntity(zero);
			}
			else
			{
				collidedEntity = WeakGameEntity.Invalid;
			}
			return flag;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
		public bool RayCastForClosestEntityOrTerrain(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out Vec3 closestPoint, out WeakGameEntity collidedEntity, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			bool flag = EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrain(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref closestPoint, ref zero, excludeBodyFlags, false);
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new WeakGameEntity(zero);
				return flag;
			}
			collidedEntity = WeakGameEntity.Invalid;
			return flag;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0000CC34 File Offset: 0x0000AE34
		public bool RayCastForClosestEntityOrTerrainFixedPhysics(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out Vec3 closestPoint, out WeakGameEntity collidedEntity, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			bool flag = EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrain(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref closestPoint, ref zero, excludeBodyFlags, true);
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new WeakGameEntity(zero);
				return flag;
			}
			collidedEntity = WeakGameEntity.Invalid;
			return flag;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
		public bool FocusRayCastForFixedPhysics(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out Vec3 closestPoint, out WeakGameEntity collidedEntity, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			bool flag = EngineApplicationInterface.IScene.FocusRayCastForFixedPhysics(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref closestPoint, ref zero, excludeBodyFlags, true);
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new WeakGameEntity(zero);
				return flag;
			}
			collidedEntity = WeakGameEntity.Invalid;
			return flag;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0000CD14 File Offset: 0x0000AF14
		public bool RayCastForClosestEntityOrTerrain(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out WeakGameEntity collidedEntity, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			Vec3 vec;
			return this.RayCastForClosestEntityOrTerrain(sourcePoint, targetPoint, out collisionDistance, out vec, out collidedEntity, rayThickness, excludeBodyFlags);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0000CD34 File Offset: 0x0000AF34
		public bool RayCastForClosestEntityOrTerrainFixedPhysics(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out WeakGameEntity collidedEntity, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			Vec3 vec;
			return this.RayCastForClosestEntityOrTerrainFixedPhysics(sourcePoint, targetPoint, out collisionDistance, out vec, out collidedEntity, rayThickness, excludeBodyFlags);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0000CD54 File Offset: 0x0000AF54
		public bool RayCastForRamming(in Vec3 sourcePoint, in Vec3 targetPoint, WeakGameEntity ignoredEntity, float rayThickness, out float collisionDistance, out Vec3 intersectionPoint, out WeakGameEntity collidedEntity, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags, BodyFlags includeBodyFlags = BodyFlags.None)
		{
			collisionDistance = float.NaN;
			intersectionPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			bool flag = EngineApplicationInterface.IScene.RayCastForRamming(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref intersectionPoint, ref zero, excludeBodyFlags, includeBodyFlags, ignoredEntity.Pointer);
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new WeakGameEntity(zero);
				return flag;
			}
			collidedEntity = WeakGameEntity.Invalid;
			return flag;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		public bool RayCastForClosestEntityOrTerrainIgnoreEntity(in Vec3 sourcePoint, in Vec3 targetPoint, WeakGameEntity ignoredEntity, out float collisionDistance, out GameEntity collidedEntity, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			Vec3 invalid = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			collisionDistance = float.NaN;
			bool flag = EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrainIgnoreEntity(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref invalid, ref zero, excludeBodyFlags, ignoredEntity.Pointer);
			if (flag && zero != UIntPtr.Zero)
			{
				collidedEntity = new GameEntity(zero);
				return flag;
			}
			collidedEntity = null;
			return flag;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0000CE30 File Offset: 0x0000B030
		public bool RayCastForClosestEntityOrTerrain(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out Vec3 closestPoint, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			return EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrain(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref closestPoint, ref zero, excludeBodyFlags, false);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0000CE74 File Offset: 0x0000B074
		public bool RayCastForClosestEntityOrTerrainFixedPhysics(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, out Vec3 closestPoint, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			collisionDistance = float.NaN;
			closestPoint = Vec3.Invalid;
			UIntPtr zero = UIntPtr.Zero;
			return EngineApplicationInterface.IScene.RayCastForClosestEntityOrTerrain(base.Pointer, sourcePoint, targetPoint, rayThickness, ref collisionDistance, ref closestPoint, ref zero, excludeBodyFlags, true);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0000CEB8 File Offset: 0x0000B0B8
		public bool RayCastForClosestEntityOrTerrainFixedPhysics(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			Vec3 vec;
			return this.RayCastForClosestEntityOrTerrainFixedPhysics(sourcePoint, targetPoint, out collisionDistance, out vec, rayThickness, excludeBodyFlags);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0000CED4 File Offset: 0x0000B0D4
		public bool RayCastForClosestEntityOrTerrain(Vec3 sourcePoint, Vec3 targetPoint, out float collisionDistance, float rayThickness = 0.01f, BodyFlags excludeBodyFlags = BodyFlags.CommonFocusRayCastExcludeFlags)
		{
			Vec3 vec;
			return this.RayCastForClosestEntityOrTerrain(sourcePoint, targetPoint, out collisionDistance, out vec, rayThickness, excludeBodyFlags);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		public void ImportNavigationMeshPrefab(string navMeshPrefabName, int navMeshGroupShift)
		{
			EngineApplicationInterface.IScene.LoadNavMeshPrefab(base.Pointer, navMeshPrefabName, navMeshGroupShift);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0000CF04 File Offset: 0x0000B104
		public void ImportNavigationMeshPrefabWithFrame(string navMeshPrefabName, MatrixFrame frame)
		{
			EngineApplicationInterface.IScene.LoadNavMeshPrefabWithFrame(base.Pointer, navMeshPrefabName, frame);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0000CF18 File Offset: 0x0000B118
		public void SaveNavMeshPrefabWithFrame(string navMeshPrefabName, MatrixFrame frame)
		{
			EngineApplicationInterface.IScene.SaveNavMeshPrefabWithFrame(base.Pointer, navMeshPrefabName, frame);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0000CF2C File Offset: 0x0000B12C
		public void SetNavMeshRegionMap(bool[] regionMap)
		{
			EngineApplicationInterface.IScene.SetNavMeshRegionMap(base.Pointer, regionMap, regionMap.Length);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0000CF42 File Offset: 0x0000B142
		public void MarkFacesWithIdAsLadder(int faceGroupId, bool isLadder)
		{
			EngineApplicationInterface.IScene.MarkFacesWithIdAsLadder(base.Pointer, faceGroupId, isLadder);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0000CF56 File Offset: 0x0000B156
		public int SetAbilityOfFacesWithId(int faceGroupId, bool isEnabled)
		{
			return EngineApplicationInterface.IScene.SetAbilityOfFacesWithId(base.Pointer, faceGroupId, isEnabled);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0000CF6A File Offset: 0x0000B16A
		public void SetBlockerDirectionForFacesWithId(int faceGroupId, float rotation)
		{
			EngineApplicationInterface.IScene.SetBlockerDirectionForFacesWithId(base.Pointer, faceGroupId, rotation);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0000CF7E File Offset: 0x0000B17E
		public bool SetAbilityOfFaceWithIndex(int faceIndex, bool isEnabled, bool updateIslandIndices)
		{
			return EngineApplicationInterface.IScene.SetAbilityOfFaceWithIndex(base.Pointer, faceIndex, isEnabled, updateIslandIndices);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0000CF93 File Offset: 0x0000B193
		public bool SwapFaceConnectionsWithID(int hubFaceGroupID, int toBeSeparatedFaceGroupId, int toBeMergedFaceGroupId, bool canFail)
		{
			return EngineApplicationInterface.IScene.SwapFaceConnectionsWithId(base.Pointer, hubFaceGroupID, toBeSeparatedFaceGroupId, toBeMergedFaceGroupId, canFail);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0000CFAA File Offset: 0x0000B1AA
		public void MergeFacesWithId(int faceGroupId0, int faceGroupId1, int newFaceGroupId)
		{
			EngineApplicationInterface.IScene.MergeFacesWithId(base.Pointer, faceGroupId0, faceGroupId1, newFaceGroupId);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0000CFBF File Offset: 0x0000B1BF
		public void SeparateFacesWithId(int faceGroupId0, int faceGroupId1)
		{
			EngineApplicationInterface.IScene.SeparateFacesWithId(base.Pointer, faceGroupId0, faceGroupId1);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0000CFD3 File Offset: 0x0000B1D3
		public bool IsAnyFaceWithId(int faceGroupId)
		{
			return EngineApplicationInterface.IScene.IsAnyFaceWithId(base.Pointer, faceGroupId);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		public UIntPtr GetNavigationMeshForPosition(in Vec3 position)
		{
			int num;
			return this.GetNavigationMeshForPosition(position, out num, 1.5f, false);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0000D004 File Offset: 0x0000B204
		public UIntPtr GetNearestNavigationMeshForPosition(in Vec3 position, float heightDifferenceLimit, bool excludeDynamicNavigationMeshes)
		{
			return EngineApplicationInterface.IScene.GetNearestNavigationMeshForPosition(base.Pointer, position, heightDifferenceLimit, excludeDynamicNavigationMeshes);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0000D019 File Offset: 0x0000B219
		public UIntPtr GetNavigationMeshForPosition(in Vec3 position, out int faceGroupId, float heightDifferenceLimit, bool excludeDynamicNavigationMeshes)
		{
			faceGroupId = int.MinValue;
			return EngineApplicationInterface.IScene.GetNavigationMeshForPosition(base.Pointer, position, ref faceGroupId, heightDifferenceLimit, excludeDynamicNavigationMeshes);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0000D037 File Offset: 0x0000B237
		public bool DoesPathExistBetweenPositions(WorldPosition position, WorldPosition destination)
		{
			return EngineApplicationInterface.IScene.DoesPathExistBetweenPositions(base.Pointer, position, destination);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0000D04B File Offset: 0x0000B24B
		public void SetLandscapeRainMaskData(byte[] data)
		{
			EngineApplicationInterface.IScene.SetLandscapeRainMaskData(base.Pointer, data);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0000D05E File Offset: 0x0000B25E
		public void EnsurePostfxSystem()
		{
			EngineApplicationInterface.IScene.EnsurePostfxSystem(base.Pointer);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0000D070 File Offset: 0x0000B270
		public void SetBloom(bool mode)
		{
			EngineApplicationInterface.IScene.SetBloom(base.Pointer, mode);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0000D083 File Offset: 0x0000B283
		public void SetDofMode(bool mode)
		{
			EngineApplicationInterface.IScene.SetDofMode(base.Pointer, mode);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0000D096 File Offset: 0x0000B296
		public void SetOcclusionMode(bool mode)
		{
			EngineApplicationInterface.IScene.SetOcclusionMode(base.Pointer, mode);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0000D0A9 File Offset: 0x0000B2A9
		public void SetExternalInjectionTexture(Texture texture)
		{
			EngineApplicationInterface.IScene.SetExternalInjectionTexture(base.Pointer, texture.Pointer);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0000D0C1 File Offset: 0x0000B2C1
		public void SetSunshaftMode(bool mode)
		{
			EngineApplicationInterface.IScene.SetSunshaftMode(base.Pointer, mode);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0000D0D4 File Offset: 0x0000B2D4
		public Vec3 GetSunDirection()
		{
			return EngineApplicationInterface.IScene.GetSunDirection(base.Pointer);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0000D0E6 File Offset: 0x0000B2E6
		public float GetNorthAngle()
		{
			return EngineApplicationInterface.IScene.GetNorthAngle(base.Pointer);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0000D0F8 File Offset: 0x0000B2F8
		public float GetNorthRotation()
		{
			float northAngle = this.GetNorthAngle();
			return 0.017453292f * -northAngle;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0000D114 File Offset: 0x0000B314
		public bool GetTerrainMinMaxHeight(out float minHeight, out float maxHeight)
		{
			minHeight = 0f;
			maxHeight = 0f;
			return EngineApplicationInterface.IScene.GetTerrainMinMaxHeight(this, ref minHeight, ref maxHeight);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0000D131 File Offset: 0x0000B331
		public void GetPhysicsMinMax(ref Vec3 min_max)
		{
			EngineApplicationInterface.IScene.GetPhysicsMinMax(base.Pointer, ref min_max);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0000D144 File Offset: 0x0000B344
		public bool IsEditorScene()
		{
			return EngineApplicationInterface.IScene.IsEditorScene(base.Pointer);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0000D156 File Offset: 0x0000B356
		public void SetMotionBlurMode(bool mode)
		{
			EngineApplicationInterface.IScene.SetMotionBlurMode(base.Pointer, mode);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0000D169 File Offset: 0x0000B369
		public void SetAntialiasingMode(bool mode)
		{
			EngineApplicationInterface.IScene.SetAntialiasingMode(base.Pointer, mode);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0000D17C File Offset: 0x0000B37C
		public void SetDLSSMode(bool mode)
		{
			EngineApplicationInterface.IScene.SetDLSSMode(base.Pointer, mode);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0000D18F File Offset: 0x0000B38F
		public IEnumerable<WeakGameEntity> FindWeakEntitiesWithTag(string tag)
		{
			return WeakGameEntity.GetEntitiesWithTag(this, tag);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0000D198 File Offset: 0x0000B398
		public WeakGameEntity FindWeakEntityWithTag(string tag)
		{
			return WeakGameEntity.GetFirstEntityWithTag(this, tag);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0000D1A1 File Offset: 0x0000B3A1
		public IEnumerable<GameEntity> FindEntitiesWithTag(string tag)
		{
			return GameEntity.GetEntitiesWithTag(this, tag);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0000D1AA File Offset: 0x0000B3AA
		public GameEntity FindEntityWithTag(string tag)
		{
			return GameEntity.GetFirstEntityWithTag(this, tag);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0000D1B3 File Offset: 0x0000B3B3
		public GameEntity FindEntityWithName(string name)
		{
			return GameEntity.GetFirstEntityWithName(this, name);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		public IEnumerable<WeakGameEntity> FindWeakEntitiesWithTagExpression(string expression)
		{
			return WeakGameEntity.GetEntitiesWithTagExpression(this, expression);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public IEnumerable<GameEntity> FindEntitiesWithTagExpression(string expression)
		{
			return GameEntity.GetEntitiesWithTagExpression(this, expression);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0000D1CE File Offset: 0x0000B3CE
		public int GetSoftBoundaryVertexCount()
		{
			return EngineApplicationInterface.IScene.GetSoftBoundaryVertexCount(base.Pointer);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		public int GetHardBoundaryVertexCount()
		{
			return EngineApplicationInterface.IScene.GetHardBoundaryVertexCount(base.Pointer);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0000D1F2 File Offset: 0x0000B3F2
		public Vec2 GetSoftBoundaryVertex(int index)
		{
			return EngineApplicationInterface.IScene.GetSoftBoundaryVertex(base.Pointer, index);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0000D205 File Offset: 0x0000B405
		public Vec2 GetHardBoundaryVertex(int index)
		{
			return EngineApplicationInterface.IScene.GetHardBoundaryVertex(base.Pointer, index);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0000D218 File Offset: 0x0000B418
		public Path GetPathWithName(string name)
		{
			return EngineApplicationInterface.IScene.GetPathWithName(base.Pointer, name);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0000D22B File Offset: 0x0000B42B
		public void DeletePathWithName(string name)
		{
			EngineApplicationInterface.IScene.DeletePathWithName(base.Pointer, name);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0000D23E File Offset: 0x0000B43E
		public void AddPath(string name)
		{
			EngineApplicationInterface.IScene.AddPath(base.Pointer, name);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0000D251 File Offset: 0x0000B451
		public void AddPathPoint(string name, MatrixFrame frame)
		{
			EngineApplicationInterface.IScene.AddPathPoint(base.Pointer, name, ref frame);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0000D266 File Offset: 0x0000B466
		public void GetBoundingBox(out Vec3 min, out Vec3 max)
		{
			min = Vec3.Invalid;
			max = Vec3.Invalid;
			EngineApplicationInterface.IScene.GetBoundingBox(base.Pointer, ref min, ref max);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0000D290 File Offset: 0x0000B490
		public void GetSceneLimits(out Vec3 min, out Vec3 max)
		{
			min = Vec3.Invalid;
			max = Vec3.Invalid;
			EngineApplicationInterface.IScene.GetSceneLimits(base.Pointer, ref min, ref max);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0000D2BA File Offset: 0x0000B4BA
		public void SetName(string name)
		{
			EngineApplicationInterface.IScene.SetName(base.Pointer, name);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0000D2CD File Offset: 0x0000B4CD
		public string GetName()
		{
			return EngineApplicationInterface.IScene.GetName(base.Pointer);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0000D2DF File Offset: 0x0000B4DF
		public string GetModulePath()
		{
			return EngineApplicationInterface.IScene.GetModulePath(base.Pointer);
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0000D2F1 File Offset: 0x0000B4F1
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x0000D303 File Offset: 0x0000B503
		public float TimeSpeed
		{
			get
			{
				return EngineApplicationInterface.IScene.GetTimeSpeed(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IScene.SetTimeSpeed(base.Pointer, value);
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0000D316 File Offset: 0x0000B516
		public void SetOwnerThread()
		{
			EngineApplicationInterface.IScene.SetOwnerThread(base.Pointer);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0000D328 File Offset: 0x0000B528
		public Path[] GetPathsWithNamePrefix(string prefix)
		{
			int numberOfPathsWithNamePrefix = EngineApplicationInterface.IScene.GetNumberOfPathsWithNamePrefix(base.Pointer, prefix);
			UIntPtr[] array = new UIntPtr[numberOfPathsWithNamePrefix];
			EngineApplicationInterface.IScene.GetPathsWithNamePrefix(base.Pointer, array, prefix);
			Path[] array2 = new Path[numberOfPathsWithNamePrefix];
			for (int i = 0; i < numberOfPathsWithNamePrefix; i++)
			{
				UIntPtr pointer = array[i];
				array2[i] = new Path(pointer);
			}
			return array2;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0000D383 File Offset: 0x0000B583
		public void SetUseConstantTime(bool value)
		{
			EngineApplicationInterface.IScene.SetUseConstantTime(base.Pointer, value);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0000D396 File Offset: 0x0000B596
		public bool CheckPointCanSeePoint(Vec3 source, Vec3 target, float? distanceToCheck = null)
		{
			if (distanceToCheck == null)
			{
				distanceToCheck = new float?(source.Distance(target));
			}
			return EngineApplicationInterface.IScene.CheckPointCanSeePoint(base.Pointer, source, target, distanceToCheck.Value);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0000D3C9 File Offset: 0x0000B5C9
		public void SetPlaySoundEventsAfterReadyToRender(bool value)
		{
			EngineApplicationInterface.IScene.SetPlaySoundEventsAfterReadyToRender(base.Pointer, value);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0000D3DC File Offset: 0x0000B5DC
		public void DisableStaticShadows(bool value)
		{
			EngineApplicationInterface.IScene.DisableStaticShadows(base.Pointer, value);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0000D3EF File Offset: 0x0000B5EF
		public Mesh GetSkyboxMesh()
		{
			return EngineApplicationInterface.IScene.GetSkyboxMesh(base.Pointer);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0000D401 File Offset: 0x0000B601
		public void SetAtmosphereWithName(string name)
		{
			EngineApplicationInterface.IScene.SetAtmosphereWithName(base.Pointer, name);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0000D414 File Offset: 0x0000B614
		public void FillEntityWithHardBorderPhysicsBarrier(GameEntity entity)
		{
			EngineApplicationInterface.IScene.FillEntityWithHardBorderPhysicsBarrier(base.Pointer, entity.Pointer);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0000D42C File Offset: 0x0000B62C
		public void ClearDecals()
		{
			EngineApplicationInterface.IScene.ClearDecals(base.Pointer);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0000D43E File Offset: 0x0000B63E
		public void ClearRuntimeDecals()
		{
			EngineApplicationInterface.IScene.ClearRuntimeDecals(base.Pointer);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0000D450 File Offset: 0x0000B650
		public void SetPhotoAtmosphereViaTod(float tod, bool withStorm)
		{
			EngineApplicationInterface.IScene.SetPhotoAtmosphereViaTod(base.Pointer, tod, withStorm);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0000D464 File Offset: 0x0000B664
		public bool IsPositionOnADynamicNavMesh(Vec3 position)
		{
			return EngineApplicationInterface.IScene.IsPositionOnADynamicNavMesh(base.Pointer, position);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0000D477 File Offset: 0x0000B677
		public void WaitWaterRendererCPUSimulation()
		{
			EngineApplicationInterface.IScene.WaitWaterRendererCPUSimulation(base.Pointer);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0000D489 File Offset: 0x0000B689
		public void EnableInclusiveAsyncPhysx()
		{
			EngineApplicationInterface.IScene.EnableInclusiveAsyncPhysx(base.Pointer);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0000D49B File Offset: 0x0000B69B
		public void EnsureWaterWakeRenderer()
		{
			EngineApplicationInterface.IScene.EnsureWaterWakeRenderer(base.Pointer);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0000D4AD File Offset: 0x0000B6AD
		public void DeleteWaterWakeRenderer()
		{
			EngineApplicationInterface.IScene.DeleteWaterWakeRenderer(base.Pointer);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0000D4BF File Offset: 0x0000B6BF
		public bool SceneHadWaterWakeRenderer()
		{
			return EngineApplicationInterface.IScene.SceneHadWaterWakeRenderer(base.Pointer);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0000D4D1 File Offset: 0x0000B6D1
		public void SetWaterWakeWorldSize(float worldSize, float eraseFactor)
		{
			EngineApplicationInterface.IScene.SetWaterWakeWorldSize(base.Pointer, worldSize, eraseFactor);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0000D4E5 File Offset: 0x0000B6E5
		public void SetWaterWakeCameraOffset(float cameraOffset)
		{
			EngineApplicationInterface.IScene.SetWaterWakeCameraOffset(base.Pointer, cameraOffset);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		public void TickWake(float dt)
		{
			EngineApplicationInterface.IScene.TickWake(base.Pointer, dt);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0000D50B File Offset: 0x0000B70B
		public void SetDoNotAddEntitiesToTickList(bool value)
		{
			EngineApplicationInterface.IScene.SetDoNotAddEntitiesToTickList(base.Pointer, value);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0000D51E File Offset: 0x0000B71E
		public void SetDontLoadInvisibleEntities(bool value)
		{
			EngineApplicationInterface.IScene.SetDontLoadInvisibleEntities(base.Pointer, value);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0000D531 File Offset: 0x0000B731
		public void SetUsesDeleteLaterSystem(bool value)
		{
			EngineApplicationInterface.IScene.SetUsesDeleteLaterSystem(base.Pointer, value);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0000D544 File Offset: 0x0000B744
		public void HandleCurrentFrameTickEntities()
		{
			EngineApplicationInterface.IScene.HandleCurrentFrameTickEntities(base.Pointer);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0000D556 File Offset: 0x0000B756
		public void ClearCurrentFrameTickEntities()
		{
			EngineApplicationInterface.IScene.ClearCurrentFrameTickEntities(base.Pointer);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0000D568 File Offset: 0x0000B768
		public void SetUseAdvancedWaterRendering(bool value)
		{
			EngineApplicationInterface.IScene.SetUseAdvancedWaterRendering(base.Pointer, value);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0000D57B File Offset: 0x0000B77B
		public Vec2 FindClosestExitPositionForPositionOnABoundaryFace(Vec3 position, UIntPtr boundaryFacePointer)
		{
			return EngineApplicationInterface.IScene.FindClosestExitPositionForPositionOnABoundaryFace(base.Pointer, position, boundaryFacePointer);
		}

		// Token: 0x040001AB RID: 427
		public static float MaximumWindSpeed = 30f;

		// Token: 0x040001AC RID: 428
		public const float AutoClimbHeight = 1.5f;

		// Token: 0x040001AD RID: 429
		public const float NavMeshHeightLimit = 1.5f;

		// Token: 0x040001AE RID: 430
		public const int SunRise = 2;

		// Token: 0x040001AF RID: 431
		public const int SunSet = 22;

		// Token: 0x040001B0 RID: 432
		public static readonly TWSharedMutex PhysicsAndRayCastLock = new TWSharedMutex();
	}
}
