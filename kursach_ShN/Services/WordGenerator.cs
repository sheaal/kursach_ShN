
using System;
using System.Collections.Generic;

namespace kursach_ShN.Services
{
    public class WordGenerator
    {
        // слова для обычных врагов (6-10 букв)
        private readonly List<string> _normalWords = new()
        {
            "PLANET",
            "MONSTER",
            "CASTLE",
            "DRAGON",
            "FOREST",
            "KNIGHT",
            "SHADOW",
            "SPIRIT",
            "WIZARD",
            "THUNDER",
            "CRYSTAL",
            "WARRIOR",
            "PHOENIX",
            "DUNGEON",
            "MYSTERY",
            "TREASURE",
            "ADVENTURE",
            "SOLDIER",
            "KINGDOM",
            "FREEDOM"
        };

        // слова для боссов (3-5 букв)
        private readonly List<string> _bossWords = new()
        {
            "CAT",
            "DOG",
            "FIRE",
            "BOSS",
            "DARK",
            "WOLF",
            "BEAR",
            "KING",
            "DEATH",
            "FLAME",
            "SWORD",
            "MAGIC",
            "STORM",
            "BLOOD",
            "DEMON"
        };

        private readonly List<string> _availableNormalWords;
        private readonly List<string> _availableBossWords;

        private readonly Random _random = new();

        public WordGenerator()
        {
            _availableNormalWords = new List<string>(_normalWords);
            _availableBossWords = new List<string>(_bossWords);
        }

        public string GenerateNormalWord()
        {
            return GetRandomWord(_normalWords, _availableNormalWords);
        }

        public string GenerateBossWord()
        {
            return GetRandomWord(_bossWords, _availableBossWords);
        }

        private string GetRandomWord(
            List<string> allWords,
            List<string> availableWords)
        {
            if (availableWords.Count == 0)
            {
                availableWords.AddRange(allWords);
            }

            int randomIndex = _random.Next(availableWords.Count);

            string selectedWord = availableWords[randomIndex];

            availableWords.RemoveAt(randomIndex);

            return selectedWord;
        }

        public void Reset()
        {
            _availableNormalWords.Clear();
            _availableNormalWords.AddRange(_normalWords);

            _availableBossWords.Clear();
            _availableBossWords.AddRange(_bossWords);
        }
    }
}
