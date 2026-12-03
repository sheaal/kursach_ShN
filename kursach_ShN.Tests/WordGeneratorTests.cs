
using System.Collections.Generic;
using Xunit;
using kursach_ShN.Services;

namespace kursach_ShN.Tests
{
    public class WordGeneratorTests
    {
        [Fact]
        public void GenerateNormalWord_ShouldReturnValidWord()
        {
            WordGenerator generator = new WordGenerator();

            string word = generator.GenerateNormalWord();

            Assert.False(string.IsNullOrWhiteSpace(word));
            Assert.Equal(word.ToUpperInvariant(), word);
        }

        [Fact]
        public void GenerateBossWord_ShouldReturnValidWord()
        {
            WordGenerator generator = new WordGenerator();

            string word = generator.GenerateBossWord();

            Assert.False(string.IsNullOrWhiteSpace(word));
            Assert.Equal(word.ToUpperInvariant(), word);
        }

        [Fact]
        public void GenerateNormalWord_ShouldNotRepeatBeforePoolIsEmpty()
        {
            WordGenerator generator = new WordGenerator();
            HashSet<string> generatedWords = new HashSet<string>();

            for (int i = 0; i < 20; i++)
            {
                string word = generator.GenerateNormalWord();

                Assert.True(generatedWords.Add(word));
            }

            Assert.Equal(20, generatedWords.Count);
        }

        [Fact]
        public void GenerateBossWord_ShouldNotRepeatBeforePoolIsEmpty()
        {
            WordGenerator generator = new WordGenerator();
            HashSet<string> generatedWords = new HashSet<string>();

            for (int i = 0; i < 15; i++)
            {
                string word = generator.GenerateBossWord();

                Assert.True(generatedWords.Add(word));
            }

            Assert.Equal(15, generatedWords.Count);
        }

        [Fact]
        public void GenerateNormalWord_ShouldRestartAfterAllWordsAreUsed()
        {
            WordGenerator generator = new WordGenerator();
            HashSet<string> generatedWords = new HashSet<string>();

            for (int i = 0; i < 20; i++)
            {
                generatedWords.Add(generator.GenerateNormalWord());
            }

            string nextWord = generator.GenerateNormalWord();

            Assert.Contains(nextWord, generatedWords);
        }

        [Fact]
        public void GenerateBossWord_ShouldRestartAfterAllWordsAreUsed()
        {
            WordGenerator generator = new WordGenerator();
            HashSet<string> generatedWords = new HashSet<string>();

            for (int i = 0; i < 15; i++)
            {
                generatedWords.Add(generator.GenerateBossWord());
            }

            string nextWord = generator.GenerateBossWord();

            Assert.Contains(nextWord, generatedWords);
        }

        [Fact]
        public void GenerateWords_ShouldUseIndependentPools()
        {
            WordGenerator generator = new WordGenerator();

            HashSet<string> bossWords = new HashSet<string>();

            for (int i = 0; i < 15; i++)
            {
                bossWords.Add(generator.GenerateBossWord());
            }

            HashSet<string> normalWords = new HashSet<string>();

            for (int i = 0; i < 20; i++)
            {
                normalWords.Add(generator.GenerateNormalWord());
            }

            Assert.Equal(15, bossWords.Count);
            Assert.Equal(20, normalWords.Count);
        }

        [Fact]
        public void Reset_ShouldRestoreNormalWords()
        {
            WordGenerator generator = new WordGenerator();

            for (int i = 0; i < 20; i++)
            {
                generator.GenerateNormalWord();
            }

            generator.Reset();

            HashSet<string> generatedWords = new HashSet<string>();

            for (int i = 0; i < 20; i++)
            {
                generatedWords.Add(generator.GenerateNormalWord());
            }

            Assert.Equal(20, generatedWords.Count);
        }

        [Fact]
        public void Reset_ShouldRestoreBossWords()
        {
            WordGenerator generator = new WordGenerator();

            for (int i = 0; i < 15; i++)
            {
                generator.GenerateBossWord();
            }

            generator.Reset();

            HashSet<string> generatedWords = new HashSet<string>();

            for (int i = 0; i < 15; i++)
            {
                generatedWords.Add(generator.GenerateBossWord());
            }

            Assert.Equal(15, generatedWords.Count);
        }

        [Fact]
        public void Reset_ShouldRestoreBothWordPools()
        {
            WordGenerator generator = new WordGenerator();

            for (int i = 0; i < 20; i++)
            {
                generator.GenerateNormalWord();
            }

            for (int i = 0; i < 15; i++)
            {
                generator.GenerateBossWord();
            }

            generator.Reset();

            HashSet<string> normalWords = new HashSet<string>();
            HashSet<string> bossWords = new HashSet<string>();

            for (int i = 0; i < 20; i++)
            {
                normalWords.Add(generator.GenerateNormalWord());
            }

            for (int i = 0; i < 15; i++)
            {
                bossWords.Add(generator.GenerateBossWord());
            }

            Assert.Equal(20, normalWords.Count);
            Assert.Equal(15, bossWords.Count);
        }
    }
}
