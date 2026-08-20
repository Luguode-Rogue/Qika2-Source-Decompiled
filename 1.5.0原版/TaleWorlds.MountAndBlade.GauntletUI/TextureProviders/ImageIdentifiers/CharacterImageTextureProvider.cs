using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace TaleWorlds.MountAndBlade.GauntletUI.TextureProviders.ImageIdentifiers
{
	// Token: 0x02000025 RID: 37
	public class CharacterImageTextureProvider : ImageIdentifierTextureProvider
	{
		// Token: 0x0600017B RID: 379 RVA: 0x000090DC File Offset: 0x000072DC
		protected override void OnCreateImageWithId(string id, string additionalArgs)
		{
			if (string.IsNullOrEmpty(id))
			{
				if (base.ThumbnailCreationData != null)
				{
					CharacterThumbnailCreationData characterThumbnailCreationData;
					if ((characterThumbnailCreationData = (base.ThumbnailCreationData as CharacterThumbnailCreationData)) == null)
					{
						goto IL_44;
					}
					CharacterCode characterCode = characterThumbnailCreationData.CharacterCode;
					if (characterCode != null && !characterCode.IsEmpty)
					{
						goto IL_44;
					}
				}
				base.OnTextureCreated(ThumbnailCacheManager.Current.GetCachedHeroSilhouetteTexture());
				return;
			}
			IL_44:
			CharacterCode characterCode2 = CharacterCode.CreateFrom(id);
			if (FaceGen.GetMaturityTypeWithAge(characterCode2.BodyProperties.Age) <= BodyMeshMaturityType.Child)
			{
				base.OnTextureCreated(null);
				return;
			}
			int customSizeX = -1;
			int customSizeY = -1;
			if (!string.IsNullOrEmpty(additionalArgs))
			{
				string[] array = additionalArgs.Split(new char[]
				{
					';'
				});
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[]
					{
						'='
					});
					if (array2.Length == 2)
					{
						int num2;
						if (array2[0] == "customSizeX")
						{
							int num;
							if (int.TryParse(array2[1], out num))
							{
								customSizeX = num;
							}
						}
						else if (array2[0] == "customSizeY" && int.TryParse(array2[1], out num2))
						{
							customSizeY = num2;
						}
					}
				}
			}
			base.ThumbnailCreationData = new CharacterThumbnailCreationData(characterCode2, new Action<Texture>(base.OnTextureCreated), new Action(base.OnTextureCreationCancelled), base.IsBig, customSizeX, customSizeY);
			ThumbnailCacheManager.Current.CreateTexture(base.ThumbnailCreationData);
		}
	}
}
