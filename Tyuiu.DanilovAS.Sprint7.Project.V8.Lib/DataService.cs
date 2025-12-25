using System.Runtime.InteropServices;

namespace Tyuiu.DanilovAS.Sprint7.Project.V8.Lib
{
    public class DataService
    {

        static int rows;
        static int columns;

        public string[,] LoadFromFileData(string filePath)// Выгрузка информации из файла в массив
        {
            string file = File.ReadAllText(filePath);
            file = file.Replace('\n', '\r');
            string[] lines = file.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            string[,] array = new string[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] line_mas = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    array[i, j] = Convert.ToString(line_mas[j]);
                }
            }
            return array;
        }
    }
}
