using System;
using System.Windows;
using System.Windows.Media;

namespace POE
{
    public class ChatMessage
    {
        public string Message { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsUserMessage { get; set; }

        public HorizontalAlignment MsgAlignment => IsUserMessage ? HorizontalAlignment.Right : HorizontalAlignment.Left;

        public Brush MsgBackground => IsUserMessage ?
            new SolidColorBrush(Color.FromRgb(52, 152, 219)) :
            new SolidColorBrush(Color.FromRgb(44, 62, 80));

        public Brush MsgForeground => IsUserMessage ?
            new SolidColorBrush(Colors.White) :
            new SolidColorBrush(Colors.White);
    }
}