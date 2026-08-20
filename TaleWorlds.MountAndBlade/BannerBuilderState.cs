using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200023D RID: 573
	public class BannerBuilderState : GameState
	{
		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x00076985 File Offset: 0x00074B85
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x00076988 File Offset: 0x00074B88
		public string DefaultBannerKey { get; }

		// Token: 0x06002179 RID: 8569 RVA: 0x00076990 File Offset: 0x00074B90
		public BannerBuilderState()
		{
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x00076998 File Offset: 0x00074B98
		public BannerBuilderState(string defaultBannerKey)
		{
			this.DefaultBannerKey = defaultBannerKey;
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x000769A7 File Offset: 0x00074BA7
		protected override void OnActivate()
		{
			base.OnActivate();
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x000769AF File Offset: 0x00074BAF
		protected override void OnFinalize()
		{
			base.OnFinalize();
		}
	}
}
