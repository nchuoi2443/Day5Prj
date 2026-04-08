using System;
using UnityEngine;

public static class LifeRefillTimerUtility
{
    public sealed class CountdownTimer
    {
        private int durationSeconds;
        private int startUnix;
        private bool completed;
        private Action onCompleted;

        public int DurationSeconds => durationSeconds;
        public int StartUnix => startUnix;
        public bool IsCompleted => completed;

        public CountdownTimer(int durationSeconds, int startUnix, Action onCompleted)
        {
            this.durationSeconds = Mathf.Max(1, durationSeconds);
            this.startUnix = startUnix;
            this.onCompleted = onCompleted;
            this.completed = false;
        }

        public void Restart(int startUnix, int durationSeconds = -1, Action onCompleted = null)
        {
            this.startUnix = startUnix;
            if (durationSeconds > 0)
            {
                this.durationSeconds = durationSeconds;
            }

            if (onCompleted != null)
            {
                this.onCompleted = onCompleted;
            }

            completed = false;
        }

        public int GetRemaining(int nowUnix)
        {
            if (completed) return 0;

            int elapsed = nowUnix - startUnix;
            int remain = durationSeconds - elapsed;
            return remain > 0 ? remain : 0;
        }

        public void Tick(int nowUnix)
        {
            if (completed) return;
            if (nowUnix - startUnix < durationSeconds) return;

            completed = true;
            onCompleted?.Invoke();
        }
    }

    public static int GetNowUnix()
    {
        DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (int)(DateTime.UtcNow - epoch).TotalSeconds;
    }

    public static void RefreshHealByTime(UserData userData, int refillSecondsPerHeal)
    {
        if (userData == null) return;

        if (refillSecondsPerHeal <= 0) refillSecondsPerHeal = 1;
        if (userData.maxHeal <= 0) userData.maxHeal = 5;
        if (userData.healLeft > userData.maxHeal) userData.healLeft = userData.maxHeal;
        if (userData.healLeft < 0) userData.healLeft = 0;

        if (userData.healLeft >= userData.maxHeal)
        {
            userData.lastHealRefillUnix = 0;
            return;
        }

        int now = GetNowUnix();
        if (userData.lastHealRefillUnix <= 0)
        {
            userData.lastHealRefillUnix = now;
            userData.Save();
            return;
        }

        int elapsed = now - userData.lastHealRefillUnix;
        if (elapsed < refillSecondsPerHeal) return;

        int refillCount = elapsed / refillSecondsPerHeal;
        userData.healLeft = Mathf.Min(userData.maxHeal, userData.healLeft + refillCount);
        userData.lastHealRefillUnix += refillCount * refillSecondsPerHeal;

        if (userData.healLeft >= userData.maxHeal)
            userData.lastHealRefillUnix = 0;

        userData.Save();
    }

    public static string GetRefillText(UserData userData, int refillSecondsPerHeal, bool isHaveHour)
    {
        if (userData == null) return "--:--";
        if (refillSecondsPerHeal <= 0) refillSecondsPerHeal = 1;

        if (userData.healLeft >= userData.maxHeal)
            return "FULL";

        int now = GetNowUnix();
        if (userData.lastHealRefillUnix <= 0)
            return FormatSeconds(refillSecondsPerHeal, isHaveHour);

        int remain = refillSecondsPerHeal - (now - userData.lastHealRefillUnix);
        if (remain < 0) remain = 0;

        return GetRemainText(remain, isHaveHour);
    }

    public static string GetInfiniteHealthText(UserData userData, bool isHaveHour)
    {
        if (userData == null) return isHaveHour ? "00:00:00" : "00:00";

        int remain = userData.GetInfiniteHealthRemainingSeconds();
        return GetRemainText(remain, isHaveHour);
    }

    public static string GetRemainText(int remainSeconds, bool isHaveHour)
    {
        if (remainSeconds <= 0)
            return isHaveHour ? "00:00:00" : "00:00";

        return FormatSeconds(remainSeconds, isHaveHour);
    }

    public static string FormatSeconds(int seconds, bool isHaveHour)
    {
        if (seconds < 0) seconds = 0;

        TimeSpan time = TimeSpan.FromSeconds(seconds);
        int totalHours = (int)time.TotalHours;

        if (isHaveHour)
            return $"{totalHours:D2}:{time.Minutes:D2}:{time.Seconds:D2}";

        return $"{time.Minutes:D2}:{time.Seconds:D2}";
    }
}
