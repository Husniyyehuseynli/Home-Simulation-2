namespace Home_Simulation_2.Entities.Base
{
    public class City : BaseEntity
    {
        public string Name { get; set; }
        public List<Place> Places { get; set; }
    }
}
