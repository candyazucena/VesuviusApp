using System;

namespace VesuviusApp.Client.Store.SharedModels
{
    public static class Extensions
    {
        public static int? GetPartCountInBoxSet(decimal? standard, decimal? set, decimal? value)
        {
            if (!set.HasValue || !value.HasValue || !standard.HasValue)
                return null;

            decimal diff = set.Value - value.Value;
            var div = Divide(diff, standard.Value);
            var rem = Remainder(diff, standard.Value);

            if (!div.HasValue)
                return null;

            if (!rem.HasValue)
                return null;

            int result = div.Value < 1 ? (int)rem.Value : (int)standard;
            return result;
        }
        public static int? GetPartCount(decimal? unit, decimal? total)
        {
            if (!unit.HasValue || !total.HasValue)
                return null;

            var div = Divide(total.Value, unit.Value);

            if (!div.HasValue)
                return null;

            int result = (int)Math.Round(div.Value);
            return result;
        }

        public static decimal? Divide(decimal dividend, decimal divisor)
        {
            if (divisor == 0)
                return null;

            return dividend / divisor;
        }

        public static decimal? Remainder(decimal dividend, decimal divisor)
        {
            if (divisor == 0)
                return null;

            return dividend % divisor;
        }
    }
}
