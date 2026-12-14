using System;
using System.Collections.Generic;
using Godot;

namespace MarioGame;

public partial class AudioManager : Node
{
    private const int SampleRate = 22050;
    private const int PoolSize = 6;

    private readonly List<AudioStreamPlayer> _players = [];
    private int _nextPlayerIndex;

    private AudioStreamWav? _jumpSfx;
    private AudioStreamWav? _coinSfx;
    private AudioStreamWav? _stompSfx;
    private AudioStreamWav? _hurtSfx;
    private AudioStreamWav? _stageClearSfx;
    private AudioStreamWav? _gameOverSfx;

    public override void _Ready()
    {
        for (int i = 0; i < PoolSize; i++)
        {
            AudioStreamPlayer player = new();
            AddChild(player);
            _players.Add(player);
        }

        _jumpSfx = CreateSweep(220.0f, 580.0f, 0.14f, 0.25f, WaveType.Square);
        _coinSfx = CreateSequence([(987.77f, 0.07f), (1318.51f, 0.22f)], 0.22f, WaveType.Square);
        _stompSfx = CreateSweep(240.0f, 75.0f, 0.11f, 0.30f, WaveType.Triangle);
        _hurtSfx = CreateSequence([(392.0f, 0.09f), (311.13f, 0.09f), (246.94f, 0.18f)], 0.24f, WaveType.Sawtooth);
        _stageClearSfx = CreateSequence(
            [(523.25f, 0.10f), (659.25f, 0.10f), (783.99f, 0.10f), (1046.50f, 0.32f)],
            0.22f,
            WaveType.Square);
        _gameOverSfx = CreateSequence(
            [(392.0f, 0.16f), (349.23f, 0.16f), (329.63f, 0.16f), (261.63f, 0.38f)],
            0.22f,
            WaveType.Triangle);
    }

    public void PlayJump() => PlayStream(_jumpSfx);
    public void PlayCoin() => PlayStream(_coinSfx);
    public void PlayStomp() => PlayStream(_stompSfx);
    public void PlayHurt() => PlayStream(_hurtSfx);
    public void PlayStageClear() => PlayStream(_stageClearSfx);
    public void PlayGameOver() => PlayStream(_gameOverSfx);

    private void PlayStream(AudioStreamWav? stream)
    {
        if (stream == null || _players.Count == 0)
        {
            return;
        }

        AudioStreamPlayer player = _players[_nextPlayerIndex];
        _nextPlayerIndex = (_nextPlayerIndex + 1) % _players.Count;
        player.Stream = stream;
        player.Play();
    }

    private enum WaveType
    {
        Square,
        Triangle,
        Sawtooth
    }

    private static AudioStreamWav CreateSweep(float startFreq, float endFreq, float duration, float volume, WaveType wave)
    {
        int sampleCount = Mathf.Max(1, (int)(SampleRate * duration));
        byte[] data = new byte[sampleCount * 2];
        float phase = 0.0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleCount;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            float envelope = 1.0f - t;
            phase += freq / SampleRate;
            float sample = SampleWave(phase, wave) * volume * envelope;
            WriteSample16(data, i, sample);
        }

        return BuildWav(data);
    }

    private static AudioStreamWav CreateSequence((float freq, float dur)[] notes, float volume, WaveType wave)
    {
        int totalSamples = 0;
        foreach ((_, float dur) in notes)
        {
            totalSamples += Mathf.Max(1, (int)(SampleRate * dur));
        }

        byte[] data = new byte[totalSamples * 2];
        int offset = 0;
        float phase = 0.0f;

        foreach ((float freq, float dur) in notes)
        {
            int count = Mathf.Max(1, (int)(SampleRate * dur));
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float envelope = t < 0.08f ? t / 0.08f : 1.0f - ((t - 0.08f) / 0.92f) * 0.65f;
                phase += freq / SampleRate;
                float sample = SampleWave(phase, wave) * volume * envelope;
                WriteSample16(data, offset + i, sample);
            }
            offset += count;
        }

        return BuildWav(data);
    }

    private static float SampleWave(float phase, WaveType wave)
    {
        float frac = phase - Mathf.Floor(phase);
        return wave switch
        {
            WaveType.Square => frac < 0.5f ? 1.0f : -1.0f,
            WaveType.Triangle => 1.0f - 4.0f * Mathf.Abs(frac - 0.5f),
            WaveType.Sawtooth => 2.0f * frac - 1.0f,
            _ => 0.0f
        };
    }

    private static void WriteSample16(byte[] buffer, int sampleIndex, float value)
    {
        short pcm = (short)(Mathf.Clamp(value, -1.0f, 1.0f) * short.MaxValue);
        int byteIndex = sampleIndex * 2;
        buffer[byteIndex] = (byte)(pcm & 0xFF);
        buffer[byteIndex + 1] = (byte)((pcm >> 8) & 0xFF);
    }

    private static AudioStreamWav BuildWav(byte[] data)
    {
        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = SampleRate,
            Stereo = false,
            Data = data
        };
    }
}
