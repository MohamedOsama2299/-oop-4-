using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace oop_4.Project_1
{
    internal class Duration
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Second { get; set; }
        public Duration(int hour, int minute, int second)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
        }
        public Duration(int second)
        {
            Hour = second / 3600;
            Minute = (second % 3600) / 60;
            Second = second % 60;
        }
        public override string ToString()
        {
            return $"{Hour} hours, {Minute} minutes, {Second} seconds";
        }
        public static Duration operator +(Duration d1, Duration d2)
        {
            return new Duration(
                d1.Hour + d2.Hour,
                d1.Minute + d2.Minute,
                d1.Second + d2.Second
            );
        }
        public static Duration operator +(Duration d1, int secondsToAdd)
        { 
            int totalSeconds = d1.Hour* 3600 + d1.Minute * 60 + d1.Second;
            totalSeconds += secondsToAdd;
            return new Duration(totalSeconds);
        }
        public static Duration operator +(int secondsToAdd, Duration d1)
        {
            int totalSeconds = d1.Hour * 3600 + d1.Minute * 60 + d1.Second;
            totalSeconds += secondsToAdd;
            return new Duration(totalSeconds);
        }

        public static Duration operator ++(Duration d1)
        {
           int totalSeconds = d1.Hour * 3600 + d1.Minute * 60 + d1.Second;
            totalSeconds += 60; 
            return new Duration(totalSeconds);
        }
        public static Duration operator --(Duration d2)
        {
            int totalSeconds = d2.Hour * 3600 + d2.Minute * 60 + d2.Second;
            totalSeconds -= 60; 
            return new Duration(totalSeconds);
        }
        public static Duration operator -(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.Hour * 3600 + d1.Minute * 60 + d1.Second;
            int totalSeconds2 = d2.Hour * 3600 + d2.Minute * 60 + d2.Second;
            int resultSeconds = totalSeconds1 - totalSeconds2;
            return new Duration(resultSeconds);
        }
        public static bool operator >(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.Hour * 3600 + d1.Minute * 60 + d1.Second;
            int totalSeconds2 = d2.Hour * 3600 + d2.Minute * 60 + d2.Second;
            return totalSeconds1 > totalSeconds2;
        }

        public static bool operator <(Duration d1, Duration d2)
        {
            int totalSeconds1 = d1.Hour * 3600 + d1.Minute * 60 + d1.Second;
            int totalSeconds2 = d2.Hour * 3600 + d2.Minute * 60 + d2.Second;
            return totalSeconds1 < totalSeconds2;
        }

          




    }
} 

