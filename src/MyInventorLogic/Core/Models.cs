using System.Globalization;

namespace MyInventorLogic.Core
{
    // Framework models: input, task and value objects, shared by every feature.
    public class Input
    {
        public double InputLength { get; set; }
        public double InputWidth { get; set; }
        public double InputHeight { get; set; }
        public double InputFlangeHeight { get; set; }
        public double InputFlangeWidth { get; set; }
        public double InputHoleDiameter { get; set; }

        public bool IsValid
            => InputLength > 0 && InputWidth > 0 && InputFlangeHeight > 0
               && InputFlangeWidth > 0 && InputHoleDiameter > 0;

        public bool IsBlockValid
            => InputLength > 0 && InputWidth > 0 && InputHeight > 0;

        public bool IsSquare => InputLength == InputWidth;
    }

    public class PartTask
    {
        public Inventor.AssemblyDocument Asm { get; set; }
        public Input Model { get; set; }
        public string OutputFolder { get; set; }
        public string PartName { get; set; }
        public string TemplatePath { get; set; }
        public string OccurrenceName { get; set; }
        public string OutputPath { get; set; }
        public ParameterValue[] Settings { get; set; }

        // naam en template van dit onderdeel
        public void Start(string name, string template)
        {
            PartName = name;
            TemplatePath = template;
        }
    }

    public class ParameterValue
    {
        public string Name { get; }
        public double Value { get; }

        public ParameterValue(string name, double value)
        {
            Name = name;
            Value = value;
        }
    }

    public static class NumberHelper
    {
        // Invariant culture: used for file names (dot as decimal separator)
        public static string FileNumber(double value)
            => value.ToString(CultureInfo.InvariantCulture);

        public static string MmText(double value)
            => value.ToString(CultureInfo.CurrentCulture) + " mm";

        // bestandsnaam opbouwen uit alle afmetingen
        public static string FileKey(Input model)
            => FileNumber(model.InputLength) + "x" + FileNumber(model.InputWidth) + "_"
               + FileNumber(model.InputFlangeHeight) + "_" + FileNumber(model.InputFlangeWidth) + "_"
               + FileNumber(model.InputHoleDiameter);

        public static string BlockFileKey(Input model)
            => FileNumber(model.InputLength) + "x" + FileNumber(model.InputWidth) + "x"
               + FileNumber(model.InputHeight);
    }
}
