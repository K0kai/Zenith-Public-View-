using System.Diagnostics;
using System.Media;

namespace ArcherTools_0._0._1.audio
{
    public static class AudioPlayer
    {
        public static async Task PlayAudioAsync(Stream stream)
        {
            try
            {
                using (var SoundPlayer = new SoundPlayer(stream))
                {
                    SoundPlayer.Play();
                    await Task.Delay(5);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error playing audio: {ex.Message}");
            }
        }
        public static void PlayAudio(Stream stream)
        {
            try
            {
                using (var SoundPlayer = new SoundPlayer(stream))
                {
                    SoundPlayer.PlaySync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error playing audio: {ex.Message}");
            }
        }
        public static async Task PlayAudioAsync(string audioFilePath)
        {
            using (var fileStream = new FileStream(audioFilePath, FileMode.Open, FileAccess.Read))
            {
                _ = PlayAudioAsync(fileStream);
                await Task.Delay(5);
            }
        }

        public static void PlayAudio(string audioFilePath)
        {
            using (var fileStream = new FileStream(audioFilePath, FileMode.Open, FileAccess.Read))
            {
               PlayAudio(fileStream);
            }
        }
    }
}
