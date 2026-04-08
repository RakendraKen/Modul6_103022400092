using System;
using System.Reflection;

namespace Modul6_103022400092
{
    public class SayaMusicTrack
    {
        private int id;
        public string title;
        private int playCount;

        public SayaMusicTrack(String title)
        {
            this.title = title;
            this.playCount = 0;
            
            Random random = new Random();
            this.id = random.Next(10000, 100000);
        }

        public int getPlayCount() { return playCount; }

        public void IncreasePlayCount (int count)
        {
            this.playCount += count;
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine();
        }

    }

    public class SayaMusicUser
    {
        private int id;
        public string username;
        private List<SayaMusicTrack> uploadedTrack;

        public SayaMusicUser(string username)
        {
            if (username != null)
            {
                throw new ArgumentException("username tidak boleh kosong");
            }
            this.username = username;
            Random random = new Random();
            this.id = random.Next(10000, 100000);

            this.uploadedTrack = new List<SayaMusicTrack>();

        }

        public int getTotalPlayCount()
        {
            int total = 0;
            foreach (SayaMusicTrack track in uploadedTrack) {
                total += track.getPlayCount();
            }

            return total;
        }

        public void AddTrack(SayaMusicTrack track)
        {
            uploadedTrack.Add(track);
        }

        public void printAllTracks()
        {
            Console.WriteLine("User: " + this.username);
            Console.WriteLine("Track 1 judul : " + uploadedTrack);
            Console.WriteLine("Track 2 judul : " + uploadedTrack);
           

        }
    }
    class program
    {

    }
}