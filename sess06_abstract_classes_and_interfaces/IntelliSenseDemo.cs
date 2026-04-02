using System;
using System.IO;

namespace sess06_abstract_classes_and_interfaces
{
    public class IntelliSenseDemo : Stream
    {
        private byte[] buffer = new byte[1024];
        private int position = 0;

        public override bool CanRead => true;

        public override bool CanSeek => true;

        public override bool CanWrite => true;

        public override long Length => buffer.Length;

        public override long Position
        {
            get => position;
            set => position = (int)value;
        }

        public override void Flush() { /* no-op */ }

        public override int Read(byte[] array, int offset, int count)
        {
            int bytesRead = Math.Min(count, buffer.Length - position);
            Array.Copy(buffer, position, array, offset, bytesRead);
            position += bytesRead;
            return bytesRead;
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            position = (int)offset;
            return position;
        }

        public override void SetLength(long value)
        {
            Array.Resize(ref buffer, (int)value);
        }

        public override void Write(byte[] array, int offset, int count)
        {
            int bytesToWrite = Math.Min(count, buffer.Length - position);
            Array.Copy(array, offset, buffer, position, bytesToWrite);
            position += bytesToWrite;
        }
    }
}

