using Trips.Data;

namespace Data.Models
{
    public interface ITripService
    {
        List<Trip> GetAllTrips();
        Trip GetTripById(int id);
        void AddTrip(Trip trip);
        void UpdateTrip(int id, Trip trip);
        void DeleteTrip(int id);
    }
}