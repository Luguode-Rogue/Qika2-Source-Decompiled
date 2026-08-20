using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000091 RID: 145
	public sealed class Texture : Resource
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0000EA10 File Offset: 0x0000CC10
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0000EA18 File Offset: 0x0000CC18
		public bool IsReleased { get; private set; }

		// Token: 0x06000D00 RID: 3328 RVA: 0x0000EA21 File Offset: 0x0000CC21
		private Texture()
		{
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0000EA29 File Offset: 0x0000CC29
		internal Texture(UIntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0000EA32 File Offset: 0x0000CC32
		public int Width
		{
			get
			{
				return EngineApplicationInterface.ITexture.GetWidth(base.Pointer);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x0000EA44 File Offset: 0x0000CC44
		public int Height
		{
			get
			{
				return EngineApplicationInterface.ITexture.GetHeight(base.Pointer);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0000EA56 File Offset: 0x0000CC56
		public int MemorySize
		{
			get
			{
				return EngineApplicationInterface.ITexture.GetMemorySize(base.Pointer);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x0000EA68 File Offset: 0x0000CC68
		public bool IsRenderTarget
		{
			get
			{
				return EngineApplicationInterface.ITexture.IsRenderTarget(base.Pointer);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0000EA7A File Offset: 0x0000CC7A
		public static Texture CreateTextureFromPath(PlatformFilePath filePath)
		{
			return EngineApplicationInterface.ITexture.CreateTextureFromPath(filePath);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0000EA87 File Offset: 0x0000CC87
		public void GetPixelData(byte[] bytes)
		{
			EngineApplicationInterface.ITexture.GetPixelData(base.Pointer, bytes);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0000EA9A File Offset: 0x0000CC9A
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x0000EAAC File Offset: 0x0000CCAC
		public string Name
		{
			get
			{
				return EngineApplicationInterface.ITexture.GetName(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.ITexture.SetName(base.Pointer, value);
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0000EABF File Offset: 0x0000CCBF
		public void TransformRenderTargetToResource(string name)
		{
			EngineApplicationInterface.ITexture.TransformRenderTargetToResourceTexture(base.Pointer, name);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0000EAD2 File Offset: 0x0000CCD2
		public static Texture GetFromResource(string resourceName)
		{
			return EngineApplicationInterface.ITexture.GetFromResource(resourceName);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0000EADF File Offset: 0x0000CCDF
		public bool IsLoaded()
		{
			return EngineApplicationInterface.ITexture.IsLoaded(base.Pointer);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0000EAF1 File Offset: 0x0000CCF1
		public void GetSDFBoundingBoxData(ref Vec3 min, ref Vec3 max)
		{
			EngineApplicationInterface.ITexture.GetSDFBoundingBoxData(base.Pointer, ref min, ref max);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0000EB05 File Offset: 0x0000CD05
		public static Texture CheckAndGetFromResource(string resourceName)
		{
			return EngineApplicationInterface.ITexture.CheckAndGetFromResource(resourceName);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0000EB14 File Offset: 0x0000CD14
		public static void ScaleTextureWithRatio(ref int tableauSizeX, ref int tableauSizeY)
		{
			float num = (float)tableauSizeX;
			float num2 = (float)tableauSizeY;
			int num3 = (int)MathF.Log(num, 2f) + 2;
			float num4 = MathF.Pow(2f, (float)num3) / num;
			tableauSizeX = (int)(num * num4);
			tableauSizeY = (int)(num2 * num4);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0000EB53 File Offset: 0x0000CD53
		public void PreloadTexture(bool blocking)
		{
			EngineApplicationInterface.ITexture.GetCurObject(base.Pointer, blocking);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0000EB66 File Offset: 0x0000CD66
		public void Release()
		{
			this.IsReleased = true;
			this.RenderTargetComponent.OnTargetReleased();
			base.ManualInvalidate();
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0000EB80 File Offset: 0x0000CD80
		public void ReleaseImmediately()
		{
			this.IsReleased = true;
			this.RenderTargetComponent.OnTargetReleased();
			EngineApplicationInterface.ITexture.Release(base.Pointer);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0000EBA4 File Offset: 0x0000CDA4
		public void ReleaseAfterNumberOfFrames(int frameCount)
		{
			this.RenderTargetComponent.OnTargetReleased();
			EngineApplicationInterface.ITexture.ReleaseAfterNumberOfFrames(base.Pointer, frameCount);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0000EBC2 File Offset: 0x0000CDC2
		public static Texture LoadTextureFromPath(string fileName, string folder)
		{
			return EngineApplicationInterface.ITexture.LoadTextureFromPath(fileName, folder);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0000EBD0 File Offset: 0x0000CDD0
		public static Texture CreateDepthTarget(string name, int width, int height)
		{
			return EngineApplicationInterface.ITexture.CreateDepthTarget(name, width, height);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0000EBDF File Offset: 0x0000CDDF
		public static Texture CreateFromByteArray(byte[] data, int width, int height)
		{
			return EngineApplicationInterface.ITexture.CreateFromByteArray(data, width, height);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0000EBEE File Offset: 0x0000CDEE
		public void SaveToFile(string path, bool isRelativePath)
		{
			EngineApplicationInterface.ITexture.SaveToFile(base.Pointer, path, isRelativePath);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0000EC02 File Offset: 0x0000CE02
		public void SetTextureAsAlwaysValid()
		{
			EngineApplicationInterface.ITexture.SaveTextureAsAlwaysValid(base.Pointer);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0000EC14 File Offset: 0x0000CE14
		public static Texture CreateFromMemory(byte[] data)
		{
			return EngineApplicationInterface.ITexture.CreateFromMemory(data);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0000EC21 File Offset: 0x0000CE21
		public static void ReleaseGpuMemories()
		{
			EngineApplicationInterface.ITexture.ReleaseGpuMemories();
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x0000EC2D File Offset: 0x0000CE2D
		public RenderTargetComponent RenderTargetComponent
		{
			get
			{
				return EngineApplicationInterface.ITexture.GetRenderTargetComponent(base.Pointer);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0000EC3F File Offset: 0x0000CE3F
		public TableauView TableauView
		{
			get
			{
				return EngineApplicationInterface.ITexture.GetTableauView(base.Pointer);
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0000EC51 File Offset: 0x0000CE51
		public object UserData
		{
			get
			{
				return this.RenderTargetComponent.UserData;
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0000EC5E File Offset: 0x0000CE5E
		private void SetTableauView(TableauView tableauView)
		{
			EngineApplicationInterface.ITexture.SetTableauView(base.Pointer, tableauView.Pointer);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0000EC78 File Offset: 0x0000CE78
		public static Texture CreateTableauTexture(string name, RenderTargetComponent.TextureUpdateEventHandler eventHandler, object objectRef, int tableauSizeX, int tableauSizeY)
		{
			Texture texture = Texture.CreateRenderTarget(name, tableauSizeX, tableauSizeY, true, true, false, false);
			RenderTargetComponent renderTargetComponent = texture.RenderTargetComponent;
			renderTargetComponent.PaintNeeded += eventHandler;
			renderTargetComponent.UserData = objectRef;
			TableauView tableauView = TableauView.CreateTableauView(name);
			tableauView.SetRenderTarget(texture);
			tableauView.SetAutoDepthTargetCreation(true);
			tableauView.SetSceneUsesSkybox(false);
			tableauView.SetClearColor(4294902015U);
			texture.SetTableauView(tableauView);
			return texture;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0000ECD5 File Offset: 0x0000CED5
		public static Texture CreateRenderTarget(string name, int width, int height, bool autoMipmaps, bool isTableau, bool createUninitialized = false, bool always_valid = false)
		{
			return EngineApplicationInterface.ITexture.CreateRenderTarget(name, width, height, autoMipmaps, isTableau, createUninitialized, always_valid);
		}
	}
}
