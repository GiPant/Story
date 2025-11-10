using UnityEngine;
using System;

public static class WavUtility
{
    public static AudioClip ToAudioClip(string path)
    {
        // Load the audio data from the WAV file
        byte[] wavData = System.IO.File.ReadAllBytes(path);

        // Convert WAV data into AudioClip
        return ConvertToAudioClip(wavData);
    }

    private static AudioClip ConvertToAudioClip(byte[] wavData)
    {
        // Determine audio format from WAV header
        int headerSize = 44;
        int frequency = BitConverter.ToInt32(wavData, 24);
        int channels = BitConverter.ToInt16(wavData, 22);
        int bytesPerSample = BitConverter.ToInt16(wavData, 34) / 8;
        int length = wavData.Length - headerSize;

        // Check if the WAV file is in the correct format for conversion
        if (channels != 1 && channels != 2)
        {
            Debug.LogError("Unsupported number of channels. Only mono and stereo are supported.");
            return null;
        }

        // Convert byte array to float array
        float[] samples = new float[length / bytesPerSample];
        int sampleIndex = 0;

        for (int i = headerSize; i < wavData.Length; i += bytesPerSample)
        {
            // Convert bytes to floating-point samples based on the bit depth
            if (bytesPerSample == 2)
            {
                // Convert 16-bit PCM to float (-1.0f to 1.0f)
                samples[sampleIndex++] = BitConverter.ToInt16(wavData, i) / 32768.0f;
            }
            else if (bytesPerSample == 4)
            {
                // Convert 32-bit PCM to float (-1.0f to 1.0f)
                samples[sampleIndex++] = BitConverter.ToInt32(wavData, i) / 2147483648.0f;
            }
            // Add support for other bit depths if necessary
            else
            {
                Debug.LogError("Unsupported bit depth. Only 16-bit and 32-bit PCM are supported.");
                return null;
            }
        }

        // Create a new AudioClip
        AudioClip audioClip = AudioClip.Create("AudioClip", samples.Length, channels, frequency, false);

        // Set the audio data
        audioClip.SetData(samples, 0);

        return audioClip;
    }

}
