using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp8
{
    public class MeetingSchedule
    {
        List<Meeting> meetings= new List<Meeting>();
        public void SetMeeting(string name, DateTime fromDate, DateTime toDate)
        {
            if(meetings.Any(m => fromDate < m.ToDate && toDate > m.FromDate))
            {
                throw new Exception("Meetingler toqqusur");
            }
            meetings.Add(new Meeting(fromDate, toDate, name));
        }
        /*FindMeetingsCount() - bu metod  parametr olaraq datetime qəbul edir 
          və həmin date-dən sonra başlayan meetinglərin sayını qaytarır*/
        public int FindMeetingsCount(DateTime date)
        {
            

            int count = meetings.Count(m => m.FromDate > date);
            return count;

        }
        /*IsExistsMeetingByName() - bu metod parametr olaraq string qəbul edir və əgər meetings listində hansısa 
         meetingin name dəyərində parametr olaraq göndərilən string dəyər varsa  true, yoxdursa false qaytarır*/
        public bool IsExistsMeetingByName(string namee)
        {
            return meetings.Any(m => m.Name == namee);
            
        }
        /*GetExistMeetings() - bu metod parametr oıaraq name dəyəri qəbul edir və əgər meetings listində 
          adında həmin dəyər olan meetinglerdən ibarət list qaytarır*/
        public List<Meeting> GetExistMeetings(string namee)
        {
            return meetings.Where(m => m.Name == namee).ToList();
        }
    }
}
