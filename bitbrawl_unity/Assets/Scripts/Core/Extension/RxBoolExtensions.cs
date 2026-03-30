using System;
using UniRx;

namespace Utilities.Extensions
{
    public static class RxBoolExtensions
    {
        public static IObservable<bool> Invert(this IObservable<bool> source)
        {
            return source.Select(x => !x);
        }

        public static IObservable<bool> WhenTrue(this IObservable<bool> source)
        {
            return source.Where(x => x);
        }

        public static IObservable<bool> WhereFalse(this IObservable<bool> source)
        {
            return source.Where(x => !x);
        }
    }
}