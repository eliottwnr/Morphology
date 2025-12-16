namespace Libraries.Files;

internal class FileManagement {
    /// <summary>
    /// Gets all content from path 
    /// </summary>
    /// <param name="path">File's path where content is located</param>
    /// <returns>All the file's content as a <see langword="string"/></returns>
    /// <exception cref="FileNotFoundException">Thrown when file in given path doesn't exists</exception>
    internal static string getAllContent(string path){
        checkPath(path);

        return File.ReadAllText(path);
    }

    /// <summary>
    /// Checks if given path is valid and throw an error
    /// </summary>
    /// <param name="path">File's path where content is located</param>
    /// <exception cref="FileNotFoundException">Thrown when file in given path doesn't exists</exception>
    private static void checkPath(string path){
        if (!File.Exists(path)){
            throw new FileNotFoundException();
        }
    }

    /// <summary>
    /// Appends line to file if it exists, otherwise creates the file and write <paramref name="line"/> 
    /// </summary>
    /// <param name="path">File's path where content is located</param>
    /// <param name="line">Line to write</param>
    internal static void writeLine(string path, string line){
        try {
            checkPath(path);
        }
        catch (FileNotFoundException){
            File.Create(path).Close();
        }

        StreamWriter writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write));
        writer.WriteLine(line);
        writer.Close();
    }
}
