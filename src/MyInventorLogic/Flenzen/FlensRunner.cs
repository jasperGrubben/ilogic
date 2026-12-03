using MyInventorLogic.Core;

namespace MyInventorLogic.Flenzen
{
    // Flenzen feature: orchestration, registered in Bootstrap.
    public static class FlensRunner
    {
        public static void Handle(Input model)
        {
            if (!model.IsValid)
            {
                AppLog.Show("Please enter all dimensions correctly.");
                return;
            }

            var data = new FlensData();
            if (!data.Validate(model)) return;

            if (!(AppLog.ThisApp.ActiveDocument is Inventor.AssemblyDocument))
            {
                AppLog.Show("This rule must run from an assembly document.");
                return;
            }

            var asm = (Inventor.AssemblyDocument)AppLog.ThisApp.ActiveDocument;
            string yTemplate = model.IsSquare ? data.TemplateX : data.TemplateY;

            var yTask = NewTask(asm, model);
            yTask.OutputFolder = data.OutputDir;
            yTask.Start("HoekInY", yTemplate);
            if (!RunPart(yTask)) return;

            var xTask = NewTask(asm, model);
            xTask.OutputFolder = data.OutputDir;
            xTask.Start("HoekInX", data.TemplateX);
            if (!RunPart(xTask)) return;

            SaveIam.SaveCopy(asm, xTask);
            AppLog.Show("The components have been processed.");
        }

        // nieuwe taak met de flens parameter instellingen
        private static PartTask NewTask(Inventor.AssemblyDocument asm, Input model)
        {
            string hole = model.IsSquare ? "d134" : "d87";
            return new PartTask
            {
                Asm = asm,
                Model = model,
                Settings = new[]
                {
                    new ParameterValue("LengteInw", model.InputLength),
                    new ParameterValue(hole, model.InputHoleDiameter),
                    new ParameterValue("d23", model.InputFlangeHeight),
                    new ParameterValue("d24", model.InputFlangeWidth)
                }
            };
        }

        // verwerk en vervang in de assembly
        private static bool RunPart(PartTask task)
        {
            if (!Compair.ProcessTask(task)) return false;
            ReplaceOccurrences(task);
            return true;
        }

        private static void ReplaceOccurrences(PartTask task)
        {
            foreach (Inventor.ComponentOccurrence occ in task.Asm.ComponentDefinition.Occurrences)
            {
                if (occ.Name == task.OccurrenceName)
                    occ.Replace(task.OutputPath, false);
            }
        }
    }
}
