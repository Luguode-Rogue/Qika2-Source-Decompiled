using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200017B RID: 379
	public class QueryData<T> : IQueryData
	{
		// Token: 0x06001424 RID: 5156 RVA: 0x0004A2FE File Offset: 0x000484FE
		public QueryData(Func<T> valueFunc, float lifetime)
		{
			this._cachedValue = default(T);
			this._expireTime = 0f;
			this._lifetime = lifetime;
			this._valueFunc = valueFunc;
			this._syncGroup = null;
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0004A332 File Offset: 0x00048532
		public QueryData(Func<T> valueFunc, float lifetime, T defaultCachedValue)
		{
			this._cachedValue = defaultCachedValue;
			this._expireTime = 0f;
			this._lifetime = lifetime;
			this._valueFunc = valueFunc;
			this._syncGroup = null;
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0004A361 File Offset: 0x00048561
		public void Evaluate(float currentTime)
		{
			this.SetValue(this._valueFunc(), currentTime);
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0004A375 File Offset: 0x00048575
		public void SetValue(T value, float currentTime)
		{
			this._cachedValue = value;
			this._expireTime = currentTime + this._lifetime;
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x0004A38C File Offset: 0x0004858C
		public T GetCachedValue()
		{
			return this._cachedValue;
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x0004A394 File Offset: 0x00048594
		public T GetCachedValueUnlessTooOld()
		{
			return this._cachedValue;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x0004A39C File Offset: 0x0004859C
		public T GetCachedValueWithMaxAge(float age)
		{
			if (Mission.Current.CurrentTime > this._expireTime - this._lifetime + MathF.Min(this._lifetime, age))
			{
				this.Expire();
				return this.Value;
			}
			return this._cachedValue;
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x0004A3D8 File Offset: 0x000485D8
		public T Value
		{
			get
			{
				float currentTime = Mission.Current.CurrentTime;
				if (currentTime >= this._expireTime)
				{
					if (this._syncGroup != null)
					{
						IQueryData[] syncGroup = this._syncGroup;
						for (int i = 0; i < syncGroup.Length; i++)
						{
							syncGroup[i].Evaluate(currentTime);
						}
					}
					this.Evaluate(currentTime);
				}
				return this._cachedValue;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0004A42C File Offset: 0x0004862C
		public void Expire()
		{
			this._expireTime = 0f;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0004A43C File Offset: 0x0004863C
		public static void SetupSyncGroup(params IQueryData[] groupItems)
		{
			for (int i = 0; i < groupItems.Length; i++)
			{
				groupItems[i].SetSyncGroup(groupItems);
			}
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x0004A462 File Offset: 0x00048662
		public void SetSyncGroup(IQueryData[] syncGroup)
		{
			this._syncGroup = syncGroup;
		}

		// Token: 0x04000538 RID: 1336
		private T _cachedValue;

		// Token: 0x04000539 RID: 1337
		private float _expireTime;

		// Token: 0x0400053A RID: 1338
		private readonly float _lifetime;

		// Token: 0x0400053B RID: 1339
		private readonly Func<T> _valueFunc;

		// Token: 0x0400053C RID: 1340
		private IQueryData[] _syncGroup;
	}
}
