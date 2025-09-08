using System;
using System.Collections.Generic;
using System.Text;

namespace CotlJsonModsLoader.JsonObjects
{
    internal class JsonTrait
    {
        public string name { get; set; }
        public string id { get; set; }
        public string description { get; set; }
        public bool isPositive { get; set; }
        public string flag { get; set; }
        public JsonEvent[] traitEffects { get; set; }

    }
}
