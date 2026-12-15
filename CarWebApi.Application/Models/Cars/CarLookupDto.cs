using CarWebApi.Mappings;

namespace CarWebApi.Models.Cars
{
    /// <summary>
    /// Элемент списка автомобилей
    /// </summary>
    public class CarLookupDto : IMapWith<Car>
    {
        /// <summary>
        /// ИД
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Название
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Мощность двигателя
        /// </summary>
        public int Pow { get; set; }

        /// <summary>
        /// Цена
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Название марки
        /// </summary>
        public string? Brand { get; set; }

        /// <summary>
        /// Маппинг
        /// </summary>
        public void Mapping(Profile profile)
        {
            profile.CreateMap<Car, CarLookupDto>()
                .ForMember(carDto => carDto.Id, opt => opt.MapFrom(car => car.Id))
                .ForMember(carDto => carDto.Name, opt => opt.MapFrom(car => car.Name))
                .ForMember(carDto => carDto.Pow, opt => opt.MapFrom(car => car.Pow))
                .ForMember(carDto => carDto.Price, opt => opt.MapFrom(car => car.Price))
                .ForMember(carDto => carDto.Brand, opt => opt.MapFrom(car => car.Brand != null ? car.Brand.Name : null));
        }
    }
}
