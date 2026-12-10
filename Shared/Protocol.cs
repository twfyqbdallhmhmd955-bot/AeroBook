using System;
using System.Text;

namespace AeroBook.Net
{
    // =====================================================
    //  The AeroBook network protocol (shared by the client and the server).
    //
    //  TCP, text based: every message is ONE line (ends with '\n').
    //  The parts of a message are separated by '|':   COMMAND|part1|part2|...
    //  Free text (names, chat) is escaped so it can never break the format.
    //
    //  Client -> Server
    //    HELLO|user                         first message after connecting
    //    WATCH|flight                       "send me the seats of this flight"
    //    BOOK|reqId|flight|row|col|name     try to book a seat (answer: RESULT)
    //    CANCEL|reqId|flight|row|col        cancel a booking   (answer: RESULT)
    //    CHAT|text                          chat message to everybody
    //    PING                               heartbeat (every 5 s)
    //    BYE                                clean disconnect
    //
    //  Server -> Client
    //    WELCOME|clientId|serverName
    //    SEATS|flight|bits                  48 chars, '1' = booked (row by row, 6 seats per row)
    //    SEAT|flight|row|col|1/0|user|id    one seat changed (sent to ALL clients, id = who did it)
    //    RESULT|reqId|OK   or   RESULT|reqId|FAIL|reason
    //    ONLINE|count|user #id,user #id,...
    //    CHAT|from|text
    //    NOTICE|text                        announcement from the server operator
    //    PONG
    //    KICK|reason
    // =====================================================
    public static class Protocol
    {
        public const int DefaultPort = 5050;
        public const int Rows = 8;
        public const int Cols = 6;
        public const int HeartbeatSeconds = 5;       // client sends PING every 5 s
        public const int TimeoutSeconds = 15;        // no message for 15 s = connection is dead

        public const string Hello = "HELLO", Watch = "WATCH", Book = "BOOK", Cancel = "CANCEL",
                            Chat = "CHAT", Ping = "PING", Pong = "PONG", Bye = "BYE",
                            Welcome = "WELCOME", Seats = "SEATS", Seat = "SEAT", Result = "RESULT",
                            Online = "ONLINE", Notice = "NOTICE", Kick = "KICK";

        // Builds one line:  Make("SEAT", "MS100", 2, 3)  ->  "SEAT|MS100|2|3"
        public static string Make(string command, params object[] parts)
        {
            var sb = new StringBuilder(command);
            foreach (object p in parts)
            {
                sb.Append('|');
                sb.Append(Escape(Convert.ToString(p, System.Globalization.CultureInfo.InvariantCulture)));
            }
            return sb.ToString();
        }

        // Splits one line back into its parts (parts[0] is the command)
        public static string[] Parse(string line)
        {
            string[] parts = (line ?? "").Split('|');
            for (int i = 0; i < parts.Length; i++) parts[i] = Unescape(parts[i]);
            return parts;
        }

        // '|' and new lines inside a text would break the message, so they are escaped
        public static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("|", "\\p").Replace("\r", "").Replace("\n", "\\n");
        }

        public static string Unescape(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf('\\') < 0) return s ?? "";
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 1 < s.Length)
                {
                    char n = s[++i];
                    sb.Append(n == 'p' ? '|' : n == 'n' ? '\n' : n);
                }
                else sb.Append(s[i]);
            }
            return sb.ToString();
        }

        // bool[8,6]  <->  "010000110000..."
        public static string SeatsToBits(bool[,] seats)
        {
            var sb = new StringBuilder(Rows * Cols);
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    sb.Append(seats[r, c] ? '1' : '0');
            return sb.ToString();
        }

        public static void BitsToSeats(string bits, bool[,] target)
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    int i = r * Cols + c;
                    target[r, c] = i < bits.Length && bits[i] == '1';
                }
        }

        public static string SeatName(int row, int col)
        {
            return (row + 1).ToString() + (char)('A' + col);
        }
    }
}
