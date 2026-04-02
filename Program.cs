/***************************
 * Author: Ksenia Dorozhko *
 ***************************/

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class FileProcessor {
  private string _directoryPath;

  public void Run() {
    Console.Write("Enter directory path: ");
    _directoryPath = Console.ReadLine();

    Dictionary<string, string> errorDictionary;
    errorDictionary = new Dictionary<string, string>();

    errorDictionary.Add("chikcen", "chicken");
    errorDictionary.Add("chiken", "chicken");
    errorDictionary.Add("chciken", "chicken");

    string[] filePaths;
    filePaths = Directory.GetFiles(_directoryPath);

    foreach (string filePath in filePaths) {
      FileStream fileStream;
      fileStream = new FileStream(filePath, FileMode.OpenOrCreate);

      StreamReader reader;
      reader = new StreamReader(fileStream);

      string fileContent;
      fileContent = reader.ReadToEnd();

      reader.Close();

      foreach (KeyValuePair<string, string> pair in errorDictionary) {
        fileContent = fileContent.Replace(pair.Key, pair.Value);
      }

      string pattern;
      pattern = @"\((\d{3})\)\s(\d{3})-(\d{2})-(\d{2})";

      string replacement;
      replacement = "+380 $1 $2 $3 $4";

      Regex regex;
      regex = new Regex(pattern);

      fileContent = regex.Replace(fileContent, replacement);

      FileStream writeStream;
      writeStream = new FileStream(filePath, FileMode.Create);

      StreamWriter writer;
      writer = new StreamWriter(writeStream);

      writer.WriteLine(fileContent);
      writer.Close();

      Console.WriteLine("File processed: " + filePath);
    }

    Console.WriteLine("Processing complete");
  }
}

class Program {
  static void Main() {
    FileProcessor processor;
    processor = new FileProcessor();

    processor.Run();
  }
}