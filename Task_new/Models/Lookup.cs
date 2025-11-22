namespace Task_new.Models
{
    public class Lookup
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int MajorCode { get; set; }
        public int MinorCode
        {
            get; set;
        }
    }
}
