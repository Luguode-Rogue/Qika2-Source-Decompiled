using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using TaleWorlds.Library;
using TaleWorlds.Library.Http;
using TaleWorlds.ServiceDiscovery.Client;

namespace TaleWorlds.Diamond.ClientApplication
{
	// Token: 0x02000042 RID: 66
	public class DiamondClientApplication
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00005834 File Offset: 0x00003A34
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000583C File Offset: 0x00003A3C
		public ApplicationVersion ApplicationVersion { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00005845 File Offset: 0x00003A45
		public ParameterContainer Parameters
		{
			get
			{
				return this._parameters;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000584D File Offset: 0x00003A4D
		// (set) Token: 0x060001BD RID: 445 RVA: 0x00005855 File Offset: 0x00003A55
		public IReadOnlyDictionary<string, string> ProxyAddressMap { get; private set; }

		// Token: 0x060001BE RID: 446 RVA: 0x00005860 File Offset: 0x00003A60
		public DiamondClientApplication(ApplicationVersion applicationVersion, ParameterContainer parameters)
		{
			this.ApplicationVersion = applicationVersion;
			this._parameters = parameters;
			this._clientApplicationObjects = new Dictionary<string, DiamondClientApplicationObject>();
			this._clientObjects = new Dictionary<string, IClient>();
			this.ProxyAddressMap = new Dictionary<string, string>();
			ServicePointManager.DefaultConnectionLimit = 1000;
			ServicePointManager.Expect100Continue = false;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000058B2 File Offset: 0x00003AB2
		public DiamondClientApplication(ApplicationVersion applicationVersion) : this(applicationVersion, new ParameterContainer())
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000058C0 File Offset: 0x00003AC0
		public object GetObject(string name)
		{
			DiamondClientApplicationObject result;
			this._clientApplicationObjects.TryGetValue(name, out result);
			return result;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000058DD File Offset: 0x00003ADD
		public void AddObject(string name, DiamondClientApplicationObject applicationObject)
		{
			this._clientApplicationObjects.Add(name, applicationObject);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000058EC File Offset: 0x00003AEC
		public void Initialize(ClientApplicationConfiguration applicationConfiguration)
		{
			this._parameters = applicationConfiguration.Parameters;
			foreach (string clientConfiguration in applicationConfiguration.Clients)
			{
				this.CreateClient(clientConfiguration, applicationConfiguration.SessionProviderType);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000592C File Offset: 0x00003B2C
		private void CreateClient(string clientConfiguration, SessionProviderType sessionProviderType)
		{
			Type type = DiamondClientApplication.FindType(clientConfiguration);
			object obj = this.CreateClientSessionProvider(clientConfiguration, sessionProviderType, this._parameters);
			IClient value = (IClient)Activator.CreateInstance(type, new object[]
			{
				this,
				obj
			});
			this._clientObjects.Add(clientConfiguration, value);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00005974 File Offset: 0x00003B74
		public object CreateClientSessionProvider(string clientName, SessionProviderType sessionProviderType, ParameterContainer parameters)
		{
			if (sessionProviderType != SessionProviderType.Rest && sessionProviderType != SessionProviderType.ThreadedRest)
			{
				throw new NotImplementedException("Other session provider types are not supported yet.");
			}
			string text;
			parameters.TryGetParameter(clientName + ".Address", out text);
			if (ServiceAddress.IsServiceAddress(text))
			{
				string serviceDiscoveryAddress;
				parameters.TryGetParameter(clientName + ".ServiceDiscovery.Address", out serviceDiscoveryAddress);
				ServiceAddressManager.ResolveAddress(serviceDiscoveryAddress, ref text);
			}
			string text2 = clientName + ".Proxy.";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> keyValuePair in parameters.Iterator)
			{
				if (keyValuePair.Key.StartsWith(text2) && keyValuePair.Key.Length > text2.Length)
				{
					dictionary[keyValuePair.Key.Substring(text2.Length)] = keyValuePair.Value;
				}
			}
			this.ProxyAddressMap = dictionary;
			string text3;
			if (dictionary.TryGetValue(text, out text3))
			{
				text = text3;
			}
			string name;
			IHttpDriver httpDriver;
			if (parameters.TryGetParameter(clientName + ".HttpDriver", out name))
			{
				httpDriver = HttpDriverManager.GetHttpDriver(name);
			}
			else
			{
				httpDriver = HttpDriverManager.GetDefaultHttpDriver();
			}
			if (sessionProviderType == SessionProviderType.Rest)
			{
				return new GenericRestSessionProvider(text, httpDriver);
			}
			return new ThreadedRestSessionFactory(text, httpDriver, parameters);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00005ABC File Offset: 0x00003CBC
		private static Assembly[] GetDiamondAssemblies()
		{
			List<Assembly> list = new List<Assembly>();
			Assembly assembly = typeof(PeerId).Assembly;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			list.Add(assembly);
			foreach (Assembly assembly2 in assemblies)
			{
				AssemblyName[] referencedAssemblies = assembly2.GetReferencedAssemblies();
				for (int j = 0; j < referencedAssemblies.Length; j++)
				{
					if (referencedAssemblies[j].ToString() == assembly.GetName().ToString())
					{
						list.Add(assembly2);
						break;
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00005B4C File Offset: 0x00003D4C
		private static Type FindType(string name)
		{
			Assembly[] diamondAssemblies = DiamondClientApplication.GetDiamondAssemblies();
			Type result = null;
			Assembly[] array = diamondAssemblies;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (Type type in array[i].GetTypesSafe(null))
				{
					if (type.Name == name)
					{
						result = type;
					}
				}
			}
			return result;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00005BC8 File Offset: 0x00003DC8
		public T GetClient<T>(string name) where T : class, IClient
		{
			IClient client;
			if (this._clientObjects.TryGetValue(name, out client))
			{
				return client as T;
			}
			return default(T);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00005BFC File Offset: 0x00003DFC
		public void Update()
		{
			foreach (IClient client in this._clientObjects.Values)
			{
			}
		}

		// Token: 0x040000A5 RID: 165
		private ParameterContainer _parameters;

		// Token: 0x040000A6 RID: 166
		private Dictionary<string, DiamondClientApplicationObject> _clientApplicationObjects;

		// Token: 0x040000A7 RID: 167
		private Dictionary<string, IClient> _clientObjects;
	}
}
