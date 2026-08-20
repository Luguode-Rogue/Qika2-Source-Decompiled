using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace NavalDLC
{
	// Token: 0x02000019 RID: 25
	public interface INavalMapSceneWrapper
	{
		// Token: 0x06000113 RID: 275
		List<ValueTuple<CampaignVec2, float>> GetSpawnPoints(string tag);

		// Token: 0x06000114 RID: 276
		Vec2 GetWindAtPosition(Vec2 position);

		// Token: 0x06000115 RID: 277
		void Tick(float dt);
	}
}
