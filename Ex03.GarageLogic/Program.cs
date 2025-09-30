using Ex03.GarageLogic;
using Ex03.GarageLogic.GarageSpace;

namespace Ex03.ConsoleUI
{
    public static class Program
    {
        public static void Main()
        {
            GarageUI ui = new GarageUI(new Garage());
            ui.Run();
        }
    }
}
