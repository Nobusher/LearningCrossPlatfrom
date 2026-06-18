
using LearnCrossPlatfrom.Models;
using LearnCrossPlatfrom.Services;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace LearnCrossPlatfrom.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IStorageService _storage;
        private const string NotesKey = "notes";

        public ObservableCollection<Note> Notes { get; } = new();

        private Note? _selectedNote;
        public Note? SelectedNote
        {
            get => _selectedNote;
            set => this.RaiseAndSetIfChanged(ref _selectedNote, value);
        }

        private string _editTitle = string.Empty;
        public string EditTitle
        {
            get => _editTitle;
            set => this.RaiseAndSetIfChanged(ref _editTitle, value);
        }

        private string _editText = string.Empty;
        public string EditText
        {
            get => _editText;
            set => this.RaiseAndSetIfChanged(ref _editText, value);
        }

        public ReactiveCommand<Unit, Unit> AddNoteCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveNoteCommand { get; }
        public ReactiveCommand<Note, Unit> DeleteNoteCommand { get; }



        public MainViewModel(IStorageService storage)
        {
            _storage = storage;

            AddNoteCommand = ReactiveCommand.Create(AddNote);
            SaveNoteCommand = ReactiveCommand.CreateFromTask(SaveNoteAsync);
            DeleteNoteCommand = ReactiveCommand.CreateFromTask<Note>(DeleteNoteAsync);

          

            LoadNotesAsync();
        }

        private void AddNote()
        {
            var note = new Note { Title = "Новая заметка" };
            Notes.Add(note);
            SelectedNote = note;
            EditTitle = note.Title;
            EditText = note.Text;
        }

        private async Task SaveNoteAsync()
        {
            try
            {
                if (SelectedNote == null) return;

                SelectedNote.Title = EditTitle;
                SelectedNote.Text = EditText;

                var data = string.Join("\n", Notes.Select(n => n.Serialize()));
                await _storage.SaveAsync(NotesKey, data);

                var index = Notes.IndexOf(SelectedNote);
                Notes[index] = SelectedNote;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Save error: {ex}");
            }
        }

        private async Task DeleteNoteAsync(Note note)
        {
            Notes.Remove(note);
            if (SelectedNote == note)
            {
                SelectedNote = null;
                EditTitle = string.Empty;
                EditText = string.Empty;
            }

            var data = string.Join("\n", Notes.Select(n => n.Serialize()));
            await _storage.SaveAsync(NotesKey, data);
        }

        private async void LoadNotesAsync()
        {
            var data = await _storage.LoadAsync(NotesKey);
            if (data == null) return;

            var notes = data.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                            .Select(Note.Deserialize)
                            .ToList();

            foreach (var note in notes)
                Notes.Add(note);
        }
    }
}
