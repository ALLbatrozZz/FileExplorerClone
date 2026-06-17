using FEC_MVVM.Commands;
using FEC_MVVM.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Input;

namespace FEC_MVVM.ViewModels
{
    //This CLASS will be our principal ViewModel.
    //I use INotifyPropertyChanged to advertise to the interface when a property change.
    public class MainViewModel : INotifyPropertyChanged
    {
        //With this event, the interface knows that a property change and must update.
        public event PropertyChangedEventHandler PropertyChanged;
        //Two piles of the record
        private readonly Stack<string> _backStack = new();
        private readonly Stack<string> _forwardStack = new();

        //Heres our variable wheres it really saves as a private field.
        private String _currentPath;

        //Public property that VIEW can use through BINDING.
        public String CurrentPath
        {
            //Returns our stored value in _currentPath.
            get => _currentPath;

            //It executes when user do: CurrentPath = "new value".
            set
            {
                _currentPath = value;

                //Now we advertise WPF that the property CurrentPath has changed, with this any linked control will update automatically.
                OnPropertyChanged(nameof(CurrentPath));
            }
        }
        // List that View will show automatically
        public ObservableCollection<FileSystemItem> Items { get; set; } = new();

        //Command that can be used by the interface, when the user activates the command, the logic defined in RelayCommand will run.
        public ICommand NavigateCommand { get; }
        //Command that will be used to double click an element and open it.
        public ICommand OpenItemCommand { get; }
        //This command will be used to click a button and go to the former folder.
        public ICommand GoUpCommand { get; }
        //This both commands will help to go back and go forward of the folders the user is in
        public ICommand GoBackCommand { get; }
        public ICommand GoForwardCommand { get; }

        //Now we do the CONSTRUCTOR, it runs automatically when created.
        //An instance of MainViewModel.
        public MainViewModel()
        {
            //Initial value that the property will have, at the start our aplication will show "C:\"
            CurrentPath = @"C:\";

            NavigateCommand = new RelayCommand(
                //Main action of the command, param contains the received value from the interface.            
                execute: (param) => LoadDirectory(param?.ToString()), //Calls to LoadDirectory
                //Verifies if the command can run, returns true only if param has valid text, else if it is empty or null returns false.
                canExecute: (param) => !string.IsNullOrWhiteSpace(param?.ToString())
            );

            GoUpCommand = new RelayCommand(
                //Logic that will run when the user activates the command
                execute: (param)=>
                {
                    //Obtains the parent folder of the actual path
                    var parent = Directory.GetParent(CurrentPath);
                    //Verifies that the parent folder exists
                    if (parent != null) { 
                        //Loads the content of the parent folder
                        LoadDirectory(parent.FullName);
                    }
                },
                //Determinate if the command can be executed
                canExecute: (param)=>Directory.GetParent(CurrentPath) != null );

            GoBackCommand = new RelayCommand(
                execute: (param) =>
                {
                    if (_backStack.Count == 0) { return; }
                    //Saves the actual in forward
                    _forwardStack.Push(CurrentPath);
                    //take out the previous
                    var previous = _backStack.Pop();
                    //Loads without do nothing in the record
                    LoadDirectory(previous);
                }, canExecute: (param) => _backStack.Count > 0
                );

            GoForwardCommand = new RelayCommand(
                execute: (param) =>
                {
                    if (_forwardStack.Count == 0) { return; }
                    //Saves the actual in back
                    _backStack.Push(CurrentPath);
                    //take out the next
                    var previous = _forwardStack.Pop();
                    //Loads without do nothing in the record
                    LoadDirectory(previous);
                }, canExecute: (param) => _forwardStack.Count > 0
                );


            // Only navegates if the item is a folder
            OpenItemCommand = new RelayCommand(
                execute: (param) =>
                {
                    if (param is FileSystemItem item && item.IsDirectory)
                        NavigateTo(item.FullPath);
                },
                canExecute: (param) => param is FileSystemItem
            );
            //Load the initial path when starts
            LoadDirectory(CurrentPath);
        }

        private void NavigateTo (string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            //saves the actual path before move
            _backStack.Push(CurrentPath);
            //Clear the record
            _forwardStack.Clear();
            LoadDirectory(path);
        }


        //Loads the content of a folder
        private void LoadDirectory(string path)
        {
            //Verifies if the folder exists, if it doesnt it ends the method to avoid errors
            if (!Directory.Exists(path)) return;

            //Updates CurrentPath with the new path, thanks to INotifyPropertyChanged the interface will show the new path automatically
            CurrentPath = path;
            //Clears the actual list of elements, this remove files and folders that were loaded previusly
            Items.Clear();

            //LOAD FOLDERS

            //Obtains all the folders that exists inside the actual path
            foreach (var dir in Directory.GetDirectories(path))
            {
                //Creates a new FileSystemItem to represent the folder.
                Items.Add(new FileSystemItem
                {                  
                    Name = Path.GetFileName(dir),  //Obtains just the name 
                    FullPath = dir,  //Saves the complete path
                    IsDirectory = true  //indicates that is a folder
                });
            }

            // LOAD FILES

            //Obtains all the files that exists inside the actual path
            foreach (var file in Directory.GetFiles(path))
            {
                //Creates a new FileSystemItem to represent the file.
                Items.Add(new FileSystemItem
                {
                    Name = Path.GetFileName(file),
                    FullPath = file,
                    IsDirectory = false  //indicates that is NOT a folder
                });
            }
        }


        //This method will be our responsible of trigger the notification and gets the name of the property that changed
        protected void OnPropertyChanged(string propertyName)
        {
            //?. -> Verifies that exist something listening the event
            //this -> Indicates what object generated the change
            //new PropertyChangedEventArgs(propertyName) -> Indicates wich property was modified
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
