using System;
using UnityEngine;

[Serializable]
public struct FixedPoint
{
    [SerializeField]
    private long value;
    public const int SCALE = 10000; // 4位小数精度，可以根据需要调整

    public FixedPoint(int i)
    {
        value = (long)i * SCALE;
    }

    public FixedPoint(float f)
    {
        value = (long)(f * SCALE + 0.5f); // 四舍五入
    }

    public FixedPoint(double d)
    {
        value = (long)(d * SCALE + 0.5);
    }

    public static FixedPoint operator +(FixedPoint a, FixedPoint b)
    {
        return new FixedPoint { value = a.value + b.value };
    }

    public static FixedPoint operator -(FixedPoint a, FixedPoint b)
    {
        return new FixedPoint { value = a.value - b.value };
    }

    public static FixedPoint operator *(FixedPoint a, FixedPoint b)
    {
        return new FixedPoint { value = (a.value * b.value) / SCALE };
    }

    public static FixedPoint operator /(FixedPoint a, FixedPoint b)
    {
        return new FixedPoint { value = (a.value * SCALE) / b.value };
    }

    public static bool operator ==(FixedPoint a, FixedPoint b)
    {
        return a.value == b.value;
    }

    public static bool operator !=(FixedPoint a, FixedPoint b)
    {
        return a.value != b.value;
    }

    public static bool operator <(FixedPoint a, FixedPoint b)
    {
        return a.value < b.value;
    }

    public static bool operator >(FixedPoint a, FixedPoint b)
    {
        return a.value > b.value;
    }

    public static bool operator <=(FixedPoint a, FixedPoint b)
    {
        return a.value <= b.value;
    }

    public static bool operator >=(FixedPoint a, FixedPoint b)
    {
        return a.value >= b.value;
    }

    public static implicit operator float(FixedPoint fp)
    {
        return (float)fp.value / SCALE;
    }

    public static implicit operator double(FixedPoint fp)
    {
        return (double)fp.value / SCALE;
    }

    public static implicit operator int(FixedPoint fp)
    {
        return (int)(fp.value / SCALE);
    }

    public override bool Equals(object obj)
    {
        if (obj is FixedPoint fp)
        {
            return this == fp;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return value.GetHashCode();
    }

    public override string ToString()
    {
        return ((float)this).ToString();
    }

    public static FixedPoint Abs(FixedPoint fp)
    {
        return new FixedPoint { value = Math.Abs(fp.value) };
    }

    public static FixedPoint Min(FixedPoint a, FixedPoint b)
    {
        return a < b ? a : b;
    }

    public static FixedPoint Max(FixedPoint a, FixedPoint b)
    {
        return a > b ? a : b;
    }
}