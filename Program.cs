namespace CW_10._11__Файловая_система_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "note.txt";
            string path2 = "backup.txt";
            File.WriteAllText(path, "Avada kedavra"); // 1й параметр - название файла (если нету - будет создан. Если есть - будет перезаписан) 2й параметр - текст
            File.AppendAllText(path, "\nSix-seven"); // 1й параметр - куда добавить , 2й параметр - текст
            

            if (File.Exists(path)) // есть ли такой файл
            {
                string content = File.ReadAllText(path);
                string[] lines = File.ReadAllLines(path);
                Console.WriteLine($"Content: {content}");

                for (int i = 0; i < lines.Length; i++)
                {
                    Console.WriteLine($"Line: {i + 1}: {lines[i]}");
                }
            }
            else
            {
                Console.WriteLine("File not exist");
            }

            string folderPath = "Folder/MiniFolder/MacroFolder/NanoFolder";

            File.Copy(path, path2, overwrite:  true); // параметры: 1 - копируем 2 - куда копируем 3 - хотим ли перезаписать
            Console.WriteLine($"File: {path} has been copied to {path2}");
            if (Directory.Exists(folderPath))
            {
                if (!File.Exists(folderPath + path2))
                {
                    File.Move(path2, $"{folderPath}/{path2}"); // указываем что и куда переносим (папка archive должна уже быть)
                    Console.WriteLine($"Move file to {folderPath}");
                }
                else
                {
                    Console.WriteLine($"File already moved");
                }
            }
            else
            {
                Directory.CreateDirectory(folderPath);
                Console.WriteLine($"Directory has been created");
                File.Move(path2, $"{folderPath}/{path2}");
                Console.WriteLine($"Move file to {folderPath}");
            }

            File.Delete(path);
            Console.WriteLine($"{path} is deleted");

            // Directory.Delete(folderPath); // ОШИБКА! удаляет только в случае если папка пуста
            Directory.Delete(folderPath, recursive: true); // удаление всех файлов и папок рекурсивным способом
            Console.WriteLine($"{folderPath} is delete ");



            string folder = "Data";
            string fileName = "config.txt";

            string fullName = Path.Combine(folder, fileName);
            
            string extention = Path.GetExtension(fullName); // .txt
            string name = Path.GetFileName(fullName); // config.txt

            using(StreamReader reader = new StreamReader(fullName))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
}
