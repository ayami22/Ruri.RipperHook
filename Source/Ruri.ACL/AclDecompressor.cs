using System;

namespace Ruri.ACL
{
    public class AclDecompressor
    {
        private readonly AclCompressedTracks _tracks;

        public bool IsValid { get; }
        public uint NumTracks { get; }
        public float Duration { get; }
        public uint NumSamples => _tracks?.NumSamples ?? 0;
        public float SampleRate => _tracks?.SampleRate ?? 0f;

        public AclDecompressor(byte[] compressedData)
        {
            if (compressedData == null || compressedData.Length == 0)
            {
                IsValid = false;
                return;
            }

            _tracks = new AclCompressedTracks(compressedData);
            IsValid = _tracks.IsValid;
            NumTracks = _tracks.IsValid ? _tracks.NumTracks : 0;
            Duration = _tracks.IsValid ? _tracks.FiniteDuration : 0.0f;
        }

        public bool Sample(float time, out AclTransform[] transforms)
        {
            transforms = null;
            if (NumTracks == 0)
                return false;

            transforms = new AclTransform[NumTracks];
            return _tracks.DecompressTransforms(time, transforms);
        }

        public void Dispose()
        {
        }
    }
}
