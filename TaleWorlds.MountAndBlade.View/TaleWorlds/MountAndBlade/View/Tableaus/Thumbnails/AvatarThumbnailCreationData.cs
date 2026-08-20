using System;
using TaleWorlds.PlayerServices.Avatar;

namespace TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails
{
	// Token: 0x0200003C RID: 60
	public class AvatarThumbnailCreationData : ThumbnailCreationData
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000EEAD File Offset: 0x0000D0AD
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000EEB5 File Offset: 0x0000D0B5
		public string AvatarID { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000EEBE File Offset: 0x0000D0BE
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000EEC6 File Offset: 0x0000D0C6
		public byte[] AvatarBytes { get; private set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000EECF File Offset: 0x0000D0CF
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000EED7 File Offset: 0x0000D0D7
		public uint Width { get; private set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
		public uint Height { get; private set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000EEF1 File Offset: 0x0000D0F1
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000EEF9 File Offset: 0x0000D0F9
		public AvatarData.ImageType ImageType { get; private set; }

		// Token: 0x0600022D RID: 557 RVA: 0x0000EF02 File Offset: 0x0000D102
		public AvatarThumbnailCreationData(string avatarID, byte[] avatarBytes, uint width, uint height, AvatarData.ImageType imageType) : base(avatarID, null, null)
		{
			this.AvatarID = avatarID;
			this.AvatarBytes = avatarBytes;
			this.Width = width;
			this.Height = height;
			this.ImageType = imageType;
		}
	}
}
