namespace Home_Simulation_2.Entities.Base
{
    public class Place : BaseEntity
    {
       
        public Place() { }
            public string Name { get; set; }
            public string FullAddress { get; set; }

            public int CityId { get; set; }
            public City City { get; set; }

            public string ImageUrl { get; set; }

            public int VisitCount { get; set; }
        }
    }