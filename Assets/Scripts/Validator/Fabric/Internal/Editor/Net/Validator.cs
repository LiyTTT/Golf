using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Fabric.Internal.Editor.Net
{
	public class Validator
	{
		private static readonly HashSet<string> ValidCommonNames = new HashSet<string> { "fabric.io", "*.fabric.io", "*.crashlytics.com", "*.google-analytics.com" };

		private static readonly HashSet<string> SkipChainValidationCommonNames = new HashSet<string> { "ssl.google-analytics.com" };

		public static bool Initialize(string dataPath)
		{
			string fileName = dataPath + "/Fabric/Managed/Certificates/DigiCertHighAssuranceEVRootCA".Replace('/', Path.DirectorySeparatorChar);
			string fileName2 = dataPath + "/Fabric/Managed/Certificates/GeoTrustGlobalCA".Replace('/', Path.DirectorySeparatorChar);
			X509Store x509Store = new X509Store(StoreName.Root, StoreLocation.CurrentUser);
			try
			{
				x509Store.Open(OpenFlags.ReadWrite);
				X509Certificate2 certificate = new X509Certificate2(fileName);
				X509Certificate2 certificate2 = new X509Certificate2(fileName2);
				x509Store.Remove(certificate);
				x509Store.Remove(certificate2);
				x509Store.Add(certificate);
				x509Store.Add(certificate2);
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				x509Store.Close();
			}
			return true;
		}

		private static bool ValidationCallback(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors errors)
		{
			if (!(sender is WebRequest))
			{
				return errors == SslPolicyErrors.None;
			}
			X509Certificate2 x509Certificate = new X509Certificate2(cert);
			chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
			string dnsSafeHost = (sender as WebRequest).RequestUri.DnsSafeHost;
			string text = x509Certificate.GetNameInfo(X509NameType.DnsName, false).ToString();
			if (!ValidCommonNames.Contains(text))
			{
				return errors == SslPolicyErrors.None;
			}
			if (!ValidateHost(dnsSafeHost, text))
			{
				return false;
			}
			try
			{
				return SkipChainValidationCommonNames.Contains(dnsSafeHost) || chain.Build(x509Certificate);
			}
			catch (Exception)
			{
			}
			return false;
		}

		private static bool ValidateHost(string requestHost, string commonName)
		{
			if (commonName.StartsWith("*."))
			{
				return ValidateHostWildcard(requestHost, commonName.Substring(2));
			}
			return requestHost.Equals(commonName, StringComparison.OrdinalIgnoreCase);
		}

		private static bool ValidateHostWildcard(string requestHost, string commonName)
		{
			if (string.IsNullOrEmpty(requestHost) || string.IsNullOrEmpty(commonName))
			{
				return false;
			}
			return requestHost.Equals(commonName, StringComparison.OrdinalIgnoreCase) || ValidateHostWildcard(requestHost.Split('.'), commonName.Split('.'));
		}

		private static bool ValidateHostWildcard(string[] requestHostParts, string[] commonNameParts)
		{
			if (requestHostParts.Length > commonNameParts.Length + 1 || requestHostParts.Length < commonNameParts.Length)
			{
				return false;
			}
			return CompareArrays(requestHostParts, requestHostParts.Length, commonNameParts, commonNameParts.Length);
		}

		private static bool CompareArrays(string[] a, int aLength, string[] b, int bLength)
		{
			if (aLength == 0 || bLength == 0)
			{
				return true;
			}
			if (a[aLength - 1].Equals(b[bLength - 1], StringComparison.OrdinalIgnoreCase))
			{
				return CompareArrays(a, aLength - 1, b, bLength - 1);
			}
			return false;
		}

		private static void InstallValidationCallback()
		{
			ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(ValidationCallback));
		}

		private static void UninstallValidationCallback()
		{
			ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Remove(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(ValidationCallback));
		}

		public static T MakeRequest<T>(Func<T> request)
		{
			return MakeRequest(request, (Exception e) =>
			{
				throw e;
			});
		}

		public static T MakeRequest<T>(Func<T> request, Action<Exception> onFailure)
		{
			try
			{
				InstallValidationCallback();
				return request();
			}
			catch (Exception obj)
			{
				onFailure(obj);
				return default(T);
			}
			finally
			{
				UninstallValidationCallback();
			}
		}
	}
}
