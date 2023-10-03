using Mono.Cecil;

public static class Program
{
    public static void Main()
    {
        var frooxEnginePath = "/mnt/LocalDisk2/SteamLibrary/steamapps/common/Resonite/Resonite_Data/Managed/FrooxEngine.dll";
        var assemblyResolver = new DefaultAssemblyResolver();
        assemblyResolver.AddSearchDirectory(Path.GetDirectoryName(frooxEnginePath));
        var assemblyDefinition = AssemblyDefinition.ReadAssembly(frooxEnginePath, new ReaderParameters
        {
            AssemblyResolver = assemblyResolver,
            ReadWrite = true
        });
        var libraryType = assemblyDefinition.MainModule.Types.First(i => i.Name.Contains("LibraryInitializer"));
        var initializeMethod = libraryType.Methods.First(i => i.Name == "Initialize");
        var instructions = initializeMethod.Body.Instructions;
        var badInstruction = instructions.First(i => i.Operand is int num && num == 4080);
        var index = instructions.IndexOf(badInstruction);
        instructions.RemoveAt(index);
        instructions.RemoveAt(index);
        //initializeMethod.Body.Instructions.Remove(badInstruction);
        assemblyDefinition.Write(Path.Combine(Environment.CurrentDirectory, "FrooxEngine.dll"));
    }
}