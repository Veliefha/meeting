using System;
namespace ConsoleApp8
{
    public class Program
    {
        static void Main(string[] args)
        {
            MeetingSchedule schedule = new MeetingSchedule();

            while (true)
            {
                Console.WriteLine("1.Yeni meeting elave et");
                Console.WriteLine("2. Yazdiginiz tarixden sonraki meetinglerin sayinigoster");
                Console.WriteLine("3.Ad uzre meetingin movcudlugunu yoxla");
                Console.WriteLine("4.aAd uzre meetingleri goster");
                Console.WriteLine("5.Cixis");
                Console.Write("Seciminizi daxil edin");
                int secim= int.Parse(Console.ReadLine());
                switch (secim)
                {
                    case 1:
                        {
                            Console.Write("Meetingin adini daxil edin:");
                            string name = Console.ReadLine();
                            Console.Write("Meetingin baslama tarixini daxil edin:");
                            DateTime fromDate = DateTime.Parse(Console.ReadLine());

                            Console.Write("Meetingin bitme tarixini qeyd edin:");
                            DateTime toDate = DateTime.Parse(Console.ReadLine());
                            try
                            {
                                schedule.SetMeeting(name, fromDate, toDate);
                                Console.WriteLine("Meeting əlavə olundu!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Xəta: " + ex.Message);
                            }

                            break;
                        }
                    case 2:
                        {
                            Console.Write("Meetingin baslama tarixini daxil edin:");
                            DateTime date = DateTime.Parse(Console.ReadLine());

                            int count = schedule.FindMeetingsCount(date);
                            Console.WriteLine($"{date} tarixinden sonra {count} eded meeting var");

                            break;
                        }
                    case 3:
                        {
                            Console.Write("Meetingin adini daxil edin:");
                            string name = Console.ReadLine();
                            bool exists = schedule.IsExistsMeetingByName(name);
                            if (exists)
                            {
                                Console.WriteLine($"{name} adli meeting movcuddur");
                            }
                            else
                            {
                                Console.WriteLine($"{name} adli meeting yoxdu");
                            }
                            break;
                        }
                    case 4:
                        {
                            Console.Write("Meetingin adini daxil edin:");
                            string name = Console.ReadLine();
                            List<Meeting> meetings = schedule.GetExistMeetings(name);

                            if (meetings.Count > 0)
                            {
                                Console.WriteLine($"'{name}' adli meetingler:");
                                foreach (var meeting in meetings)
                                {
                                    Console.WriteLine($"Ad: {meeting.Name}, Başlama: {meeting.FromDate}, Bitmə: {meeting.ToDate}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"'{name}' adli hec bir meeting tapilmadi.");
                            }

                            break;
                        }
                    case 5:
                        {
                            Console.WriteLine("Programdan cixilir");
                            return;
                        

                            
                }
                        default:
                        {
                            Console.WriteLine("Yanlis regem daxil etmisiz");
                            break;
                        }
                    
                }
               

            }


        }
    }

}
   