using System;
using System.Runtime.InteropServices;
using TaleWorlds.Core;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200021F RID: 543
	[EngineStruct("Skin_generation_params", false, null)]
	public struct SkinGenerationParams
	{
		// Token: 0x06001FBE RID: 8126 RVA: 0x0006E1CC File Offset: 0x0006C3CC
		public static SkinGenerationParams Create()
		{
			SkinGenerationParams result;
			result._skinMeshesVisibilityMask = 481;
			result._underwearType = Equipment.UnderwearTypes.FullUnderwear;
			result._bodyMeshType = 0;
			result._hairCoverType = 0;
			result._beardCoverType = 0;
			result._prepareImmediately = false;
			result._bodyDeformType = -1;
			result._faceDirtAmount = 0f;
			result._gender = 0;
			result._race = 0;
			result._useTranslucency = false;
			result._useTesselation = false;
			result._faceCacheId = 0;
			return result;
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x0006E24C File Offset: 0x0006C44C
		public SkinGenerationParams(int skinMeshesVisibilityMask, Equipment.UnderwearTypes underwearType, int bodyMeshType, int hairCoverType, int beardCoverType, int bodyDeformType, bool prepareImmediately, float faceDirtAmount, int gender, int race, bool useTranslucency, bool useTesselation, int faceCacheID)
		{
			this._skinMeshesVisibilityMask = skinMeshesVisibilityMask;
			this._underwearType = underwearType;
			this._bodyMeshType = bodyMeshType;
			this._hairCoverType = hairCoverType;
			this._beardCoverType = beardCoverType;
			this._bodyDeformType = bodyDeformType;
			this._prepareImmediately = prepareImmediately;
			this._faceDirtAmount = faceDirtAmount;
			this._gender = gender;
			this._race = race;
			this._useTranslucency = useTranslucency;
			this._useTesselation = useTesselation;
			this._faceCacheId = faceCacheID;
		}

		// Token: 0x04000ACF RID: 2767
		public int _skinMeshesVisibilityMask;

		// Token: 0x04000AD0 RID: 2768
		public Equipment.UnderwearTypes _underwearType;

		// Token: 0x04000AD1 RID: 2769
		public int _bodyMeshType;

		// Token: 0x04000AD2 RID: 2770
		public int _hairCoverType;

		// Token: 0x04000AD3 RID: 2771
		public int _beardCoverType;

		// Token: 0x04000AD4 RID: 2772
		public int _bodyDeformType;

		// Token: 0x04000AD5 RID: 2773
		[MarshalAs(UnmanagedType.U1)]
		public bool _prepareImmediately;

		// Token: 0x04000AD6 RID: 2774
		[MarshalAs(UnmanagedType.U1)]
		public bool _useTranslucency;

		// Token: 0x04000AD7 RID: 2775
		[MarshalAs(UnmanagedType.U1)]
		public bool _useTesselation;

		// Token: 0x04000AD8 RID: 2776
		public float _faceDirtAmount;

		// Token: 0x04000AD9 RID: 2777
		public int _gender;

		// Token: 0x04000ADA RID: 2778
		public int _race;

		// Token: 0x04000ADB RID: 2779
		public int _faceCacheId;
	}
}
