/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class MqttParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>需要同步的MQTT Topic列表, CSV格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topics")]
        public string Topics{ get; set; }

        /// <summary>
        /// <p>用于控制会话的持久性。cleanSession 为true时，连接时会创建一个全新的会话。 cleanSession = false时，连接时会恢复之前的会话。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CleanSession")]
        public bool? CleanSession{ get; set; }

        /// <summary>
        /// <p>MQTT instance-id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resource")]
        public string Resource{ get; set; }

        /// <summary>
        /// <p>MQTT实例VIP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>MQTT VIP 端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// <p>MQTT实例用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>MQTT实例内账户密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// <p>QoS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qos")]
        public long? Qos{ get; set; }

        /// <summary>
        /// <p>tasks.max 订阅Topic的并发Task个数, 默认为1; 当设置大于1时, 使用Shared Subscription</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTasks")]
        public long? MaxTasks{ get; set; }

        /// <summary>
        /// <p>MQTT 实例的Service VIP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceVip")]
        public string ServiceVip{ get; set; }

        /// <summary>
        /// <p>MQTT实例的VPC ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqVpcId")]
        public string UniqVpcId{ get; set; }

        /// <summary>
        /// <p>是否为自建集群, MQTT只支持非自建集群</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelfBuilt")]
        public bool? SelfBuilt{ get; set; }

        /// <summary>
        /// <p>MQTT消息过滤sql语句</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlFilter")]
        public string SqlFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Topics", this.Topics);
            this.SetParamSimple(map, prefix + "CleanSession", this.CleanSession);
            this.SetParamSimple(map, prefix + "Resource", this.Resource);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "Qos", this.Qos);
            this.SetParamSimple(map, prefix + "MaxTasks", this.MaxTasks);
            this.SetParamSimple(map, prefix + "ServiceVip", this.ServiceVip);
            this.SetParamSimple(map, prefix + "UniqVpcId", this.UniqVpcId);
            this.SetParamSimple(map, prefix + "SelfBuilt", this.SelfBuilt);
            this.SetParamSimple(map, prefix + "SqlFilter", this.SqlFilter);
        }
    }
}

