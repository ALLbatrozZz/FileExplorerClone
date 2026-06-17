using System;
using System.Collections.Generic;
using System.Text;

namespace FEC_MVVM.Models
{
    //Represents an element of the archive system, this class only stores information, doesnt have navegation logic neither interface code.
    public class FileSystemItem
    {
        //Name that will show to the user, example: photo.jpg, game.exe.
        public string Name { get; set; }
        //Complete path of the element, example: C:\Users\Jhon\Documents.
        public string FullPath { get; set; }
        //Indicates if the element is a folder -> True=Folder, False=archive.
        public bool IsDirectory { get; set; }

        //With help of IsDirectory it put the icon 📁 in true or 📄 in false.
        public string Icon => IsDirectory ? "📁" : "📄";
    }
}
