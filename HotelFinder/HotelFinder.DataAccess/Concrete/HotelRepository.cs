using HotelFinder.DataAccess.Abstract;
using HotelFinder.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelFinder.DataAccess.Concrete
{
    public class HotelRepository : IHotelRepository
    {
        private readonly HotelDBContext _dbContext;

        public HotelRepository(HotelDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Hotel> CreateHotel(Hotel hotel)
        {
            _dbContext.Hotels.Add(hotel);
            await _dbContext.SaveChangesAsync();
            return hotel;
        }

        public async Task DeleteHotel(int id)
        {
            var deletedHotel = await GetHotelByID(id);
            if (deletedHotel != null)
            {
                _dbContext.Hotels.Remove(deletedHotel);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<List<Hotel>> GetAllHotels()
        {
            return await _dbContext.Hotels.ToListAsync();
        }

        public async Task<Hotel> GetHotelByID(int id)
        {
            return await _dbContext.Hotels.FindAsync(id);
        }

        public async Task<Hotel> GetHotelByName(string name)
        {
            return await _dbContext.Hotels.FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());
        }

        public async Task<Hotel> UpdateHotel(Hotel hotel)
        {
            var existingHotel = await _dbContext.Hotels.FindAsync(hotel.Id);
            if (existingHotel == null)
                return null;

            existingHotel.Name = hotel.Name;
            existingHotel.City = hotel.City;
            await _dbContext.SaveChangesAsync();
            return existingHotel;
        }
    }
}