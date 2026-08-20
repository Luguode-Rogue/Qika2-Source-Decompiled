using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000072 RID: 114
	public class MBWorkspace<T> where T : IMBCollection, new()
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0000E801 File Offset: 0x0000CA01
		public T StartUsingWorkspace()
		{
			this._isBeingUsed = true;
			if (this._workspace == null)
			{
				this._workspace = Activator.CreateInstance<T>();
			}
			return this._workspace;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000E828 File Offset: 0x0000CA28
		public void StopUsingWorkspace()
		{
			this._isBeingUsed = false;
			this._workspace.Clear();
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000E842 File Offset: 0x0000CA42
		public T GetWorkspace()
		{
			return this._workspace;
		}

		// Token: 0x04000146 RID: 326
		private bool _isBeingUsed;

		// Token: 0x04000147 RID: 327
		private T _workspace;
	}
}
