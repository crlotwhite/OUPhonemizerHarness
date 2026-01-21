extern alias Harness;

using OpenUtau.Classic;
using OpenUtau.Core.Ustx;

namespace Phonemizer.Tests;

public class DefaultPhonemizerTests {
    private static USinger GetDummySinger() {
        var voicebank = new Voicebank {
            BasePath = "null",
            File = "null",
            Name = "Dummy",
        };
        var otoSet = new OtoSet {
            File = "null",
            Name = "",
        };
        otoSet.Otos.Add(new Oto {
            Alias = "a",
            Wav = "a.wav",
            Phonetic = "a",
        });
        voicebank.OtoSets.Add(otoSet);
        return new ClassicSinger(voicebank);
    }

    [Fact]
    public void Process_WithDummySinger_UsesLyricAsPhoneme() {
        var phonemizer = new Harness::OpenUtau.Core.DefaultPhonemizer();
        phonemizer.SetSinger(GetDummySinger());

        var note = new OpenUtau.Api.Phonemizer.Note {
            lyric = "a",
            duration = 480,
            position = 0,
            tone = 60,
        };

        var result = phonemizer.Process(
            notes: new[] { note },
            prev: null,
            next: null,
            prevNeighbour: null,
            nextNeighbour: null,
            prevNeighbours: Array.Empty<OpenUtau.Api.Phonemizer.Note>());

        Assert.NotNull(result.phonemes);
        Assert.Single(result.phonemes);
        Assert.Equal("a", result.phonemes[0].phoneme);
    }

    [Fact]
    public void Process_WhenLyricNotInOto_UsesLyricAsPhoneme() {
        var phonemizer = new Harness::OpenUtau.Core.DefaultPhonemizer();
        phonemizer.SetSinger(GetDummySinger());

        var note = new OpenUtau.Api.Phonemizer.Note {
            lyric = "b",
            duration = 480,
            position = 0,
            tone = 60,
        };

        var result = phonemizer.Process(
            notes: new[] { note },
            prev: null,
            next: null,
            prevNeighbour: null,
            nextNeighbour: null,
            prevNeighbours: Array.Empty<OpenUtau.Api.Phonemizer.Note>());

        Assert.NotNull(result.phonemes);
        Assert.Single(result.phonemes);
        Assert.Equal("b", result.phonemes[0].phoneme);
    }

    [Fact]
    public void Process_WithMultipleNotes_UsesFirstNoteLyric() {
        var phonemizer = new Harness::OpenUtau.Core.DefaultPhonemizer();
        phonemizer.SetSinger(GetDummySinger());

        var first = new OpenUtau.Api.Phonemizer.Note {
            lyric = "a",
            duration = 480,
            position = 0,
            tone = 60,
        };
        var second = new OpenUtau.Api.Phonemizer.Note {
            lyric = "+",
            duration = 480,
            position = 480,
            tone = 60,
        };

        var result = phonemizer.Process(
            notes: new[] { first, second },
            prev: null,
            next: null,
            prevNeighbour: null,
            nextNeighbour: null,
            prevNeighbours: Array.Empty<OpenUtau.Api.Phonemizer.Note>());

        Assert.NotNull(result.phonemes);
        Assert.Single(result.phonemes);
        Assert.Equal("a", result.phonemes[0].phoneme);
    }
}
