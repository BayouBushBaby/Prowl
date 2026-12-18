// This file is part of the Prowl Game Engine
// Licensed under the MIT License. See the LICENSE file in the project root for details.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

using static Prowl.PaperUI.PaperID;


namespace Prowl.PaperUI;

public readonly struct PaperID
{
    public static readonly PaperID Empty;

    public readonly int Value;

    private PaperID(int value) => Value = value;

    public override int GetHashCode() => Value;

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);

    public static implicit operator PaperID(int i) => new(i);

    public static explicit operator int(PaperID id) => id.Value;

    public static implicit operator PaperID(string? s)
    {
        if (string.IsNullOrEmpty(s)) return Empty;
        else return new(s.GetHashCode());
    }



    public PaperID With(Arg arg)
        => Combine(this, arg);

    public PaperID With(Arg arg1, Arg arg2)
        => Combine(this, arg1, arg2);

    public PaperID With(Arg arg1, Arg arg2, Arg arg3)
        => Combine(this, arg1, arg2, arg3);

    public PaperID With(Arg arg1, Arg arg2, Arg arg3, Arg arg4)
        => Combine(this, arg1, arg2, arg3, arg4);

    public PaperID With(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5)
        => Combine(this, arg1, arg2, arg3, arg4, arg5);

    public PaperID With(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5, Arg arg6)
        => Combine(this, arg1, arg2, arg3, arg4, arg5, arg6);

    public PaperID With(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5, Arg arg6, Arg arg7)
        => Combine(this, arg1, arg2, arg3, arg4, arg5, arg6, arg7);



    public static PaperID Combine(Arg arg)
       => new(HashCode.Combine(arg._hash));

    public static PaperID Combine(Arg arg1, Arg arg2)
        => new(HashCode.Combine(arg1._hash, arg2._hash));

    public static PaperID Combine(Arg arg1, Arg arg2, Arg arg3)
        => new(HashCode.Combine(arg1._hash, arg2._hash, arg3._hash));

    public static PaperID Combine(Arg arg1, Arg arg2, Arg arg3, Arg arg4)
        => new(HashCode.Combine(arg1._hash, arg2._hash, arg3._hash, arg4._hash));

    public static PaperID Combine(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5)
        => new(HashCode.Combine(arg1._hash, arg2._hash, arg3._hash, arg4._hash, arg5._hash));

    public static PaperID Combine(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5, Arg arg6)
        => new(HashCode.Combine(arg1._hash, arg2._hash, arg3._hash, arg4._hash, arg5._hash, arg6._hash));

    public static PaperID Combine(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5, Arg arg6, Arg arg7)
        => new(HashCode.Combine(arg1._hash, arg2._hash, arg3._hash, arg4._hash, arg5._hash, arg6._hash, arg7._hash));

    public static PaperID Combine(Arg arg1, Arg arg2, Arg arg3, Arg arg4, Arg arg5, Arg arg6, Arg arg7, Arg arg8)
        => new(HashCode.Combine(arg1._hash, arg2._hash, arg3._hash, arg4._hash, arg5._hash, arg6._hash, arg7._hash, arg8._hash));



    public readonly ref struct Arg
    {
        public static Arg Empty => new();
        internal readonly int _hash;
        internal Arg(int hash) => _hash = hash;

        public static implicit operator Arg(byte i) => new(i);

        public static implicit operator Arg(int i) => new(i);

        public static implicit operator Arg(PaperID id) => new(id.Value);

        public static implicit operator Arg(string? s)
            => string.IsNullOrEmpty(s) ? Empty : new(s.GetHashCode());
    }

}
