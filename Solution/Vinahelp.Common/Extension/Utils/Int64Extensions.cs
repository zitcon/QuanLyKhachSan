using System;

namespace Vinahelp.Common.Extension.Utils
{
    public static class Int64Extensions
    {
        public static string ToUnitFromBytes(this long current)
        {
            if (current < 1024)
            {
                return $"{current} Bytes";
            }

            double kb = (double)current / 1024;
            if (kb < 1024)
            {
                kb = Math.Round(kb, 2);
                return $"{kb} KB";
            }

            double mb = (double)kb / 1024;
            if (mb < 1024)
            {
                mb = Math.Round(mb, 2);
                return $"{mb} MB";
            }

            double gb = (double)mb / 1024;
            if (gb < 1024)
            {
                gb = Math.Round(gb, 2);
                return $"{gb} GB";
            }

            double tb = (double)gb / 1024;
            tb = Math.Round(tb, 2);
            return $"{tb} TB";
        }

        public static string ToUnitFromKBytes(this long current)
        {
            if (current < 1024)
            {
                return $"{current} KB";
            }

            double mb = (double)current / 1024;
            if (mb < 1024)
            {
                mb = Math.Round(mb, 2);
                return $"{mb} MB";
            }

            double gb = (double)mb / 1024;
            if (gb < 1024)
            {
                gb = Math.Round(gb, 2);
                return $"{gb} GB";
            }

            double tb = (double)gb / 1024;
            tb = Math.Round(tb, 2);
            return $"{tb} TB";
        }

        public static string ToUnitFromMBytes(this long current)
        {
            if (current < 1024)
            {
                return $"{current} MB";
            }

            double gb = (double)current / 1024;
            if (gb < 1024)
            {
                gb = Math.Round(gb, 2);
                return $"{gb} GB";
            }

            double tb = (double)gb / 1024;
            tb = Math.Round(tb, 2);
            return $"{tb} TB";
        }
    }
}

