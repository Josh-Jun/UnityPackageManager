/* *
 * ===============================================
 * author      : Junzi@macbook
 * e-mail      : shijun_z@163.com
 * create time : 2026年9月25 11:32
 * function    : 
 * ===============================================
 * */

using System;

public static class CrossAssemblyEventArgsData
{
    public static CrossAssemblyEventArgsData<T> Create<T>(T arg)
    {
        return new CrossAssemblyEventArgsData<T>(arg);
    }
    public static CrossAssemblyEventArgsDataBase Create<T1, T2>(T1 arg1, T2 arg2)
    {
        return new CrossAssemblyEventArgsData<T1, T2>(arg1, arg2);
    }
    public static CrossAssemblyEventArgsDataBase Create<T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3)
    {
        return new CrossAssemblyEventArgsData<T1, T2, T3>(arg1, arg2, arg3);
    }
    public static CrossAssemblyEventArgsDataBase Create<T1, T2, T3, T4>(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        return new CrossAssemblyEventArgsData<T1, T2, T3, T4>(arg1, arg2, arg3, arg4);
    }
}

[Serializable]
public class CrossAssemblyEventArgsData<T> : CrossAssemblyEventArgsDataBase
{
    public T Arg;
    public CrossAssemblyEventArgsData(T arg)
    {
        this.Arg = arg;
    }
}

[Serializable]
public class CrossAssemblyEventArgsData<T1, T2> : CrossAssemblyEventArgsDataBase
{
    public T1 Arg1;
    public T2 Arg2;
    public CrossAssemblyEventArgsData(T1 arg1, T2 arg2)
    {
        this.Arg1 = arg1;
        this.Arg2 = arg2;
    }
}

[Serializable]
public class CrossAssemblyEventArgsData<T1, T2, T3> : CrossAssemblyEventArgsDataBase
{
    public T1 Arg1;
    public T2 Arg2;
    public T3 Arg3;
    public CrossAssemblyEventArgsData(T1 arg1, T2 arg2, T3 arg3)
    {
        this.Arg1 = arg1;
        this.Arg2 = arg2;
        this.Arg3 = arg3;
    }
}

[Serializable]
public class CrossAssemblyEventArgsData<T1, T2, T3, T4> : CrossAssemblyEventArgsDataBase
{
    public T1 Arg1;
    public T2 Arg2;
    public T3 Arg3;
    public T4 Arg4;
    public CrossAssemblyEventArgsData(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        this.Arg1 = arg1;
        this.Arg2 = arg2;
        this.Arg3 = arg3;
        this.Arg4 = arg4;
    }
}