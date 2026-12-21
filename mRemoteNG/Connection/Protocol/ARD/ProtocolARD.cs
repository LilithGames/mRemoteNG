using System;
using System.Runtime.Versioning;
using mRemoteNG.Connection.Protocol.VNC;

namespace mRemoteNG.Connection.Protocol.ARD
{
    /// <summary>
    /// Connects to macOS Screen Sharing. Logs in with the macOS user name and password when a
    /// user name is set (RFB security types 36, 33 or 30, whichever the Mac offers first in that
    /// order), otherwise falls back to the VNC password.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public class ProtocolARD : ProtocolVNC
    {
        public ProtocolARD()
        {
        }

        public new enum Defaults
        {
            Port = 5900
        }

        protected override string GetAuthenticationUserName(ConnectionInfo info) =>
            string.IsNullOrEmpty(info?.Username) ? null : info.Username;
    }
}
