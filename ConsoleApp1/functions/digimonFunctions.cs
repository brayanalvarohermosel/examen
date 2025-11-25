using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using digimonApi.Services;
using digimonModels.Models;

namespace digimonFunctions.Functions
{
    public static class MenuFunctions
    {
        public static async Task SearchItem(ApiService service, List<SavedDigimon> saved)
        {
            Console.Write("Introduce el nombre o el id del digimon: ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No puede estar vacío.\n");
                return;
            }

            SavedDigimon? digimon = await service.GetItemAsync(input);

            if (digimon == null)
            {
                Console.WriteLine("Digimon no encontrado.\n");
                return;
            }

            Console.WriteLine($"Nombre: {digimon.Name}");
            Console.WriteLine($"Nivel: {digimon.Level}");
            Console.WriteLine($"Tipo: {digimon.Type}");
         

            Console.Write("¿Quieres guardarlo en tu lista? (s/n): ");
            string op = (Console.ReadLine() ?? "").Trim().ToLower();

            if (op == "s")
            {
                saved.Add(digimon);
                Console.WriteLine("Digimon guardado correctamente.");
            }
            else
            {
                Console.WriteLine("No guardado.");
            }
        }

        public static void ListItems(List<SavedDigimon> saved)
        {
            if (saved.Count == 0)
            {
                Console.WriteLine("No tienes Digimons guardados todavía.");
                return;
            }

            Console.WriteLine("=== MIS DIGIMONS===");

            for (int i = 0; i < saved.Count; i++)
            {
                var item = saved[i];
                Console.WriteLine($"{i + 1}. {item.Name} ({item.Level}) - {item.Type}");
            }
        }

        public static void SaveToFile(List<SavedDigimon> saved, string filename = "mis_digimons.json")
        {
            if (saved.Count == 0)
            {
                Console.WriteLine("No tienes Digimons guardados todavía.");
                return;
            }

            try
            {
                var opts = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                string json = System.Text.Json.JsonSerializer.Serialize(saved, opts);
                System.IO.File.WriteAllText(filename, json);
                Console.WriteLine($"Lista guardada correctamente en {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error guardando la lista: {ex.Message}");
            }
        }
    }
}