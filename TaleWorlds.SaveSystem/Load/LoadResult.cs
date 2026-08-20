using System;
using System.Collections.Generic;
using System.Linq;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x0200003C RID: 60
	public class LoadResult
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000C34D File Offset: 0x0000A54D
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000C355 File Offset: 0x0000A555
		public object Root { get; private set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000C35E File Offset: 0x0000A55E
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000C366 File Offset: 0x0000A566
		public bool Successful { get; private set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000C36F File Offset: 0x0000A56F
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000C377 File Offset: 0x0000A577
		public LoadError[] Errors { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000C380 File Offset: 0x0000A580
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000C388 File Offset: 0x0000A588
		public MetaData MetaData { get; private set; }

		// Token: 0x06000260 RID: 608 RVA: 0x0000C391 File Offset: 0x0000A591
		private LoadResult()
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C399 File Offset: 0x0000A599
		internal static LoadResult CreateSuccessful(object root, MetaData metaData, LoadCallbackInitializator loadCallbackInitializator)
		{
			return new LoadResult
			{
				Root = root,
				Successful = true,
				MetaData = metaData,
				_loadCallbackInitializator = loadCallbackInitializator
			};
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		internal static LoadResult CreateFailed(IEnumerable<LoadError> errors)
		{
			return new LoadResult
			{
				Successful = false,
				Errors = errors.ToArray<LoadError>()
			};
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C3D6 File Offset: 0x0000A5D6
		public void InitializeObjects()
		{
			this._loadCallbackInitializator.InitializeObjects();
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C3E3 File Offset: 0x0000A5E3
		public void AfterInitializeObjects()
		{
			this._loadCallbackInitializator.AfterInitializeObjects();
		}

		// Token: 0x040000B9 RID: 185
		private LoadCallbackInitializator _loadCallbackInitializator;
	}
}
