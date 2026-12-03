using System;
using System.Diagnostics;
using System.Net;
using System.Threading;

namespace VaumisDevLauncher
{
    internal sealed class RouteProfile
    {
        private readonly Uri proxy;
        private static readonly string[] Names = { "HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY", "WS_PROXY", "WSS_PROXY", "NO_PROXY" };
        internal RouteProfile(Uri proxy) { this.proxy = proxy; }
        internal string Description { get { return proxy == null ? "Direct / OS-managed route (not proof of VPN)" : "Explicit HTTP proxy"; } }
        internal static Uri ParseProxy(string raw)
        {
            Uri uri;
            if (String.IsNullOrWhiteSpace(raw) || !Uri.TryCreate(raw.Trim(), UriKind.Absolute, out uri) ||
                uri.Scheme != "http" || uri.Port <= 0 || !String.IsNullOrEmpty(uri.UserInfo) ||
                uri.AbsolutePath != "/" || !String.IsNullOrEmpty(uri.Query) || !String.IsNullOrEmpty(uri.Fragment))
                throw new ArgumentException("Enter a configured HTTP proxy URI without credentials, path or query.");
            return uri;
        }
        internal static RouteProfile Select(string mode, string manual, Uri[] destinations)
        {
            if (mode == "Direct") return new RouteProfile(null);
            if (mode == "Manual") return new RouteProfile(ParseProxy(manual));
            if (mode != "System") throw new ArgumentException("Select a route.");
            IWebProxy system = WebRequest.GetSystemWebProxy();
            Uri selected = null;
            foreach (Uri destination in destinations)
            {
                if (system.IsBypassed(destination))
                    throw new InvalidOperationException("System proxy bypasses an endpoint. Select Direct explicitly if authorized.");
                Uri actual = ParseProxy(system.GetProxy(destination).AbsoluteUri);
                if (selected != null && !selected.Equals(actual))
                    throw new InvalidOperationException("Different system proxy routes cannot be represented by one CLI environment.");
                selected = actual;
            }
            if (selected == null) throw new InvalidOperationException("No configured system proxy found.");
            return new RouteProfile(selected);
        }
        internal void Apply(ProcessStartInfo psi)
        {
            // Child only; leave parent, user and machine settings intact.
            foreach (string name in Names) psi.EnvironmentVariables.Remove(name);
            if (proxy != null)
            {
                psi.EnvironmentVariables["HTTP_PROXY"] = proxy.AbsoluteUri;
                psi.EnvironmentVariables["HTTPS_PROXY"] = proxy.AbsoluteUri;
                psi.EnvironmentVariables["WS_PROXY"] = proxy.AbsoluteUri;
                psi.EnvironmentVariables["WSS_PROXY"] = proxy.AbsoluteUri;
            }
            psi.EnvironmentVariables["NO_PROXY"] = "localhost,127.0.0.1,::1";
        }
        internal static bool IsReachableStatus(int code)
        {
            // Authentication is not verified by an unauthenticated HEAD response.
            return (code >= 200 && code < 400) || code == 401 || code == 404 || code == 405;
        }
        internal int Probe(Uri endpoint, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(endpoint);
            request.Method = "HEAD";
            request.AllowAutoRedirect = false;
            request.Timeout = 10000;
            request.ReadWriteTimeout = 10000;
            request.Proxy = proxy == null ? null : new WebProxy(proxy);
            request.KeepAlive = false;
            using (token.Register(delegate { request.Abort(); }))
            {
                try
                {
                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                        return (int)response.StatusCode;
                }
                catch (WebException ex)
                {
                    token.ThrowIfCancellationRequested();
                    using (HttpWebResponse response = ex.Response as HttpWebResponse)
                        return response == null ? 0 : (int)response.StatusCode;
                }
            }
        }
    }
}
