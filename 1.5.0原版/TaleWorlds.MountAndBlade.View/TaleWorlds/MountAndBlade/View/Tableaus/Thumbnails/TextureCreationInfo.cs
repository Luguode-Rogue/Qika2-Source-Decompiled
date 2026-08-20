using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails
{
	// Token: 0x0200004B RID: 75
	public struct TextureCreationInfo
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000273 RID: 627 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public bool IsSuccess
		{
			get
			{
				return this.IsValid && (this.CreatedNewTexture || this.UsingExistingTexture);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000274 RID: 628 RVA: 0x000113D0 File Offset: 0x0000F5D0
		public bool IsFail
		{
			get
			{
				return this.IsValid && !this.CreatedNewTexture && !this.UsingExistingTexture;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000113F0 File Offset: 0x0000F5F0
		public static TextureCreationInfo WithNewTexture(Texture texture = null)
		{
			return new TextureCreationInfo
			{
				IsValid = true,
				CreatedNewTexture = true,
				Texture = texture
			};
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00011420 File Offset: 0x0000F620
		public static TextureCreationInfo WithExistingTexture(Texture texture)
		{
			return new TextureCreationInfo
			{
				IsValid = true,
				UsingExistingTexture = true,
				Texture = texture
			};
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00011450 File Offset: 0x0000F650
		public static TextureCreationInfo Fail()
		{
			return new TextureCreationInfo
			{
				IsValid = true
			};
		}

		// Token: 0x0400014E RID: 334
		public bool IsValid;

		// Token: 0x0400014F RID: 335
		public bool CreatedNewTexture;

		// Token: 0x04000150 RID: 336
		public bool UsingExistingTexture;

		// Token: 0x04000151 RID: 337
		public Texture Texture;
	}
}
