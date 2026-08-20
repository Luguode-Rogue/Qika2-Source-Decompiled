using System;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x02000217 RID: 535
	public abstract class CharacterCreationStageBase
	{
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x000939DD File Offset: 0x00091BDD
		// (set) Token: 0x060020AA RID: 8362 RVA: 0x000939E5 File Offset: 0x00091BE5
		public ICharacterCreationStageListener Listener { get; set; }

		// Token: 0x060020AB RID: 8363 RVA: 0x000939EE File Offset: 0x00091BEE
		protected internal virtual void OnFinalize()
		{
			ICharacterCreationStageListener listener = this.Listener;
			if (listener == null)
			{
				return;
			}
			listener.OnStageFinalize();
		}
	}
}
