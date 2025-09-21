namespace FnfAutoPlayer.Class
{
    public class JsonConfig
    {
        public class Config
        {
            public class Root
            {
                
            }
        }

        public class OfficialChart
        {
            public class Root
            {
                public JsonConfig.OfficialChart.Notes notes { get; set; }
            }

            public class Notes
            {
                public JsonConfig.OfficialChart.NoteInfo[] easy { get; set; }
                public JsonConfig.OfficialChart.NoteInfo[] normal { get; set; }
                public JsonConfig.OfficialChart.NoteInfo[] hard { get; set; }
                public JsonConfig.OfficialChart.NoteInfo[] erect { get; set; }
                public JsonConfig.OfficialChart.NoteInfo[] nightmare { get; set; }
                public JsonConfig.OfficialChart.NoteInfo[] EXCEPTION { get; set; }
            }

            public class NoteInfo
            {
                public double t { get; set; }
                public double d { get; set; }
                public double l { get; set; }
            }
        }
    }
}
