using System;
using System.Collections.Generic;
using OOP_lab3.Models;

namespace OOP_lab3.Serialization
{
    /// <summary>
    /// Registry that maps XML tag names to factory functions for creating LibraryItem instances.
    ///
    /// Design goal: adding a new subclass requires ONLY registering one new entry here.
    /// No if-else, no switch-case, no reflection is used to determine the concrete type.
    /// Dispatch is done via Dictionary lookup — O(1) and fully polymorphic.
    /// </summary>
    public static class ItemFactory
    {
        /// <summary>
        /// Maps each XML tag name to a zero-argument factory function
        /// that returns a fresh instance of the corresponding LibraryItem subclass.
        /// </summary>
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

        /// <summary>
        /// Creates a blank instance of the LibraryItem subclass identified by <paramref name="xmlTag"/>.
        /// Returns null if the tag is not registered.
        /// </summary>
        public static LibraryItem? Create(string xmlTag) =>
            _factories.TryGetValue(xmlTag, out var factory) ? factory() : null;

        /// <summary>
        /// Returns all registered XML tag names. Used to populate the "Add item" type selector.
        /// </summary>
        public static IEnumerable<string> RegisteredTags => _factories.Keys;
    }
}
