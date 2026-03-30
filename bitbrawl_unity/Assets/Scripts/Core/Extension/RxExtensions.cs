using System;
using UniRx;
using UnityEngine.UI;

namespace Utilities.Extensions
{
    public static class RxExtensions
    {
        public static IObservable<T> WhereNotNull<T>(this IObservable<T> source) where T : class
        {
            return source.Where(x => x != null);
        }

        public static IDisposable TwoWayBind(this Slider slider, IReactiveProperty<float> property)
        {
            var d1 = property.Subscribe(slider.SetValueWithoutNotify);
            var d2 = slider.onValueChanged.AsObservable().Subscribe(value => property.Value = value);

            return StableCompositeDisposable.Create(d1, d2);
        }
    }
}