using System;
using System.Collections.Generic;
using OOP_lab3.Models;

namespace OOP_lab3.Serialization
{
    /// Registry that maps XML tag names to factory functions for creating LibraryItem instances
    public static class ItemFactory
    {
        /// Maps each XML tag name to a zero-argument factory function
        private static readonly Dictionary<string, Func<LibraryItem>> _factories =
            new Dictionary<string, Func<LibraryItem>>
            {
                { "Book",            () => new Book()            },
                { "Magazine",        () => new Magazine()        },
                { "Newspaper",       () => new Newspaper()       },
                { "Textbook",        () => new Textbook()        },
                { "ScientificJournal", () => new ScientificJournal() },
                { "Encyclopedia",    () => new Encyclopedia()    },
                // To add a new type: insert one line here, e.g.:
                // { "Comic", () => new Comic() },
            };

        public static LibraryItem? Create(string xmlTag) =>
            _factories.TryGetValue(xmlTag, out var factory) ? factory() : null;

        public static IEnumerable<string> RegisteredTags => _factories.Keys;
    }
}
