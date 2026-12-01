using Ecs.BgJob;

int failures = 0;

void Check(string name, bool condition)
{
    if (condition)
    {
        Console.WriteLine($"PASS: {name}");
    }
    else
    {
        failures++;
        Console.WriteLine($"FAIL: {name}");
    }
}

void CheckEq<T>(string name, T expected, T actual)
{
    bool equal = expected is null ? actual is null : expected.Equals(actual);
    if (equal)
    {
        Console.WriteLine($"PASS: {name} (期望 {expected})");
    }
    else
    {
        failures++;
        Console.WriteLine($"FAIL: {name} (期望 {expected}，实际 {actual})");
    }
}

// ---------- DispatchRetryPolicy：失败退避 ----------
CheckEq("第1次失败后等待 2s", 2000, DispatchRetryPolicy.DelayBeforeRetryMs(1));
CheckEq("第2次失败后等待 5s", 5000, DispatchRetryPolicy.DelayBeforeRetryMs(2));
CheckEq("第3次失败后等待 10s", 10000, DispatchRetryPolicy.DelayBeforeRetryMs(3));
CheckEq("第4次失败后等待 20s", 20000, DispatchRetryPolicy.DelayBeforeRetryMs(4));
CheckEq("第5次失败后等待 30s（封顶）", 30000, DispatchRetryPolicy.DelayBeforeRetryMs(5));
CheckEq("超上限后仍封顶 30s", 30000, DispatchRetryPolicy.DelayBeforeRetryMs(99));
CheckEq("非法输入（0 次）按第1次处理 2s", 2000, DispatchRetryPolicy.DelayBeforeRetryMs(0));

// ---------- DispatchRetryPolicy：失败上限 ----------
Check("第4次失败后不应放弃", !DispatchRetryPolicy.ShouldAbort(4));
Check("第5次失败后应放弃", DispatchRetryPolicy.ShouldAbort(5));
Check("超过上限仍应放弃", DispatchRetryPolicy.ShouldAbort(6));
CheckEq("失败上限为 5", 5, DispatchRetryPolicy.MaxConsecutiveFailures);

// ---------- 汇总 ----------
Console.WriteLine();
if (failures == 0)
{
    Console.WriteLine($"全部通过（{failures} 个失败）");
}
else
{
    Console.WriteLine($"存在 {failures} 个失败断言");
}

return failures;
