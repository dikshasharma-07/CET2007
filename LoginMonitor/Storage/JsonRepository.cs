using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using LoginMonitor.Exceptions;

namespace LoginMonitor.Storage
{
    // Reads and writes a list of any type T to a JSON file.
    public class JsonRepository<T> : IRepository<T>
    {
        private readonly string filePath;

        public JsonRepository(string filePath)
        {
            this.filePath = filePath;
        }

        public List<T> LoadAll()
        {
            if (!File.Exists(filePath))
            {
                throw new LoginDataException("The file '" + Path.GetFileName(filePath) + "' was not found.");
            }

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    throw new LoginDataException("The file '" + Path.GetFileName(filePath) + "' is empty.");
                }

                List<T> items = JsonSerializer.Deserialize<List<T>>(json);
                if (items == null)
                {
                    throw new LoginDataException("The file '" + Path.GetFileName(filePath) + "' has no data.");
                }
                return items;
            }
            catch (JsonException ex)
            {
                // the text is not correct JSON (malformed data)
                throw new LoginDataException("The file '" + Path.GetFileName(filePath) + "' is malformed: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new LoginDataException("The file '" + Path.GetFileName(filePath) + "' could not be read: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new LoginDataException("No permission to read '" + Path.GetFileName(filePath) + "'.", ex);
            }
        }

        public void SaveAll(List<T> items)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(items, options);
                File.WriteAllText(filePath, json);
            }
            catch (IOException ex)
            {
                throw new LoginDataException("The file '" + Path.GetFileName(filePath) + "' could not be saved: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new LoginDataException("No permission to write '" + Path.GetFileName(filePath) + "'.", ex);
            }
        }
    }
}
