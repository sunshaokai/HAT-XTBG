using MQTTnet;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using MQTTnet.Client.Publishing;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LeaRun.WindowsIot
{
    public partial class MQTTClient : Form
    {
        /// <summary>
        /// The managed client for publish.
        /// </summary>
        private IManagedMqttClient publishClient;

        /// <summary>
        /// The managed client for subscriber.
        /// </summary>
        private IManagedMqttClient subscriberClient;

        private string brokerAddress;
        private int brokerPort;
        public MQTTClient()
        {
            InitializeComponent();
            this.btnDisconnectionPublish.Enabled = false;
            this.btnDisconnectionSub.Enabled = false;
            this.txbPort.Text = "1883";
            this.txbAddress.Text = "192.168.10.11";
            this.txtPageSize.Text = "20";
            this.txbClientIdPublish.Text = Guid.NewGuid().ToString("N");
            this.txbClientIdSub.Text = Guid.NewGuid().ToString("N");
        }

        private void MQTTClient_Load(object sender, EventArgs e)
        {

        }

        private async void btnConnectionPublish_Click(object sender, EventArgs e)
        {
            brokerAddress = this.txbAddress.Text.Trim();
            var brokerPortString = this.txbPort.Text.Trim();
            var clientId = this.txbClientIdPublish.Text.Trim();
            if (brokerAddress.IsNullOrEmpty() || brokerPortString.IsNullOrEmpty())
            {
                MessageBox.Show("Broker address or port is not config!");
                return;
            }
            if (!int.TryParse(brokerPortString, out brokerPort))
            {
                MessageBox.Show("Broker port config error!");
                return;
            }
            if (clientId.IsNullOrEmpty())
            {
                MessageBox.Show("Publish client's id is not config!");
                return;
            }

            var mqttFactory = new MqttFactory();

            var tlsOptions = new MqttClientTlsOptions
            {
                UseTls = false,
                IgnoreCertificateChainErrors = true,
                IgnoreCertificateRevocationErrors = true,
                AllowUntrustedCertificates = true
            };

            var options = new MqttClientOptions
            {
                ClientId = clientId,
                ProtocolVersion = MqttProtocolVersion.V311,
                ChannelOptions = new MqttClientTcpOptions
                {
                    Server = brokerAddress,
                    Port = brokerPort,
                    TlsOptions = tlsOptions
                }
            };
            options.Credentials = new MqttClientCredentials
            {
                Username = "admin",
                Password = Encoding.UTF8.GetBytes("123456")
            };

            if (options.ChannelOptions == null)
            {
                throw new InvalidOperationException();
            }

            options.CleanSession = true;
            options.KeepAlivePeriod = TimeSpan.FromMinutes(1);
            publishClient = mqttFactory.CreateManagedMqttClient();

            this.publishClient.UseApplicationMessageReceivedHandler(this.PublishHandleReceivedApplicationMessage);
            this.publishClient.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnPublisherConnected);
            this.publishClient.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnPublisherDisconnected);

            await this.publishClient.StartAsync(
                    new ManagedMqttClientOptions
                    {
                        ClientOptions = options
                    });

            this.btnDisconnectionPublish.Enabled = true;
            this.btnConnectionPublish.Enabled = false;
            this.btnGeneratePublishClientId.Enabled = false;
            this.txbClientIdPublish.ReadOnly = true;
        }

        private async void btnDisconnectionPublish_Click(object sender, EventArgs e)
        {
            if (this.publishClient == null)
            {
                MessageBox.Show("不存在发布客户端");
                return;
            }
            await publishClient.StopAsync();
            this.publishClient = null;
            this.btnConnectionPublish.Enabled = true;
            this.btnDisconnectionPublish.Enabled = false;

            this.btnGeneratePublishClientId.Enabled = true;
            this.txbClientIdPublish.ReadOnly = false;
        }

        private void btnGeneratePublishClientId_Click(object sender, EventArgs e)
        {
            this.txbClientIdPublish.Text = Guid.NewGuid().ToString("N");
        }

        private async void btnPublish_ClickAsync(object sender, EventArgs e)
        {
            var publishTopic = this.txtPublishTopic.Text.Trim();
            if (publishTopic.IsNullOrEmpty())
            {
                MessageBox.Show("请输入主题后再进行发布操作！");
                return;
            }
            if (!int.TryParse(this.txtPageSize.Text.Trim(), out int pageSize))
            {
                pageSize = 1024 * 20;
            }
            else
            {
                pageSize = 1024 * pageSize;
            }

            //var buf = File.ReadAllBytes("D://bg.png");
            var buf = System.Text.Encoding.UTF8.GetBytes("我是一只小小小小鸟，想要飞却非也飞不高哦");
            var count = Math.Ceiling(buf.Length * 1.0 / pageSize);


            long id = new Random().Next(10000, 99999);
            for (int i = 0; i < count; i++)
            {
                var subpackage = new Subpackage()
                {
                    Id = id,
                    TotalSize = buf.Length,
                    CType = CheckType.NoCheck
                };
                var message = new MqttApplicationMessage()
                {
                    Topic = publishTopic,
                    QualityOfServiceLevel = MqttQualityOfServiceLevel.AtLeastOnce,
                    //Payload = Encoding.UTF8.GetBytes(message),
                };
                var data = buf.Skip(i * pageSize).Take(pageSize).ToArray();
                subpackage.OffSet = i * pageSize;
                subpackage.Size = data.Length;
                var subpackageProto = ProtobufHelper.ObjectToBytes(subpackage);
                var length = (short)subpackageProto.Length;
                byte[] lenArr = BitConverter.GetBytes(length);
                var payload = new byte[data.Length];
                //var payload = new byte[lenArr.Length + subpackageProto.Length + data.Length];
                //lenArr.CopyTo(payload, 0);
                //subpackageProto.CopyTo(payload, lenArr.Length);
                //data.CopyTo(payload, lenArr.Length + subpackageProto.Length);
                data.CopyTo(payload, 0);

                message.Payload = payload;
                var result = await publishClient.PublishAsync(message);

                if (result.ReasonCode == MqttClientPublishReasonCode.Success)
                {
                    this.txtLogPublish.Text = $"第{i + 1}包发送成功!时间{DateTime.Now:O}" + Environment.NewLine + this.txtLogPublish.Text;

                }
                else
                {
                    this.txtLogPublish.Text = $"第{i + 1}包发送状态{result.ReasonCode}!时间{DateTime.Now:O}" + Environment.NewLine + this.txtLogPublish.Text;

                }
            }
        }
        private void OnPublisherDisconnected(MqttClientDisconnectedEventArgs obj)
        {
            string message = $"Publish client disconnection at {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff")}!";
            this.BeginInvoke((MethodInvoker)delegate { this.txtLogPublish.Text = message + Environment.NewLine + this.txtLogPublish.Text; });
        }

        private void OnPublisherConnected(MqttClientConnectedEventArgs obj)
        {
            string message = $"Publish client Connected at {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff")}!";
            this.BeginInvoke((MethodInvoker)delegate { this.txtLogPublish.Text = message + Environment.NewLine + this.txtLogPublish.Text; });

        }
        private Task PublishHandleReceivedApplicationMessage(MqttApplicationMessageReceivedEventArgs arg)
        {
            var item = $"Timestamp: {DateTime.Now:O} | Topic: {arg.ApplicationMessage.Topic} | Payload: {arg.ApplicationMessage.ConvertPayloadToString()} | QoS: {arg.ApplicationMessage.QualityOfServiceLevel}";
            this.BeginInvoke((MethodInvoker)delegate { this.txtLogPublish.Text = item + Environment.NewLine + this.txtLogPublish.Text; });
            return Task.CompletedTask;
        }

        private async void btnConnectionSub_Click(object sender, EventArgs e)
        {
            if (brokerAddress.IsNullOrEmpty())
            {
                brokerAddress = this.txbAddress.Text.Trim();
            }

            var brokerPortString = this.txbPort.Text.Trim();
            var clientId = this.txbClientIdSub.Text.Trim();
            if (brokerAddress.IsNullOrEmpty() || brokerPortString.IsNullOrEmpty())
            {
                MessageBox.Show("Broker address or port is not config!");
                return;
            }
            if (!int.TryParse(brokerPortString, out brokerPort))
            {
                MessageBox.Show("Broker port config error!");
                return;
            }
            if (clientId.IsNullOrEmpty())
            {
                MessageBox.Show("Subscriber client'id is not config!");
                return;
            }

            var mqttFactory = new MqttFactory();

            var tlsOptions = new MqttClientTlsOptions
            {
                UseTls = false,
                IgnoreCertificateChainErrors = true,
                IgnoreCertificateRevocationErrors = true,
                AllowUntrustedCertificates = true
            };

            var options = new MqttClientOptions
            {
                ClientId = clientId,
                ProtocolVersion = MqttProtocolVersion.V311,
                ChannelOptions = new MqttClientTcpOptions
                {
                    Server = brokerAddress,
                    Port = brokerPort,
                    TlsOptions = tlsOptions
                }
            };
            options.Credentials = new MqttClientCredentials
            {
                Username = "admin",
                Password = Encoding.UTF8.GetBytes("123456")
            };
            if (options.ChannelOptions == null)
            {
                throw new InvalidOperationException();
            }

            options.CleanSession = true;
            options.KeepAlivePeriod = TimeSpan.FromMinutes(1);
            subscriberClient = mqttFactory.CreateManagedMqttClient();

            this.subscriberClient.UseApplicationMessageReceivedHandler(this.SubHandleReceivedApplicationMessage);
            this.subscriberClient.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnSubsciberConnected);
            this.subscriberClient.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnSubsciberDisconnected);

            await subscriberClient.StartAsync(
             new ManagedMqttClientOptions
             {
                 ClientOptions = options
             });

            this.btnDisconnectionSub.Enabled = true;
            this.btnConnectionSub.Enabled = false;

            this.btnGenerateSub.Enabled = false;
            this.txbClientIdSub.ReadOnly = true;
        }
        private void OnSubsciberDisconnected(MqttClientDisconnectedEventArgs obj)
        {
            string message = $"Subsciber client Disconnected at {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff")}!";
            this.BeginInvoke((MethodInvoker)delegate { this.txtLogSub.Text = message + Environment.NewLine + this.txtLogSub.Text; });
        }

        private void OnSubsciberConnected(MqttClientConnectedEventArgs obj)
        {
            string message = $"Subsciber client Connected at {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff")}!";
            this.BeginInvoke((MethodInvoker)delegate { this.txtLogSub.Text = message + Environment.NewLine + this.txtLogSub.Text; });
        }

        private Task SubHandleReceivedApplicationMessage(MqttApplicationMessageReceivedEventArgs arg)
        {
            var response = ProtobufHelper.BytesToObject<SubpackageResponse>(arg.ApplicationMessage.Payload);
            string s = System.Text.Encoding.UTF8.GetString(arg.ApplicationMessage.Payload);
            var item = $"Timestamp: {DateTime.Now:O} | Topic: {arg.ApplicationMessage.Topic} | Payload: {s}{response?.Id},{response?.IsSuccess} | QoS: {arg.ApplicationMessage.QualityOfServiceLevel}";
            this.BeginInvoke((MethodInvoker)delegate { this.txtLogSub.Text = item + Environment.NewLine + this.txtLogSub.Text; });
            return Task.CompletedTask;
        }

        private async void btnDisconnectionSub_Click(object sender, EventArgs e)
        {
            if (this.subscriberClient == null)
            {
                MessageBox.Show("不存在发布客户端");
                return;
            }
            try
            {
                await this.subscriberClient.StopAsync();
            }
            catch (Exception)
            {

                MessageBox.Show("停止失败");
                return;
            }

            this.subscriberClient = null;
            this.btnConnectionSub.Enabled = true;
            this.btnDisconnectionSub.Enabled = false;

            this.btnGenerateSub.Enabled = true;
            this.txbClientIdSub.ReadOnly = false;
        }

        private void btnGenerateSub_Click(object sender, EventArgs e)
        {
            this.txbClientIdSub.Text = Guid.NewGuid().ToString("N");
        }

        private async void btnSub_ClickAsync(object sender, EventArgs e)
        {
            var subTopic = this.txtSubTopic.Text.Trim();
            if (subTopic.IsNullOrEmpty())
            {
                MessageBox.Show("请输入主题后再进行订阅操作！");
                return;
            }
            if (subscriberClient == null)
            {
                MessageBox.Show("请连接订阅客户端连接后再继续订阅！");
                return;
            }
            if (!subscriberClient.IsConnected)
            {
                MessageBox.Show("请订阅客户端连接后再继续订阅！");
                return;
            }
            var topicFilter = new MqttTopicFilter { Topic = subTopic };
            await subscriberClient.SubscribeAsync(topicFilter);

            this.txtLogSub.Text = "Topic " + subTopic + " is subscribed" + Environment.NewLine + this.txtLogSub.Text;

        }
    }
}
