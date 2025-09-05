using System.Diagnostics;
using Data.Models;

namespace Trips.Data
{
    public class TripService : ITripService
    {
        public void AddTrip(Trip trip)
        {
            Data.Trips.Add(trip);
        }

        public void DeleteTrip(int id)
        {
            var trip = Data.Trips.FirstOrDefault(n => n.Id == id);
            if (trip != null)
            {
                Data.Trips.Remove(trip);
            }
        }

        public List<Trip> GetAllTrips()
        {
            return Data.Trips.ToList();
        }

        public Trip GetTripById(int id)
        {
            return Data.Trips.FirstOrDefault(n => n.Id == id);
        }

        public void UpdateTrip(int id, Trip trip)
        {
            var oldTrip = Data.Trips.FirstOrDefault(n => n.Id == id);
            if (oldTrip != null)
            {
                oldTrip.Name = trip.Name;
                oldTrip.Description = trip.Description;
                oldTrip.DateStarted = trip.DateStarted;
                oldTrip.DateCompleted = trip.DateCompleted;
            }
        }
    }
}