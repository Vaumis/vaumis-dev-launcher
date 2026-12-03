using System;
using System.Diagnostics;
using VaumisDevLauncher;
internal static class RouteProfileTests
{
    private static int count;
    private static void Check(bool ok, string description) { if (!ok) throw new Exception(description); count++; }
    private static void Reject(string value) { bool fail = false; try { RouteProfile.ParseProxy(value); } catch (ArgumentException) { fail = true; } Check(fail, "invalid proxy rejected"); }
    private static int Main()
    {
        Reject("socks5://127.0.0.1:1080"); Reject("http://user:pass@127.0.0.1:8080"); Reject("http://localhost:8080/path"); Reject("http://localhost:8080/?secret=x"); Reject("");
        Uri uri = RouteProfile.ParseProxy("http://127.0.0.1:8080");
        var profile = new RouteProfile(uri);
        var psi = new ProcessStartInfo();
        psi.EnvironmentVariables["ALL_PROXY"] = "old";
        psi.EnvironmentVariables["HTTPS_PROXY"] = "old";
        string before = Environment.GetEnvironmentVariable("HTTPS_PROXY");
        profile.Apply(psi);
        Check(psi.EnvironmentVariables["HTTPS_PROXY"] == uri.AbsoluteUri, "HTTPS scope");
        Check(psi.EnvironmentVariables["WSS_PROXY"] == uri.AbsoluteUri, "WebSocket scope");
        Check(!psi.EnvironmentVariables.ContainsKey("ALL_PROXY"), "old child ALL_PROXY removed");
        Check(Environment.GetEnvironmentVariable("HTTPS_PROXY") == before, "parent unchanged");
        new RouteProfile(null).Apply(psi);
        Check(!psi.EnvironmentVariables.ContainsKey("HTTPS_PROXY"), "direct child clears inherited proxy");
        Check(RouteProfile.IsReachableStatus(200), "success");
        Check(RouteProfile.IsReachableStatus(401), "auth required is reachability only");
        Check(!RouteProfile.IsReachableStatus(403), "blocked");
        Check(!RouteProfile.IsReachableStatus(407), "proxy auth required");
        Check(!RouteProfile.IsReachableStatus(429), "rate limit");
        Check(!RouteProfile.IsReachableStatus(503), "unavailable");
        Console.WriteLine("PASS: " + count + " route-profile assertions");
        return 0;
    }
}
