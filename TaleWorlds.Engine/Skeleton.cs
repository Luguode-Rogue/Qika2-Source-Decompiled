using System;
using System.Collections.Generic;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200008C RID: 140
	[EngineClass("rglSkeleton")]
	public sealed class Skeleton : NativeObject
	{
		// Token: 0x06000C71 RID: 3185 RVA: 0x0000DF08 File Offset: 0x0000C108
		internal Skeleton(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0000DF17 File Offset: 0x0000C117
		public static Skeleton CreateFromModel(string modelName)
		{
			return EngineApplicationInterface.ISkeleton.CreateFromModel(modelName);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0000DF24 File Offset: 0x0000C124
		public static Skeleton CreateFromModelWithNullAnimTree(GameEntity entity, string modelName, float boneScale = 1f)
		{
			return EngineApplicationInterface.ISkeleton.CreateFromModelWithNullAnimTree(entity.Pointer, modelName, boneScale);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0000DF38 File Offset: 0x0000C138
		public bool IsValid
		{
			get
			{
				return base.Pointer != UIntPtr.Zero;
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0000DF4A File Offset: 0x0000C14A
		public string GetName()
		{
			return EngineApplicationInterface.ISkeleton.GetName(this);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0000DF57 File Offset: 0x0000C157
		public string GetBoneName(sbyte boneIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetBoneName(this, boneIndex);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0000DF65 File Offset: 0x0000C165
		public sbyte GetBoneChildAtIndex(sbyte boneIndex, sbyte childIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetBoneChildAtIndex(this, boneIndex, childIndex);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0000DF74 File Offset: 0x0000C174
		public sbyte GetBoneChildCount(sbyte boneIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetBoneChildCount(this, boneIndex);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0000DF82 File Offset: 0x0000C182
		public sbyte GetParentBoneIndex(sbyte boneIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetParentBoneIndex(this, boneIndex);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0000DF90 File Offset: 0x0000C190
		public void AddMeshToBone(UIntPtr mesh, sbyte boneIndex)
		{
			EngineApplicationInterface.ISkeleton.AddMeshToBone(base.Pointer, mesh, boneIndex);
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		public void Freeze(bool p)
		{
			EngineApplicationInterface.ISkeleton.Freeze(base.Pointer, p);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0000DFB7 File Offset: 0x0000C1B7
		public bool IsFrozen()
		{
			return EngineApplicationInterface.ISkeleton.IsFrozen(base.Pointer);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0000DFC9 File Offset: 0x0000C1C9
		public void SetBoneLocalFrame(sbyte boneIndex, MatrixFrame localFrame)
		{
			EngineApplicationInterface.ISkeleton.SetBoneLocalFrame(base.Pointer, boneIndex, ref localFrame);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0000DFDE File Offset: 0x0000C1DE
		public sbyte GetBoneCount()
		{
			return EngineApplicationInterface.ISkeleton.GetBoneCount(base.Pointer);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		public void GetBoneBody(sbyte boneIndex, ref CapsuleData data)
		{
			EngineApplicationInterface.ISkeleton.GetBoneBody(base.Pointer, boneIndex, ref data);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0000E004 File Offset: 0x0000C204
		public static bool SkeletonModelExist(string skeletonModelName)
		{
			return EngineApplicationInterface.ISkeleton.SkeletonModelExist(skeletonModelName);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0000E011 File Offset: 0x0000C211
		public void ForceUpdateBoneFrames()
		{
			EngineApplicationInterface.ISkeleton.ForceUpdateBoneFrames(base.Pointer);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0000E024 File Offset: 0x0000C224
		public MatrixFrame GetBoneEntitialFrameWithIndex(sbyte boneIndex)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneEntitialFrameWithIndex(base.Pointer, boneIndex, ref result);
			return result;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0000E050 File Offset: 0x0000C250
		public MatrixFrame GetBoneEntitialFrameWithName(string boneName)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneEntitialFrameWithName(base.Pointer, boneName, ref result);
			return result;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0000E079 File Offset: 0x0000C279
		public RagdollState GetCurrentRagdollState()
		{
			return EngineApplicationInterface.ISkeleton.GetCurrentRagdollState(base.Pointer);
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0000E08B File Offset: 0x0000C28B
		public void ActivateRagdoll()
		{
			EngineApplicationInterface.ISkeleton.ActivateRagdoll(base.Pointer);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0000E09D File Offset: 0x0000C29D
		public sbyte GetSkeletonBoneMapping(sbyte boneIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetSkeletonBoneMapping(base.Pointer, boneIndex);
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0000E0B0 File Offset: 0x0000C2B0
		public void AddMesh(Mesh mesh)
		{
			EngineApplicationInterface.ISkeleton.AddMesh(base.Pointer, mesh.Pointer);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		public void ClearComponents()
		{
			EngineApplicationInterface.ISkeleton.ClearComponents(base.Pointer);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0000E0DA File Offset: 0x0000C2DA
		public void AddComponent(GameEntityComponent component)
		{
			EngineApplicationInterface.ISkeleton.AddComponent(base.Pointer, component.Pointer);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0000E0F2 File Offset: 0x0000C2F2
		public bool HasComponent(GameEntityComponent component)
		{
			return EngineApplicationInterface.ISkeleton.HasComponent(base.Pointer, component.Pointer);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0000E10A File Offset: 0x0000C30A
		public void RemoveComponent(GameEntityComponent component)
		{
			EngineApplicationInterface.ISkeleton.RemoveComponent(base.Pointer, component.Pointer);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0000E122 File Offset: 0x0000C322
		public void ClearMeshes(bool clearBoneComponents = true)
		{
			EngineApplicationInterface.ISkeleton.ClearMeshes(base.Pointer, clearBoneComponents);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0000E135 File Offset: 0x0000C335
		public int GetComponentCount(GameEntity.ComponentType componentType)
		{
			return EngineApplicationInterface.ISkeleton.GetComponentCount(base.Pointer, componentType);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0000E148 File Offset: 0x0000C348
		public void UpdateEntitialFramesFromLocalFrames()
		{
			EngineApplicationInterface.ISkeleton.UpdateEntitialFramesFromLocalFrames(base.Pointer);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0000E15A File Offset: 0x0000C35A
		public void ResetFrames()
		{
			EngineApplicationInterface.ISkeleton.ResetFrames(base.Pointer);
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0000E16C File Offset: 0x0000C36C
		public GameEntityComponent GetComponentAtIndex(GameEntity.ComponentType componentType, int index)
		{
			return EngineApplicationInterface.ISkeleton.GetComponentAtIndex(base.Pointer, componentType, index);
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0000E180 File Offset: 0x0000C380
		public void SetUsePreciseBoundingVolume(bool value)
		{
			EngineApplicationInterface.ISkeleton.SetUsePreciseBoundingVolume(base.Pointer, value);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0000E194 File Offset: 0x0000C394
		public MatrixFrame GetBoneEntitialRestFrame(sbyte boneIndex, bool useBoneMapping)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneEntitialRestFrame(base.Pointer, boneIndex, useBoneMapping, ref result);
			return result;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		public MatrixFrame GetBoneLocalRestFrame(sbyte boneIndex, bool useBoneMapping = true)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneLocalRestFrame(base.Pointer, boneIndex, useBoneMapping, ref result);
			return result;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0000E1EC File Offset: 0x0000C3EC
		public MatrixFrame GetBoneEntitialRestFrame(sbyte boneIndex)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneEntitialRestFrame(base.Pointer, boneIndex, true, ref result);
			return result;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0000E218 File Offset: 0x0000C418
		public MatrixFrame GetBoneEntitialFrameAtChannel(int channelNo, sbyte boneIndex)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneEntitialFrameAtChannel(base.Pointer, channelNo, boneIndex, ref result);
			return result;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0000E244 File Offset: 0x0000C444
		public MatrixFrame GetBoneEntitialFrame(sbyte boneIndex)
		{
			MatrixFrame result = default(MatrixFrame);
			EngineApplicationInterface.ISkeleton.GetBoneEntitialFrame(base.Pointer, boneIndex, ref result);
			return result;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0000E26D File Offset: 0x0000C46D
		public int GetBoneComponentCount(sbyte boneIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetBoneComponentCount(base.Pointer, boneIndex);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0000E280 File Offset: 0x0000C480
		public GameEntityComponent GetBoneComponentAtIndex(sbyte boneIndex, int componentIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetBoneComponentAtIndex(base.Pointer, boneIndex, componentIndex);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0000E294 File Offset: 0x0000C494
		public bool HasBoneComponent(sbyte boneIndex, GameEntityComponent component)
		{
			return EngineApplicationInterface.ISkeleton.HasBoneComponent(base.Pointer, boneIndex, component);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0000E2A8 File Offset: 0x0000C4A8
		public void AddComponentToBone(sbyte boneIndex, GameEntityComponent component)
		{
			EngineApplicationInterface.ISkeleton.AddComponentToBone(base.Pointer, boneIndex, component);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		public void RemoveBoneComponent(sbyte boneIndex, GameEntityComponent component)
		{
			EngineApplicationInterface.ISkeleton.RemoveBoneComponent(base.Pointer, boneIndex, component);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0000E2D0 File Offset: 0x0000C4D0
		public void ClearMeshesAtBone(sbyte boneIndex)
		{
			EngineApplicationInterface.ISkeleton.ClearMeshesAtBone(base.Pointer, boneIndex);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0000E2E3 File Offset: 0x0000C4E3
		public void TickAnimations(float dt, MatrixFrame globalFrame, bool tickAnimsForChildren)
		{
			EngineApplicationInterface.ISkeleton.TickAnimations(base.Pointer, ref globalFrame, dt, tickAnimsForChildren);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0000E2F9 File Offset: 0x0000C4F9
		public void TickAnimationsAndForceUpdate(float dt, MatrixFrame globalFrame, bool tickAnimsForChildren)
		{
			EngineApplicationInterface.ISkeleton.TickAnimationsAndForceUpdate(base.Pointer, ref globalFrame, dt, tickAnimsForChildren);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0000E30F File Offset: 0x0000C50F
		public float GetAnimationParameterAtChannel(int channelNo)
		{
			return EngineApplicationInterface.ISkeleton.GetSkeletonAnimationParameterAtChannel(base.Pointer, channelNo);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0000E322 File Offset: 0x0000C522
		public void SetAnimationParameterAtChannel(int channelNo, float parameter)
		{
			EngineApplicationInterface.ISkeleton.SetSkeletonAnimationParameterAtChannel(base.Pointer, channelNo, parameter);
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0000E336 File Offset: 0x0000C536
		public float GetAnimationSpeedAtChannel(int channelNo)
		{
			return EngineApplicationInterface.ISkeleton.GetSkeletonAnimationSpeedAtChannel(base.Pointer, channelNo);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0000E349 File Offset: 0x0000C549
		public void SetAnimationSpeedAtChannel(int channelNo, float speed)
		{
			EngineApplicationInterface.ISkeleton.SetSkeletonAnimationSpeedAtChannel(base.Pointer, channelNo, speed);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0000E35D File Offset: 0x0000C55D
		public void SetUptoDate(bool value)
		{
			EngineApplicationInterface.ISkeleton.SetSkeletonUptoDate(base.Pointer, value);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0000E370 File Offset: 0x0000C570
		public string GetAnimationAtChannel(int channelNo)
		{
			return EngineApplicationInterface.ISkeleton.GetAnimationAtChannel(base.Pointer, channelNo);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0000E383 File Offset: 0x0000C583
		public int GetAnimationIndexAtChannel(int channelNo)
		{
			return EngineApplicationInterface.ISkeleton.GetAnimationIndexAtChannel(base.Pointer, channelNo);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0000E396 File Offset: 0x0000C596
		public void EnableScriptDrivenPostIntegrateCallback()
		{
			EngineApplicationInterface.ISkeleton.EnableScriptDrivenPostIntegrateCallback(base.Pointer);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		public void ResetCloths()
		{
			EngineApplicationInterface.ISkeleton.ResetCloths(base.Pointer);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0000E3BA File Offset: 0x0000C5BA
		public IEnumerable<Mesh> GetAllMeshes()
		{
			NativeObjectArray nativeObjectArray = NativeObjectArray.Create();
			EngineApplicationInterface.ISkeleton.GetAllMeshes(this, nativeObjectArray);
			foreach (NativeObject nativeObject in ((IEnumerable<NativeObject>)nativeObjectArray))
			{
				Mesh mesh = (Mesh)nativeObject;
				yield return mesh;
			}
			IEnumerator<NativeObject> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0000E3CA File Offset: 0x0000C5CA
		public static sbyte GetBoneIndexFromName(string skeletonModelName, string boneName)
		{
			return EngineApplicationInterface.ISkeleton.GetBoneIndexFromName(skeletonModelName, boneName);
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0000E3D8 File Offset: 0x0000C5D8
		internal Transformation GetEntitialOutTransform(UIntPtr animResultPointer, sbyte boneIndex)
		{
			return EngineApplicationInterface.ISkeleton.GetEntitialOutTransform(base.Pointer, animResultPointer, boneIndex);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0000E3EC File Offset: 0x0000C5EC
		internal void SetOutBoneDisplacement(UIntPtr animResultPointer, sbyte boneIndex, Vec3 displacement)
		{
			EngineApplicationInterface.ISkeleton.SetOutBoneDisplacement(base.Pointer, animResultPointer, boneIndex, displacement);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0000E401 File Offset: 0x0000C601
		internal void SetOutQuat(UIntPtr animResultPointer, sbyte boneIndex, Mat3 rotation)
		{
			EngineApplicationInterface.ISkeleton.SetOutQuat(base.Pointer, animResultPointer, boneIndex, rotation);
		}

		// Token: 0x040001C5 RID: 453
		public const sbyte MaxBoneCount = 64;
	}
}
