using System;
using System.Collections.Generic;
public abstract class FileSystemComponent
{
    protected string name;
    public FileSystemComponent(string name) { this.name = name; }
    public abstract void Display(int depth);
    public virtual void Add(FileSystemComponent component) { throw new NotImplementedException(); }
    public virtual void Remove(FileSystemComponent component) { throw new NotImplementedException(); }
    public virtual FileSystemComponent GetChild(int index) { throw new NotImplementedException(); }
}
public class File : FileSystemComponent
{
    public File(string name) : base(name) { }
    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Файл: " + name);
    }
}
public class Directory : FileSystemComponent
{
    private List<FileSystemComponent> children = new List<FileSystemComponent>();
    public Directory(string name) : base(name) { }
    public override void Add(FileSystemComponent component)
    {
        if (!children.Contains(component))
        {
            children.Add(component);
            Console.WriteLine($"Добавлен элемент '{component.GetType().Name}' в папку '{name}'.");
        }
        else Console.WriteLine($"Элемент уже существует в папке '{name}'.");
    }
    public override void Remove(FileSystemComponent component)
    {
        if (children.Contains(component))
        {
            children.Remove(component);
            Console.WriteLine($"Удалён элемент из папки '{name}'.");
        }
        else Console.WriteLine($"Элемент не найден в папке '{name}'.");
    }
    public override FileSystemComponent GetChild(int index)
    {
        return children[index];
    }
    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Папка: " + name);
        foreach (var component in children)
            component.Display(depth + 1);
    }
}
class Program
{
    static void Main()
    {
        Directory root = new Directory("Главная");
        File file1 = new File("Отчёт.docx");
        File file2 = new File("Фото.png");
        Directory subDir = new Directory("Документы");
        File subFile1 = new File("План.xlsx");
        root.Add(file1);
        root.Add(file2);
        subDir.Add(subFile1);
        root.Add(subDir);
        Console.WriteLine("\nСтруктура файловой системы:");
        root.Display(1);
        Console.WriteLine("\nПроверка удаления:");
        root.Remove(file1);
        root.Display(1);
    }
}