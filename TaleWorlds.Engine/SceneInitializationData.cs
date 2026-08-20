using System;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200007F RID: 127
	[EngineStruct("rglScene_initialization_data", false, null)]
	public struct SceneInitializationData
	{
		// Token: 0x06000AC7 RID: 2759 RVA: 0x0000B240 File Offset: 0x00009440
		public SceneInitializationData(bool initializeWithDefaults)
		{
			if (initializeWithDefaults)
			{
				this.CamPosFromScene = MatrixFrame.Identity;
				this.InitPhysicsWorld = true;
				this.LoadNavMesh = true;
				this.InitFloraNodes = true;
				this.UsePhysicsMaterials = true;
				this.EnableFloraPhysics = true;
				this.UseTerrainMeshBlending = true;
				this.DoNotUseLoadingScreen = false;
				this.CreateOros = false;
				this.ForTerrainShaderCompile = false;
				this.InitSkyboxFromStart = true;
				return;
			}
			this.CamPosFromScene = MatrixFrame.Identity;
			this.InitPhysicsWorld = false;
			this.LoadNavMesh = false;
			this.InitFloraNodes = false;
			this.UsePhysicsMaterials = false;
			this.EnableFloraPhysics = false;
			this.UseTerrainMeshBlending = false;
			this.DoNotUseLoadingScreen = false;
			this.CreateOros = false;
			this.ForTerrainShaderCompile = false;
			this.InitSkyboxFromStart = true;
		}

		// Token: 0x04000199 RID: 409
		public MatrixFrame CamPosFromScene;

		// Token: 0x0400019A RID: 410
		[MarshalAs(UnmanagedType.U1)]
		public bool InitPhysicsWorld;

		// Token: 0x0400019B RID: 411
		[MarshalAs(UnmanagedType.U1)]
		public bool LoadNavMesh;

		// Token: 0x0400019C RID: 412
		[MarshalAs(UnmanagedType.U1)]
		public bool InitFloraNodes;

		// Token: 0x0400019D RID: 413
		[MarshalAs(UnmanagedType.U1)]
		public bool UsePhysicsMaterials;

		// Token: 0x0400019E RID: 414
		[MarshalAs(UnmanagedType.U1)]
		public bool EnableFloraPhysics;

		// Token: 0x0400019F RID: 415
		[MarshalAs(UnmanagedType.U1)]
		public bool UseTerrainMeshBlending;

		// Token: 0x040001A0 RID: 416
		[MarshalAs(UnmanagedType.U1)]
		public bool DoNotUseLoadingScreen;

		// Token: 0x040001A1 RID: 417
		[MarshalAs(UnmanagedType.U1)]
		public bool CreateOros;

		// Token: 0x040001A2 RID: 418
		[MarshalAs(UnmanagedType.U1)]
		public bool ForTerrainShaderCompile;

		// Token: 0x040001A3 RID: 419
		[MarshalAs(UnmanagedType.U1)]
		public bool InitSkyboxFromStart;
	}
}
