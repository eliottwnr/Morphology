namespace Libraries.Files;

internal class FileManagement {
    /// <summary>
    /// Gets all content from path 
    /// </summary>
    /// <param name="path">File's path where content is located</param>
    /// <returns>All the file's content as a <see langword="string"/></returns>
    /// <exception cref="ArgumentException">Thrown when file in given path doesn't exists</exception>
    internal static string getAllContent(string path){
        checkPath(path);

        return File.ReadAllText(path);
    }

    /// <summary>
    /// Checks if given path is valid and throw an error
    /// </summary>
    /// <param name="path">File's path where content is located</param>
    /// <exception cref="ArgumentException">Thrown when file in given path doesn't exists</exception>
    private static void checkPath(string path){
        if (!File.Exists(path)){
            throw new FileNotFoundException();
        }
    }
}
