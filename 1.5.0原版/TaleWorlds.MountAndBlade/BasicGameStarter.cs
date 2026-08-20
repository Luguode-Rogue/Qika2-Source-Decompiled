using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E6 RID: 486
	public class BasicGameStarter : IGameStarter
	{
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x0006209A File Offset: 0x0006029A
		IEnumerable<GameModel> IGameStarter.Models
		{
			get
			{
				return this._models;
			}
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x000620A2 File Offset: 0x000602A2
		public BasicGameStarter()
		{
			this._models = new List<GameModel>();
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000620B8 File Offset: 0x000602B8
		public T GetModel<T>() where T : GameModel
		{
			for (int i = this._models.Count - 1; i >= 0; i--)
			{
				T result;
				if ((result = (this._models[i] as T)) != null)
				{
					return result;
				}
			}
			return default(T);
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00062107 File Offset: 0x00060307
		public void AddModel(GameModel gameModel)
		{
			this._models.Add(gameModel);
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00062118 File Offset: 0x00060318
		public void AddModel<T>(MBGameModel<T> gameModel) where T : GameModel
		{
			T model = this.GetModel<T>();
			gameModel.Initialize(model);
			this._models.Add(gameModel);
		}

		// Token: 0x040009A3 RID: 2467
		private List<GameModel> _models;
	}
}
