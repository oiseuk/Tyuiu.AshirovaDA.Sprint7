using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Tyuiu.AshirovaDA.Sprint7.V13.Lib
{
    public class Country
    {
        public string Name { get; set; }
        public string Capital { get; set; }
        public double Area { get; set; }
        public bool IsDeveloped { get; set; }
        public long Population { get; set; }
        public string Nationality { get; set; }
        public string Note { get; set; }
    }

    public class DataService
    {
        public List<Country> LoadFromCsv(string path)
        {
            var list = new List<Country>();
            if (!File.Exists(path)) return list;

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (i == 1 && line.Length > 0 && line[0] == '\uFEFF')
                    line = line.Substring(1);

                var p = line.Split(';');
                if (p.Length < 7) continue;

                string devStr = p[3].Trim().ToLower();
                bool isDev = devStr == "да" || devStr == "true" || devStr == "1";

                double area;
                double.TryParse(p[2].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out area);

                long pop;
                long.TryParse(p[4].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out pop);

                list.Add(new Country
                {
                    Name = p[0].Trim(),
                    Capital = p[1].Trim(),
                    Area = area,
                    IsDeveloped = isDev,
                    Population = pop,
                    Nationality = p[5].Trim(),
                    Note = p[6].Trim()
                });
            }
            return list;
        }

        public void SaveToCsv(string path, List<Country> countries)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Название страны;Столица;Площадь территории (км²);Развитая страна;Население (чел.);Преобладающая национальность;Примечание");
            foreach (var c in countries)
            {
                sb.AppendLine($"{c.Name};{c.Capital};{c.Area.ToString(CultureInfo.InvariantCulture)};{(c.IsDeveloped ? "Да" : "Нет")};{c.Population};{c.Nationality};{c.Note}");
            }
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        public List<Country> FilterByDeveloped(List<Country> data, bool? isDeveloped)
        {
            if (isDeveloped == null) return data;
            return data.Where(c => c.IsDeveloped == isDeveloped.Value).ToList();
        }

        public List<Country> SearchByName(List<Country> data, string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return data;
            return data.Where(c => c.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public List<Country> SortByPopulation(List<Country> data, bool ascending = true)
        {
            return ascending
                ? data.OrderBy(c => c.Population).ToList()
                : data.OrderByDescending(c => c.Population).ToList();
        }

        public List<Country> SortByArea(List<Country> data, bool ascending = true)
        {
            return ascending
                ? data.OrderBy(c => c.Area).ToList()
                : data.OrderByDescending(c => c.Area).ToList();
        }

        public double GetAveragePopulation(List<Country> data)
        {
            if (data.Count == 0) return 0;
            return data.Average(c => (double)c.Population);
        }

        public double GetMaxArea(List<Country> data)
        {
            if (data.Count == 0) return 0;
            return data.Max(c => c.Area);
        }

        public double GetMinArea(List<Country> data)
        {
            if (data.Count == 0) return 0;
            return data.Min(c => c.Area);
        }

        public int GetTotalCount(List<Country> data) => data.Count;

        public long GetSumPopulation(List<Country> data)
        {
            if (data.Count == 0) return 0;
            return data.Sum(c => c.Population);
        }

        public long GetMaxPopulation(List<Country> data)
        {
            if (data.Count == 0) return 0;
            return data.Max(c => c.Population);
        }

        public long GetMinPopulation(List<Country> data)
        {
            if (data.Count == 0) return 0;
            return data.Min(c => c.Population);
        }
    }
}