using System;
using System.Diagnostics;

namespace VaumisDevLauncher
{
    // One scan owns a generation. A network change or newer scan invalidates it.
    // The clock is monotonic in production and injectable for offline tests.
    internal sealed class RouteSessionGuard
    {
        private readonly object gate = new object();
        private readonly Func<long> clock;
        private readonly long maxAgeMs;
        private long generation;
        private long verifiedAt;
        private bool pending;
        private bool verified;
        private bool refreshCaptured;
        private long refreshStartedAt;

        internal RouteSessionGuard(long maxAgeMs)
            : this(maxAgeMs, NewClock()) { }

        internal RouteSessionGuard(long maxAgeMs, Func<long> clock)
        {
            if (maxAgeMs <= 0) throw new ArgumentOutOfRangeException("maxAgeMs");
            if (clock == null) throw new ArgumentNullException("clock");
            this.clock = clock;
            this.maxAgeMs = maxAgeMs;
        }

        private static Func<long> NewClock()
        {
            Stopwatch watch = Stopwatch.StartNew();
            return delegate { return watch.ElapsedMilliseconds; };
        }

        internal long Begin()
        {
            lock (gate)
            {
                generation++;
                pending = true;
                verified = false;
                refreshCaptured = false;
                return generation;
            }
        }

        internal void Invalidate()
        {
            lock (gate)
            {
                generation++;
                pending = false;
                verified = false;
                refreshCaptured = false;
            }
        }

        internal bool TryComplete(long scanGeneration)
        {
            lock (gate)
            {
                if (!pending || scanGeneration != generation) return false;
                verifiedAt = clock();
                pending = false;
                verified = true;
                return true;
            }
        }

        // Background renewal must never revive an invalidated or expired generation.
        internal bool TryCaptureFresh(out long capturedGeneration)
        {
            lock(gate)
            {
                capturedGeneration=generation;
                return IsFresh();
            }
        }

        internal bool TryRenew(long capturedGeneration)
        {
            lock(gate)
            {
                if(capturedGeneration!=generation||!IsFresh())return false;
                verifiedAt=clock();
                refreshCaptured=false;
                generation++;
                return true;
            }
        }

        // Complete a fresh, independently verified background scan even if the old
        // launch authorization expired during the scan. A newer generation always wins.
        internal bool TryCompleteRefresh(long capturedGeneration, long startedAt)
        {
            lock(gate)
            {
                long now=clock();
                if(capturedGeneration!=generation||pending||!refreshCaptured||startedAt!=refreshStartedAt)return false;
                refreshCaptured=false;
                if(startedAt<verifiedAt||now<startedAt||now-startedAt>=maxAgeMs)return false;
                verifiedAt=now;verified=true;generation++;return true;
            }
        }

        internal bool TryCaptureRefresh(out long capturedGeneration,out long startedAt)
        {
            lock(gate)
            {
                capturedGeneration=generation;startedAt=clock();
                refreshCaptured=IsFresh();refreshStartedAt=startedAt;return refreshCaptured;
            }
        }

        internal bool TryRevoke(long capturedGeneration)
        {
            lock(gate)
            {
                if(capturedGeneration!=generation)return false;
                Invalidate();
                return true;
            }
        }

        internal bool IsFresh()
        {
            lock (gate)
            {
                if (!verified) return false;
                long now = clock();
                if (now < verifiedAt || now - verifiedAt >= maxAgeMs)
                {
                    verified = false;
                    if(now<verifiedAt)refreshCaptured=false;
                    return false;
                }
                return true;
            }
        }
    }
}
