using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Map.DistanceCache
{
	// Token: 0x02000231 RID: 561
	public readonly struct NavigationCacheElement<T> : IEquatable<NavigationCacheElement<T>> where T : ISettlementDataHolder
	{
		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x00095E3C File Offset: 0x0009403C
		public CampaignVec2 PortPosition
		{
			get
			{
				T settlement = this.Settlement;
				return settlement.PortPosition;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x00095E60 File Offset: 0x00094060
		public CampaignVec2 GatePosition
		{
			get
			{
				T settlement = this.Settlement;
				return settlement.GatePosition;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x00095E84 File Offset: 0x00094084
		public string StringId
		{
			get
			{
				T settlement = this.Settlement;
				return settlement.StringId;
			}
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x00095EA5 File Offset: 0x000940A5
		public NavigationCacheElement(T settlement, bool isPortUsed)
		{
			this.Settlement = settlement;
			this.IsPortUsed = isPortUsed;
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x00095EB8 File Offset: 0x000940B8
		public static void Sort(ref NavigationCacheElement<T> settlement1, ref NavigationCacheElement<T> settlement2, out bool isPairChanged)
		{
			isPairChanged = false;
			int num = string.Compare(settlement1.StringId, settlement2.StringId, StringComparison.Ordinal);
			if (num < 0 || (num == 0 && settlement1.IsPortUsed))
			{
				return;
			}
			NavigationCacheElement<T> navigationCacheElement = settlement2;
			NavigationCacheElement<T> navigationCacheElement2 = settlement1;
			settlement1 = navigationCacheElement;
			settlement2 = navigationCacheElement2;
			isPairChanged = true;
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00095F0A File Offset: 0x0009410A
		public override int GetHashCode()
		{
			return this.StringId.GetDeterministicHashCode() * 2 + (this.IsPortUsed ? 1 : 0);
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x00095F28 File Offset: 0x00094128
		public override bool Equals(object obj)
		{
			if (obj is NavigationCacheElement<T>)
			{
				NavigationCacheElement<T> navigationCacheElement = (NavigationCacheElement<T>)obj;
				return this.StringId == navigationCacheElement.StringId && this.IsPortUsed == navigationCacheElement.IsPortUsed;
			}
			return false;
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x00095F6E File Offset: 0x0009416E
		public bool Equals(NavigationCacheElement<T> other)
		{
			return EqualityComparer<T>.Default.Equals(this.Settlement, other.Settlement) && this.IsPortUsed == other.IsPortUsed;
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x00095F98 File Offset: 0x00094198
		public static bool operator ==(NavigationCacheElement<T> left, NavigationCacheElement<T> right)
		{
			return left.Equals(right);
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x00095FA2 File Offset: 0x000941A2
		public static bool operator !=(NavigationCacheElement<T> left, NavigationCacheElement<T> right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040009D6 RID: 2518
		public readonly T Settlement;

		// Token: 0x040009D7 RID: 2519
		public readonly bool IsPortUsed;
	}
}
