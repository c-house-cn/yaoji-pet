using System;
using System.Globalization;

namespace Clay
{
    public class Album
    {
        public const int CellCount = 12;
        public const int MaxHits = 99999;

        public int[] Hits = new int[12];

        public Album()
        {
            Hits = new int[12];
        }

        public int Total
        {
            get
            {
                int total = 0;
                if (Hits != null)
                {
                    int count = Hits.Length < CellCount ? Hits.Length : CellCount;
                    for (int i = 0; i < count; i++)
                    {
                        int value = Hits[i];
                        if (value < 0) value = 0;
                        else if (value > MaxHits) value = MaxHits;
                        total += value;
                    }
                }
                return total;
            }
        }

        public int Unlocked
        {
            get
            {
                int unlocked = 0;
                if (Hits != null)
                {
                    int count = Hits.Length < CellCount ? Hits.Length : CellCount;
                    for (int i = 0; i < count; i++)
                    {
                        if (Hits[i] > 0) unlocked++;
                    }
                }
                return unlocked;
            }
        }

        public bool Add(int flavor, int grade)
        {
            if (flavor < 0 || flavor > 2 || grade < 0 || grade > 3)
            {
                return false;
            }

            if (Hits == null || Hits.Length != CellCount)
            {
                Hits = new int[CellCount];
            }

            int index = flavor * 4 + grade;
            int current = Hits[index];
            if (current >= MaxHits)
            {
                Hits[index] = MaxHits;
                return false;
            }
            if (current < 0)
            {
                current = 0;
            }

            Hits[index] = current + 1;
            return current == 0;
        }

        public string Pack()
        {
            string[] values = new string[CellCount];
            for (int i = 0; i < CellCount; i++)
            {
                int value = 0;
                if (Hits != null && i < Hits.Length)
                {
                    value = Hits[i];
                    if (value < 0) value = 0;
                    else if (value > MaxHits) value = MaxHits;
                }
                values[i] = value.ToString(CultureInfo.InvariantCulture);
            }
            return string.Join(",", values);
        }

        public void Unpack(string data)
        {
            int[] values = new int[CellCount];
            if (!string.IsNullOrEmpty(data))
            {
                string[] parts = data.Split(',');
                int count = parts.Length < CellCount ? parts.Length : CellCount;
                for (int i = 0; i < count; i++)
                {
                    int value;
                    string text = parts[i].Trim();
                    if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                    {
                        if (value < 0) value = 0;
                        else if (value > MaxHits) value = MaxHits;
                        values[i] = value;
                    }
                }
            }
            Hits = values;
        }
    }
}
