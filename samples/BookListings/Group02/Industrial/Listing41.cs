using CP.Collections;
using System.Reactive.Linq;

namespace BookListings.Industrial;
public static class Listing41
{
    public static float Run()
    {
        using var state = new HashTableRx(useUpperCase: false);
        state["Machine.Running"] = true;
        state["Machine.Temperature.PV"] = 26.4f;
        var observed = 0f;
        using var temperature = state.Observe<float>("Machine.Temperature.PV", static value => Convert.ToSingle(value)).Subscribe(value => observed = value);
        state.Value("Machine.Temperature.PV", 28.0f);
        return observed;
    }
}


