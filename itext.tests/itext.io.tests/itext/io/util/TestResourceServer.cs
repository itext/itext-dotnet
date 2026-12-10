/*
    This file is part of the iText (R) project.
    Copyright (c) 1998-2026 Apryse Group NV
    Authors: Apryse Software.

    This program is offered under a commercial and under the AGPL license.
    For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

    AGPL licensing:
    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU Affero General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU Affero General Public License for more details.

    You should have received a copy of the GNU Affero General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */
﻿using iText.IO.Font;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// A simple HTTP server for testing purposes.
/// </summary>
public class TestResourceServer
{

    private static IDictionary<int, string> Phrases = new Dictionary<int, string>()
        {
            { 100, "Continue" },
            { 101, "Switching Protocols" },
            { 102, "Processing" },

            { 200, "OK" },
            { 201, "Created" },
            { 202, "Accepted" },
            { 203, "Non-Authoritative Information" },
            { 204, "No Content" },
            { 205, "Reset Content" },
            { 206, "Partial Content" },
            { 207, "Multi-Status" },
            { 208, "Already Reported" },
            { 226, "IM Used" },

            { 300, "Multiple Choices" },
            { 301, "Moved Permanently" },
            { 302, "Found" },
            { 303, "See Other" },
            { 304, "Not Modified" },
            { 305, "Use Proxy" },
            { 306, "Switch Proxy" },
            { 307, "Temporary Redirect" },
            { 308, "Permanent Redirect" },

            { 400, "Bad Request" },
            { 401, "Unauthorized" },
            { 402, "Payment Required" },
            { 403, "Forbidden" },
            { 404, "Not Found" },
            { 405, "Method Not Allowed" },
            { 406, "Not Acceptable" },
            { 407, "Proxy Authentication Required" },
            { 408, "Request Timeout" },
            { 409, "Conflict" },
            { 410, "Gone" },
            { 411, "Length Required" },
            { 412, "Precondition Failed" },
            { 413, "Payload Too Large" },
            { 414, "URI Too Long" },
            { 415, "Unsupported Media Type" },
            { 416, "Range Not Satisfiable" },
            { 417, "Expectation Failed" },
            { 418, "I'm a teapot" },
            { 419, "Authentication Timeout" },
            { 421, "Misdirected Request" },
            { 422, "Unprocessable Entity" },
            { 423, "Locked" },
            { 424, "Failed Dependency" },
            { 426, "Upgrade Required" },
            { 428, "Precondition Required" },
            { 429, "Too Many Requests" },
            { 431, "Request Header Fields Too Large" },
            { 451, "Unavailable For Legal Reasons" },

            { 500, "Internal Server Error" },
            { 501, "Not Implemented" },
            { 502, "Bad Gateway" },
            { 503, "Service Unavailable" },
            { 504, "Gateway Timeout" },
            { 505, "HTTP Version Not Supported" },
            { 506, "Variant Also Negotiates" },
            { 507, "Insufficient Storage" },
            { 508, "Loop Detected" },
            { 510, "Not Extended" },
            { 511, "Network Authentication Required" },
        };
    private const string LF = "\r\n";
    private volatile int _port = 8000;
    private volatile bool _started = false;
    private volatile bool _failed = false;
    private volatile bool _stop = false;
    private volatile bool _stopped = false;

    private volatile Exception _exception;
    private readonly Action<Socket, Request>[] _connectionHandlers;
    private readonly long TIMEOUT_TICKS = TimeSpan.TicksPerSecond * 50;
    private Thread _serverThread;

    public TestResourceServer(params Action<Socket, Request>[] connectionHandlers)
    {
        _connectionHandlers = connectionHandlers;
    }

    public static String Normalize(String header)
    {
        return header.ToLowerInvariant();
    }

    /// <summary>
    /// Creates a simple response handler that returns a basic HTML response.
    /// </summary>
    public static Action<Socket, Request> CreateSimpleResponseHandler()
    {
        return (socket, request) =>
        {
            try
            {
                string response = "HTTP/1.1 200 OK\r\n"
                    + "Content-Type: text/html; charset=UTF-8\r\n\r\n"
                    + "<!DOCTYPE html>\n"
                    + "<html>\n"
                    + "<body>\n"
                    + "basic response\n"
                    + "</body>\n"
                    + "</html>\n";

                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                socket.Send(responseBytes);
            }
            catch (Exception e)
            {
                throw new ApplicationException("Error sending response", e);
            }            
        };
    }

    /// <summary>
    /// Creates a custom response handler with specified status code, description, body, and headers.
    /// </summary>
    public static Action<Socket, Request> CreateCustomResponseHandler(int statusCode,
        string body, params string[] headers)
    {
        return (socket, request) =>
        {
            string statusDescription = Phrases[statusCode];
            try
            {
                StringBuilder sb = new StringBuilder("HTTP/1.1 ")
                    .Append(statusCode).Append(' ')
                    .Append(statusDescription).Append(LF);

                int headerIndex = 0;
                while (headerIndex < headers.Length / 2)
                {
                    sb.Append(headers[headerIndex * 2]).Append(": ")
                        .Append(headers[headerIndex * 2 + 1]).Append(LF);
                    headerIndex++;
                }

                sb.Append(LF)
                    .Append("<!DOCTYPE html>\n"
                        + "<html>\n"
                        + "<body>\n")
                    .Append(body).Append('\n')
                    .Append("</body>\n"
                        + "</html>\n");

                byte[] responseBytes = Encoding.UTF8.GetBytes(sb.ToString());
                socket.Send(responseBytes);
            }
            catch (Exception e)
            {
                throw new ApplicationException("Error sending response", e);
            }            
        };
    }

    /// <summary>
    /// Starts the server in a background thread.
    /// </summary>
    public bool Start()
    {
        _serverThread = new Thread(Run)
        {
            Name = "TestHttpServer",
            IsBackground = true
        };
        _serverThread.Start();
        long startTime = DateTime.UtcNow.Ticks;
        

        while (!_started && !_failed && TIMEOUT_TICKS > (DateTime.UtcNow.Ticks - startTime))
        {
            Thread.Sleep(10);
        }
        return _started;
    }

    private void Run()
    {
        try
        {
            StartServer();
        }
        catch (IOException e)
        {
            _failed = true;
            Console.WriteLine("Error starting ServerSocket: " + e);
            throw new ApplicationException("Error starting server", e);
        }
    }

    public int GetPort()
    {
        return _port;
    }

    public bool IsStarted()
    {
        return _started;
    }

    public bool IsFailed()
    {
        return _failed;
    }

    public bool StopServer()
    {
        _stop = true;
        long startTime = DateTime.UtcNow.Ticks;

        while (!_stopped && !_failed && TIMEOUT_TICKS > (DateTime.UtcNow.Ticks - startTime))
        {
            Thread.Sleep(10);
        }
        return !_failed && _stopped && TIMEOUT_TICKS > (DateTime.UtcNow.Ticks - startTime);
    }

    public Exception GetException()
    {
        return _exception;
    }

    public bool IsStopped()
    {
        return _stopped;
    }

    /// <summary>
    /// Waits for the server to start up.
    /// </summary>
      
    private void StartServer()
    {
        int tryCount = 0;
        int handlerIndex = 0;

        while (!_started && !_stop)
        {
            try
            {
                TcpListener server = new TcpListener(IPAddress.Loopback, _port);                
                server.Start(10);
                tryCount++;
                _started = true;

                try
                {
                    while (!_stop)
                    {
                        try
                        {
                            // Set a timeout on the server socket
                            //server.Server.ReceiveTimeout = 5000;

                            if (server.Pending())
                            {
                                Socket clientSocket = server.AcceptSocket();
                                try
                                {
                                    Request parsedRequest = ParseRequest(clientSocket);
                                    _connectionHandlers[handlerIndex].Invoke(clientSocket, parsedRequest);

                                    if (clientSocket.Connected)
                                    {
                                        clientSocket.Close();
                                    }
                                    handlerIndex = (handlerIndex + 1) % _connectionHandlers.Length;
                                }
                                finally
                                {
                                    if (clientSocket != null && clientSocket.Connected)
                                    {
                                        clientSocket.Dispose();
                                    }
                                }
                            }
                            else
                            {
                                Thread.Sleep(50);
                            }
                        }                        
                        catch (Exception e)
                        {
                            _exception = e;
                            _failed = true;
                            _stop = true;
                            throw new ApplicationException("Error handling connection", e);
                        }
                    }
                    _stopped = true;
                }
                finally
                {
                    server.Stop();
                }
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
            {
                if (tryCount > 100)
                {
                    _failed = true;
                    _exception = ex;
                    throw;
                }
                _port++;
            }
            catch (Exception e)
            {
                _failed = true;
                _exception = e;
                throw;
            }
        }
    }

    public Uri GetBaseUrl()
    {
        return new Uri($"http://127.0.0.1:{GetPort()}/");
    }

    public Uri CreateUrl(string resourceAndQuery)
    {
        return new Uri($"http://127.0.0.1:{GetPort()}/{resourceAndQuery}");
    }

    private Request ParseRequest(Socket socket)
    {
        using (NetworkStream stream = new NetworkStream(socket, false))
        {
            byte[] headersBytes = ReadHeaders(stream);
            string headersText = Encoding.ASCII.GetString(headersBytes);
            string[] requestLines = headersText.Split(new[] { LF }, StringSplitOptions.None);
            if (requestLines.Length == 0 || string.IsNullOrEmpty(requestLines[0]))
            {
                throw new InvalidOperationException("Empty request");
            }

            string requestLine = requestLines[0];

            string[] requestParts = requestLine.Split(new[] { ' ' }, StringSplitOptions.None);
            if (requestParts.Length < 3)
            {
                throw new InvalidOperationException("Invalid request format");
            }

            Dictionary<string, List<string>> headers = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            for (int i = 1; i < requestLines.Length; i++)
            {
                string headerLine = requestLines[i];
                if (string.IsNullOrEmpty(headerLine))
                {
                    break;
                }

                int colonIndex = headerLine.IndexOf(':');
                if (colonIndex > 0)
                {
                    string headerName = Normalize(headerLine.Substring(0, colonIndex).Trim());
                    string headerValue = headerLine.Substring(colonIndex + 1).Trim();
                    if (!headers.TryGetValue(headerName, out List<string> values))
                    {
                        values = new List<string>();
                        headers[headerName] = values;
                    }
                    values.Add(headerValue);
                }
            }

            byte[] payload = new byte[0];
            int contentLength;
            if (headers.TryGetValue(Normalize("Content-Length"), out List<string> contentLengthValue)
                && int.TryParse(contentLengthValue[0], out contentLength)
                && contentLength > 0)
            {
                payload = ReadExactBytes(stream, contentLength);
            }

            return new Request(requestParts[0], requestParts[1], requestParts[2], headers, payload);
        }
    }

    private static byte[] ReadHeaders(NetworkStream stream)
    {
        byte[] separator = { (byte)'\r', (byte)'\n', (byte)'\r', (byte)'\n' };
        int separatorIndex = 0;

        using (MemoryStream headersBuffer = new MemoryStream())
        {
            while (separatorIndex < separator.Length)
            {
                int value = stream.ReadByte();
                if (value < 0)
                {
                    throw new InvalidOperationException("Unexpected end of stream while reading request headers");
                }

                byte current = (byte)value;
                headersBuffer.WriteByte(current);

                if (current == separator[separatorIndex])
                {
                    separatorIndex++;
                }
                else
                {
                    separatorIndex = current == separator[0] ? 1 : 0;
                }
            }

            return headersBuffer.ToArray();
        }
    }

    private static byte[] ReadExactBytes(Stream stream, int count)
    {
        byte[] result = new byte[count];
        int totalRead = 0;

        while (totalRead < count)
        {
            int read = stream.Read(result, totalRead, count - totalRead);
            if (read <= 0)
            {
                throw new InvalidOperationException("Unexpected end of stream while reading request body");
            }

            totalRead += read;
        }

        return result;
    }

    /// <summary>
    /// Represents an HTTP request.
    /// </summary>
    public class Request
    {
        private readonly Dictionary<string,List<string>> _headers;
        private readonly string _method;
        private readonly string _path;
        private readonly string _version;
        private readonly byte[] _payload;

        public Request(string method, string path, string version, Dictionary<string, List<string>> headers, byte[] payload)
        {
            _method = method;
            _path = path;
            _version = version;
            _headers = headers.ToDictionary(e=> Normalize(e.Key), v => v.Value);            
            _payload = payload;
        }

        public string GetMethod()
        {
            return _method;
        }

        public string GetPath()
        {
            return _path;
        }

        public string GetVersion()
        {
            return _version;
        }

        public Dictionary<string, List<string>> GetHeaders()
        {
            return _headers;
        }

        public byte[] GetPayload()
        {
            return _payload;
        }

        public bool ContainsHeader(string headerName) 
        {
            return _headers.ContainsKey(Normalize(headerName));
        }

        public List<string> GetHeader(string headerName)
        {
            return _headers[Normalize(headerName)];
        }
    }
}