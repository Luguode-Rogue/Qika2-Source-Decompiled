using System;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000091 RID: 145
	public struct MeetingSceneData
	{
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00056669 File Offset: 0x00054869
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x00056671 File Offset: 0x00054871
		public string SceneID { get; private set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x0005667A File Offset: 0x0005487A
		// (set) Token: 0x060012B7 RID: 4791 RVA: 0x00056682 File Offset: 0x00054882
		public string CultureString { get; private set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0005668B File Offset: 0x0005488B
		public CultureObject Culture
		{
			get
			{
				return MBObjectManager.Instance.GetObject<CultureObject>(this.CultureString);
			}
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0005669D File Offset: 0x0005489D
		public MeetingSceneData(string sceneID, string cultureString)
		{
			this.SceneID = sceneID;
			this.CultureString = cultureString;
		}
	}
}
