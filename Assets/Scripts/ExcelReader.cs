using UnityEngine;
using System.Collections.Generic;
using System.IO;
using ExcelDataReader;
public class ExcelReader : MonoBehaviour
{
    public struct ExcelData
    {
        public string CharacterName;
        public string DialogueLine;
        public string avatarImagePath; // Add this line to store the avatar image path
        public string audioFilePath; // Add this line to store the audio file path
        public string BackgroundImagePath; // Add this line to store the background image path
        public string BackgroundAudioPath; // Add this line to store the background audio path
        public string Character1Action;
        public string X1;
        public string Character1ImagePath;
        public string Character2Action;
        public string X2;
        public string lastBackgroundImage;
        public string lastBackgroundMusic;
        public string lastCoordinateX1;
        public string lastCoordinateX2;
        public string Character2ImagePath;
    }
  public static List<ExcelData> ReadExcel(string filePath)
    {
        List<ExcelData> excelDataList = new List<ExcelData>();
   using(var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
        {
            using(var reader = ExcelReaderFactory.CreateReader(stream))
            {
                while (reader.Read())
                {
                    if (reader.Depth == 0) // Skip the header row
                        continue;

                    ExcelData data = new ExcelData
                    {
                        CharacterName = reader.IsDBNull(0) ? string.Empty : reader.GetValue(0)?.ToString(),
                        DialogueLine = reader.IsDBNull(1) ? string.Empty : reader.GetValue(1)?.ToString(),
                        avatarImagePath = reader.IsDBNull(2) ? string.Empty : reader.GetValue(2)?.ToString(),
                        audioFilePath = reader.IsDBNull(3) ? string.Empty : reader.GetValue(3)?.ToString(),
                        BackgroundImagePath = reader.IsDBNull(4) ? string.Empty : reader.GetValue(4)?.ToString(),
                        BackgroundAudioPath = reader.IsDBNull(5) ? string.Empty : reader.GetValue(5)?.ToString(),
                        Character1Action = reader.IsDBNull(6) ? string.Empty : reader.GetValue(6)?.ToString(),
                        X1 = reader.IsDBNull(7) ? string.Empty : reader.GetValue(7)?.ToString(),
                        Character1ImagePath = reader.IsDBNull(8) ? string.Empty : reader.GetValue(8)?.ToString(),
                        Character2Action = reader.IsDBNull(9) ? string.Empty : reader.GetValue(9)?.ToString(),
                        X2 = reader.IsDBNull(10) ? string.Empty : reader.GetValue(10)?.ToString(),
                        Character2ImagePath = reader.IsDBNull(11) ? string.Empty : reader.GetValue(11)?.ToString(),
                        lastBackgroundImage = reader.IsDBNull(12) ? string.Empty : reader.GetValue(12)?.ToString(),
                        lastBackgroundMusic = reader.IsDBNull(13) ? string.Empty : reader.GetValue(13)?.ToString(),
                        lastCoordinateX1 = reader.IsDBNull(14) ? string.Empty : reader.GetValue(14)?.ToString(),
                        lastCoordinateX2=reader.IsDBNull(15)?string.Empty:reader.GetValue(15)?.ToString()
                    };
                    excelDataList.Add(data);
                }
            }
        }

        // Implement the logic to read the Excel file and populate the excelDataList
        // You can use a library like NPOI or ExcelDataReader to read the Excel file

        return excelDataList;

    }
}
