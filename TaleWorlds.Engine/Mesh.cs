using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000068 RID: 104
	[EngineClass("rglMesh")]
	public sealed class Mesh : Resource
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x0000955E File Offset: 0x0000775E
		internal Mesh(UIntPtr meshPointer) : base(meshPointer)
		{
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00009567 File Offset: 0x00007767
		public static Mesh CreateMeshWithMaterial(Material material)
		{
			return EngineApplicationInterface.IMesh.CreateMeshWithMaterial(material.Pointer);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00009579 File Offset: 0x00007779
		public static Mesh CreateMesh(bool editable = true)
		{
			return EngineApplicationInterface.IMesh.CreateMesh(editable);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00009586 File Offset: 0x00007786
		public Mesh GetBaseMesh()
		{
			return EngineApplicationInterface.IMesh.GetBaseMesh(base.Pointer);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00009598 File Offset: 0x00007798
		public static Mesh GetFromResource(string meshName)
		{
			return EngineApplicationInterface.IMesh.GetMeshFromResource(meshName);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000095A5 File Offset: 0x000077A5
		public static Mesh GetRandomMeshWithVdecl(int inputLayout)
		{
			return EngineApplicationInterface.IMesh.GetRandomMeshWithVdecl(inputLayout);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000095B2 File Offset: 0x000077B2
		public void SetColorAndStroke(uint color, uint strokeColor, bool drawStroke)
		{
			this.Color = color;
			this.Color2 = strokeColor;
			EngineApplicationInterface.IMesh.SetColorAndStroke(base.Pointer, drawStroke);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000095D3 File Offset: 0x000077D3
		public void SetMeshRenderOrder(int renderOrder)
		{
			EngineApplicationInterface.IMesh.SetMeshRenderOrder(base.Pointer, renderOrder);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000095E6 File Offset: 0x000077E6
		public bool HasTag(string str)
		{
			return EngineApplicationInterface.IMesh.HasTag(base.Pointer, str);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x000095F9 File Offset: 0x000077F9
		public Mesh CreateCopy()
		{
			return EngineApplicationInterface.IMesh.CreateMeshCopy(base.Pointer);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0000960B File Offset: 0x0000780B
		public void SetMaterial(string newMaterialName)
		{
			EngineApplicationInterface.IMesh.SetMaterialByName(base.Pointer, newMaterialName);
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0000961E File Offset: 0x0000781E
		public void SetVectorArgument(float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3)
		{
			EngineApplicationInterface.IMesh.SetVectorArgument(base.Pointer, vectorArgument0, vectorArgument1, vectorArgument2, vectorArgument3);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00009635 File Offset: 0x00007835
		public void SetVectorArgument2(float vectorArgument0, float vectorArgument1, float vectorArgument2, float vectorArgument3)
		{
			EngineApplicationInterface.IMesh.SetVectorArgument2(base.Pointer, vectorArgument0, vectorArgument1, vectorArgument2, vectorArgument3);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0000964C File Offset: 0x0000784C
		public Vec3 GetVectorArgument()
		{
			return EngineApplicationInterface.IMesh.GetVectorArgument(base.Pointer);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0000965E File Offset: 0x0000785E
		public Vec3 GetVectorArgument2()
		{
			return EngineApplicationInterface.IMesh.GetVectorArgument2(base.Pointer);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00009670 File Offset: 0x00007870
		public void SetupAdditionalBoneBuffer(int numBones)
		{
			EngineApplicationInterface.IMesh.SetupAdditionalBoneBuffer(base.Pointer, numBones);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00009683 File Offset: 0x00007883
		public void SetAdditionalBoneFrame(int boneIndex, in MatrixFrame frame)
		{
			EngineApplicationInterface.IMesh.SetAdditionalBoneFrame(base.Pointer, boneIndex, frame);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00009697 File Offset: 0x00007897
		public void SetMaterial(Material material)
		{
			EngineApplicationInterface.IMesh.SetMaterial(base.Pointer, material.Pointer);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x000096AF File Offset: 0x000078AF
		public Material GetMaterial()
		{
			return EngineApplicationInterface.IMesh.GetMaterial(base.Pointer);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x000096C1 File Offset: 0x000078C1
		public Material GetSecondMaterial()
		{
			return EngineApplicationInterface.IMesh.GetSecondMaterial(base.Pointer);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x000096D3 File Offset: 0x000078D3
		public int AddFaceCorner(Vec3 position, Vec3 normal, Vec2 uvCoord, uint color, UIntPtr lockHandle)
		{
			if (base.IsValid)
			{
				return EngineApplicationInterface.IMesh.AddFaceCorner(base.Pointer, position, normal, uvCoord, color, lockHandle);
			}
			return -1;
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x000096F6 File Offset: 0x000078F6
		public int AddFace(int patchNode0, int patchNode1, int patchNode2, UIntPtr lockHandle)
		{
			if (base.IsValid)
			{
				return EngineApplicationInterface.IMesh.AddFace(base.Pointer, patchNode0, patchNode1, patchNode2, lockHandle);
			}
			return -1;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00009717 File Offset: 0x00007917
		public void ClearMesh()
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.ClearMesh(base.Pointer);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00009731 File Offset: 0x00007931
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x00009751 File Offset: 0x00007951
		public string Name
		{
			get
			{
				if (base.IsValid)
				{
					return EngineApplicationInterface.IMesh.GetName(base.Pointer);
				}
				return string.Empty;
			}
			set
			{
				EngineApplicationInterface.IMesh.SetName(base.Pointer, value);
			}
		}

		// Token: 0x17000056 RID: 86
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x00009764 File Offset: 0x00007964
		public MBMeshCullingMode CullingMode
		{
			set
			{
				if (base.IsValid)
				{
					EngineApplicationInterface.IMesh.SetCullingMode(base.Pointer, (uint)value);
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x0000977F File Offset: 0x0000797F
		public float MorphTime
		{
			set
			{
				if (base.IsValid)
				{
					EngineApplicationInterface.IMesh.SetMorphTime(base.Pointer, value);
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x000097CF File Offset: 0x000079CF
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0000979A File Offset: 0x0000799A
		public uint Color
		{
			get
			{
				return EngineApplicationInterface.IMesh.GetColor(base.Pointer);
			}
			set
			{
				if (base.IsValid)
				{
					EngineApplicationInterface.IMesh.SetColor(base.Pointer, value);
					return;
				}
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\Mesh.cs", "Color", 331);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00009816 File Offset: 0x00007A16
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x000097E1 File Offset: 0x000079E1
		public uint Color2
		{
			get
			{
				return EngineApplicationInterface.IMesh.GetColor2(base.Pointer);
			}
			set
			{
				if (base.IsValid)
				{
					EngineApplicationInterface.IMesh.SetColor2(base.Pointer, value);
					return;
				}
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\Mesh.cs", "Color2", 354);
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00009828 File Offset: 0x00007A28
		public void SetColorAlpha(uint newAlpha)
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.SetColorAlpha(base.Pointer, newAlpha);
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00009843 File Offset: 0x00007A43
		public uint GetFaceCount()
		{
			if (!base.IsValid)
			{
				return 0U;
			}
			return EngineApplicationInterface.IMesh.GetFaceCount(base.Pointer);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0000985F File Offset: 0x00007A5F
		public uint GetFaceCornerCount()
		{
			if (!base.IsValid)
			{
				return 0U;
			}
			return EngineApplicationInterface.IMesh.GetFaceCornerCount(base.Pointer);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0000987B File Offset: 0x00007A7B
		public void ComputeNormals()
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.ComputeNormals(base.Pointer);
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00009895 File Offset: 0x00007A95
		public void ComputeTangents()
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.ComputeTangents(base.Pointer);
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000098B0 File Offset: 0x00007AB0
		public void AddMesh(string meshResourceName, MatrixFrame meshFrame)
		{
			if (base.IsValid)
			{
				Mesh fromResource = Mesh.GetFromResource(meshResourceName);
				EngineApplicationInterface.IMesh.AddMeshToMesh(base.Pointer, fromResource.Pointer, ref meshFrame);
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x000098E4 File Offset: 0x00007AE4
		public void AddMesh(Mesh mesh, MatrixFrame meshFrame)
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.AddMeshToMesh(base.Pointer, mesh.Pointer, ref meshFrame);
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00009908 File Offset: 0x00007B08
		public MatrixFrame GetLocalFrame()
		{
			if (base.IsValid)
			{
				MatrixFrame result = default(MatrixFrame);
				EngineApplicationInterface.IMesh.GetLocalFrame(base.Pointer, ref result);
				return result;
			}
			return default(MatrixFrame);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00009942 File Offset: 0x00007B42
		public void SetLocalFrame(MatrixFrame meshFrame)
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.SetLocalFrame(base.Pointer, ref meshFrame);
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0000995E File Offset: 0x00007B5E
		public void SetVisibilityMask(VisibilityMaskFlags visibilityMask)
		{
			EngineApplicationInterface.IMesh.SetVisibilityMask(base.Pointer, visibilityMask);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00009971 File Offset: 0x00007B71
		public void UpdateBoundingBox()
		{
			if (base.IsValid)
			{
				EngineApplicationInterface.IMesh.UpdateBoundingBox(base.Pointer);
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0000998B File Offset: 0x00007B8B
		public void SetAsNotEffectedBySeason()
		{
			EngineApplicationInterface.IMesh.SetAsNotEffectedBySeason(base.Pointer);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0000999D File Offset: 0x00007B9D
		public float GetBoundingBoxWidth()
		{
			if (!base.IsValid)
			{
				return 0f;
			}
			return EngineApplicationInterface.IMesh.GetBoundingBoxWidth(base.Pointer);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x000099BD File Offset: 0x00007BBD
		public float GetBoundingBoxHeight()
		{
			if (!base.IsValid)
			{
				return 0f;
			}
			return EngineApplicationInterface.IMesh.GetBoundingBoxHeight(base.Pointer);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x000099DD File Offset: 0x00007BDD
		public Vec3 GetBoundingBoxMin()
		{
			return EngineApplicationInterface.IMesh.GetBoundingBoxMin(base.Pointer);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x000099EF File Offset: 0x00007BEF
		public Vec3 GetBoundingBoxMax()
		{
			return EngineApplicationInterface.IMesh.GetBoundingBoxMax(base.Pointer);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00009A04 File Offset: 0x00007C04
		public void AddTriangle(Vec3 p1, Vec3 p2, Vec3 p3, Vec2 uv1, Vec2 uv2, Vec2 uv3, uint color, UIntPtr lockHandle)
		{
			EngineApplicationInterface.IMesh.AddTriangle(base.Pointer, p1, p2, p3, uv1, uv2, uv3, color, lockHandle);
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00009A30 File Offset: 0x00007C30
		public void AddTriangleWithVertexColors(Vec3 p1, Vec3 p2, Vec3 p3, Vec2 uv1, Vec2 uv2, Vec2 uv3, uint c1, uint c2, uint c3, UIntPtr lockHandle)
		{
			EngineApplicationInterface.IMesh.AddTriangleWithVertexColors(base.Pointer, p1, p2, p3, uv1, uv2, uv3, c1, c2, c3, lockHandle);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00009A5E File Offset: 0x00007C5E
		public void HintIndicesDynamic()
		{
			EngineApplicationInterface.IMesh.HintIndicesDynamic(base.Pointer);
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00009A70 File Offset: 0x00007C70
		public void HintVerticesDynamic()
		{
			EngineApplicationInterface.IMesh.HintVerticesDynamic(base.Pointer);
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00009A82 File Offset: 0x00007C82
		public void RecomputeBoundingBox()
		{
			EngineApplicationInterface.IMesh.RecomputeBoundingBox(base.Pointer);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00009A94 File Offset: 0x00007C94
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00009AA6 File Offset: 0x00007CA6
		public BillboardType Billboard
		{
			get
			{
				return EngineApplicationInterface.IMesh.GetBillboard(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IMesh.SetBillboard(base.Pointer, value);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00009AB9 File Offset: 0x00007CB9
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00009ACB File Offset: 0x00007CCB
		public VisibilityMaskFlags VisibilityMask
		{
			get
			{
				return EngineApplicationInterface.IMesh.GetVisibilityMask(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.IMesh.SetVisibilityMask(base.Pointer, value);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00009ADE File Offset: 0x00007CDE
		public int EditDataFaceCornerCount
		{
			get
			{
				return EngineApplicationInterface.IMesh.GetEditDataFaceCornerCount(base.Pointer);
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00009AF0 File Offset: 0x00007CF0
		public void SetEditDataFaceCornerVertexColor(int index, uint color)
		{
			EngineApplicationInterface.IMesh.SetEditDataFaceCornerVertexColor(base.Pointer, index, color);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00009B04 File Offset: 0x00007D04
		public uint GetEditDataFaceCornerVertexColor(int index)
		{
			return EngineApplicationInterface.IMesh.GetEditDataFaceCornerVertexColor(base.Pointer, index);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00009B17 File Offset: 0x00007D17
		public void PreloadForRendering()
		{
			EngineApplicationInterface.IMesh.PreloadForRendering(base.Pointer);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00009B29 File Offset: 0x00007D29
		public void SetContourColor(Vec3 color, bool alwaysVisible, bool maskMesh)
		{
			EngineApplicationInterface.IMesh.SetContourColor(base.Pointer, color, alwaysVisible, maskMesh);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00009B3E File Offset: 0x00007D3E
		public void DisableContour()
		{
			EngineApplicationInterface.IMesh.DisableContour(base.Pointer);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00009B50 File Offset: 0x00007D50
		public void SetExternalBoundingBox(BoundingBox bbox)
		{
			EngineApplicationInterface.IMesh.SetExternalBoundingBox(base.Pointer, ref bbox);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00009B64 File Offset: 0x00007D64
		public void AddEditDataUser()
		{
			EngineApplicationInterface.IMesh.AddEditDataUser(base.Pointer);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00009B76 File Offset: 0x00007D76
		public void ReleaseEditDataUser()
		{
			EngineApplicationInterface.IMesh.ReleaseEditDataUser(base.Pointer);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00009B88 File Offset: 0x00007D88
		public void SetEditDataPolicy(EditDataPolicy policy)
		{
			EngineApplicationInterface.IMesh.SetEditDataPolicy(base.Pointer, policy);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00009B9B File Offset: 0x00007D9B
		public UIntPtr LockEditDataWrite()
		{
			return EngineApplicationInterface.IMesh.LockEditDataWrite(base.Pointer);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00009BAD File Offset: 0x00007DAD
		public void UnlockEditDataWrite(UIntPtr handle)
		{
			EngineApplicationInterface.IMesh.UnlockEditDataWrite(base.Pointer, handle);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00009BC0 File Offset: 0x00007DC0
		public void SetCustomClipPlane(Vec3 clipPlanePosition, Vec3 clipPlaneNormal, int planeIndex)
		{
			EngineApplicationInterface.IMesh.SetCustomClipPlane(base.Pointer, clipPlanePosition, clipPlaneNormal, planeIndex);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00009BD5 File Offset: 0x00007DD5
		public float GetClothLinearVelocityMultiplier()
		{
			return EngineApplicationInterface.IMesh.GetClothLinearVelocityMultiplier(base.Pointer);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00009BE7 File Offset: 0x00007DE7
		public bool HasCloth()
		{
			return EngineApplicationInterface.IMesh.HasCloth(base.Pointer);
		}
	}
}
