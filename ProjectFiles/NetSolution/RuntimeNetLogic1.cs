#region Using directives
using System;
using System.Globalization;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.HMIProject;
using FTOptix.UI;
using FTOptix.NativeUI;
using FTOptix.Core;
using FTOptix.CoreBase;
using FTOptix.NetLogic;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.IO.Pipes;
using System.IO;
using System.Text;
using System.Diagnostics;
using FTOptix.CommunicationDriver;
using FTOptix.MicroController;
using FTOptix.WebUI;
using FTOptix.RAEtherNetIP;
#endregion

public class RuntimeNetLogic1 : FTOptix.NetLogic.BaseNetLogic
{ 

    [ExportMethod]
    public void SocketServer_listen(
        NodeId textboxNodeId,
        NodeId textboxNodeId2,
        NodeId textboxNodeId3,
        NodeId textboxNodeId4,
        NodeId textboxNodeId5,
        NodeId textboxNodeId6,
        NodeId textboxNodeId7,
        NodeId textboxNodeId8,
        NodeId textboxNodeId9,
        NodeId textboxNodeId10,
        NodeId textboxNodeId11,
        NodeId textboxNodeId12,
        NodeId textboxNodeId13,
        NodeId textboxNodeId14,
        NodeId textboxNodeId15,
        NodeId textboxNodeId16,
        NodeId textboxNodeId17,
        NodeId textboxNodeId18,
        NodeId textboxNodeId19,
        NodeId textboxNodeId20,
        NodeId textboxNodeId21,
        NodeId textboxNodeId22,
        NodeId textboxNodeId23,
        NodeId textboxNodeId24,
        NodeId textboxNodeId25,
        NodeId textboxNodeId26,
        NodeId textboxNodeId27,
        NodeId textboxNodeId28,
        NodeId textboxNodeId29,
        NodeId textboxNodeId30,
        NodeId textboxNodeId31,
        NodeId textboxNodeId32,
        NodeId textboxNodeId33,
        NodeId textboxNodeId34,
        NodeId textboxNodeId35,
        NodeId textboxNodeId36,
        NodeId textboxNodeId37,
        NodeId textboxNodeId38,
        NodeId textboxNodeId39
        )
    {
        var textbox = InformationModel.Get<TextBox>(textboxNodeId);
        var textbox2 = InformationModel.Get<TextBox>(textboxNodeId2);
        var textbox3 = InformationModel.Get<TextBox>(textboxNodeId3);
        var textbox4 = InformationModel.Get<TextBox>(textboxNodeId4);
        var textbox5 = InformationModel.Get<TextBox>(textboxNodeId5);
        var textbox6 = InformationModel.Get<TextBox>(textboxNodeId6);
        var textbox7 = InformationModel.Get<TextBox>(textboxNodeId7);
        var textbox8 = InformationModel.Get<TextBox>(textboxNodeId8);
        var textbox9 = InformationModel.Get<TextBox>(textboxNodeId9);
        var textbox10 = InformationModel.Get<TextBox>(textboxNodeId10);
        var textbox11 = InformationModel.Get<TextBox>(textboxNodeId11);
        var textbox12 = InformationModel.Get<TextBox>(textboxNodeId12);
        var textbox13 = InformationModel.Get<TextBox>(textboxNodeId13);
        var textbox14 = InformationModel.Get<TextBox>(textboxNodeId14);
        var textbox15 = InformationModel.Get<TextBox>(textboxNodeId15);
        var textbox16 = InformationModel.Get<TextBox>(textboxNodeId16);
        var textbox17 = InformationModel.Get<TextBox>(textboxNodeId17);
        var textbox18 = InformationModel.Get<TextBox>(textboxNodeId18);
        var textbox19 = InformationModel.Get<TextBox>(textboxNodeId19);
        var textbox20 = InformationModel.Get<TextBox>(textboxNodeId20);
        var textbox21 = InformationModel.Get<TextBox>(textboxNodeId21);
        var textbox22 = InformationModel.Get<TextBox>(textboxNodeId22);
        var textbox23 = InformationModel.Get<TextBox>(textboxNodeId23);
        var textbox24 = InformationModel.Get<TextBox>(textboxNodeId24);
        var textbox25 = InformationModel.Get<TextBox>(textboxNodeId25);
        var textbox26 = InformationModel.Get<TextBox>(textboxNodeId26);
        var textbox27 = InformationModel.Get<TextBox>(textboxNodeId27);

        var textbox28 = InformationModel.Get<TextBox>(textboxNodeId28);
        var textbox29 = InformationModel.Get<TextBox>(textboxNodeId29);
        var textbox30 = InformationModel.Get<TextBox>(textboxNodeId30);
        var textbox31 = InformationModel.Get<TextBox>(textboxNodeId31);
        var textbox32 = InformationModel.Get<TextBox>(textboxNodeId32);
        var textbox33 = InformationModel.Get<TextBox>(textboxNodeId33);
        var textbox34 = InformationModel.Get<TextBox>(textboxNodeId34);
        var textbox35 = InformationModel.Get<TextBox>(textboxNodeId35);
        var textbox36 = InformationModel.Get<TextBox>(textboxNodeId36);
        var textbox37 = InformationModel.Get<TextBox>(textboxNodeId37);
        var textbox38 = InformationModel.Get<TextBox>(textboxNodeId38);
        var textbox39 = InformationModel.Get<TextBox>(textboxNodeId39);

        var writeTextBoxes = new[]
        {
            textbox28, textbox29, textbox30, textbox31, textbox32, textbox33,
            textbox34, textbox35, textbox36, textbox37, textbox38, textbox39
        };

        textbox28.Text="0";
        textbox29.Text="0";
        textbox30.Text="0";
        textbox31.Text="0";
        textbox32.Text="0";
        textbox33.Text="0";
        textbox34.Text="0";
        textbox35.Text="0";
        textbox36.Text="0";
        textbox37.Text="0";
        textbox38.Text="0";
        textbox39.Text="0";
        
        
        textbox.Text = "A button has been pressed";
        Log.Info("A button has been pressed");
        TcpListener listener = new TcpListener(System.Net.IPAddress.Any, 2000);
        listener.Start();
        textbox.Text = "Waiting for a connection.";
        Log.Info("Waiting for a connection.");
        while (true)
        {
            using (TcpClient client = listener.AcceptTcpClient())
            {
                var clientRemoteIP = client.Client.RemoteEndPoint;
                Log.Info(clientRemoteIP.ToString());
                textbox.Text = "Client accepted from IP " + clientRemoteIP.ToString();
                Log.Info("Client accepted.");

                using (NetworkStream stream = client.GetStream())
                using (StreamWriter sw = new StreamWriter(stream))
                {
                    byte[] buffer = new byte[1024];
                    while (true)
                    {
                        try
                        {
                            int recv = stream.Read(buffer, 0, buffer.Length);
                            if (recv == 0)
                                break;

                            string request = System.Text.Encoding.UTF8.GetString(buffer, 0, recv);
                            //textbox2.FontSize = 40;
                            textbox2.Text = request;
                            string writeVariables = request.Trim();
                            if (writeVariables.StartsWith("{") && writeVariables.EndsWith("}"))
                                writeVariables = writeVariables.Substring(1, writeVariables.Length - 2);

                            foreach (string writeVariable in writeVariables.Split(','))
                            {
                                int separatorIndex = writeVariable.IndexOf(':');
                                if (separatorIndex <= 0 ||
                                    writeVariable.IndexOf(':', separatorIndex + 1) >= 0)
                                {
                                    Log.Info("Could not parse PLC write variable pair: " + writeVariable);
                                    continue;
                                }

                                string label = writeVariable.Substring(0, separatorIndex).Trim();
                                const string labelPrefix = "PLCWriteVariable";
                                if (!label.StartsWith(labelPrefix, StringComparison.Ordinal) ||
                                    !int.TryParse(
                                        label.Substring(labelPrefix.Length),
                                        NumberStyles.None,
                                        CultureInfo.InvariantCulture,
                                        out int variableIndex) ||
                                    variableIndex < 1 ||
                                    variableIndex > writeTextBoxes.Length)
                                {
                                    Log.Info("Unknown PLC write variable: " + label);
                                    continue;
                                }

                                if (!int.TryParse(
                                    writeVariable.Substring(separatorIndex + 1).Trim(),
                                    NumberStyles.Integer,
                                    CultureInfo.InvariantCulture,
                                    out int writeValue))
                                {
                                    Log.Info("Could not parse " + label + " as a 32-bit integer: " + writeVariable);
                                    continue;
                                }

                                writeTextBoxes[variableIndex - 1].Text =
                                    writeValue.ToString(CultureInfo.InvariantCulture);
                            }

                            Log.Info("request received: " + request);
                            textbox3.Text = $"{{PLCvariable1:{textbox4.Text},PLCvariable2:{textbox5.Text},PLCvariable3:{textbox6.Text},PLCvariable1_1100:{textbox7.Text},PLCvariable2_1100:{textbox8.Text},PLCvariable3_1100:{textbox9.Text},PLCvariable7:{textbox10.Text},PLCvariable8:{textbox11.Text},PLCvariable9:{textbox12.Text},PLCvariable10:{textbox13.Text},PLCvariable11:{textbox14.Text},PLCvariable12:{textbox15.Text},PLCvariable13:{textbox16.Text},PLCvariable14:{textbox17.Text},PLCvariable15:{textbox18.Text},PLCvariable16:{textbox19.Text},PLCvariable17:{textbox20.Text},PLCvariable18:{textbox21.Text},PLCvariable19:{textbox22.Text},PLCvariable20:{textbox23.Text},PLCvariable21:{textbox24.Text},PLCvariable22:{textbox25.Text},PLCvariable23:{textbox26.Text},PLCvariable24:{textbox27.Text}}}";
                            sw.WriteLine(textbox3.Text);
                            sw.Flush();
                            
                        }
                        catch (Exception e)
                        {
                            Log.Info("Something went wrong: " + e.ToString());
                            sw.WriteLine(e.ToString());
                            sw.Flush();
                            break;
                        }
                    }
                }
            }
        }
    }
 }
