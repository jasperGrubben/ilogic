using Inventor;

namespace MyInventorLogic
{
    // User parameter helpers.
    // The API stores internal units: length = cm, area = cm^2,
    // angle = radian. Convert at the boundary, e.g. SetUserMm.
    public static class Params
    {
        public static double GetUser(Parameters defs, string name)
        {
            return ((UserParameter)defs[name]).Value;
        }

        public static void SetUser(Parameters defs, string name, double value)
        {
            ((UserParameter)defs[name]).Value = value;
        }

        public static void SetUserMm(Parameters defs, string name, double mm)
        {
            SetUser(defs, name, mm / 10.0);
        }
    }
}
