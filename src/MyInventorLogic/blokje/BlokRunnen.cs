using MyInventorLogic.Core;

namespace MyInventorLogic.Blokje
{
    public static class BlokRunner
    {
        public static void Handle(Input model)
        {
            if (!model.IsBlockValid)
            {
                AppLog.Show("Please enter a positive length, width, and height.");
                return;
            }

            var data = new BlokData();
            if (!data.Validate()) return;

            SaveIpt.SaveCopy(model, data);
            AppLog.Show("The block has been processed.");
        }
    }
}