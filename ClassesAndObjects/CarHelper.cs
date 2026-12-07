using System;
using System.Collections.Generic;
using System.Text;

namespace ClassesAndObjects
{
    internal static class CarHelper
    {
        public static List<string> GetAcceptedModels()
        {
            var list = new List<string>() { "Ford", "BMW", "Dacia" };
            return list;
        }
    }
}
