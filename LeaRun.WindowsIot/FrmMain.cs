// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Form1.cs" company="Hämmer Electronics">
//   Copyright (c) 2020 All rights reserved.
// </copyright>
// <summary>
//   The main form.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace LeaRun.WindowsIot
{
    using System;
    using System.Data.Common;
    using System.Text;
    using System.Text.Json;
    using System.Threading;
    using System.Timers;
    using System.Windows.Forms;
    using IoTSharp.Data.Taos;
    using LeaRun.WindowsIot.EntityModel;
    using MQTTnet;
    using MQTTnet.Client.Connecting;
    using MQTTnet.Client.Disconnecting;
    using MQTTnet.Client.Options;
    using MQTTnet.Client.Receiving;
    using MQTTnet.Extensions.ManagedClient;
    using MQTTnet.Formatter;
    using MQTTnet.Protocol;
    using MQTTnet.Server;

    using Timer = System.Timers.Timer;

    /// <summary>
    /// The main form.
    /// </summary>
    public partial class FrmMain : Form
    {
        /// <summary>
        /// The managed publisher client.
        /// </summary>
        private IManagedMqttClient managedMqttClientPublisher;

        /// <summary>
        /// The managed subscriber client.
        /// </summary>
        private IManagedMqttClient managedMqttClientSubscriber;

        /// <summary>
        /// The MQTT server.
        /// </summary>
        private IMqttServer mqttServer;

        /// <summary>
        /// The port.
        /// </summary>
        private string port = "1883";

        /// <summary>
        /// Initializes a new instance of the <see cref="FrmMain"/> class.
        /// </summary>
        public FrmMain()
        {
            this.InitializeComponent();

            var timer = new Timer
            {
                AutoReset = true, Enabled = true, Interval = 1000
            };

            timer.Elapsed += this.TimerElapsed;
        }

        /// <summary>
        /// Handles the publisher connected event.
        /// </summary>
        /// <param name="x">The MQTT client connected event args.</param>
        private static void OnPublisherConnected(MqttClientConnectedEventArgs x)
        {
            MessageBox.Show("Publisher Connected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Handles the publisher disconnected event.
        /// </summary>
        /// <param name="x">The MQTT client disconnected event args.</param>
        private static void OnPublisherDisconnected(MqttClientDisconnectedEventArgs x)
        {
            MessageBox.Show("Publisher Disconnected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Handles the subscriber connected event.
        /// </summary>
        /// <param name="x">The MQTT client connected event args.</param>
        private static void OnSubscriberConnected(MqttClientConnectedEventArgs x)
        {
            //MessageBox.Show("Subscriber Connected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Handles the subscriber disconnected event.
        /// </summary>
        /// <param name="x">The MQTT client disconnected event args.</param>
        private static void OnSubscriberDisconnected(MqttClientDisconnectedEventArgs x)
        {
            //MessageBox.Show("Subscriber Disconnected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// The method that handles the button click to generate a message.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private void ButtonGeneratePublishedMessageClick(object sender, EventArgs e)
        {
            var message = $"{{\"dt\":\"{DateTime.Now.ToLongDateString()} {DateTime.Now.ToLongTimeString()}\"}}";
            this.TextBoxPublish.Text = message;
        }

        /// <summary>
        /// The method that handles the button click to publish a message.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonPublishClick(object sender, EventArgs e)
        {
            ((Button)sender).Enabled = false;

            try
            {
                var payload = Encoding.UTF8.GetBytes(this.TextBoxPublish.Text);
                var message = new MqttApplicationMessageBuilder().WithTopic(this.TextBoxTopicPublished.Text.Trim()).WithPayload(payload).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).WithRetainFlag().Build();

                if (this.managedMqttClientPublisher != null)
                {
                    await this.managedMqttClientPublisher.PublishAsync(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Occurs", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ((Button)sender).Enabled = true;
        }

        /// <summary>
        /// The method that handles the button click to start the publisher.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonPublisherStartClick(object sender, EventArgs e)
        {
            var mqttFactory = new MqttFactory();

            var tlsOptions = new MqttClientTlsOptions
            {
                UseTls = false, IgnoreCertificateChainErrors = true, IgnoreCertificateRevocationErrors = true, AllowUntrustedCertificates = true
            };

            var options = new MqttClientOptions
            {
                ClientId = "ClientPublisher",
                ProtocolVersion = MqttProtocolVersion.V311,
                ChannelOptions = new MqttClientTcpOptions
                {
                    // Server = "localhost"
                    Server = "192.168.10.11", Port = int.Parse(this.TextBoxPort.Text.Trim()), TlsOptions = tlsOptions
                }
            };

            if (options.ChannelOptions == null)
            {
                throw new InvalidOperationException();
            }

            options.Credentials = new MqttClientCredentials
            {
                Username = "username", Password = Encoding.UTF8.GetBytes("password")
            };

            options.CleanSession = true;
            options.KeepAlivePeriod = TimeSpan.FromSeconds(5);
            this.managedMqttClientPublisher = mqttFactory.CreateManagedMqttClient();
            this.managedMqttClientPublisher.UseApplicationMessageReceivedHandler(this.HandleReceivedApplicationMessage);
            this.managedMqttClientPublisher.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnPublisherConnected);
            this.managedMqttClientPublisher.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnPublisherDisconnected);

            await this.managedMqttClientPublisher.StartAsync(
                new ManagedMqttClientOptions
                {
                    ClientOptions = options
                });
        }

        /// <summary>
        /// The method that handles the button click to stop the publisher.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonPublisherStopClick(object sender, EventArgs e)
        {
            if (this.managedMqttClientPublisher == null)
            {
                return;
            }

            await this.managedMqttClientPublisher.StopAsync();
            this.managedMqttClientPublisher = null;
        }

        /// <summary>
        /// The method that handles the button click to start the server.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonServerStartClick(object sender, EventArgs e)
        {
            if (this.mqttServer != null)
            {
                return;
            }

            var storage = new JsonServerStorage();
            storage.Clear();
            this.mqttServer = new MqttFactory().CreateMqttServer();
            var options = new MqttServerOptions();
            options.DefaultEndpointOptions.Port = int.Parse(this.TextBoxPort.Text);
            options.Storage = storage;
            options.EnablePersistentSessions = true;
            options.ConnectionValidator = new MqttServerConnectionValidatorDelegate(
                c =>
                {
                    if (c.ClientId.Length < 10)
                    {
                        c.ReasonCode = MqttConnectReasonCode.ClientIdentifierNotValid;
                        return;
                    }

                    if (c.Username != "username")
                    {
                        c.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                        return;
                    }

                    if (c.Password != "password")
                    {
                        c.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                        return;
                    }

                    c.ReasonCode = MqttConnectReasonCode.Success;
                });

            try
            {
                await this.mqttServer.StartAsync(options);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Occurs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await this.mqttServer.StopAsync();
                this.mqttServer = null;
            }
        }

        /// <summary>
        /// The method that handles the button click to stop the server.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonServerStopClick(object sender, EventArgs e)
        {
            if (this.mqttServer == null)
            {
                return;
            }

            await this.mqttServer.StopAsync();
            this.mqttServer = null;
        }

        /// <summary>
        /// The method that handles the button click to subscribe to a certain topic.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonSubscribeClick(object sender, EventArgs e)
        {
            var topicFilter = new MqttTopicFilter { Topic = this.TextBoxTopicSubscribed.Text.Trim() };
            await this.managedMqttClientSubscriber.SubscribeAsync(topicFilter);
            MessageBox.Show("Topic " + this.TextBoxTopicSubscribed.Text.Trim() + " is subscribed", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// The method that handles the button click to start the subscriber.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonSubscriberStartClick(object sender, EventArgs e)
        {
            DbProviderFactories.RegisterFactory("TDengine", TaosFactory.Instance);
            builder = new TaosConnectionStringBuilder()
            {

                DataSource = "192.168.10.11",
                DataBase = "iotsharp",
                Username = "root",
                Password = "taosdata",
                Port = 6030,
                PoolSize = 20,
            };
            builder = builder.UseWebSocket();
            using (var connection = new TaosConnection(builder.ConnectionString))
            {
                connection.Open();
                connection.CreateCommand($"create database if not exists {builder.DataBase};").ExecuteNonQuery();
                connection.CreateCommand($"create STABLE IF NOT EXISTS  iot_dbbj_cjb (ts timestamp,zxygdnzbj int) tags (cid int,did nchar(64), err int, func int, gid nchar(64));").ExecuteNonQuery();
                connection.CreateCommand($"create STABLE IF NOT EXISTS  iot_db_cjb (ts timestamp,zxygdnz FLOAT,fxygdnz FLOAT,zxygdnf FLOAT,zxygdnp FLOAT,zxygdng FLOAT,fxygdnf FLOAT,fxygdnp FLOAT,fxygdng FLOAT,zhwg1zdn FLOAT,zhwg2zdn FLOAT,zxygzzdxl nchar(64),fxygzzdxl nchar(64),ssygzgl FLOAT) tags (cid int,did nchar(64), err int, func int, gid nchar(64));").ExecuteNonQuery();
            }
            var mqttFactory = new MqttFactory();

            var tlsOptions = new MqttClientTlsOptions
            {
                UseTls = false, IgnoreCertificateChainErrors = true, IgnoreCertificateRevocationErrors = true, AllowUntrustedCertificates = true
            };

            var options = new MqttClientOptions
            {
                ClientId = "ClientSubscriber",
                ProtocolVersion = MqttProtocolVersion.V311,
                ChannelOptions = new MqttClientTcpOptions
                {
                    //Server="localhost"
                    Server = "192.168.10.11", Port = int.Parse(this.TextBoxPort.Text.Trim()), TlsOptions = tlsOptions
                }
            };

            if (options.ChannelOptions == null)
            {
                throw new InvalidOperationException();
            }

            options.Credentials = new MqttClientCredentials
            {
                Username = "username",
                Password = Encoding.UTF8.GetBytes("password")
            };

            options.CleanSession = true;
            options.KeepAlivePeriod = TimeSpan.FromSeconds(5);

            this.managedMqttClientSubscriber = mqttFactory.CreateManagedMqttClient();
            this.managedMqttClientSubscriber.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnSubscriberConnected);
            this.managedMqttClientSubscriber.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnSubscriberDisconnected);
            this.managedMqttClientSubscriber.ApplicationMessageReceivedHandler = new MqttApplicationMessageReceivedHandlerDelegate(this.OnSubscriberMessageReceived);

            await this.managedMqttClientSubscriber.StartAsync(
                new ManagedMqttClientOptions
                {
                    ClientOptions = options
                });
        }

        /// <summary>
        /// The method that handles the button click to stop the subscriber.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private async void ButtonSubscriberStopClick(object sender, EventArgs e)
        {
            if (this.managedMqttClientSubscriber == null)
            {
                return;
            }

            await this.managedMqttClientSubscriber.StopAsync();
            this.managedMqttClientSubscriber = null;
        }

        /// <summary>
        /// Handles the received application message event.
        /// </summary>
        /// <param name="x">The MQTT application message received event args.</param>
        private void HandleReceivedApplicationMessage(MqttApplicationMessageReceivedEventArgs x)
        {
            var item = $"Timestamp: {DateTime.Now:O} | Topic: {x.ApplicationMessage.Topic} | Payload: {x.ApplicationMessage.ConvertPayloadToString()} | QoS: {x.ApplicationMessage.QualityOfServiceLevel}";
            this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = item + Environment.NewLine + this.TextBoxSubscriber.Text; });
        }
        TaosConnectionStringBuilder builder = null;
        /// <summary>
        /// Handles the received subscriber message event.
        /// </summary>
        /// <param name="x">The MQTT application message received event args.</param>
        private void OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs x)
        {
            var item = $"Timestamp: {DateTime.Now:O} | Topic: {x.ApplicationMessage.Topic} | Payload: {x.ApplicationMessage.ConvertPayloadToString()} | QoS: {x.ApplicationMessage.QualityOfServiceLevel}";
            var item1 = x.ApplicationMessage.ConvertPayloadToString();
            int s = ASCIIEncoding.Default.GetBytes(item1).Length;
            TSDataNew listEntity = JsonSerializer.Deserialize<TSDataNew>(x.ApplicationMessage.ConvertPayloadToString())!;
            if (listEntity != null)
            {
                UploadTelemetryDataNew(listEntity);
                this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = item1 ; });
            }
            //TSData listEntity = JsonSerializer.Deserialize<TSData>(x.ApplicationMessage.ConvertPayloadToString())!;
            //if (listEntity != null)
            //{
            //    listEntity.Topic = x.ApplicationMessage.Topic;
            //        UploadTelemetryData(listEntity);
            //    this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = item + Environment.NewLine + this.TextBoxSubscriber.Text; });
            //}

        }
        private void UploadTelemetryDataNew(TSDataNew listEntity)
        {
            Thread thred = new Thread(new ParameterizedThreadStart(ThreadProcNew!));
            thred.Start(listEntity);
        }
        private void ThreadProcNew(object td)
        {
            try
            {
                TSDataNew listEntity = (TSDataNew)td;
                using (var connection = new TaosConnection(builder.ConnectionString))
                {
                    connection.Open();
                    //connection.ChangeDatabase(builder.DataBase);
                    switch (listEntity.func)
                    {
                        case 2:
                        case 6:
                            listEntity.time = listEntity.time.Replace("/", "-");
                            listEntity.points.zxygdnz = SetIsNull(listEntity.points.zxygdnz);
                            listEntity.points.fxygdnz = SetIsNull(listEntity.points.fxygdnz);
                            listEntity.points.zxygdnf = SetIsNull(listEntity.points.zxygdnf);
                            listEntity.points.zxygdnp = SetIsNull(listEntity.points.zxygdnp);
                            listEntity.points.zxygdng = SetIsNull(listEntity.points.zxygdng);
                            listEntity.points.fxygdnf = SetIsNull(listEntity.points.fxygdnf);
                            listEntity.points.fxygdnp = SetIsNull(listEntity.points.fxygdnp);
                            listEntity.points.fxygdng = SetIsNull(listEntity.points.fxygdng);
                            listEntity.points.zhwg1zdn = SetIsNull(listEntity.points.zhwg1zdn);
                            listEntity.points.zhwg2zdn = SetIsNull(listEntity.points.zhwg2zdn);
                            listEntity.points.ssygzgl = SetIsNull(listEntity.points.ssygzgl);
                            if (listEntity.did.Contains("db"))
                            {
                                if (listEntity.did.Contains("bj"))
                                {
                                    connection.CreateCommand($"insert into iot_db_cjb_{listEntity.did} using iot_dbbj_cjb tags ({listEntity.cid}, '{listEntity.did}',{listEntity.err},{listEntity.func},'{listEntity.gid}') values ( '{listEntity.time}', {listEntity.points.zxygdnzbj});").ExecuteNonQuery();
                                }
                                else
                                {
                                    try
                                    {
                                        connection.CreateCommand($"insert into iot_db_cjb_{listEntity.did} using iot_db_cjb tags ({listEntity.cid}, '{listEntity.did}',{listEntity.err},{listEntity.func},'{listEntity.gid}') values ( '{listEntity.time}', {listEntity.points.zxygdnz},{listEntity.points.fxygdnz}, {listEntity.points.zxygdnf}, {listEntity.points.zxygdnp}, {listEntity.points.zxygdng}, {listEntity.points.fxygdnf}, {listEntity.points.fxygdnp}, {listEntity.points.fxygdng}, {listEntity.points.zhwg1zdn}, {listEntity.points.zhwg2zdn}, '{listEntity.points.zxygzzdxl}', '{listEntity.points.fxygzzdxl}', {listEntity.points.ssygzgl});").ExecuteNonQuery();
                                    }
                                    catch (TaosException ex)
                                    {
                                        throw ex;
                                    }
                                }
                                this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = "插入成功"+ listEntity.time + Environment.NewLine + this.TextBoxSubscriber.Text; });
                            }

                            break;
                        default:
                            break;
                    }

                  
                }
            }
            catch (Exception)
            {

                throw;
            }
           
        }
        private void UploadTelemetryData(TSData listEntity)
        {
            Thread thred = new Thread(new ParameterizedThreadStart(ThreadProc!));
            thred.Start(listEntity);
        }
        private void ThreadProc(object td)
        {
            TSData listEntity = (TSData)td;
            var database = builder.DataBase;
            using (var connection = new TaosConnection(builder.ConnectionString))
            {
                connection.Open();
                connection.ChangeDatabase(builder.DataBase);
                switch (listEntity.cmdId)
                {
                    case 3:
                        connection.CreateCommand($"create STABLE IF NOT EXISTS  iot_xtb (time timestamp, csq nchar(64), gps_location nchar(64),gps_time nchar(64)) tags (gwSn nchar(64),seq nchar(64), ver nchar(64),cmdId int);").ExecuteNonQuery();
                        string sql = $"insert into {listEntity.gwSn}_xtb using iot_xtb tags ('{listEntity.gwSn}', '{listEntity.seq}', '{listEntity.ver}',{listEntity.cmdId}) values ( '{listEntity.time}', '{listEntity.csq}','{listEntity.gps_location}','{listEntity.gps_time}' );";
                        connection.CreateCommand(sql).ExecuteNonQuery();
                        break;
                    case 103:

                        for (int i = 0; i < listEntity.devList.Count; i++)
                        {
                            //水表
                            if (listEntity.devList[i].devSn == "10001")
                            {
                                connection.CreateCommand($"create STABLE IF NOT EXISTS  iot_sb (ts timestamp,ssll FLOAT,ssls FLOAT,zxljszzs FLOAT,zxljszxs FLOAT,fxljszzs FLOAT,fxljszxs FLOAT,llbfb FLOAT) tags (devSn nchar(64),devSort nchar(64), ver nchar(64),cmdId int, type int);").ExecuteNonQuery();
                                //listEntity.devList[i].varList.正向累积数值小数 = listEntity.devList[i].varList.正向累积数值小数 == null ? 0 : listEntity.devList[i].varList.正向累积数值小数;
                                //listEntity.devList[i].varList.反向累积数值小数 = listEntity.devList[i].varList.反向累积数值小数 == null ? 0 : listEntity.devList[i].varList.反向累积数值小数;
                                connection.CreateCommand($"insert into iot_sb_{listEntity.devList[i].devSn} using iot_sb tags ('{listEntity.devList[i].devSn}', '{listEntity.devList[i].devSort}', '{listEntity.ver}',{listEntity.cmdId},{listEntity.type}) values ( '{listEntity.time}', {listEntity.devList[i].varList.ssll},{listEntity.devList[i].varList.ssls},{listEntity.devList[i].varList.zxljszzs},{listEntity.devList[i].varList.zxljszxs},{listEntity.devList[i].varList.fxljszzs},{listEntity.devList[i].varList.fxljszxs},{listEntity.devList[i].varList.ljbfb} );").ExecuteNonQuery();
                            }
                            //电表
                            if (listEntity.devList[i].devSn == "012100105151" || listEntity.devList[i].devSn == "012100105149")
                            {
                                connection.CreateCommand($"create STABLE IF NOT EXISTS  iot_db (ts timestamp,DC00000000 FLOAT,DC02010100 FLOAT,DC02010200 FLOAT,DC02010300 FLOAT,DC02020100 FLOAT,DC02020200 FLOAT,DC02020300 FLOAT,DC02030000 FLOAT,DC02030100 FLOAT,DC02030200 FLOAT,DC02030300 FLOAT,DC02040000 FLOAT,DC02040100 FLOAT,DC02040200 FLOAT,DC02040300 FLOAT,DC02050000 FLOAT,DC02050100 FLOAT,DC02050200 FLOAT,DC02050300 FLOAT,DC02060000 FLOAT,DC02060100 FLOAT,DC02060200 FLOAT,DC02060300 FLOAT,DC02800002 FLOAT,DC02800004 FLOAT,DC00010000 FLOAT,DC00020000 FLOAT) tags (devSn nchar(64),devSort nchar(64), ver nchar(64),cmdId int, type int);").ExecuteNonQuery();
                                listEntity.devList[i].varList.DC00000000 = SetIsNull(listEntity.devList[i].varList.DC00000000);
                                listEntity.devList[i].varList.DC02010100 = SetIsNull(listEntity.devList[i].varList.DC02010100);
                                listEntity.devList[i].varList.DC02010200 = SetIsNull(listEntity.devList[i].varList.DC02010200);
                                listEntity.devList[i].varList.DC02010300 = SetIsNull(listEntity.devList[i].varList.DC02010300);
                                listEntity.devList[i].varList.DC02020100 = SetIsNull(listEntity.devList[i].varList.DC02020100);
                                listEntity.devList[i].varList.DC02020200 = SetIsNull(listEntity.devList[i].varList.DC02020200);
                                listEntity.devList[i].varList.DC02020300 = SetIsNull(listEntity.devList[i].varList.DC02020300);
                                listEntity.devList[i].varList.DC02030000 = SetIsNull(listEntity.devList[i].varList.DC02030000);
                                listEntity.devList[i].varList.DC02030100 = SetIsNull(listEntity.devList[i].varList.DC02030100);
                                listEntity.devList[i].varList.DC02030200 = SetIsNull(listEntity.devList[i].varList.DC02030200);
                                listEntity.devList[i].varList.DC02030300 = SetIsNull(listEntity.devList[i].varList.DC02030300);
                                listEntity.devList[i].varList.DC02040000 = SetIsNull(listEntity.devList[i].varList.DC02040000);
                                listEntity.devList[i].varList.DC02040100 = SetIsNull(listEntity.devList[i].varList.DC02040100);
                                listEntity.devList[i].varList.DC02040200 = SetIsNull(listEntity.devList[i].varList.DC02040200);
                                listEntity.devList[i].varList.DC02040300 = SetIsNull(listEntity.devList[i].varList.DC02040300);
                                listEntity.devList[i].varList.DC02050000 = SetIsNull(listEntity.devList[i].varList.DC02050000);
                                listEntity.devList[i].varList.DC02050100 = SetIsNull(listEntity.devList[i].varList.DC02050100);
                                listEntity.devList[i].varList.DC02050200 = SetIsNull(listEntity.devList[i].varList.DC02050200);
                                listEntity.devList[i].varList.DC02050300 = SetIsNull(listEntity.devList[i].varList.DC02050300);
                                listEntity.devList[i].varList.DC02060000 = SetIsNull(listEntity.devList[i].varList.DC02060000);
                                listEntity.devList[i].varList.DC02060100 = SetIsNull(listEntity.devList[i].varList.DC02060100);
                                listEntity.devList[i].varList.DC02060200 = SetIsNull(listEntity.devList[i].varList.DC02060200);
                                listEntity.devList[i].varList.DC02060300 = SetIsNull(listEntity.devList[i].varList.DC02060300);
                                listEntity.devList[i].varList.DC02800002 = SetIsNull(listEntity.devList[i].varList.DC02800002);
                                listEntity.devList[i].varList.DC02800004 = SetIsNull(listEntity.devList[i].varList.DC02800004);
                                listEntity.devList[i].varList.DC00010000 = SetIsNull(listEntity.devList[i].varList.DC00010000);
                                listEntity.devList[i].varList.DC00020000 = SetIsNull(listEntity.devList[i].varList.DC00020000);
                               
                                connection.CreateCommand($"insert into iot_db_{listEntity.devList[i].devSn} using iot_db tags ('{listEntity.devList[i].devSn}', '{listEntity.devList[i].devSort}', '{listEntity.ver}',{listEntity.cmdId},{listEntity.type}) values ( '{listEntity.time}', {listEntity.devList[i].varList.DC00000000},{listEntity.devList[i].varList.DC02010100}, {listEntity.devList[i].varList.DC02010200}, {listEntity.devList[i].varList.DC02010300}, {listEntity.devList[i].varList.DC02020100}, {listEntity.devList[i].varList.DC02020200}, {listEntity.devList[i].varList.DC02020300}, {listEntity.devList[i].varList.DC02030000}, {listEntity.devList[i].varList.DC02030100}, {listEntity.devList[i].varList.DC02030200}, {listEntity.devList[i].varList.DC02030300}, {listEntity.devList[i].varList.DC02040000}, {listEntity.devList[i].varList.DC02040100}, {listEntity.devList[i].varList.DC02040200}, {listEntity.devList[i].varList.DC02040300}, {listEntity.devList[i].varList.DC02050000}, {listEntity.devList[i].varList.DC02050100}, {listEntity.devList[i].varList.DC02050200}, {listEntity.devList[i].varList.DC02050300}, {listEntity.devList[i].varList.DC02060000}, {listEntity.devList[i].varList.DC02060100}, {listEntity.devList[i].varList.DC02060200}, {listEntity.devList[i].varList.DC02060300}, {listEntity.devList[i].varList.DC02800002}, {listEntity.devList[i].varList.DC02800004}, {listEntity.devList[i].varList.DC00010000}, {listEntity.devList[i].varList.DC00020000} );").ExecuteNonQuery();
                                //connection.CreateCommand($"create STABLE IF NOT EXISTS  iot_db (ts timestamp,DC00000000 FLOAT,DC02010100 FLOAT,DC02010200 FLOAT,DC02010300 FLOAT,DC02020100 FLOAT,DC02020200 FLOAT,DC02020300 FLOAT,DC02030000 FLOAT,DC02030100 FLOAT,DC02030200 FLOAT,DC02030300 FLOAT,DC02040000 FLOAT,DC02040100 FLOAT,DC02040200 FLOAT) tags (devSn nchar(64),devSort nchar(64), ver nchar(64),cmdId int, type int);").ExecuteNonQuery();
                                //listEntity.devList[i].varList.DC00010000 = listEntity.devList[i].varList.DC00010000 == null ? 0 : listEntity.devList[i].varList.DC00010000;
                                //listEntity.devList[i].varList.DC00020000 = listEntity.devList[i].varList.DC00020000 == null ? 0 : listEntity.devList[i].varList.DC00020000;
                                //connection.CreateCommand($"insert into iot_db_{listEntity.devList[i].devSn} using iot_db tags ('{listEntity.devList[i].devSn}', '{listEntity.devList[i].devSort}', '{listEntity.ver}',{listEntity.cmdId},{listEntity.type}) values ( '{listEntity.time}', {listEntity.devList[i].varList.DC00000000},{listEntity.devList[i].varList.DC02010100}, {listEntity.devList[i].varList.DC02010200}, {listEntity.devList[i].varList.DC02010300}, {listEntity.devList[i].varList.DC02020100}, {listEntity.devList[i].varList.DC02020200}, {listEntity.devList[i].varList.DC02020300}, {listEntity.devList[i].varList.DC02030000}, {listEntity.devList[i].varList.DC02030100}, {listEntity.devList[i].varList.DC02030200}, {listEntity.devList[i].varList.DC02030300}, {listEntity.devList[i].varList.DC02040000}, {listEntity.devList[i].varList.DC02040100}, {listEntity.devList[i].varList.DC02040200} );").ExecuteNonQuery();
                            }
                        }
                        break;
                    default:
                        break;
                }
               
                this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = Environment.NewLine + this.TextBoxSubscriber.Text; });
            }
        }
        public float? SetIsNull(float? f)
        {
            return (f == null ? 0 : f);
        }
       
        /// <summary>
        /// The method that handles the text changes in the text box.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private void TextBoxPortTextChanged(object sender, EventArgs e)
        {
            // ReSharper disable once StyleCop.SA1126
            if (int.TryParse(this.TextBoxPort.Text, out _))
            {
                this.port = this.TextBoxPort.Text.Trim();
            }
            else
            {
                this.TextBoxPort.Text = this.port;
                this.TextBoxPort.SelectionStart = this.TextBoxPort.Text.Length;
                this.TextBoxPort.SelectionLength = 0;
            }
        }

        /// <summary>
        /// The method that handles the timer events.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            this.BeginInvoke(
                (MethodInvoker)delegate
                {
                    // Server
                    this.TextBoxPort.Enabled = this.mqttServer == null;
                    this.ButtonServerStart.Enabled = this.mqttServer == null;
                    this.ButtonServerStop.Enabled = this.mqttServer != null;

                    // Publisher
                    this.ButtonPublisherStart.Enabled = this.managedMqttClientPublisher == null;
                    this.ButtonPublisherStop.Enabled = this.managedMqttClientPublisher != null;

                    // Subscriber
                    this.ButtonSubscriberStart.Enabled = this.managedMqttClientSubscriber == null;
                    this.ButtonSubscriberStop.Enabled = this.managedMqttClientSubscriber != null;
                });
        }
    }
}
